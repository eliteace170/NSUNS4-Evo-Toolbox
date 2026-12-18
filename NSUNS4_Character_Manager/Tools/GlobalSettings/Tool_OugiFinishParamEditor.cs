using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Tools
{
    public partial class Tool_OugiFinishParamEditor : Form
    {
        private sealed class Entry
        {
            internal byte[] Record;
            internal string[] Strings;
            internal Entry Copy() { return new Entry { Record = (byte[])Record.Clone(), Strings = (string[])Strings.Clone() }; }
        }
        private static readonly int[] StringOffsets = { 0, 8, 24, 32, 40, 48, 96, 112, 128 };
        private static readonly Encoding StringEncoding = Encoding.GetEncoding(28591);
        private readonly List<Entry> entries = new List<Entry>();
        private byte[] prefix;
        private int headerStart;
        private XfbinParserBackend backend;
        private XfbinBinaryChunkItem chunk;
        public bool FileOpen = false;
        public string FilePath = "";
        public int EntryCount { get { return entries.Count; } }
        public Tool_OugiFinishParamEditor() { InitializeComponent(); }
        private void EditorLoad(object sender, EventArgs e) { if (File.Exists(Main.ougiFinishPath)) OpenFile(Main.ougiFinishPath); }
        private void OpenClick(object sender, EventArgs e) { if (openDialog.ShowDialog() == DialogResult.OK) OpenFile(openDialog.FileName); }
        private uint ReadAcquisitionMode()
        {
            if (type_cb.SelectedIndex >= 0) return (uint)type_cb.SelectedIndex;
            uint value;
            if (!uint.TryParse(type_cb.Text, out value)) throw new InvalidDataException("Acquisition mode must be 0, 1, 2, or a numeric uint value.");
            return value;
        }
        private void InfoClick(object sender, EventArgs e)
        {
            MessageBox.Show("Edits version-1000 OugiFinishParam collection / shop records (0x90 bytes).\n\nHover over a field for its template context and offsets. ID boxes show the low and high 16-bit words in hexadecimal.\n\nCollection key: OUGIFINISH_character_C_U_F. C = costume, U = default ultimate, F = finish slot 1–4. Lookup: exact > XX_U_F > XX_XX_F. A locked exact key still shadows fallback keys.\n\nOpen condition IDs are external persistent conditions, separate from finish slots and item unlock state. IDs 0/1 start enabled; triggers for 491/492 remain unresolved.\n\nUnconfirmed fields retain their numeric values without assigning speculative meanings. Reserved values are hexadecimal. Save section is the only action that applies field edits. File > Save / Save as writes only applied values; Copy section copies only applied values.", "OugiFinishParam context");
        }
        private void OpenFile(string path)
        {
            XfbinParserBackend candidate = null;
            try
            {
                byte[] data = File.ReadAllBytes(path);
                XfbinBinaryChunkItem candidateChunk = null;
                if (data.Length >= 4 && Encoding.ASCII.GetString(data, 0, 4) == "NUCC")
                {
                    candidate = new XfbinParserBackend(path);
                    candidateChunk = candidate.FindBinaryChunkItem("OugiFinishParam");
                    if (candidateChunk == null) throw new InvalidDataException("OugiFinishParam binary chunk was not found.");
                    data = candidateChunk.BinaryData;
                }
                int start;
                byte[] loadedPrefix;
                List<Entry> loaded = Parse(data, out start, out loadedPrefix);
                ClearFile();
                backend = candidate; candidate = null; chunk = candidateChunk;
                headerStart = start; prefix = loadedPrefix; entries.AddRange(loaded);
                FilePath = path; FileOpen = true; RefreshEntries(0);
                if (start == 4 && ReadBigEndian(data, 0) != data.Length - 4)
                    MessageBox.Show("The wrapper size differs from the payload length. Saving will correct it.");
            }
            catch (Exception ex) { MessageBox.Show("Could not open file: " + ex.Message); }
            finally { if (candidate != null) candidate.Dispose(); }
        }
        private static uint ReadBigEndian(byte[] bytes, int offset)
        {
            return ((uint)bytes[offset] << 24) | ((uint)bytes[offset + 1] << 16) | ((uint)bytes[offset + 2] << 8) | bytes[offset + 3];
        }
        private static List<Entry> Parse(byte[] data, out int start, out byte[] loadedPrefix)
        {
            start = 0;
            if (data.Length < 16) throw new InvalidDataException("Truncated header.");
            if (BitConverter.ToUInt32(data, 0) != 1000)
            {
                if (data.Length < 20 || BitConverter.ToUInt32(data, 4) != 1000) throw new InvalidDataException("Expected version 1000.");
                start = 4;
            }
            uint count = BitConverter.ToUInt32(data, start + 4);
            long table = checked(start + 8L + BitConverter.ToInt64(data, start + 8));
            if (table < start + 16 || table > data.Length || count > (data.Length - table) / 144)
                throw new InvalidDataException("Invalid record table pointer/count.");
            long tableEnd = table + count * 144L;
            loadedPrefix = data.Take((int)table).ToArray();
            var result = new List<Entry>();
            for (int i = 0; i < count; i++)
            {
                int recordStart = (int)table + i * 144;
                var entry = new Entry { Record = data.Skip(recordStart).Take(144).ToArray(), Strings = new string[9] };
                for (int j = 0; j < StringOffsets.Length; j++)
                {
                    int address = recordStart + StringOffsets[j];
                    long relative = BitConverter.ToInt64(data, address);
                    if (relative == 0) continue;
                    long target = checked(address + relative);
                    if (target < tableEnd || target >= data.Length) throw new InvalidDataException("Invalid string pointer at 0x" + address.ToString("X"));
                    int end = (int)target;
                    while (end < data.Length && data[end] != 0) end++;
                    if (end == data.Length) throw new InvalidDataException("Unterminated string at 0x" + target.ToString("X"));
                    entry.Strings[j] = StringEncoding.GetString(data, (int)target, end - (int)target);
                }
                result.Add(entry);
            }
            return result;
        }
        public byte[] ConvertToFile()
        {
            if (!FileOpen) throw new InvalidOperationException("Open a file first.");
            var output = new List<byte>(prefix);
            foreach (Entry entry in entries) output.AddRange(entry.Record);
            for (int i = 0; i < entries.Count; i++)
                for (int j = 0; j < StringOffsets.Length; j++)
                {
                    int address = prefix.Length + i * 144 + StringOffsets[j];
                    string value = entries[i].Strings[j];
                    long relative = value == null ? 0 : output.Count - (long)address;
                    Put(output, address, BitConverter.GetBytes(relative));
                    if (value != null) { output.AddRange(StringEncoding.GetBytes(value)); output.Add(0); }
                }
            Put(output, headerStart + 4, BitConverter.GetBytes((uint)entries.Count));
            if (headerStart == 4)
            {
                byte[] size = BitConverter.GetBytes((uint)(output.Count - 4));
                Array.Reverse(size); Put(output, 0, size);
            }
            return output.ToArray();
        }
        private static void Put(List<byte> data, int offset, byte[] value) { for (int i = 0; i < value.Length; i++) data[offset + i] = value[i]; }
        private void RefreshEntries(int index)
        {
            listBox1.BeginUpdate();
            try
            {
                listBox1.Items.Clear();
                foreach (Entry entry in entries) listBox1.Items.Add(entry.Strings[1] ?? "<null collection key>");
                if (entries.Count > 0) listBox1.SelectedIndex = Math.Max(0, Math.Min(index, entries.Count - 1));

            }
            finally
            {
                listBox1.EndUpdate();
            }
        }
        private void SelectEntry(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            if (index < 0) return;
            Entry entry = entries[index];
            charName_tb.Text = entry.Strings[0] ?? "";
            NameSec_tb.Text = entry.Strings[1] ?? "";
            VariantIndex_UnconfirmedEdit.Value = BitConverter.ToUInt32(entry.Record, 16);
            Reserved14Edit.Value = BitConverter.ToUInt32(entry.Record, 20);
            NameFile_tb.Text = entry.Strings[2] ?? "";
            PathFile_tb.Text = entry.Strings[3] ?? "";
            MessageId_tb.Text = entry.Strings[4] ?? "";
            Preview_tb.Text = entry.Strings[5] ?? "";
            RyoCostEdit.Value = BitConverter.ToUInt32(entry.Record, 56);
            sect_v1.Value = BitConverter.ToUInt32(entry.Record, 60) & 0xFFFF;
            sect_v2.Value = BitConverter.ToUInt32(entry.Record, 60) >> 16;
            uint mode = BitConverter.ToUInt32(entry.Record, 64);
            if (mode <= 2) type_cb.SelectedIndex = (int)mode;
            else { type_cb.SelectedIndex = -1; type_cb.Text = mode.ToString(); }
            AcquisitionInfo_UnconfirmedEdit.Value = BitConverter.ToUInt32(entry.Record, 68);
            Flag48_UnconfirmedEdit.Value = BitConverter.ToUInt32(entry.Record, 72);
            char_v1.Value = BitConverter.ToUInt32(entry.Record, 76) & 0xFFFF;
            char_v2.Value = BitConverter.ToUInt32(entry.Record, 76) >> 16;
            SecondaryCostEdit.Value = BitConverter.ToUInt32(entry.Record, 80);
            HideFromGalleryEdit.Value = BitConverter.ToUInt32(entry.Record, 84);
            MaterialRequirementModeEdit.Value = BitConverter.ToUInt32(entry.Record, 88);
            Reserved5CEdit.Value = BitConverter.ToUInt32(entry.Record, 92);
            Cost1_tb.Text = entry.Strings[6] ?? "";
            Material1QuantityEdit.Value = BitConverter.ToUInt32(entry.Record, 104);
            Reserved6CEdit.Value = BitConverter.ToUInt32(entry.Record, 108);
            Cost2_tb.Text = entry.Strings[7] ?? "";
            Material2QuantityEdit.Value = BitConverter.ToUInt32(entry.Record, 120);
            Reserved7CEdit.Value = BitConverter.ToUInt32(entry.Record, 124);
            Material3KeyEdit.Text = entry.Strings[8] ?? "";
            Material3QuantityEdit.Value = BitConverter.ToUInt32(entry.Record, 136);
            Reserved8CEdit.Value = BitConverter.ToUInt32(entry.Record, 140);
        }
        private void ApplyEntry()
        {
            int index = listBox1.SelectedIndex;
            if (index < 0) return;
            Entry entry = entries[index].Copy();
            entry.Strings[0] = ReadText(charName_tb.Text, entry.Strings[0]);
            entry.Strings[1] = ReadText(NameSec_tb.Text, entry.Strings[1]);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)VariantIndex_UnconfirmedEdit.Value), 0, entry.Record, 16, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)Reserved14Edit.Value), 0, entry.Record, 20, 4);
            entry.Strings[2] = ReadText(NameFile_tb.Text, entry.Strings[2]);
            entry.Strings[3] = ReadText(PathFile_tb.Text, entry.Strings[3]);
            entry.Strings[4] = ReadText(MessageId_tb.Text, entry.Strings[4]);
            entry.Strings[5] = ReadText(Preview_tb.Text, entry.Strings[5]);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)RyoCostEdit.Value), 0, entry.Record, 56, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(((uint)sect_v1.Value | ((uint)sect_v2.Value << 16))), 0, entry.Record, 60, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(ReadAcquisitionMode()), 0, entry.Record, 64, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)AcquisitionInfo_UnconfirmedEdit.Value), 0, entry.Record, 68, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)Flag48_UnconfirmedEdit.Value), 0, entry.Record, 72, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(((uint)char_v1.Value | ((uint)char_v2.Value << 16))), 0, entry.Record, 76, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)SecondaryCostEdit.Value), 0, entry.Record, 80, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)HideFromGalleryEdit.Value), 0, entry.Record, 84, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)MaterialRequirementModeEdit.Value), 0, entry.Record, 88, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)Reserved5CEdit.Value), 0, entry.Record, 92, 4);
            entry.Strings[6] = ReadText(Cost1_tb.Text, entry.Strings[6]);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)Material1QuantityEdit.Value), 0, entry.Record, 104, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)Reserved6CEdit.Value), 0, entry.Record, 108, 4);
            entry.Strings[7] = ReadText(Cost2_tb.Text, entry.Strings[7]);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)Material2QuantityEdit.Value), 0, entry.Record, 120, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)Reserved7CEdit.Value), 0, entry.Record, 124, 4);
            entry.Strings[8] = ReadText(Material3KeyEdit.Text, entry.Strings[8]);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)Material3QuantityEdit.Value), 0, entry.Record, 136, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((uint)Reserved8CEdit.Value), 0, entry.Record, 140, 4);
            entries[index] = entry;
            listBox1.Items[index] = entry.Strings[1] ?? "<null collection key>";
        }
        private static string ReadText(string text, string previous)
        {
            if (text.Any(c => c == '\0' || c > 255)) throw new InvalidDataException("Strings must contain single-byte characters and no embedded nulls.");
            return text.Length == 0 && previous != "" ? null : text;
        }
        private void ApplyClick(object sender, EventArgs e) { try { ApplyEntry(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void CopyClick(object sender, EventArgs e) { AddID(); }
        public void AddID()
        {
            if (!FileOpen) return;
            try
            {
                int index = listBox1.SelectedIndex;
                entries.Add(index < 0 ? new Entry { Record = new byte[144], Strings = new string[9] } : entries[index].Copy());
                RefreshEntries(entries.Count - 1);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void DeleteClick(object sender, EventArgs e) { RemoveID(listBox1.SelectedIndex); }
        public void RemoveID(int index) { if (index < 0 || index >= entries.Count) return; entries.RemoveAt(index); RefreshEntries(index); }
        private void CloseClick(object sender, EventArgs e) { ClearFile(); }
        public void ClearFile()
        {
            if (backend != null) backend.Dispose();
            backend = null; chunk = null; entries.Clear(); prefix = null;
            FileOpen = false; FilePath = ""; listBox1.Items.Clear();

        }
        private void SearchClick(object sender, EventArgs e)
        {
            for (int step = 1; step <= entries.Count; step++)
            {
                int index = (listBox1.SelectedIndex + step) % entries.Count;
                if (entries[index].Strings.Any(s => s != null && s.IndexOf(Search_TB.Text, StringComparison.OrdinalIgnoreCase) >= 0))
                { listBox1.SelectedIndex = index; return; }
            }
            MessageBox.Show("No matching entry.");
        }
        private void SaveClick(object sender, EventArgs e) { if (FileOpen) SaveTo(FilePath); }
        private void SaveAsClick(object sender, EventArgs e) { SaveFileAs(); }
        public void SaveFileAs()
        {
            if (!FileOpen) return;
            saveDialog.FileName = Path.GetFileName(FilePath);
            if (saveDialog.ShowDialog() == DialogResult.OK) SaveTo(saveDialog.FileName);
        }
        private void SaveTo(string path)
        {
            try
            {
                byte[] data = ConvertToFile();
                if (File.Exists(path)) File.Copy(path, path + ".backup", true);
                if (backend == null) File.WriteAllBytes(path, data);
                else
                {
                    backend.UpsertChunk(chunk.ChunkName, chunk.ChunkName, chunk.ChunkType, chunk.ChunkPath, ".binary", data, chunk.Version, chunk.VersionAttribute);
                    backend.RepackTo(path);
                }
                FilePath = path;
                MessageBox.Show("File saved to " + path);
            }
            catch (Exception ex) { MessageBox.Show("Could not save file: " + ex.Message); }
        }
    }
}
