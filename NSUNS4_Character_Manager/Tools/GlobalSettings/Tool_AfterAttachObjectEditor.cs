using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Tools
{
    public partial class Tool_AfterAttachObjectEditor : Form
    {
        public Tool_AfterAttachObjectEditor()
        {
            InitializeComponent();

        }
        public List<float> materialOverrideList = new List<float>();
        // Includes the reserved +0x24 word and original null-pointer markers.
        public List<byte[]> recordBytesList = new List<byte[]>();
        private AttachBinaryDocument binaryDocument;
        private TextBox[] floatEditors { get { return new[] { Xpos_v, Ypos_v, Zpos_v, Xrot_v, Yrot_v, Zrot_v, XScale_v, YScale_v, ZScale_v }; } }

        private List<float>[] FloatLists()
        {
            return new[] { XPosList, YPosList, ZPosList, XRotList, YRotList, ZRotList, XScaleList, YScaleList, ZScaleList };
        }

        private static bool TryValue(string text, out int value)
        {
            string numeric = text.Split(new[] { " - " }, StringSplitOptions.None)[0].Trim();
            return int.TryParse(numeric, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static void SelectValue(ComboBox combo, int value)
        {
            foreach (object item in combo.Items)
            {
                int candidate;
                if (TryValue(item.ToString(), out candidate) && candidate == value) { combo.SelectedItem = item; return; }
            }
            combo.SelectedIndex = -1;
            combo.Text = value.ToString(CultureInfo.InvariantCulture);
        }

        public bool FileOpen = false;
        public string FilePath = "";
        public byte[] FileBytes = new byte[0];
        public int EntryCount = 0;
        public List<string> characode1List = new List<string>();
        public List<string> characode2List = new List<string>();
        public List<string> bone1List = new List<string>();
        public List<string> pathList = new List<string>();
        public List<string> meshList = new List<string>();
        public List<string> bone2List = new List<string>();
        public List<float> XPosList = new List<float>();
        public List<float> YPosList = new List<float>();
        public List<float> ZPosList = new List<float>();
        public List<float> XRotList = new List<float>();
        public List<float> YRotList = new List<float>();
        public List<float> ZRotList = new List<float>();
        public List<float> XScaleList = new List<float>();
        public List<float> YScaleList = new List<float>();
        public List<float> ZScaleList = new List<float>();
        public List<int> value1List = new List<int>();
        public List<int> value2List = new List<int>();
        public List<int> value3List = new List<int>();
        private void Tool_afterAttachObject_Load(object sender, EventArgs e)
        {
            if (File.Exists(Main.afterAttachObjectPath)) {
                OpenFile(Main.afterAttachObjectPath);
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFile();
        }


        public void OpenFile(string basepath = "")
        {
            OpenFileDialog o = new OpenFileDialog();
            {
                o.DefaultExt = ".xfbin";
                o.Filter = "*.xfbin|*.xfbin";
            }
            if (basepath != "") {
                o.FileName = basepath;
            } else o.ShowDialog();
            if (!(o.FileName != "") || !File.Exists(o.FileName))
            {
                return;
            }
            // Validate the complete input before replacing the open document.
            var document = AttachBinaryDocument.Read(File.ReadAllBytes(o.FileName));
            ClearFile();
            binaryDocument = document;
            FilePath = o.FileName;
            FileBytes = File.ReadAllBytes(FilePath);
            FileOpen = true;
            EntryCount = document.Records.Count;
            foreach (var record in document.Records)
            {
                recordBytesList.Add((byte[])record.Data.Clone());
                characode1List.Add(record.Strings[0]); characode2List.Add(record.Strings[1]);
                bone1List.Add(record.Strings[2]); pathList.Add(record.Strings[3]);
                meshList.Add(record.Strings[4]); bone2List.Add(record.Strings[5]);
                value1List.Add(BitConverter.ToInt32(record.Data, 0x20));
                value2List.Add(BitConverter.ToInt32(record.Data, 0x60));
                value3List.Add(BitConverter.ToInt32(record.Data, 0x64));
                materialOverrideList.Add(BitConverter.ToSingle(record.Data, 0x5C));
                var lists = FloatLists();
                for (int i = 0; i < lists.Length; i++) lists[i].Add(BitConverter.ToSingle(record.Data, 0x38 + i * 4));
            }
            for (int x = 0; x < EntryCount; x++)
            {
                string NewItem = "Characode: " + characode1List[x] + ", Costume: " + characode2List[x];
                listBox1.Items.Add(NewItem);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int x = listBox1.SelectedIndex;
            if (x > -1 && x < listBox1.Items.Count)
            {
                Characode1_tb.Text = characode1List[x];
                Characode2_tb.Text = characode2List[x];
                path_tb.Text = pathList[x];
                mesh_tb.Text = meshList[x];
                bone1_tb.Text = bone1List[x];
                bone2_tb.Text = bone2List[x];
                var lists = FloatLists();
                for (int i = 0; i < lists.Length; i++) floatEditors[i].Text = lists[i][x].ToString("R", CultureInfo.InvariantCulture);
                materialOverrideEditor.Text = materialOverrideList[x].ToString("R", CultureInfo.InvariantCulture);
                paddingEditor.Text = BitConverter.ToUInt32(recordBytesList[x], 0x24).ToString("X8");
                SelectValue(type_combobox, value1List[x]);
                SelectValue(value_v2_cb, value2List[x]);
                SelectValue(State_combobox, value3List[x]);
            }

        }

        private void type_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                if(listBox1.SelectedIndex>-1)
                {
                    AddID();
                }
                else
                {
                    MessageBox.Show("No entry selected...");
                }
            }
            else
            {
                MessageBox.Show("No file loaded...");
            }
        }
        public void AddID()
        {

            int x = listBox1.SelectedIndex;
            // Generate new preset ID
            string Characode = characode1List[x];
            string Costume = characode2List[x];
            string path = pathList[x];
            string mesh = meshList[x];
            string bone1 = bone1List[x];
            string bone2 = bone2List[x];
            int value1 = value1List[x];
            int value2 = value2List[x];
            int value3 = value3List[x];
            float Xpos = XPosList[x];
            float Ypos = YPosList[x];
            float Zpos = ZPosList[x];
            float Xrot = XRotList[x];
            float Yrot = YRotList[x];
            float Zrot = ZRotList[x];
            float XScale = XScaleList[x];
            float YScale = YScaleList[x];
            float ZScale = ZScaleList[x];
            characode1List.Add(Characode);
            characode2List.Add(Costume);
            meshList.Add(mesh);
            pathList.Add(path);
            bone1List.Add(bone1);
            bone2List.Add(bone2);
            value1List.Add(value1);
            value2List.Add(value2);
            value3List.Add(value3);
            XPosList.Add(Xpos);
            YPosList.Add(Ypos);
            ZPosList.Add(Zpos);
            XRotList.Add(Xrot);
            YRotList.Add(Yrot);
            ZRotList.Add(Zrot);
            XScaleList.Add(XScale);
            YScaleList.Add(YScale);
            ZScaleList.Add(ZScale);
            materialOverrideList.Add(materialOverrideList[x]);
            recordBytesList.Add((byte[])recordBytesList[x].Clone());
            int x2 = EntryCount;
            string NewItem = "Characode: " + characode1List[x2] + ", Costume: " + characode2List[x2];
            listBox1.Items.Add(NewItem);
            EntryCount++;
            listBox1.SelectedIndex = listBox1.Items.Count - 1;
            if (Visible) MessageBox.Show("New entry added");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                if (listBox1.SelectedIndex > -1)
                {
                    SaveID();
                }
                else
                {
                    MessageBox.Show("No entry selected...");
                }
                
            }
            else
            {
                MessageBox.Show("No file loaded...");
            }
        }
        public void SaveID()
        {
            int x = listBox1.SelectedIndex;
            if (x > -1)
            {
                float[] values = new float[10];
                int type, condition, state;
                uint padding;
                if (!TryValue(type_combobox.Text, out type) || !TryValue(value_v2_cb.Text, out condition) ||
                    !TryValue(State_combobox.Text, out state) ||
                    !uint.TryParse(paddingEditor.Text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out padding))
                { MessageBox.Show("Enter a signed 32-bit option value and eight hexadecimal digits for reserved bytes."); return; }
                for (int i = 0; i < 10; i++)
                    if (!float.TryParse(i == 9 ? materialOverrideEditor.Text : floatEditors[i].Text,
                        NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]))
                    { MessageBox.Show("Enter valid float values using a decimal point."); return; }
                characode1List[x] = Characode1_tb.Text;
                characode2List[x] = Characode2_tb.Text;
                pathList[x] = path_tb.Text;
                meshList[x] = mesh_tb.Text;
                bone1List[x] = bone1_tb.Text;
                bone2List[x] = bone2_tb.Text;
                var lists = FloatLists();
                for (int i = 0; i < lists.Length; i++)
                    if (floatEditors[i].Text != lists[i][x].ToString("R", CultureInfo.InvariantCulture)) lists[i][x] = values[i];
                if (materialOverrideEditor.Text != materialOverrideList[x].ToString("R", CultureInfo.InvariantCulture))
                    materialOverrideList[x] = values[9];
                Buffer.BlockCopy(BitConverter.GetBytes(padding), 0, recordBytesList[x], 0x24, 4);
                value1List[x] = type; value2List[x] = condition; value3List[x] = state;
                string NewItem = "Characode: " + characode1List[x] + ", Costume: " + characode2List[x];
                listBox1.Items[x] = NewItem;
                if (Visible) MessageBox.Show("Entry saved");
            }
            else
            {
                MessageBox.Show("No entry selected.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                if (listBox1.SelectedIndex > -1)
                {
                    RemoveID(listBox1.SelectedIndex);
                }
                else
                {
                    MessageBox.Show("No entry selected...");
                }
                
            }
            else
            {
                MessageBox.Show("No file loaded...");
            }
        }
        public void RemoveID(int Index)
        {
            if (listBox1.Items.Count > Index)
            {
                if (listBox1.SelectedIndex > 0)
                {
                    listBox1.SelectedIndex--;
                }
                else
                {
                    listBox1.ClearSelected();
                }

                characode1List.RemoveAt(Index);
                characode2List.RemoveAt(Index);
                pathList.RemoveAt(Index);
                meshList.RemoveAt(Index);
                bone1List.RemoveAt(Index);
                bone2List.RemoveAt(Index);
                value1List.RemoveAt(Index);
                value2List.RemoveAt(Index);
                value3List.RemoveAt(Index);
                materialOverrideList.RemoveAt(Index);
                recordBytesList.RemoveAt(Index);
                XPosList.RemoveAt(Index);
                YPosList.RemoveAt(Index);
                ZPosList.RemoveAt(Index);
                XRotList.RemoveAt(Index);
                YRotList.RemoveAt(Index);
                ZRotList.RemoveAt(Index);
                XScaleList.RemoveAt(Index);
                YScaleList.RemoveAt(Index);
                ZScaleList.RemoveAt(Index);
                listBox1.Items.RemoveAt(Index);
                EntryCount--;
                if (Visible) MessageBox.Show("Entry deleted");
            }
            else
            {
                MessageBox.Show("No item to delete...");
            }
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                DialogResult msg = MessageBox.Show("Are you sure you want to close this file?", "", MessageBoxButtons.OKCancel);
                if (msg == DialogResult.OK)
                {
                    CloseFile();
                }
            }
            else
            {
                MessageBox.Show("No file loaded...");
            }
        }
        public void CloseFile()
        {
            ClearFile();
            FileOpen = false;
            FilePath = "";
        }
        public void ClearFile()
        {
            binaryDocument = null;
            materialOverrideList.Clear();
            recordBytesList.Clear();
            FileBytes = new byte[0];
            EntryCount = 0;
            characode1List = new List<string>();
            characode2List = new List<string>();
            bone1List = new List<string>();
            pathList = new List<string>();
            meshList = new List<string>();
            bone2List = new List<string>();
            XPosList = new List<float>();
            YPosList = new List<float>();
            ZPosList = new List<float>();
            XRotList = new List<float>();
            YRotList = new List<float>();
            ZRotList = new List<float>();
            value1List = new List<int>();
            value2List = new List<int>();
            value3List = new List<int>();
            XScaleList = new List<float>();
            YScaleList = new List<float>();
            ZScaleList = new List<float>();
            listBox1.Items.Clear();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                SaveFile();
            }
            else
            {
                MessageBox.Show("No file loaded...");
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                SaveFileAs();
            }
            else
            {
                MessageBox.Show("No file loaded...");
            }
        }
        public void SaveFile()
        {
            if (FilePath != "")
            {
                byte[] output = ConvertToFile();
                if (File.Exists(FilePath + ".backup"))
                {
                    File.Delete(FilePath + ".backup");
                }
                File.Copy(FilePath, FilePath + ".backup");
                File.WriteAllBytes(FilePath, output);
                if (this.Visible) MessageBox.Show("File saved to " + FilePath + ".");
            }
            else
            {
                SaveFileAs();
            }
        }

        public void SaveFileAs(string basepath = "")
        {
            SaveFileDialog s = new SaveFileDialog();
            {
                s.DefaultExt = ".xfbin";
                s.Filter = "*.xfbin|*.xfbin";
            }
            if (basepath != "")
                s.FileName = basepath;
            else
                s.ShowDialog();
            if (!(s.FileName != ""))
            {
                return;
            }
            byte[] output = ConvertToFile();
            if (s.FileName == FilePath)
            {
                if (File.Exists(FilePath + ".backup"))
                {
                    File.Delete(FilePath + ".backup");
                }
                File.Copy(FilePath, FilePath + ".backup");
            }
            else
            {
                FilePath = s.FileName;
            }
            File.WriteAllBytes(FilePath, output);
            if (basepath == "")
                MessageBox.Show("File saved to " + FilePath + ".");
        }
        public byte[] ConvertToFile()
        {
            if (binaryDocument == null) throw new InvalidOperationException("No attachment file loaded.");
            var records = new List<AttachBinaryDocument.Record>();
            var strings = new[] { characode1List, characode2List, bone1List, pathList, meshList, bone2List };
            var floats = FloatLists();
            for (int i = 0; i < EntryCount; i++)
            {
                var data = (byte[])recordBytesList[i].Clone();
                Buffer.BlockCopy(BitConverter.GetBytes(value1List[i]), 0, data, 0x20, 4);
                Buffer.BlockCopy(BitConverter.GetBytes(value2List[i]), 0, data, 0x60, 4);
                Buffer.BlockCopy(BitConverter.GetBytes(value3List[i]), 0, data, 0x64, 4);
                Buffer.BlockCopy(BitConverter.GetBytes(materialOverrideList[i]), 0, data, 0x5C, 4);
                for (int j = 0; j < floats.Length; j++) Buffer.BlockCopy(BitConverter.GetBytes(floats[j][i]), 0, data, 0x38 + j * 4, 4);
                records.Add(new AttachBinaryDocument.Record { Data = data, Strings = strings.Select(list => list[i]).ToArray() });
            }
            return binaryDocument.Write(records);
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Search_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                if (Search_TB.Text != "")
                {
                    if (Main.SearchStringIndex(characode1List, Search_TB.Text, EntryCount, listBox1.SelectedIndex) != -1)
                    {
                        listBox1.SelectedIndex = Main.SearchStringIndex(characode1List, Search_TB.Text, EntryCount,listBox1.SelectedIndex);
                    }
                    else
                    {
                        if (Main.SearchStringIndex(characode1List, Search_TB.Text, EntryCount, 0) != -1)
                        {
                            listBox1.SelectedIndex = Main.SearchStringIndex(characode1List, Search_TB.Text, EntryCount, -1);
                        }
                        else
                        {
                            MessageBox.Show("Section with that name doesn't exist in file");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Write name of section in textbox");
                }
            }
            else
            {
                MessageBox.Show("Open file before trying to search section");
            }
        }

        private void label11_Click(object sender, EventArgs e) {

        }

        private void label10_Click(object sender, EventArgs e) {

        }

        private void label9_Click(object sender, EventArgs e) {

        }
    }
}

