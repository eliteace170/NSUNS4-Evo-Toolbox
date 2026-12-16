using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace NSUNS4_Character_Manager
{
    /// <summary>
    /// Lossless NUCC container reader/writer. Payload layouts belong to the individual editors.
    /// Page-local slots and global reference targets are deliberately separate index spaces.
    /// </summary>
    internal sealed class XfbinContainer
    {
        private static readonly Encoding TableEncoding = Encoding.GetEncoding(932, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        internal sealed class Chunk
        {
            internal int LocalIndex, Version, Attribute;
            internal int Offset = -1, Size;
            internal byte[] Replacement;
        }

        internal sealed class Page
        {
            internal readonly List<int> Maps = new List<int>();
            internal readonly List<Reference> References = new List<Reference>();
            internal readonly List<Chunk> Chunks = new List<Chunk>();
        }

        internal sealed class Map
        {
            internal int Type, Path, Name;
        }

        internal sealed class Reference
        {
            internal int Name, Map;
        }

        // Retain original string bytes, including encodings and padding we do not interpret.
        private sealed class Strings
        {
            internal readonly List<string> Values = new List<string>();
            internal readonly List<byte[]> Bytes = new List<byte[]>();
            private readonly Dictionary<string, int> lookup = new Dictionary<string, int>(StringComparer.Ordinal);

            internal int Add(string text)
            {
                text = text ?? string.Empty;
                if (text.IndexOf('\0') >= 0) throw new ArgumentException("XFBIN names cannot contain NUL characters.");
                int index;
                if (lookup.TryGetValue(text, out index)) return index;
                byte[] encoded = TableEncoding.GetBytes(text + "\0");
                index = Values.Count;
                Values.Add(text);
                Bytes.Add(encoded);
                lookup.Add(text, index);
                return index;
            }

            internal void Read(byte[] source, ref int position, int count, int size)
            {
                Require(source, position, size);
                if (count > size) throw Invalid("String count exceeds its table size.");
                int end = position + size;
                for (int i = 0; i < count; i++)
                {
                    int start = position;
                    while (position < end && source[position] != 0) position++;
                    if (position == end) throw Invalid("Unterminated table string.");
                    string text;
                    try { text = TableEncoding.GetString(source, start, position - start); }
                    catch (DecoderFallbackException ex) { throw new InvalidDataException("Invalid CP932 table string.", ex); }
                    Values.Add(text);
                    if (!lookup.ContainsKey(text)) lookup.Add(text, i);
                    Bytes.Add(Slice(source, start, ++position - start));
                }
                if (position != end) throw Invalid("String table size does not match its contents.");
            }

            internal int Size { get { return Bytes.Sum(bytes => bytes.Length); } }
            internal void Write(Stream stream) { foreach (byte[] bytes in Bytes) stream.Write(bytes, 0, bytes.Length); }
        }

        internal readonly byte[] Source;
        internal readonly List<Page> Pages = new List<Page>();
        private readonly Strings types = new Strings(), paths = new Strings(), names = new Strings();
        private readonly List<Map> maps = new List<Map>();
        private readonly List<int> unusedMaps = new List<int>();
        private readonly List<Reference> unusedReferences = new List<Reference>();
        private readonly int prefixSize;
        private readonly int tableSizeBias;
        private bool tableChanged;

        internal XfbinContainer(byte[] source)
        {
            Source = source;
            Require(source, 0, 0x44);
            if (source[0] != 'N' || source[1] != 'U' || source[2] != 'C' || source[3] != 'C')
                throw Invalid("Invalid NUCC signature.");
            int mapCount = Count(source, 0x34), mapSize = Count(source, 0x38);
            int indexCount = Count(source, 0x3C), referenceCount = Count(source, 0x40);
            if ((long)mapCount * 12 != mapSize) throw Invalid("Invalid chunk-map table size.");
            int position = 0x44;
            types.Read(source, ref position, Count(source, 0x1C), Count(source, 0x20));
            paths.Read(source, ref position, Count(source, 0x24), Count(source, 0x28));
            names.Read(source, ref position, Count(source, 0x2C), Count(source, 0x30));
            position = checked((int)(((long)position + 3) & ~3L));
            long end = (long)position + mapSize + (long)referenceCount * 8 + (long)indexCount * 4;
            if (end > source.Length) throw Invalid("Truncated chunk table.");
            for (int i = 0; i < mapCount; i++, position += 12)
            {
                var map = new Map { Type = Count(source, position), Path = Count(source, position + 4), Name = Count(source, position + 8) };
                if (map.Type >= types.Values.Count || map.Path >= paths.Values.Count || map.Name >= names.Values.Count)
                    throw Invalid("Chunk map refers outside a string table.");
                maps.Add(map);
            }
            var references = new List<Reference>();
            for (int i = 0; i < referenceCount; i++, position += 8)
            {
                var reference = new Reference { Name = Count(source, position), Map = Count(source, position + 4) };
                if (reference.Name >= names.Values.Count || reference.Map >= maps.Count) throw Invalid("Invalid chunk reference.");
                references.Add(reference);
            }
            var indices = new List<int>();
            for (int i = 0; i < indexCount; i++, position += 4)
            {
                int index = Count(source, position);
                if (index >= maps.Count) throw Invalid("Invalid global chunk-map index.");
                indices.Add(index);
            }
            prefixSize = position;
            // Files in circulation use more than one table-size convention. Preserve the
            // source convention when rebuilding instead of rewriting unrelated header fields.
            tableSizeBias = checked(Count(source, 0x10) - (prefixSize - 0x1C - referenceCount * 8));
            int pageStart = 0, referenceStart = 0;
            while (position < source.Length)
            {
                var page = new Page();
                while (true)
                {
                    Require(source, position, 12);
                    var chunk = new Chunk
                    {
                        Offset = position, Size = Count(source, position), LocalIndex = Count(source, position + 4),
                        Version = source[position + 8] * 256 + source[position + 9],
                        Attribute = source[position + 10] * 256 + source[position + 11]
                    };
                    Require(source, position + 12, chunk.Size);
                    if ((long)pageStart + chunk.LocalIndex >= indices.Count) throw Invalid("Invalid page-local chunk index.");
                    string type = types.Values[maps[indices[pageStart + chunk.LocalIndex]].Type];
                    page.Chunks.Add(chunk);
                    position += 12 + chunk.Size;
                    if (type != "nuccChunkPage") continue;
                    if (chunk.Size < 8) throw Invalid("Truncated page terminator.");
                    int pageSize = Count(source, chunk.Offset + 12), refSize = Count(source, chunk.Offset + 16);
                    if ((long)pageStart + pageSize > indices.Count || (long)referenceStart + refSize > references.Count)
                        throw Invalid("Page tables exceed the container tables.");
                    if (page.Chunks.Any(c => c.LocalIndex >= pageSize)) throw Invalid("Chunk index exceeds its page's slots.");
                    page.Maps.AddRange(indices.GetRange(pageStart, pageSize));
                    page.References.AddRange(references.GetRange(referenceStart, refSize));
                    pageStart += pageSize;
                    referenceStart += refSize;
                    Pages.Add(page);
                    break;
                }
            }
            // Keep unassigned tail slots for files that carry additional index metadata.
            unusedMaps.AddRange(indices.Skip(pageStart));
            unusedReferences.AddRange(references.Skip(referenceStart));
        }

        internal XfbinParserChunkMap Identity(int mapIndex)
        {
            Map map = maps[mapIndex];
            return new XfbinParserChunkMap { Type = types.Values[map.Type], Path = paths.Values[map.Path], Name = names.Values[map.Name] };
        }

        internal XfbinParserChunkMap Identity(Page page, Chunk chunk) { return Identity(page.Maps[chunk.LocalIndex]); }
        internal string Type(Page page, Chunk chunk) { return types.Values[maps[page.Maps[chunk.LocalIndex]].Type]; }
        internal string ReferenceName(Reference reference) { return names.Values[reference.Name]; }
        internal static bool IsControl(string type) { return type == "nuccChunkNull" || type == "nuccChunkPage" || type == "nuccChunkIndex"; }
        internal byte[] Data(Chunk chunk) { return chunk.Replacement == null ? Slice(Source, chunk.Offset + 12, chunk.Size) : (byte[])chunk.Replacement.Clone(); }

        internal void Replace(Chunk chunk, byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            chunk.Replacement = (byte[])data.Clone();
        }

        internal void Rename(Page page, Chunk chunk, XfbinParserChunkMap identity)
        {
            int index = page.Maps[chunk.LocalIndex];
            if (Same(Identity(index), identity)) return;
            // Mutate the global identity so references in other pages still target this chunk.
            maps[index] = ToMap(identity);
            tableChanged = true;
        }

        private Map ToMap(XfbinParserChunkMap identity)
        {
            return new Map { Type = types.Add(identity.Type), Path = paths.Add(identity.Path), Name = names.Add(identity.Name) };
        }

        private int AddMap(XfbinParserChunkMap identity)
        {
            Map value = ToMap(identity);
            int index = maps.FindIndex(m => m.Type == value.Type && m.Path == value.Path && m.Name == value.Name);
            if (index >= 0) return index;
            maps.Add(value);
            return maps.Count - 1;
        }

        internal Page AddPage(int version, int attribute)
        {
            var page = new Page();
            page.Maps.Add(AddMap(new XfbinParserChunkMap { Type = "nuccChunkNull", Name = "", Path = "" }));
            page.Maps.Add(AddMap(new XfbinParserChunkMap { Type = "nuccChunkPage", Name = "Page0", Path = "" }));
            page.Maps.Add(AddMap(new XfbinParserChunkMap { Type = "nuccChunkIndex", Name = "index", Path = "" }));
            page.Chunks.Add(new Chunk { LocalIndex = 0, Version = version, Attribute = attribute, Replacement = new byte[0] });
            page.Chunks.Add(new Chunk { LocalIndex = 1, Version = version, Attribute = attribute, Replacement = new byte[8] });
            Pages.Add(page);
            tableChanged = true;
            return page;
        }

        internal Chunk AddChunk(Page page, XfbinParserChunkMap identity, byte[] data, int version, int attribute)
        {
            var chunk = new Chunk { LocalIndex = page.Maps.Count, Version = version, Attribute = attribute, Replacement = (byte[])data.Clone() };
            page.Maps.Add(AddMap(identity));
            page.Chunks.Insert(page.Chunks.Count - 1, chunk);
            tableChanged = true;
            return chunk;
        }

        internal void RemoveBinaryChunk(Page page, Chunk chunk)
        {
            page.Chunks.Remove(chunk);
            // Drop a dedicated binary page. Shared pages keep their map slots and references.
            if (page.Maps.Count != 4 || page.References.Count != 0
                || Identity(page.Maps[3]).Type != "nuccChunkIndex"
                || page.Chunks.Last().LocalIndex != 2
                || page.Chunks.Take(page.Chunks.Count - 1).Any(c => c.LocalIndex != 0 || c.Size != 0
                    || Type(page, c) != "nuccChunkNull"))
                return;

            if (page.Chunks.Count != 2)
            {
                // Some containers store a leading null frame before the first page.
                if (page.Chunks.Count != 3 || Pages.Count < 2 || Pages[0] != page
                    || !Same(Identity(page.Maps[0]), Identity(Pages[1].Maps[0])))
                    return;
                Pages[1].Chunks.Insert(0, page.Chunks[0]);
            }

            Pages.Remove(page);
            tableChanged = true;
        }

        internal void ReorderPages(IList<Page> orderedPages)
        {
            if (orderedPages == null) throw new ArgumentNullException(nameof(orderedPages));
            var managed = new HashSet<Page>(orderedPages);
            if (managed.Count != orderedPages.Count) throw new ArgumentException("A page was selected more than once.", nameof(orderedPages));
            foreach (Page page in orderedPages)
                if (!Pages.Contains(page)) throw new ArgumentException("Page does not belong to this container.", nameof(orderedPages));

            var currentManaged = Pages.Where(managed.Contains).ToList();
            if (currentManaged.SequenceEqual(orderedPages)) return;

            int firstIndex = Pages.FindIndex(managed.Contains);
            Pages.RemoveAll(managed.Contains);
            if (firstIndex < 0 || firstIndex > Pages.Count) firstIndex = Pages.Count;
            Pages.InsertRange(firstIndex, orderedPages);
            tableChanged = true;
        }

        internal void SetMaps(Page page, Chunk target, List<XfbinParserChunkMap> references)
        {
            var identities = new List<XfbinParserChunkMap>(references);
            // Resource payloads store local slots. Preserve their slots unless this page's
            // sole payload is the target whose editor explicitly rebuilt those references.
            foreach (var chunk in page.Chunks)
            {
                XfbinParserChunkMap identity = Identity(page, chunk);
                if (!identities.Any(m => Same(m, identity))) identities.Add(identity);
            }
            foreach (int index in page.Maps)
            {
                var identity = Identity(index);
                if (!identities.Any(m => Same(m, identity))) identities.Add(identity);
            }
            var newSlots = page.Chunks.Select(chunk => identities.FindIndex(m => Same(m, Identity(page, chunk)))).ToList();
            bool hasOtherPayload = page.Chunks.Any(c => c != target && !IsControl(Type(page, c)) && (c.Replacement == null ? c.Size : c.Replacement.Length) > 0);
            if (hasOtherPayload)
            {
                for (int i = 0; i < page.Maps.Count; i++)
                    if (i >= identities.Count || !Same(Identity(page.Maps[i]), identities[i]))
                        throw new InvalidOperationException("Cannot reorder shared page slots while other chunk payloads use them. Edit a page with one data chunk or retain the existing slot order.");
            }
            var rebuilt = identities.Select(AddMap).ToList();
            if (page.Maps.SequenceEqual(rebuilt)) return;
            for (int i = 0; i < page.Chunks.Count; i++) page.Chunks[i].LocalIndex = newSlots[i];
            page.Maps.Clear();
            page.Maps.AddRange(rebuilt);
            tableChanged = true;
        }

        internal static bool Same(XfbinParserChunkMap a, XfbinParserChunkMap b)
        {
            return a.Type == b.Type && a.Path == b.Path && a.Name == b.Name;
        }

        internal static void ValidateIdentity(XfbinParserChunkMap identity)
        {
            foreach (string value in new[] { identity.Type, identity.Path, identity.Name })
            {
                if (value == null || value.IndexOf('\0') >= 0) throw new ArgumentException("XFBIN identities require strings without NUL characters.");
                // Validate the complete edit before modifying any shared string/map tables.
                TableEncoding.GetByteCount(value);
            }
        }

        internal void Write(Stream output)
        {
            if (!tableChanged) output.Write(Source, 0, prefixSize);
            else WriteTables(output);
            foreach (Page page in Pages)
            foreach (Chunk chunk in page.Chunks)
            {
                byte[] data = chunk.Replacement;
                int size = data == null ? chunk.Size : data.Length;
                bool terminator = Type(page, chunk) == "nuccChunkPage";
                if (terminator && tableChanged)
                {
                    data = Data(chunk);
                    PutWord(data, 0, page.Maps.Count);
                    PutWord(data, 4, page.References.Count);
                }
                Word(output, size); Word(output, chunk.LocalIndex);
                output.WriteByte((byte)(chunk.Version >> 8)); output.WriteByte((byte)chunk.Version);
                output.WriteByte((byte)(chunk.Attribute >> 8)); output.WriteByte((byte)chunk.Attribute);
                if (data == null) output.Write(Source, chunk.Offset + 12, size);
                else output.Write(data, 0, data.Length);
            }
        }

        private void WriteTables(Stream output)
        {
            int indexCount = checked(Pages.Sum(p => p.Maps.Count) + unusedMaps.Count);
            int refCount = checked(Pages.Sum(p => p.References.Count) + unusedReferences.Count);
            long stringsEnd = 0x44L + types.Size + paths.Size + names.Size;
            int padding = (int)((4 - stringsEnd % 4) % 4);
            int tableSize = checked((int)(stringsEnd + padding - 0x1C + (long)maps.Count * 12 + (long)indexCount * 4 + tableSizeBias));
            byte[] header = Slice(Source, 0, 0x1C);
            PutWord(header, 0x10, tableSize);
            output.Write(header, 0, header.Length);
            Word(output, types.Values.Count); Word(output, types.Size);
            Word(output, paths.Values.Count); Word(output, paths.Size);
            Word(output, names.Values.Count); Word(output, names.Size);
            Word(output, maps.Count); Word(output, checked(maps.Count * 12));
            Word(output, indexCount); Word(output, refCount);
            types.Write(output); paths.Write(output); names.Write(output);
            for (int i = 0; i < padding; i++) output.WriteByte(0);
            foreach (Map map in maps) { Word(output, map.Type); Word(output, map.Path); Word(output, map.Name); }
            foreach (Reference reference in Pages.SelectMany(p => p.References).Concat(unusedReferences))
            { Word(output, reference.Name); Word(output, reference.Map); }
            foreach (int index in Pages.SelectMany(p => p.Maps).Concat(unusedMaps)) Word(output, index);
        }

        internal static void WriteFile(string path, Action<Stream> write)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Output path is required.", nameof(path));
            string fullPath = Path.GetFullPath(path);
            string temporary = Path.Combine(Path.GetDirectoryName(fullPath), ".xfbin-" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                { write(stream); stream.Flush(true); }
                if (File.Exists(fullPath)) File.Replace(temporary, fullPath, null);
                else File.Move(temporary, fullPath);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }

        internal static int Count(byte[] source, int offset)
        {
            Require(source, offset, 4);
            uint value = (uint)(source[offset] << 24 | source[offset + 1] << 16 | source[offset + 2] << 8 | source[offset + 3]);
            if (value > int.MaxValue) throw Invalid("XFBIN count or offset exceeds supported file size.");
            return (int)value;
        }

        internal static void Word(Stream stream, int value)
        {
            stream.WriteByte((byte)(value >> 24)); stream.WriteByte((byte)(value >> 16));
            stream.WriteByte((byte)(value >> 8)); stream.WriteByte((byte)value);
        }

        private static void PutWord(byte[] bytes, int offset, int value)
        {
            bytes[offset] = (byte)(value >> 24); bytes[offset + 1] = (byte)(value >> 16);
            bytes[offset + 2] = (byte)(value >> 8); bytes[offset + 3] = (byte)value;
        }

        private static byte[] Slice(byte[] source, int offset, int size)
        {
            Require(source, offset, size);
            var result = new byte[size];
            Buffer.BlockCopy(source, offset, result, 0, size);
            return result;
        }

        private static void Require(byte[] source, int offset, int size)
        {
            if (source == null || offset < 0 || size < 0 || offset > source.Length - size) throw Invalid("Truncated XFBIN data.");
        }

        private static InvalidDataException Invalid(string message) { return new InvalidDataException(message); }
    }
}
