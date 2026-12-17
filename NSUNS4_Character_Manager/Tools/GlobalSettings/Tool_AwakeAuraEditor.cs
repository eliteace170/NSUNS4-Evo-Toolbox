using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Tools
{
    public partial class Tool_AwakeAuraEditor : Form
    {
        private const string AwakeAuraClipboardPrefix = "NSUNS4EvoToolbox.AwakeAuraEntry:";

        private void Tool_AwakeAuraEditor_Load(object sender, EventArgs e)
        {
            if (File.Exists(Main.awakeAuraPath)) {
                OpenFile(Main.awakeAuraPath);
            }
        }
        public Tool_AwakeAuraEditor()
        {
            InitializeComponent();
        }

        public bool FileOpen = false;
        public string FilePath = "";
        public byte[] fileBytes = new byte[0];
        public int EntryCount = 0;

        public List<string> CharacodeList = new List<string>();
        public List<string> SkillFileList = new List<string>();
        public List<string> EffectList = new List<string>();
        public List<string> MainBoneList = new List<string>();
        public List<string> SecondBoneList = new List<string>();

        public List<int> AwakeModeValue_true_List = new List<int>();
        public List<int> AwakeModeValue_false_List = new List<int>();
        public List<int> ConstantValue_List = new List<int>();
        public List<int> SecondBoneValue_1_List = new List<int>();
        public List<int> SecondBoneValue_2_List = new List<int>();
        public List<int> SecondBoneValue_3_List = new List<int>();
        public List<int> Unused1_List = new List<int>();
        public List<int> Unused2_List = new List<int>();



        // File layout: 296-byte header, then EntryCount records of 0x48 bytes, then the strings.
        // String fields hold 64-bit offsets relative to the field itself (0 = no string).
        private const int HeaderSize = 296;
        private const int EntrySize = 0x48;
        private const int EntryCountOffset = 284;

        public void OpenFile(string basepath = "") {
            OpenFileDialog o = new OpenFileDialog();
            {
                o.DefaultExt = ".xfbin";
                o.Filter = "*.xfbin|*.xfbin";
            }
            if (basepath != "") {
                o.FileName = basepath;
            } else {
                o.ShowDialog();
            }
            if (!(o.FileName != "") || !File.Exists(o.FileName))
            {
                return;
            }
            ClearFile();
            try
            {
                byte[] FileBytes = File.ReadAllBytes(o.FileName);
                if (FileBytes.Length < HeaderSize)
                    throw new InvalidDataException("File is too small.");
                int count = BitConverter.ToInt32(FileBytes, EntryCountOffset);
                if (count < 0 || HeaderSize + (long)count * EntrySize > FileBytes.Length)
                    throw new InvalidDataException("Entry count does not fit in the file.");

                for (int x2 = 0; x2 < count; x2++)
                {
                    int entry = HeaderSize + EntrySize * x2;
                    AddEntry(
                        ReadString(FileBytes, entry + 0),
                        ReadString(FileBytes, entry + 16),
                        ReadString(FileBytes, entry + 24),
                        ReadString(FileBytes, entry + 40),
                        ReadString(FileBytes, entry + 56),
                        BitConverter.ToInt32(FileBytes, entry + 12),
                        BitConverter.ToInt32(FileBytes, entry + 8),
                        BitConverter.ToInt32(FileBytes, entry + 32),
                        BitConverter.ToInt32(FileBytes, entry + 48),
                        BitConverter.ToInt32(FileBytes, entry + 64),
                        BitConverter.ToInt32(FileBytes, entry + 68),
                        BitConverter.ToInt32(FileBytes, entry + 36),
                        BitConverter.ToInt32(FileBytes, entry + 52));
                }
            }
            catch (Exception ex)
            {
                ClearFile();
                FileOpen = false;
                FilePath = "";
                MessageBox.Show("Could not read " + o.FileName + ":\n" + ex.Message);
                return;
            }
            FileOpen = true;
            FilePath = o.FileName;
        }

        // Reads the zero-terminated string that the 64-bit relative pointer at fieldPos points to.
        private static string ReadString(byte[] bytes, int fieldPos)
        {
            long relative = BitConverter.ToInt64(bytes, fieldPos);
            if (relative == 0)
                return "";
            long pos = fieldPos + relative;
            if (pos < 0 || pos >= bytes.Length)
                throw new InvalidDataException("String pointer at 0x" + fieldPos.ToString("X") + " points outside the file.");
            StringBuilder sb = new StringBuilder();
            while (pos < bytes.Length && bytes[pos] != 0)
            {
                sb.Append((char)bytes[pos]);
                pos++;
            }
            return sb.ToString();
        }

        // Adds one entry to every list and to the list box. All entry adds go through here so the lists stay the same length.
        public void AddEntry(string characode, string skill, string effect, string mainBone, string secondBone,
            int awakeModeTrue, int awakeModeFalse, int constant, int secondValue1, int secondValue2, int secondValue3,
            int unused1, int unused2)
        {
            CharacodeList.Add(characode);
            SkillFileList.Add(skill);
            EffectList.Add(effect);
            MainBoneList.Add(mainBone);
            SecondBoneList.Add(secondBone);
            AwakeModeValue_true_List.Add(awakeModeTrue);
            AwakeModeValue_false_List.Add(awakeModeFalse);
            ConstantValue_List.Add(constant);
            SecondBoneValue_1_List.Add(secondValue1);
            SecondBoneValue_2_List.Add(secondValue2);
            SecondBoneValue_3_List.Add(secondValue3);
            Unused1_List.Add(unused1);
            Unused2_List.Add(unused2);
            EntryCount++;
            listBox1.Items.Add("Characode:" + characode);
        }

        // Copies entry `index` of another awakeAura file into this one (used by Import Character).
        public void AddEntryFrom(Tool_AwakeAuraEditor source, int index)
        {
            AddEntry(source.CharacodeList[index], source.SkillFileList[index], source.EffectList[index],
                source.MainBoneList[index], source.SecondBoneList[index],
                source.AwakeModeValue_true_List[index], source.AwakeModeValue_false_List[index],
                source.ConstantValue_List[index], source.SecondBoneValue_1_List[index],
                source.SecondBoneValue_2_List[index], source.SecondBoneValue_3_List[index],
                source.Unused1_List[index], source.Unused2_List[index]);
        }

        // Removes one entry from every list and from the list box.
        public void RemoveEntry(int index)
        {
            CharacodeList.RemoveAt(index);
            SkillFileList.RemoveAt(index);
            EffectList.RemoveAt(index);
            MainBoneList.RemoveAt(index);
            SecondBoneList.RemoveAt(index);
            AwakeModeValue_true_List.RemoveAt(index);
            AwakeModeValue_false_List.RemoveAt(index);
            ConstantValue_List.RemoveAt(index);
            SecondBoneValue_1_List.RemoveAt(index);
            SecondBoneValue_2_List.RemoveAt(index);
            SecondBoneValue_3_List.RemoveAt(index);
            Unused1_List.RemoveAt(index);
            Unused2_List.RemoveAt(index);
            EntryCount--;
            if (index < listBox1.Items.Count)
                listBox1.Items.RemoveAt(index);
        }

        // Text fields are written as single bytes, so only printable ASCII can be saved.
        private bool CheckText(params string[] values)
        {
            foreach (string value in values)
            {
                foreach (char c in value)
                {
                    if (c < 0x20 || c > 0x7E)
                    {
                        MessageBox.Show("\"" + value + "\" contains a character that can't be saved. Use only English letters, numbers and symbols.");
                        return false;
                    }
                }
            }
            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                CopyEntryToClipboard();
            }
            else
            {
                MessageBox.Show("No file loaded...");
            }
        }

        private void CopyEntryToClipboard()
        {
            int index = listBox1.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Select entry");
                return;
            }

            using (MemoryStream stream = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(2);
                writer.Write(CharacodeList[index]);
                writer.Write(SkillFileList[index]);
                writer.Write(EffectList[index]);
                writer.Write(MainBoneList[index]);
                writer.Write(SecondBoneList[index]);
                writer.Write(AwakeModeValue_true_List[index]);
                writer.Write(AwakeModeValue_false_List[index]);
                writer.Write(ConstantValue_List[index]);
                writer.Write(SecondBoneValue_1_List[index]);
                writer.Write(SecondBoneValue_2_List[index]);
                writer.Write(SecondBoneValue_3_List[index]);
                writer.Write(Unused1_List[index]);
                writer.Write(Unused2_List[index]);
                writer.Flush();

                Clipboard.SetText(AwakeAuraClipboardPrefix + Convert.ToBase64String(stream.ToArray()));
            }

            MessageBox.Show("Entry copied to clipboard.");
        }

        private void pasteButton_Click(object sender, EventArgs e)
        {
            if (!FileOpen)
            {
                MessageBox.Show("No file loaded...");
                return;
            }

            if (!Clipboard.ContainsText())
            {
                MessageBox.Show("No AwakeAura entry found on the clipboard.");
                return;
            }

            string clipboardText = Clipboard.GetText();
            if (!clipboardText.StartsWith(AwakeAuraClipboardPrefix, StringComparison.Ordinal))
            {
                MessageBox.Show("No AwakeAura entry found on the clipboard.");
                return;
            }

            try
            {
                byte[] payload = Convert.FromBase64String(clipboardText.Substring(AwakeAuraClipboardPrefix.Length));
                using (MemoryStream stream = new MemoryStream(payload))
                using (BinaryReader reader = new BinaryReader(stream))
                {
                    int clipVersion = reader.ReadInt32();
                    if (clipVersion != 1 && clipVersion != 2)
                    {
                        MessageBox.Show("The AwakeAura clipboard entry is not supported.");
                        return;
                    }

                    string characode = reader.ReadString();
                    string skill = reader.ReadString();
                    string effect = reader.ReadString();
                    string mainBone = reader.ReadString();
                    string secondBone = reader.ReadString();
                    int awakeModeTrue = reader.ReadInt32();
                    int awakeModeFalse = reader.ReadInt32();
                    int constant = reader.ReadInt32();
                    int secondValue1 = reader.ReadInt32();
                    int secondValue2 = reader.ReadInt32();
                    int secondValue3 = reader.ReadInt32();
                    int unused1 = clipVersion >= 2 ? reader.ReadInt32() : 0;
                    int unused2 = clipVersion >= 2 ? reader.ReadInt32() : 0;

                    if (stream.Position != stream.Length)
                    {
                        MessageBox.Show("The AwakeAura clipboard entry is invalid.");
                        return;
                    }

                    if (!CheckText(characode, skill, effect, mainBone, secondBone))
                        return;
                    AddEntry(characode, skill, effect, mainBone, secondBone, awakeModeTrue, awakeModeFalse,
                        constant, secondValue1, secondValue2, secondValue3, unused1, unused2);
                }

                listBox1.SelectedIndex = listBox1.Items.Count - 1;
                MessageBox.Show("Entry pasted from clipboard.");
            }
            catch (Exception)
            {
                MessageBox.Show("The AwakeAura clipboard entry is invalid.");
            }
        }

        public void AddID()
        {
            // Generate new preset ID
            if (listBox1.SelectedIndex != -1)
            {
                if (!CheckText(Characode_text.Text, SkillFile_text.Text, Effect_text.Text, MainBone_text.Text, SecondBone_text.Text))
                    return;
                AddEntry(Characode_text.Text, SkillFile_text.Text, Effect_text.Text, MainBone_text.Text, SecondBone_text.Text,
                    awakeCheck.Checked ? 1 : 0, normalCheck.Checked ? 1 : 0, mainPrefixCheck.Checked ? 1 : 0,
                    secondPrefixCheck.Checked ? 1 : 0, GetPlacement(), altTextureCheck.Checked ? 1 : 0,
                    (int)unused1Box.Value, (int)unused2Box.Value);
                listBox1.SelectedIndex = listBox1.Items.Count - 1;
                MessageBox.Show("New entry added.");
            }
            else
            {
                MessageBox.Show("Select entry");
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                RemoveID(listBox1.SelectedIndex);
            }
            else
            {
                MessageBox.Show("No file loaded...");
            }
        }
        public void RemoveID(int Index)
        {
            if (Index < 0 || Index >= EntryCount)
            {
                MessageBox.Show("No item to delete...");
                return;
            }
            if (listBox1.SelectedIndex > 0)
            {
                listBox1.SelectedIndex--;
            }
            else
            {
                listBox1.ClearSelected();
            }
            RemoveEntry(Index);
            MessageBox.Show("Entry deleted.");
        }
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFile();
        }
        public void ClearFile()
        {
            CharacodeList = new List<string>();
            SkillFileList = new List<string>();
            EffectList = new List<string>();
            MainBoneList = new List<string>();
            SecondBoneList = new List<string>();
            AwakeModeValue_true_List = new List<int>();
            AwakeModeValue_false_List = new List<int>();
            ConstantValue_List = new List<int>();
            SecondBoneValue_1_List = new List<int>();
            SecondBoneValue_2_List = new List<int>();
            SecondBoneValue_3_List = new List<int>();
            Unused1_List = new List<int>();
            Unused2_List = new List<int>();
            EntryCount = 0;
            listBox1.Items.Clear();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int x = listBox1.SelectedIndex;
            if (x > -1 && x < listBox1.Items.Count)
            {
                Characode_text.Text = CharacodeList[x];
                SkillFile_text.Text = SkillFileList[x];
                Effect_text.Text = EffectList[x];
                MainBone_text.Text = MainBoneList[x];
                SecondBone_text.Text = SecondBoneList[x];

                awakeCheck.Checked = AwakeModeValue_true_List[x] != 0;
                normalCheck.Checked = AwakeModeValue_false_List[x] != 0;
                mainPrefixCheck.Checked = ConstantValue_List[x] != 0;
                secondPrefixCheck.Checked = SecondBoneValue_1_List[x] != 0;
                SetPlacement(SecondBoneValue_2_List[x]);
                altTextureCheck.Checked = SecondBoneValue_3_List[x] != 0;
                unused1Box.Value = Unused1_List[x];
                unused2Box.Value = Unused2_List[x];
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                SaveID();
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
                if (!CheckText(Characode_text.Text, SkillFile_text.Text, Effect_text.Text, MainBone_text.Text, SecondBone_text.Text))
                    return;
                string Characode = Characode_text.Text;
                string Skill = SkillFile_text.Text;
                string Effect = Effect_text.Text;
                string MainBone = MainBone_text.Text;
                string SecondBone = SecondBone_text.Text;

                CharacodeList[x] = Characode;
                SkillFileList[x] = Skill;
                EffectList[x] = Effect;
                MainBoneList[x] = MainBone;
                SecondBoneList[x] = SecondBone;

                AwakeModeValue_true_List[x] = awakeCheck.Checked ? 1 : 0;
                AwakeModeValue_false_List[x] = normalCheck.Checked ? 1 : 0;
                ConstantValue_List[x] = mainPrefixCheck.Checked ? 1 : 0;
                SecondBoneValue_1_List[x] = secondPrefixCheck.Checked ? 1 : 0;
                SecondBoneValue_2_List[x] = GetPlacement();
                SecondBoneValue_3_List[x] = altTextureCheck.Checked ? 1 : 0;
                Unused1_List[x] = (int)unused1Box.Value;
                Unused2_List[x] = (int)unused2Box.Value;

                string NewItem = "Characode:" + CharacodeList[x];
                listBox1.Items[x] = NewItem;
                MessageBox.Show("Entry saved.");
            }
            else
            {
                MessageBox.Show("No entry selected.");
            }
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

        private void closeFileToolStripMenuItem_Click(object sender, EventArgs e)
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
        public void SaveFile()
        {
            if (FilePath != "")
            {
                MakeBackup();
                File.WriteAllBytes(FilePath, ConvertToFile());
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
            if (s.FileName == FilePath)
            {
                MakeBackup();
            }
            else
            {
                FilePath = s.FileName;
            }
            File.WriteAllBytes(FilePath, ConvertToFile());
            if (basepath == "")
                MessageBox.Show("File saved to " + FilePath + ".");
        }

        private void MakeBackup()
        {
            if (!File.Exists(FilePath))
                return;
            File.Copy(FilePath, FilePath + ".backup", true);
        }

        public byte[] ConvertToFile()
        {
            byte[] header = new byte[HeaderSize]
            {
                0x4E,
                0x55,
                0x43,
                0x43,
                0x00,
                0x00,
                0x00,
                0x79,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0xD4,
                0x00,
                0x00,
                0x00,
                0x03,
                0x00,
                0x79,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x04,
                0x00,
                0x00,
                0x00,
                0x3B,
                0x00,
                0x00,
                0x00,
                0x02,
                0x00,
                0x00,
                0x00,
                0x1A,
                0x00,
                0x00,
                0x00,
                0x04,
                0x00,
                0x00,
                0x00,
                0x17,
                0x00,
                0x00,
                0x00,
                0x04,
                0x00,
                0x00,
                0x00,
                0x30,
                0x00,
                0x00,
                0x00,
                0x04,
                0x00,
                0x00,
                0x00,
                0x00,
                0x6E,
                0x75,
                0x63,
                0x63,
                0x43,
                0x68,
                0x75,
                0x6E,
                0x6B,
                0x4E,
                0x75,
                0x6C,
                0x6C,
                0x00,
                0x6E,
                0x75,
                0x63,
                0x63,
                0x43,
                0x68,
                0x75,
                0x6E,
                0x6B,
                0x42,
                0x69,
                0x6E,
                0x61,
                0x72,
                0x79,
                0x00,
                0x6E,
                0x75,
                0x63,
                0x63,
                0x43,
                0x68,
                0x75,
                0x6E,
                0x6B,
                0x50,
                0x61,
                0x67,
                0x65,
                0x00,
                0x6E,
                0x75,
                0x63,
                0x63,
                0x43,
                0x68,
                0x75,
                0x6E,
                0x6B,
                0x49,
                0x6E,
                0x64,
                0x65,
                0x78,
                0x00,
                0x00,
                0x62,
                0x69,
                0x6E,
                0x5F,
                0x6C,
                0x65,
                0x2F,
                0x78,
                0x36,
                0x34,
                0x2F,
                0x61,
                0x77,
                0x61,
                0x6B,
                0x65,
                0x41,
                0x75,
                0x72,
                0x61,
                0x2E,
                0x62,
                0x69,
                0x6E,
                0x00,
                0x00,
                0x61,
                0x77,
                0x61,
                0x6B,
                0x65,
                0x41,
                0x75,
                0x72,
                0x61,
                0x00,
                0x50,
                0x61,
                0x67,
                0x65,
                0x30,
                0x00,
                0x69,
                0x6E,
                0x64,
                0x65,
                0x78,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x01,
                0x00,
                0x00,
                0x00,
                0x01,
                0x00,
                0x00,
                0x00,
                0x01,
                0x00,
                0x00,
                0x00,
                0x02,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x02,
                0x00,
                0x00,
                0x00,
                0x03,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x03,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x01,
                0x00,
                0x00,
                0x00,
                0x02,
                0x00,
                0x00,
                0x00,
                0x03,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x79,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x79,
                0x00,
                0x00,
                0x00,
                0x00,
                0xAC,
                0xD4,
                0x00,
                0x00,
                0x00,
                0x01,
                0x00,
                0x79,
                0x00,
                0x00,
                0x00,
                0x00,
                0xAC,
                0xD0,
                0xE9,
                0x03,
                0x00,
                0x00,
                0x4E,
                0x01,
                0x00,
                0x00,
                0x08,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00,
                0x00
            };
            List<byte> file = new List<byte>(header);
            file.AddRange(new byte[EntryCount * EntrySize]);

            for (int x2 = 0; x2 < EntryCount; x2++)
            {
                int entry = HeaderSize + EntrySize * x2;

                // Strings, in the same order and padding as the game's file.
                WritePointer(file, entry + 0, AppendString(file, CharacodeList[x2], 16));
                WritePointer(file, entry + 16, AppendString(file, SkillFileList[x2], 32));
                WritePointer(file, entry + 24, AppendString(file, EffectList[x2], 48));
                WritePointer(file, entry + 40, AppendString(file, MainBoneList[x2], 48));
                // An empty second bone is stored as a null pointer, like the game's file.
                if (SecondBoneList[x2] != "")
                    WritePointer(file, entry + 56, AppendString(file, SecondBoneList[x2], 16));

                // Values
                WriteInt(file, entry + 8, AwakeModeValue_false_List[x2]);
                WriteInt(file, entry + 12, AwakeModeValue_true_List[x2]);
                WriteInt(file, entry + 32, ConstantValue_List[x2]);
                WriteInt(file, entry + 36, Unused1_List[x2]);
                WriteInt(file, entry + 48, SecondBoneValue_1_List[x2]);
                WriteInt(file, entry + 52, Unused2_List[x2]);
                WriteInt(file, entry + 64, SecondBoneValue_2_List[x2]);
                WriteInt(file, entry + 68, SecondBoneValue_3_List[x2]);
            }

            // Chunk sizes (big-endian) and entry count.
            int chunkSize = file.Count - 280;
            WriteIntBigEndian(file, 276, chunkSize);
            WriteIntBigEndian(file, 264, chunkSize + 4);
            WriteInt(file, EntryCountOffset, EntryCount);

            byte[] finalBytes = new byte[20]
            {
                0, 0, 0, 8, 0, 0, 0, 2, 0, 121, 24, 0, 0, 0, 0, 4, 0, 0, 0, 0
            };
            file.AddRange(finalBytes);
            return file.ToArray();
        }

        // Appends a zero-terminated string padded to at least minLength bytes and returns where it starts.
        // An empty string still gets its own zero block so the pointer never lands on the next string.
        private static int AppendString(List<byte> file, string value, int minLength)
        {
            int start = file.Count;
            foreach (char c in value)
                file.Add((byte)c);
            int padded = Math.Max(minLength, value.Length + 1);
            for (int i = value.Length; i < padded; i++)
                file.Add(0);
            return start;
        }

        private static void WritePointer(List<byte> file, int fieldPos, int target)
        {
            byte[] bytes = BitConverter.GetBytes((long)(target - fieldPos));
            for (int i = 0; i < 8; i++)
                file[fieldPos + i] = bytes[i];
        }

        private static void WriteInt(List<byte> file, int pos, int value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            for (int i = 0; i < 4; i++)
                file[pos + i] = bytes[i];
        }

        private static void WriteIntBigEndian(List<byte> file, int pos, int value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            for (int i = 0; i < 4; i++)
                file[pos + i] = bytes[3 - i];
        }

        private void Search_Click(object sender, EventArgs e)
        {
            if (FileOpen)
            {
                if (Search_TB.Text != "")
                {
                    if (Main.SearchStringIndex(CharacodeList, Search_TB.Text, EntryCount, listBox1.SelectedIndex) != -1)
                    {
                        listBox1.SelectedIndex = Main.SearchStringIndex(CharacodeList, Search_TB.Text, EntryCount, listBox1.SelectedIndex);
                    }
                    else
                    {
                        if (Main.SearchStringIndex(CharacodeList, Search_TB.Text, EntryCount, 0) != -1)
                        {
                            listBox1.SelectedIndex = Main.SearchStringIndex(CharacodeList, Search_TB.Text, EntryCount, -1);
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

        // Placement (+0x40): 0 main bone, 1 ground, 2 between main and second bone. Other values are kept as "Other value".
        private int placementOther = 0;
        private int GetPlacement() {
            int i = placementComboBox.SelectedIndex;
            return i >= 0 && i < 3 ? i : placementOther;
        }
        private void SetPlacement(int value) {
            while (placementComboBox.Items.Count > 3) placementComboBox.Items.RemoveAt(3);
            if (value >= 0 && value < 3) {
                placementComboBox.SelectedIndex = value;
                return;
            }
            placementOther = value;
            placementComboBox.Items.Add("Other value (" + value + ")");
            placementComboBox.SelectedIndex = 3;
        }
    }
}