namespace NSUNS4_Character_Manager.Tools
{
    // PC little-endian x64 layout, verified against S4 1406BBED4 and Connections 14081B380.
    // Container discovery follows XFBIN chunk maps, rather than a fixed absolute offset.
    internal sealed class AttachBinaryDocument
    {
        internal sealed class Record { public byte[] Data; public string[] Strings; }
        internal readonly List<Record> Records = new List<Record>();
        private static readonly int[] StringOffsets = { 0, 8, 0x10, 0x18, 0x28, 0x30 };
        private static readonly Encoding ByteText = Encoding.GetEncoding(28591, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        private byte[] original, payload;
        private int chunkOffset, chunkSize, recordBase;

        private static void Check(byte[] bytes, int offset, int size)
        {
            if (offset < 0 || size < 0 || offset > bytes.Length - size) throw new InvalidDataException("Truncated or invalid afterAttachObject data.");
        }
        private static int BE(byte[] bytes, int offset)
        {
            Check(bytes, offset, 4);
            return checked((int)((uint)bytes[offset] << 24 | (uint)bytes[offset + 1] << 16 | (uint)bytes[offset + 2] << 8 | bytes[offset + 3]));
        }
        private static void PutBE(byte[] bytes, int offset, int value)
        {
            for (int i = 0; i < 4; i++) bytes[offset + i] = (byte)((uint)value >> (24 - i * 8));
        }
        private static string[] Table(byte[] bytes, int offset, int size)
        {
            Check(bytes, offset, size);
            return Encoding.UTF8.GetString(bytes, offset, size).Split('\0');
        }
        private static string ReadString(byte[] bytes, int field)
        {
            long relative = BitConverter.ToInt64(bytes, field);
            if (relative == 0) return "";
            int start = checked((int)(field + relative));
            Check(bytes, start, 1);
            int end = Array.IndexOf(bytes, (byte)0, start);
            if (end < 0) throw new InvalidDataException("Unterminated attachment string.");
            return ByteText.GetString(bytes, start, end - start);
        }

        internal static AttachBinaryDocument Read(byte[] bytes)
        {
            Check(bytes, 0, 0x44);
            if (Encoding.ASCII.GetString(bytes, 0, 4) != "NUCC") throw new InvalidDataException("Expected an XFBIN file.");
            int typeSize = BE(bytes, 0x20), pathSize = BE(bytes, 0x28), nameSize = BE(bytes, 0x30);
            string[] types = Table(bytes, 0x44, typeSize);
            string[] names = Table(bytes, checked(0x44 + typeSize + pathSize), nameSize);
            int maps = checked((0x44 + typeSize + pathSize + nameSize + 3) & ~3);
            int indices = checked(maps + BE(bytes, 0x38) + checked(BE(bytes, 0x40) * 8));
            int indexCount = BE(bytes, 0x3C), mapCount = BE(bytes, 0x34);
            Check(bytes, maps, checked(mapCount * 12)); Check(bytes, indices, checked(indexCount * 4));
            int offset = checked(indices + indexCount * 4), pageStart = 0;
            var result = new AttachBinaryDocument { original = (byte[])bytes.Clone(), chunkOffset = -1 };
            while (offset < bytes.Length)
            {
                Check(bytes, offset, 12);
                int size = BE(bytes, offset), index = checked(pageStart + BE(bytes, offset + 4));
                Check(bytes, offset + 12, size);
                if (index < 0 || index >= indexCount) throw new InvalidDataException("Invalid XFBIN chunk index.");
                int map = BE(bytes, indices + index * 4);
                if (map >= mapCount) throw new InvalidDataException("Invalid XFBIN chunk map.");
                int type = BE(bytes, maps + map * 12), name = BE(bytes, maps + map * 12 + 8);
                if (type >= types.Length || name >= names.Length) throw new InvalidDataException("Invalid XFBIN name/type index.");
                if (types[type] == "nuccChunkBinary" && names[name] == "afterAttachObject")
                {
                    if (result.chunkOffset >= 0) throw new InvalidDataException("Multiple afterAttachObject chunks are not supported.");
                    if (size < 20 || BE(bytes, offset + 12) != size - 4) throw new InvalidDataException("Invalid binary chunk size.");
                    result.chunkOffset = offset; result.chunkSize = size;
                    result.payload = bytes.Skip(offset + 16).Take(size - 4).ToArray();
                }
                if (types[type] == "nuccChunkPage")
                {
                    if (size < 4) throw new InvalidDataException("Invalid XFBIN page.");
                    pageStart = checked(pageStart + BE(bytes, offset + 12));
                }
                offset = checked(offset + 12 + size);
            }
            if (result.chunkOffset < 0) throw new InvalidDataException("No afterAttachObject binary chunk found.");
            byte[] data = result.payload;
            int count = BitConverter.ToInt32(data, 4);
            long relativeBase = BitConverter.ToInt64(data, 8);
            result.recordBase = relativeBase == 0 && count == 0 ? 16 : checked((int)(8 + relativeBase));
            if (count < 0 || result.recordBase < 16) throw new InvalidDataException("Unsupported attachment record table.");
            Check(data, result.recordBase, checked(count * 0x68));
            for (int i = 0; i < count; i++)
            {
                int start = result.recordBase + i * 0x68;
                result.Records.Add(new Record { Data = data.Skip(start).Take(0x68).ToArray(),
                    Strings = StringOffsets.Select(field => ReadString(data, start + field)).ToArray() });
            }
            return result;
        }

        internal byte[] Write(List<Record> records)
        {
            if (records.Count == Records.Count && records.Zip(Records, (a, b) => a.Data.SequenceEqual(b.Data) && a.Strings.SequenceEqual(b.Strings)).All(equal => equal))
                return (byte[])original.Clone();
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream, ByteText))
            {
                writer.Write(payload, 0, recordBase);
                foreach (var record in records) writer.Write(record.Data);
                var pool = new Dictionary<string, long>();
                for (int i = 0; i < records.Count; i++)
                {
                    Record record = records[i];
                    for (int j = 0; j < StringOffsets.Length; j++)
                    {
                        string text = record.Strings[j] ?? "";
                        if (text.IndexOf('\0') >= 0) throw new InvalidDataException("Attachment strings cannot contain NUL characters.");
                        int field = recordBase + i * 0x68 + StringOffsets[j];
                        if (text.Length == 0 && BitConverter.ToInt64(record.Data, StringOffsets[j]) == 0)
                        { stream.Position = field; writer.Write(0L); continue; }
                        long target;
                        if (!pool.TryGetValue(text, out target))
                        {
                            stream.Position = stream.Length; target = stream.Position;
                            writer.Write(ByteText.GetBytes(text)); writer.Write((byte)0);
                            pool.Add(text, target);
                        }
                        stream.Position = field; writer.Write(target - field);
                    }
                }
                stream.Position = stream.Length;
                while ((stream.Length & 7) != 0) writer.Write((byte)0);
                stream.Position = 4; writer.Write(records.Count);
                stream.Position = 8; writer.Write((long)recordBase - 8);
                byte[] body = stream.ToArray();
                int suffix = chunkOffset + 12 + chunkSize;
                byte[] output = new byte[checked(chunkOffset + 16 + body.Length + original.Length - suffix)];
                Buffer.BlockCopy(original, 0, output, 0, chunkOffset + 16);
                Buffer.BlockCopy(body, 0, output, chunkOffset + 16, body.Length);
                Buffer.BlockCopy(original, suffix, output, chunkOffset + 16 + body.Length, original.Length - suffix);
                PutBE(output, chunkOffset, body.Length + 4); PutBE(output, chunkOffset + 12, body.Length);
                return output;
            }
        }
    }
}
