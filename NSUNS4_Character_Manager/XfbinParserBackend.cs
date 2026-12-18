using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NSUNS4_Character_Manager
{
    /// <summary>
    /// In-process XFBIN container editing shared by the toolbox editors. The historical
    /// class name is retained for callers; no external parser or unpack folder is used.
    /// BinaryData is the complete raw chunk payload, including any payload-specific prefix.
    /// </summary>
    public sealed class XfbinParserBackend : IDisposable
    {
        private const string BinaryChunkType = "nuccChunkBinary";
        private readonly XfbinContainer container;
        private readonly bool preserveContainerBytes;
        private bool disposed;

        public string SourceFilePath { get; private set; }
        // Compatibility property: parsing never creates a working directory.
        public string WorkingDirectory { get { return null; } }

        public XfbinParserBackend(string sourceFilePath) : this(sourceFilePath, false) { }

        public XfbinParserBackend(string sourceFilePath, bool preserveContainerBytes)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath))
                throw new ArgumentException("Source XFBIN path is required.", nameof(sourceFilePath));
            SourceFilePath = Path.GetFullPath(sourceFilePath);
            this.preserveContainerBytes = preserveContainerBytes;
            container = new XfbinContainer(File.ReadAllBytes(SourceFilePath));
        }

        private XfbinParserBackend(string sourceFilePath, byte[] source)
        {
            SourceFilePath = sourceFilePath;
            container = new XfbinContainer(source);
        }

        internal XfbinParserBackend ForkOriginal()
        {
            EnsureOpen();
            return new XfbinParserBackend(SourceFilePath, container.Source);
        }

        internal XfbinBinaryChunkItem AddBinaryChunkPage(string name, string path, byte[] data, int version, int attribute)
        {
            EnsureOpen();
            var identity = new XfbinParserChunkMap { Name = name, Path = path, Type = BinaryChunkType };
            XfbinContainer.ValidateIdentity(identity);
            var page = container.AddPage(version, attribute);
            var chunk = container.AddChunk(page, identity, data, version, attribute);
            container.SetMaps(page, chunk, new List<XfbinParserChunkMap>
            {
                container.Identity(page, page.Chunks[0]),
                identity,
                container.Identity(page, page.Chunks[page.Chunks.Count - 1]),
                container.Identity(page.Maps[2])
            });
            return Item(page, chunk, container.Pages.Count - 1, 0);
        }

        internal void ReorderBinaryChunkPages(IList<XfbinBinaryChunkItem> orderedItems)
        {
            EnsureOpen();
            if (orderedItems == null) throw new ArgumentNullException(nameof(orderedItems));
            var pages = new List<XfbinContainer.Page>(orderedItems.Count);
            var seenPages = new HashSet<XfbinContainer.Page>();
            foreach (var item in orderedItems)
            {
                ValidateItem(item);
                string type = container.Type(item.SourcePage, item.SourceChunk);
                if (!string.Equals(type, BinaryChunkType, StringComparison.OrdinalIgnoreCase) || XfbinContainer.IsControl(type))
                    throw new ArgumentException("Only binary chunks can be reordered.", nameof(orderedItems));
                if (!seenPages.Add(item.SourcePage))
                    throw new InvalidOperationException("Cannot reorder multiple binary chunks stored on the same page.");
                if (item.SourcePage.Chunks.Count(chunk => !XfbinContainer.IsControl(container.Type(item.SourcePage, chunk))) != 1)
                    throw new InvalidOperationException("Cannot reorder a page that contains multiple data chunks.");
                pages.Add(item.SourcePage);
            }
            container.ReorderPages(pages);
        }

        internal void RemoveBinaryChunk(XfbinBinaryChunkItem item)
        {
            ValidateItem(item);
            container.RemoveBinaryChunk(item.SourcePage, item.SourceChunk);
        }

        internal void RenameBinaryChunk(XfbinBinaryChunkItem item, string name, string path)
        {
            ValidateItem(item);
            var identity = new XfbinParserChunkMap { Name = name, Path = path, Type = BinaryChunkType };
            XfbinContainer.ValidateIdentity(identity);
            container.Rename(item.SourcePage, item.SourceChunk, identity);
        }

        public List<XfbinBinaryChunkPage> GetBinaryChunkPages() { return GetChunkPages(BinaryChunkType); }
        public List<XfbinBinaryChunkItem> GetBinaryChunks() { return GetChunkItems(BinaryChunkType); }

        public List<XfbinBinaryChunkItem> GetChunkItems(string chunkType)
        {
            EnsureOpen();
            var result = new List<XfbinBinaryChunkItem>();
            for (int pageIndex = 0; pageIndex < container.Pages.Count; pageIndex++)
            {
                XfbinContainer.Page page = container.Pages[pageIndex];
                int itemIndex = 0;
                foreach (XfbinContainer.Chunk chunk in page.Chunks)
                {
                    string type = container.Type(page, chunk);
                    if (XfbinContainer.IsControl(type)) continue;
                    if (string.Equals(type, chunkType, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Add(Item(page, chunk, pageIndex, itemIndex));
                    }
                    itemIndex++;
                }
            }
            return result;
        }

        public List<XfbinBinaryChunkPage> GetChunkPages(string chunkType)
        {
            EnsureOpen();
            var result = new List<XfbinBinaryChunkPage>();
            var definitions = new Dictionary<int, XfbinParserPageDefinition>();
            foreach (XfbinBinaryChunkItem item in GetChunkItems(chunkType))
            {
                XfbinParserPageDefinition definition;
                if (!definitions.TryGetValue(item.PageIndex, out definition))
                {
                    definition = Definition(item.SourcePage);
                    definitions.Add(item.PageIndex, definition);
                }
                result.Add(new XfbinBinaryChunkPage
                {
                    Index = item.PageIndex, BinaryFileName = item.FileName, BinaryData = item.BinaryData,
                    ChunkName = item.ChunkName, ChunkPath = item.ChunkPath, ChunkType = item.ChunkType,
                    Version = item.Version, VersionAttribute = item.VersionAttribute, Definition = definition
                });
            }
            return result;
        }

        private XfbinParserPageDefinition Definition(XfbinContainer.Page page)
        {
            return new XfbinParserPageDefinition
            {
                ChunkMaps = page.Maps.Select(container.Identity).ToList(),
                ChunkReferences = page.References.Select(reference => (object)new XfbinParserChunkReference
                {
                    Name = container.ReferenceName(reference), Chunk = container.Identity(reference.Map)
                }).ToList(),
                Chunks = page.Chunks.Where(chunk => !XfbinContainer.IsControl(container.Type(page, chunk)))
                    .Select(chunk => new XfbinParserChunkEntry
                    {
                        Chunk = container.Identity(page, chunk), FileName = FileName(container.Identity(page, chunk)),
                        Version = chunk.Version, VersionAttribute = chunk.Attribute
                    }).ToList()
            };
        }

        public XfbinBinaryChunkItem FindBinaryChunkItem(string chunkName) { return FindChunkItem(chunkName, BinaryChunkType); }
        public XfbinBinaryChunkItem FindChunkItem(string chunkName, string chunkType)
        {
            EnsureOpen();
            for (int pageIndex = 0; pageIndex < container.Pages.Count; pageIndex++)
            {
                var page = container.Pages[pageIndex];
                int itemIndex = 0;
                foreach (var chunk in page.Chunks)
                {
                    string type = container.Type(page, chunk);
                    if (XfbinContainer.IsControl(type)) continue;
                    if (string.Equals(type, chunkType, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(container.Identity(page, chunk).Name, chunkName, StringComparison.OrdinalIgnoreCase))
                        return Item(page, chunk, pageIndex, itemIndex);
                    itemIndex++;
                }
            }
            return null;
        }

        private XfbinBinaryChunkItem Item(XfbinContainer.Page page, XfbinContainer.Chunk chunk, int pageIndex, int itemIndex)
        {
            XfbinParserChunkMap identity = container.Identity(page, chunk);
            return new XfbinBinaryChunkItem
            {
                Owner = this, SourcePage = page, SourceChunk = chunk,
                PageIndex = pageIndex, ChunkIndex = itemIndex,
                FileName = FileName(identity), BinaryData = container.Data(chunk),
                ChunkName = identity.Name, ChunkPath = identity.Path, ChunkType = identity.Type,
                Version = chunk.Version, VersionAttribute = chunk.Attribute
            };
        }

        /// <summary>Replaces an exact chunk, including chunks sharing a name in different pages.</summary>
        public void ReplaceChunkData(XfbinBinaryChunkItem item, byte[] data)
        {
            ValidateItem(item);
            container.Replace(item.SourceChunk, data);
        }

        public void UpsertBinaryChunk(string oldChunkName, string newChunkName, string chunkPath, byte[] chunkData)
        {
            // A replaced chunk keeps the version the file already had; only new chunks get 99/37494.
            EnsureOpen();
            XfbinBinaryChunkItem existing = string.IsNullOrWhiteSpace(oldChunkName) ? null : FindChunkItem(oldChunkName, BinaryChunkType);
            if (existing == null && !string.IsNullOrWhiteSpace(newChunkName))
                existing = FindChunkItem(newChunkName, BinaryChunkType);
            int version = existing != null ? existing.SourceChunk.Version : 99;
            int versionAttribute = existing != null ? existing.SourceChunk.Attribute : 37494;
            UpsertChunk(oldChunkName, newChunkName, BinaryChunkType, chunkPath, ".binary", chunkData, version, versionAttribute);
        }

        public void UpsertChunk(string oldChunkName, string newChunkName, string chunkType, string chunkPath,
            string fileExtension, byte[] chunkData, int version, int versionAttribute)
        {
            EnsureOpen();
            if (string.IsNullOrWhiteSpace(newChunkName)) throw new ArgumentException("Chunk name is required.", nameof(newChunkName));
            if (string.IsNullOrWhiteSpace(chunkType) || XfbinContainer.IsControl(chunkType)) throw new ArgumentException("A data chunk type is required.", nameof(chunkType));
            if (chunkData == null) throw new ArgumentNullException(nameof(chunkData));
            if (version < 0 || version > ushort.MaxValue || versionAttribute < 0 || versionAttribute > ushort.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(version), "Chunk version and attribute must fit in 16 bits.");
            if (newChunkName.IndexOf('\0') >= 0 || chunkType.IndexOf('\0') >= 0 || (chunkPath ?? "").IndexOf('\0') >= 0)
                throw new ArgumentException("XFBIN names cannot contain NUL characters.");
            var identity = new XfbinParserChunkMap { Name = newChunkName, Type = chunkType, Path = chunkPath ?? string.Empty };
            XfbinContainer.ValidateIdentity(identity);
            var existing = string.IsNullOrWhiteSpace(oldChunkName) ? null : FindChunkItem(oldChunkName, chunkType);
            existing = existing ?? FindChunkItem(newChunkName, chunkType);
            if (existing != null)
            {
                container.Rename(existing.SourcePage, existing.SourceChunk, identity);
                container.Replace(existing.SourceChunk, chunkData);
                existing.SourceChunk.Version = version;
                existing.SourceChunk.Attribute = versionAttribute;
                return;
            }
            XfbinContainer.Page target = null;
            // Binary parameters can share pages. Resource chunks need their own local
            // slots because their editors may subsequently change payload references.
            if (chunkType == BinaryChunkType)
            {
                int bestCount = 0;
                foreach (var page in container.Pages)
                {
                    var matches = page.Chunks.Where(chunk => container.Type(page, chunk) == chunkType).ToList();
                    if (matches.Any(chunk => ChunkDirectory(container.Identity(page, chunk).Path) == ChunkDirectory(chunkPath)))
                    { target = page; break; }
                    if (matches.Count > bestCount) { target = page; bestCount = matches.Count; }
                }
            }
            if (target == null) target = container.AddPage(version, versionAttribute);
            container.AddChunk(target, identity, chunkData, version, versionAttribute);
        }

        public void DeleteBinaryChunk(string chunkName) { DeleteChunk(chunkName, BinaryChunkType); }
        public void DeleteChunk(string chunkName, string chunkType)
        {
            EnsureOpen();
            XfbinBinaryChunkItem item = FindChunkItem(chunkName, chunkType);
            if (item == null) return;
            // Keep slots/reference-only maps: removing one would silently retarget opaque
            // payload references. Never delete unrelated chunks just because they share a page.
            item.SourcePage.Chunks.RemoveAll(chunk =>
            {
                var identity = container.Identity(item.SourcePage, chunk);
                return string.Equals(identity.Type, chunkType, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(identity.Name, chunkName, StringComparison.OrdinalIgnoreCase);
            });
        }

        public void SetChunkPageChunkMaps(string chunkName, string chunkType, List<XfbinParserChunkMap> referenceChunkMaps)
        {
            EnsureOpen();
            var item = FindChunkItem(chunkName, chunkType);
            if (item == null) throw new InvalidOperationException("Chunk page was not found for chunk map update: " + chunkName);
            var references = (referenceChunkMaps ?? new List<XfbinParserChunkMap>()).Where(x => x != null)
                .Select(x => new XfbinParserChunkMap { Type = x.Type ?? "", Name = x.Name ?? "", Path = x.Path ?? "" }).ToList();
            if (references.Any(x => x.Type.IndexOf('\0') >= 0 || x.Name.IndexOf('\0') >= 0 || x.Path.IndexOf('\0') >= 0))
                throw new ArgumentException("XFBIN names cannot contain NUL characters.", nameof(referenceChunkMaps));
            foreach (var reference in references) XfbinContainer.ValidateIdentity(reference);
            container.SetMaps(item.SourcePage, item.SourceChunk, references);
        }

        public void RepackTo(string outputPath)
        {
            EnsureOpen();
            XfbinContainer.WriteFile(outputPath, container.Write);
        }

        /// <summary>
        /// Save selected binary bodies against the original snapshot. Apart from their size
        /// words and bodies, every original byte is retained. This does not change the session.
        /// </summary>
        public void SaveBinaryChunkEditsTo(string outputPath, IDictionary<XfbinBinaryChunkItem, byte[]> edits)
        {
            EnsureOpen();
            if (!preserveContainerBytes) throw new InvalidOperationException("Open the backend with preserveContainerBytes enabled before saving binary edits.");
            if (edits == null) throw new ArgumentNullException(nameof(edits));
            var replacements = new SortedDictionary<int, Tuple<int, byte[]>>();
            foreach (var edit in edits)
            {
                ValidateItem(edit.Key);
                XfbinContainer.Chunk chunk = edit.Key.SourceChunk;
                if (container.Type(edit.Key.SourcePage, chunk) != BinaryChunkType || chunk.Offset < 0 || edit.Value == null)
                    throw new ArgumentException("Only original binary chunk bodies can be replaced.", nameof(edits));
                if (replacements.ContainsKey(chunk.Offset)) throw new ArgumentException("A binary chunk was selected more than once.", nameof(edits));
                replacements.Add(chunk.Offset, Tuple.Create(chunk.Size, edit.Value));
            }
            XfbinContainer.WriteFile(outputPath, output =>
            {
                byte[] source = container.Source;
                int cursor = 0;
                foreach (var replacement in replacements)
                {
                    int offset = replacement.Key;
                    byte[] data = replacement.Value.Item2;
                    output.Write(source, cursor, offset - cursor);
                    XfbinContainer.Word(output, data.Length);
                    output.Write(source, offset + 4, 8);
                    output.Write(data, 0, data.Length);
                    cursor = offset + 12 + replacement.Value.Item1;
                }
                output.Write(source, cursor, source.Length - cursor);
            });
        }

        private void ValidateItem(XfbinBinaryChunkItem item)
        {
            EnsureOpen();
            if (item == null || item.Owner != this || item.SourcePage == null || item.SourceChunk == null
                || !item.SourcePage.Chunks.Contains(item.SourceChunk))
                throw new ArgumentException("Chunk does not belong to this open parser session.", nameof(item));
        }

        private static string FileName(XfbinParserChunkMap map)
        {
            string extension = map.Type.StartsWith("nuccChunk", StringComparison.Ordinal) ? map.Type.Substring(9).ToLowerInvariant() : "chunk";
            return map.Name + "." + extension;
        }
        private static string ChunkDirectory(string path)
        {
            string normalized = (path ?? "").Replace('\\', '/');
            int slash = normalized.LastIndexOf('/');
            return slash < 0 ? normalized : normalized.Substring(0, slash);
        }
        private void EnsureOpen() { if (disposed) throw new ObjectDisposedException(nameof(XfbinParserBackend)); }
        public void Dispose() { disposed = true; }
    }

    public sealed class XfbinBinaryChunkPage
    {
        public int Index;
        // Legacy filesystem fields are null: use BinaryData and Definition instead.
        public string DirectoryPath;
        public string PageJsonPath;
        public string BinaryFileName;
        public byte[] BinaryData;
        public string ChunkName;
        public string ChunkPath;
        public string ChunkType;
        public int Version;
        public int VersionAttribute;
        public XfbinParserPageDefinition Definition;
    }

    public sealed class XfbinBinaryChunkItem
    {
        internal XfbinParserBackend Owner;
        internal XfbinContainer.Page SourcePage;
        internal XfbinContainer.Chunk SourceChunk;
        public int PageIndex;
        public int ChunkIndex;
        // Legacy filesystem fields are null. Use ReplaceChunkData to save an exact item.
        public string DirectoryPath;
        public string PageJsonPath;
        public string FileName;
        public string FilePath;
        public byte[] BinaryData;
        public string ChunkName;
        public string ChunkPath;
        public string ChunkType;
        public int Version;
        public int VersionAttribute;
    }

    public sealed class XfbinParserPageDefinition
    {
        public List<XfbinParserChunkMap> ChunkMaps;
        public List<object> ChunkReferences;
        public List<XfbinParserChunkEntry> Chunks;

        /// <summary>Deep copy; chunk references of unknown types are kept as the same objects.</summary>
        public XfbinParserPageDefinition Clone()
        {
            return new XfbinParserPageDefinition
            {
                ChunkMaps = ChunkMaps == null ? null : ChunkMaps.Select(x => x == null ? null : x.Clone()).ToList(),
                ChunkReferences = ChunkReferences == null ? null : ChunkReferences
                    .Select(x => x is XfbinParserChunkReference reference ? reference.Clone() : x).ToList(),
                Chunks = Chunks == null ? null : Chunks.Select(x => x == null ? null : x.Clone()).ToList()
            };
        }
    }
    public sealed class XfbinParserChunkEntry
    {
        public string FileName;
        public int Version;
        public int VersionAttribute;
        public XfbinParserChunkMap Chunk;

        public XfbinParserChunkEntry Clone()
        {
            return new XfbinParserChunkEntry { FileName = FileName, Version = Version, VersionAttribute = VersionAttribute, Chunk = Chunk == null ? null : Chunk.Clone() };
        }
    }
    public sealed class XfbinParserChunkMap
    {
        public string Name;
        public string Type;
        public string Path;

        public XfbinParserChunkMap Clone()
        {
            return new XfbinParserChunkMap { Name = Name, Type = Type, Path = Path };
        }
    }
    public sealed class XfbinParserChunkReference
    {
        public string Name;
        public XfbinParserChunkMap Chunk;

        public XfbinParserChunkReference Clone()
        {
            return new XfbinParserChunkReference { Name = Name, Chunk = Chunk == null ? null : Chunk.Clone() };
        }
    }
}
