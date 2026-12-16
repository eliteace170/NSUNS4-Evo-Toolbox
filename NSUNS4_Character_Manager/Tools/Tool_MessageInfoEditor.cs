using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Tools
{
    public partial class Tool_MessageInfoEditor : Form
    {
        private const int EnglishLanguageIndex = 2;

        public Tool_MessageInfoEditor()
        {
            InitializeComponent();
        }
        //Добавить кнопки Add, Remove,Change 
        public List<string> FilePaths = new List<string>();
        public List<byte[]> FileBytesList = new List<byte[]>();
        public List<int> EntryCounts = new List<int>();
        public List<List<byte[]>> CRC32CodesList = new List<List<byte[]>>();
        public List<List<byte[]>> MainTextsList = new List<List<byte[]>>();
        public List<List<byte[]>> ExtraTextsList = new List<List<byte[]>>();
        public List<List<int>> ACBFilesList = new List<List<int>>();
        public List<List<int>> CueIDsList = new List<List<int>>();
        public List<List<int>> VoiceOnlysList = new List<List<int>>();
        public List<bool> OpenedFile = new List<bool>();
        // Text copy settings (+24 source message hash, +28 which text to copy), per language, keyed by the message's CRC32.
        // Only entries that use the feature are stored; every other entry is saved with 0 / -1.
        public List<Dictionary<int, TextSource>> TextSourcesList = new List<Dictionary<int, TextSource>>();

        public struct TextSource
        {
            public int SourceHash;   // +24: hash of the message to copy text from (0 = none)
            public short TextSlot;   // +28: -1 = off, 0 = speaker name, 1 = message text
        }

        private static readonly Regex HashPattern = new Regex("^[0-9A-Fa-f]{2}(-[0-9A-Fa-f]{2}){3}$");

        private TextSource GetTextSource(int language, int index)
        {
            TextSource source;
            if (language < TextSourcesList.Count
                && TextSourcesList[language].TryGetValue(BitConverter.ToInt32(CRC32CodesList[language][index], 0), out source))
                return source;
            return new TextSource { SourceHash = 0, TextSlot = -1 };
        }

        private void SetTextSource(int language, int index, TextSource source)
        {
            int key = BitConverter.ToInt32(CRC32CodesList[language][index], 0);
            if (source.SourceHash == 0 && source.TextSlot == -1)
                TextSourcesList[language].Remove(key);
            else
                TextSourcesList[language][key] = source;
        }

        // Accepts a message ID (hashed like the CRC32 field) or a hash written as XX-XX-XX-XX. Empty = none.
        private static int ParseSourceHash(string text)
        {
            text = text.Trim();
            if (text == "") return 0;
            if (HashPattern.IsMatch(text))
                return BitConverter.ToInt32(text.Split('-').Select(h => Convert.ToByte(h, 16)).ToArray(), 0);
            return BitConverter.ToInt32(Main.crc32(text), 0);
        }
        //public int ListIndex = 0;
        private void openFilesselectFolderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog c = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog();
            c.IsFolderPicker = true;

            if (c.ShowDialog() == Microsoft.WindowsAPICodePack.Dialogs.CommonFileDialogResult.Ok) {
                if (Directory.Exists(c.FileName)) {
                    OpenFilesStart(c.FileName);
                }
            }
            
        }

        public void OpenFilesStart(string basepath = "") {
            ClearFiles();
            ARAE_Main_textbox.Enabled = false;
            ARAE_Extra_textbox.Enabled = false;
            CHI_Main_textbox.Enabled = false;
            CHI_Extra_textbox.Enabled = false;
            ENG_Main_textbox.Enabled = false;
            ENG_Extra_textbox.Enabled = false;
            ESMX_Main_textbox.Enabled = false;
            ESMX_Extra_textbox.Enabled = false;
            FRE_Main_textbox.Enabled = false;
            FRE_Extra_textbox.Enabled = false;
            GER_Main_textbox.Enabled = false;
            GER_Extra_textbox.Enabled = false;
            ITA_Main_textbox.Enabled = false;
            ITA_Extra_textbox.Enabled = false;
            KOKR_Main_textbox.Enabled = false;
            KOKR_Extra_textbox.Enabled = false;
            POL_Main_textbox.Enabled = false;
            POL_Extra_textbox.Enabled = false;
            POR_Main_textbox.Enabled = false;
            POR_Extra_textbox.Enabled = false;
            RUS_Main_textbox.Enabled = false;
            RUS_Extra_textbox.Enabled = false;
            SPA_Main_textbox.Enabled = false;
            SPA_Extra_textbox.Enabled = false;
            JPN_Main_textbox.Enabled = false;
            JPN_Extra_textbox.Enabled = false;

            

            if (basepath == "") {
                Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog c = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog();
                c.IsFolderPicker = true;
                if (c.ShowDialog() == Microsoft.WindowsAPICodePack.Dialogs.CommonFileDialogResult.Ok) {
                    basepath = c.FileName;
                }
            }
            
            bool exist = false;
            for (int i = 0; i < Program.LANG.Length; i++) {
                string path = basepath + "\\WIN64\\" + Program.LANG[i] + "\\messageInfo.bin.xfbin";
                if (File.Exists(path)) {
                    exist = true;
                    OpenedFile.Add(true);
                    FilePaths.Add(path);
                } else {
                    OpenedFile.Add(false);
                    FilePaths.Add("");
                }
            }
            if (!exist) {
                MessageBox.Show("No files were found.");
                OpenedFile.Clear();
                FilePaths.Clear();
                return;
            }

            comboBox2.SelectedIndex = -1;
            OpenFiles(FilePaths);
            if (OpenedFile[0]) {
                ARAE_Main_textbox.Enabled = true;
                ARAE_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[1]) {
                CHI_Main_textbox.Enabled = true;
                CHI_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[2]) {
                ENG_Main_textbox.Enabled = true;
                ENG_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[3]) {
                ESMX_Main_textbox.Enabled = true;
                ESMX_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[4]) {
                FRE_Main_textbox.Enabled = true;
                FRE_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[5]) {
                GER_Main_textbox.Enabled = true;
                GER_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[6]) {
                ITA_Main_textbox.Enabled = true;
                ITA_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[7]) {
                KOKR_Main_textbox.Enabled = true;
                KOKR_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[8]) {
                POL_Main_textbox.Enabled = true;
                POL_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[9]) {
                POR_Main_textbox.Enabled = true;
                POR_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[10]) {
                RUS_Main_textbox.Enabled = true;
                RUS_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[11]) {
                SPA_Main_textbox.Enabled = true;
                SPA_Extra_textbox.Enabled = true;
            }
            if (OpenedFile[12]) {
                JPN_Main_textbox.Enabled = true;
                JPN_Extra_textbox.Enabled = true;
            }
            int displayLanguageIndex = OpenedFile.Count > EnglishLanguageIndex && OpenedFile[EnglishLanguageIndex]
                ? EnglishLanguageIndex
                : OpenedFile.FindIndex(opened => opened);
            if (displayLanguageIndex >= 0) {
                comboBox2.SelectedIndex = displayLanguageIndex;
            }
            listBox1.SelectedIndex = -1;
        }

        public void OpenFiles(List<string> Paths)
        {
            for (int i = 0; i< Paths.Count; i++)
            {
                OpenFile(Paths[i]);
            }
        }
        public void OpenFile(string basepath)
        {
            if (basepath != "")
            {
                byte[] FileBytes = File.ReadAllBytes(basepath);
                FileBytesList.Add(FileBytes);
                int EntryCount = BitConverter.ToInt32(FileBytes, 288);
                EntryCounts.Add(EntryCount);

                List<byte[]> CRC32Codes = new List<byte[]>(EntryCount);
                List<byte[]> MainTexts = new List<byte[]>(EntryCount);
                List<byte[]> ExtraTexts = new List<byte[]>(EntryCount);
                List<int> ACBFiles = new List<int>(EntryCount);
                List<int> CueIDs = new List<int>(EntryCount);
                List<int> VoiceOnlys = new List<int>(EntryCount);
                Dictionary<int, TextSource> TextSources = new Dictionary<int, TextSource>();

                for (int entryIndex = 0; entryIndex < EntryCount; entryIndex++)
                {
                    int entryOffset = 300 + 40 * entryIndex;
                    byte[] CRC32Code = new byte[4];
                    Buffer.BlockCopy(FileBytes, entryOffset, CRC32Code, 0, CRC32Code.Length);

                    int extraTextOffset = entryOffset + 8 + BitConverter.ToInt32(FileBytes, entryOffset + 8);
                    int mainTextOffset = entryOffset + 16 + BitConverter.ToInt32(FileBytes, entryOffset + 16);

                    CRC32Codes.Add(CRC32Code);
                    ExtraTexts.Add(ReadNullTerminatedBytes(FileBytes, extraTextOffset));
                    MainTexts.Add(ReadNullTerminatedBytes(FileBytes, mainTextOffset));
                    ACBFiles.Add(ReadUInt16LittleEndian(FileBytes, entryOffset + 30));
                    CueIDs.Add(ReadUInt16LittleEndian(FileBytes, entryOffset + 32));
                    VoiceOnlys.Add(ReadUInt16LittleEndian(FileBytes, entryOffset + 34));

                    TextSource source = new TextSource
                    {
                        SourceHash = BitConverter.ToInt32(FileBytes, entryOffset + 24),
                        TextSlot = BitConverter.ToInt16(FileBytes, entryOffset + 28)
                    };
                    if (source.SourceHash != 0 || source.TextSlot != -1)
                        TextSources[BitConverter.ToInt32(CRC32Code, 0)] = source;
                }

                CRC32CodesList.Add(CRC32Codes);
                ExtraTextsList.Add(ExtraTexts);
                MainTextsList.Add(MainTexts);
                ACBFilesList.Add(ACBFiles);
                CueIDsList.Add(CueIDs);
                VoiceOnlysList.Add(VoiceOnlys);
                TextSourcesList.Add(TextSources);
            }
            else
            {
                List<byte[]> emptyList = new List<byte[]>();
                List<int> emptyIntList = new List<int>();
                EntryCounts.Add(0);
                FileBytesList.Add(new byte[0]);
                CRC32CodesList.Add(emptyList);
                ExtraTextsList.Add(emptyList);
                MainTextsList.Add(emptyList);
                ACBFilesList.Add(emptyIntList);
                CueIDsList.Add(emptyIntList);
                VoiceOnlysList.Add(emptyIntList);
                TextSourcesList.Add(new Dictionary<int, TextSource>());
            }
        }

        private static byte[] ReadNullTerminatedBytes(byte[] data, int offset)
        {
            if (offset < 0 || offset >= data.Length)
            {
                return new byte[0];
            }

            int terminatorOffset = Array.IndexOf(data, (byte)0, offset);
            int length = (terminatorOffset >= 0 ? terminatorOffset : data.Length) - offset;
            byte[] value = new byte[length];
            Buffer.BlockCopy(data, offset, value, 0, length);
            return value;
        }

        private static int ReadUInt16LittleEndian(byte[] data, int offset)
        {
            return data[offset] | (data[offset + 1] << 8);
        }

        public void ClearFiles()
        {
            FilePaths = new List<string>();
            FileBytesList = new List<byte[]>();
            EntryCounts = new List<int>();
            CRC32CodesList = new List<List<byte[]>>();
            MainTextsList = new List<List<byte[]>>();
            ExtraTextsList = new List<List<byte[]>>();
            ACBFilesList = new List<List<int>>();
            CueIDsList = new List<List<int>>();
            VoiceOnlysList = new List<List<int>>();
            TextSourcesList = new List<Dictionary<int, TextSource>>();
            OpenedFile = new List<bool>();
            listBox1.Items.Clear();
    }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(FilePaths.Count>0)
            {
                if (comboBox2.SelectedIndex != -1)
                {
                    if (OpenedFile[comboBox2.SelectedIndex])
                    {
                        int languageIndex = comboBox2.SelectedIndex;
                        object[] entries = new object[EntryCounts[languageIndex]];
                        for (int i = 0; i < entries.Length; i++)
                        {
                            entries[i] = Encoding.UTF8.GetString(MainTextsList[languageIndex][i]);
                        }

                        listBox1.BeginUpdate();
                        try
                        {
                            listBox1.Items.Clear();
                            listBox1.RightToLeft = languageIndex == 0 ? RightToLeft.Yes : RightToLeft.No;
                            listBox1.Items.AddRange(entries);
                        }
                        finally
                        {
                            listBox1.EndUpdate();
                        }
                    }
                    else
                    {
                        MessageBox.Show("File isn't opened.");
                    }
                }
            }    
            else
            {
                MessageBox.Show("Open files");
            }
        }

        private short otherTextSlot = -1;

        // Sound bank dropdown: item 0 = no voice, item N + 1 = bank N, last item (when added) = a value with no item.
        private const int AcbItemCount = 19;
        private int otherAcbValue = 0xFFFF;

        private void SetAcbValue(int value)
        {
            while (comboBox1.Items.Count > AcbItemCount) comboBox1.Items.RemoveAt(AcbItemCount);
            if (value == 0xFFFF)
                comboBox1.SelectedIndex = 0;
            else if (value >= 0 && value < AcbItemCount - 1)
                comboBox1.SelectedIndex = value + 1;
            else
            {
                otherAcbValue = value;
                comboBox1.Items.Add("Other value (" + value + ")");
                comboBox1.SelectedIndex = AcbItemCount;
            }
        }

        private int GetAcbValue()
        {
            if (comboBox1.SelectedIndex <= 0) return 0xFFFF;
            if (comboBox1.SelectedIndex >= AcbItemCount) return otherAcbValue;
            return comboBox1.SelectedIndex - 1;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            if (index > -1 && index < listBox1.Items.Count)
            {
                if (OpenedFile[0])
                {
                    ARAE_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[0][index]);
                    ARAE_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[0][index]);
                }
                if (OpenedFile[1])
                {
                    CHI_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[1][index]);
                    CHI_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[1][index]);
                }
                if (OpenedFile[2])
                {
                    ENG_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[2][index]);
                    ENG_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[2][index]);
                }
                if (OpenedFile[3])
                {
                    ESMX_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[3][index]);
                    ESMX_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[3][index]);
                }
                if (OpenedFile[4])
                {
                    FRE_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[4][index]);
                    FRE_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[4][index]);
                }
                if (OpenedFile[5])
                {
                    GER_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[5][index]);
                    GER_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[5][index]);
                }
                if (OpenedFile[6])
                {
                    ITA_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[6][index]);
                    ITA_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[6][index]);
                }
                if (OpenedFile[7])
                {
                    KOKR_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[7][index]);
                    KOKR_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[7][index]);
                }
                if (OpenedFile[8])
                {
                    POL_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[8][index]);
                    POL_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[8][index]);
                }
                if (OpenedFile[9])
                {
                    POR_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[9][index]);
                    POR_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[9][index]);
                }
                if (OpenedFile[10])
                {
                    RUS_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[10][index]);
                    RUS_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[10][index]);
                }
                if (OpenedFile[11])
                {
                    SPA_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[11][index]);
                    SPA_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[11][index]);
                }
                if (OpenedFile[12])
                {
                    JPN_Main_textbox.Text = Encoding.UTF8.GetString(MainTextsList[12][index]);
                    JPN_Extra_textbox.Text = Encoding.UTF8.GetString(ExtraTextsList[12][index]);
                }
                textBox1.Text = BitConverter.ToString(CRC32CodesList[comboBox2.SelectedIndex][index]);
                int index2 = 0;
                for (int i = 0; i < OpenedFile.Count; i++)
                {
                    if (OpenedFile[i])
                    {
                        index2 = i;
                        continue;
                    }

                }
                if (CueIDsList[index2][index] == 0xFFFF)
                    numericUpDown1.Value = -1;
                else
                    numericUpDown1.Value = CueIDsList[index2][index];
                SetAcbValue(ACBFilesList[index2][index]);
                if (VoiceOnlysList[index2][index] == 0)
                {
                    checkBox1.Checked = false;
                }
                else
                {
                    checkBox1.Checked = true;
                }
                TextSource source = GetTextSource(index2, index);
                textSourceTextBox.Text = source.SourceHash == 0 ? "" : BitConverter.ToString(BitConverter.GetBytes(source.SourceHash));
                if (source.TextSlot >= -1 && source.TextSlot <= 1)
                {
                    while (textSlotComboBox.Items.Count > 3) textSlotComboBox.Items.RemoveAt(3);
                    textSlotComboBox.SelectedIndex = source.TextSlot + 1;
                }
                else
                {
                    while (textSlotComboBox.Items.Count > 3) textSlotComboBox.Items.RemoveAt(3);
                    textSlotComboBox.Items.Add("Other value (" + source.TextSlot + ")");
                    textSlotComboBox.SelectedIndex = 3;
                    otherTextSlot = source.TextSlot;
                }
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (OpenedFile.Count > 0)
            {
                if (OpenedFile[comboBox2.SelectedIndex])
                {
                    if (textBox2.Text != "")
                    {
                        bool found = false;
                        byte[] FindCRC32 = Main.crc32(textBox2.Text);
                        for (int i =0; i<CRC32CodesList[comboBox2.SelectedIndex].Count;i++)
                        {
                            if(BitConverter.ToString(CRC32CodesList[comboBox2.SelectedIndex][i]) == BitConverter.ToString(FindCRC32))
                            {
                                listBox1.SelectedIndex = i;
                                found = true;
                                continue;
                            }
                        }
                        if (!found)
                        {
                            MessageBox.Show("Couldn't find section with that message ID");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Write text");
                    }
                }
                else
                {
                    MessageBox.Show("Open file before trying to search text");
                }
            }
            else
            {
                MessageBox.Show("Open files before trying to search text");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if(OpenedFile.Count>0)
            {
                if (OpenedFile[comboBox2.SelectedIndex])
                {
                    if (textBox4.Text != "")
                    {
                        List<string> NameList = new List<string>();
                        for (int i = 0; i < MainTextsList[comboBox2.SelectedIndex].Count; i++)
                        {
                            NameList.Add(Encoding.UTF8.GetString(MainTextsList[comboBox2.SelectedIndex][i]));
                        }
                        if (Main.SearchStringIndex(NameList, textBox4.Text, EntryCounts[comboBox2.SelectedIndex], listBox1.SelectedIndex) != -1)
                        {
                            listBox1.SelectedIndex = Main.SearchStringIndex(NameList, textBox4.Text, EntryCounts[comboBox2.SelectedIndex], listBox1.SelectedIndex);
                        }
                        else
                        {
                            if (Main.SearchStringIndex(NameList, textBox4.Text, EntryCounts[comboBox2.SelectedIndex], 0) != -1)
                            {
                                listBox1.SelectedIndex = Main.SearchStringIndex(NameList, textBox4.Text, EntryCounts[comboBox2.SelectedIndex], -1);
                            }
                            else
                            {
                                MessageBox.Show("Section with that text doesn't exist in file");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Write text");
                    }
                }
                else
                {
                    MessageBox.Show("Open file before trying to search text");
                }
            }    
            else
            {
                MessageBox.Show("Open files before trying to search text");
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
                numericUpDown1.Hexadecimal = true;
            else
                numericUpDown1.Hexadecimal = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                AddSection();
            }   
            else
            {
                AddNewSection();
            }
        }

        private void AddSection()
        {
            for (int i = 0; i < FilePaths.Count; i++)
            {
                if (OpenedFile[i])
                {
                    int index = listBox1.SelectedIndex;
                    CRC32CodesList[i].Add(new byte[4] { 0xFF, 0xFF, 0xFF, 0xFF });
                    MainTextsList[i].Add(MainTextsList[i][index]);
                    ExtraTextsList[i].Add(ExtraTextsList[i][index]);
                    ACBFilesList[i].Add(ACBFilesList[i][index]);
                    CueIDsList[i].Add(CueIDsList[i][index]);
                    VoiceOnlysList[i].Add(VoiceOnlysList[i][index]);
                    EntryCounts[i]++;
                }
                    
                    
            }
            listBox1.Items.Add(Encoding.UTF8.GetString(MainTextsList[comboBox2.SelectedIndex][MainTextsList[comboBox2.SelectedIndex].Count - 1]));
            listBox1.SelectedIndex = listBox1.Items.Count - 1;
        }
        private void AddNewSection() {
            for (int i = 0; i < FilePaths.Count; i++) {
                if (OpenedFile[i]) {
                    CRC32CodesList[i].Add(new byte[4] { 0xFF, 0xFF, 0xFF, 0xFF });
                    MainTextsList[i].Add(new byte[0]);
                    ExtraTextsList[i].Add(new byte[0]);
                    ACBFilesList[i].Add(0);
                    CueIDsList[i].Add(0);
                    VoiceOnlysList[i].Add(0);
                    EntryCounts[i]++;
                }
            }
            listBox1.Items.Add(Encoding.UTF8.GetString(MainTextsList[comboBox2.SelectedIndex][MainTextsList[comboBox2.SelectedIndex].Count - 1]));
            listBox1.SelectedIndex = listBox1.Items.Count - 1;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                RemoveSection();
            }
            else
            {
                MessageBox.Show("Select any section so you could remove data of it");
            }
        }

        private void RemoveSection()
        {
            int index = listBox1.SelectedIndex;
            for (int i = 0; i < FilePaths.Count; i++)
            {
                if (OpenedFile[i])
                {
                    CRC32CodesList[i].RemoveAt(index);
                    MainTextsList[i].RemoveAt(index);
                    ExtraTextsList[i].RemoveAt(index);
                    ACBFilesList[i].RemoveAt(index);
                    CueIDsList[i].RemoveAt(index);
                    VoiceOnlysList[i].RemoveAt(index);
                    EntryCounts[i]--;
                }


            }
            if (listBox1.SelectedIndex > 0)
            {
                listBox1.SelectedIndex--;
            }
            else
            {
                listBox1.ClearSelected();
            }
            listBox1.Items.RemoveAt(index);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                int index = listBox1.SelectedIndex;
                int newSourceHash = ParseSourceHash(textSourceTextBox.Text);
                short newTextSlot = textSlotComboBox.SelectedIndex >= 3 ? otherTextSlot : (short)(textSlotComboBox.SelectedIndex - 1);
                for (int j = 0; j < FilePaths.Count; j++)
                {
                    if (OpenedFile[j])
                    {
                        // Clear the old setting first, so it follows the entry if its message ID changes.
                        SetTextSource(j, index, new TextSource { SourceHash = 0, TextSlot = -1 });
                        if (textBox3.Text != "")
                            CRC32CodesList[j][index] = Main.crc32(textBox3.Text);
                        ACBFilesList[j][index] = GetAcbValue();
                        CueIDsList[j][index] = (int)numericUpDown1.Value;
                        if (checkBox1.Checked)
                            VoiceOnlysList[j][index] = 1;
                        else
                            VoiceOnlysList[j][index] = 0;
                        SetTextSource(j, index, new TextSource { SourceHash = newSourceHash, TextSlot = newTextSlot });
                    }

                }
                if (OpenedFile[0])
                {
                    MainTextsList[0][index] = Encoding.UTF8.GetBytes(ARAE_Main_textbox.Text);
                    ExtraTextsList[0][index] = Encoding.UTF8.GetBytes(ARAE_Extra_textbox.Text);
                }
                if (OpenedFile[1])
                {
                    MainTextsList[1][index] = Encoding.UTF8.GetBytes(CHI_Main_textbox.Text);
                    ExtraTextsList[1][index] = Encoding.UTF8.GetBytes(CHI_Extra_textbox.Text);
                }
                if (OpenedFile[2])
                {
                    MainTextsList[2][index] = Encoding.UTF8.GetBytes(ENG_Main_textbox.Text);
                    ExtraTextsList[2][index] = Encoding.UTF8.GetBytes(ENG_Extra_textbox.Text);
                }
                if (OpenedFile[3])
                {
                    MainTextsList[3][index] = Encoding.UTF8.GetBytes(ESMX_Main_textbox.Text);
                    ExtraTextsList[3][index] = Encoding.UTF8.GetBytes(ESMX_Extra_textbox.Text);
                }
                if (OpenedFile[4])
                {
                    MainTextsList[4][index] = Encoding.UTF8.GetBytes(FRE_Main_textbox.Text);
                    ExtraTextsList[4][index] = Encoding.UTF8.GetBytes(FRE_Extra_textbox.Text);
                }
                if (OpenedFile[5])
                {
                    MainTextsList[5][index] = Encoding.UTF8.GetBytes(GER_Main_textbox.Text);
                    ExtraTextsList[5][index] = Encoding.UTF8.GetBytes(GER_Extra_textbox.Text);
                }
                if (OpenedFile[6])
                {
                    MainTextsList[6][index] = Encoding.UTF8.GetBytes(ITA_Main_textbox.Text);
                    ExtraTextsList[6][index] = Encoding.UTF8.GetBytes(ITA_Extra_textbox.Text);
                }
                if (OpenedFile[7])
                {
                    MainTextsList[7][index] = Encoding.UTF8.GetBytes(KOKR_Main_textbox.Text);
                    ExtraTextsList[7][index] = Encoding.UTF8.GetBytes(KOKR_Extra_textbox.Text);
                }
                if (OpenedFile[8])
                {
                    MainTextsList[8][index] = Encoding.UTF8.GetBytes(POL_Main_textbox.Text);
                    ExtraTextsList[8][index] = Encoding.UTF8.GetBytes(POL_Extra_textbox.Text);
                }
                if (OpenedFile[9])
                {
                    MainTextsList[9][index] = Encoding.UTF8.GetBytes(POR_Main_textbox.Text);
                    ExtraTextsList[9][index] = Encoding.UTF8.GetBytes(POR_Extra_textbox.Text);
                }
                if (OpenedFile[10])
                {
                    MainTextsList[10][index] = Encoding.UTF8.GetBytes(RUS_Main_textbox.Text);
                    ExtraTextsList[10][index] = Encoding.UTF8.GetBytes(RUS_Extra_textbox.Text);
                }
                if (OpenedFile[11])
                {
                    MainTextsList[11][index] = Encoding.UTF8.GetBytes(SPA_Main_textbox.Text);
                    ExtraTextsList[11][index] = Encoding.UTF8.GetBytes(SPA_Extra_textbox.Text);
                }
                if (OpenedFile[12])
                {
                    MainTextsList[12][index] = Encoding.UTF8.GetBytes(JPN_Main_textbox.Text);
                    ExtraTextsList[12][index] = Encoding.UTF8.GetBytes(JPN_Extra_textbox.Text);
                }
                if (comboBox2.SelectedIndex == 0)
                    listBox1.Items[index] = ARAE_Main_textbox.Text;    
                else if (comboBox2.SelectedIndex == 1)
                    listBox1.Items[index] = CHI_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 2)
                    listBox1.Items[index] = ENG_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 3)
                    listBox1.Items[index] = ESMX_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 4)
                    listBox1.Items[index] = FRE_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 5)
                    listBox1.Items[index] = GER_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 6)
                    listBox1.Items[index] = ITA_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 7)
                    listBox1.Items[index] = KOKR_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 8)
                    listBox1.Items[index] = POL_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 9)
                    listBox1.Items[index] = POR_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 10)
                    listBox1.Items[index] = RUS_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 11)
                    listBox1.Items[index] = SPA_Main_textbox.Text;
                else if (comboBox2.SelectedIndex == 12)
                    listBox1.Items[index] = JPN_Main_textbox.Text;
                //listBox1.SelectedIndex--;
                //listBox1.SelectedIndex++;
            }
            else
            {
                MessageBox.Show("Select section which you want to edit");
            }
        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void copyCrc32Button_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                Clipboard.SetText(textBox1.Text.Replace("-", ""));
            }
        }

        private void CopyLanguageTexts(bool mainToExtra)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select an entry before copying its text.");
                return;
            }

            TextBox[] mainTextBoxes = new TextBox[]
            {
                ARAE_Main_textbox,
                CHI_Main_textbox,
                ENG_Main_textbox,
                ESMX_Main_textbox,
                FRE_Main_textbox,
                GER_Main_textbox,
                ITA_Main_textbox,
                KOKR_Main_textbox,
                POL_Main_textbox,
                POR_Main_textbox,
                RUS_Main_textbox,
                SPA_Main_textbox,
                JPN_Main_textbox
            };

            TextBox[] extraTextBoxes = new TextBox[]
            {
                ARAE_Extra_textbox,
                CHI_Extra_textbox,
                ENG_Extra_textbox,
                ESMX_Extra_textbox,
                FRE_Extra_textbox,
                GER_Extra_textbox,
                ITA_Extra_textbox,
                KOKR_Extra_textbox,
                POL_Extra_textbox,
                POR_Extra_textbox,
                RUS_Extra_textbox,
                SPA_Extra_textbox,
                JPN_Extra_textbox
            };

            for (int i = 0; i < mainTextBoxes.Length; i++)
            {
                TextBox source = mainToExtra ? mainTextBoxes[i] : extraTextBoxes[i];
                TextBox destination = mainToExtra ? extraTextBoxes[i] : mainTextBoxes[i];
                destination.Text = source.Text;
            }
        }

        private void copyMainToExtraButton_Click(object sender, EventArgs e)
        {
            CopyLanguageTexts(true);
        }

        private void copyExtraToMainButton_Click(object sender, EventArgs e)
        {
            CopyLanguageTexts(false);
        }

        private void hashSearchButton_Click(object sender, EventArgs e)
        {
            int languageIndex = comboBox2.SelectedIndex;
            if (languageIndex < 0 || languageIndex >= OpenedFile.Count || !OpenedFile[languageIndex])
            {
                MessageBox.Show("Open a language file before searching for a hash.");
                return;
            }

            string hash = hashSearchTextBox.Text.Trim().Replace("-", "").Replace(" ", "");
            if (hash.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                hash = hash.Substring(2);
            }

            uint hashValue;
            if (hash.Length != 8 || !uint.TryParse(hash, System.Globalization.NumberStyles.HexNumber,
                System.Globalization.CultureInfo.InvariantCulture, out hashValue))
            {
                MessageBox.Show("Enter an 8-digit hexadecimal hash, for example 12340E2F.");
                return;
            }

            string normalizedHash = hash.ToUpperInvariant();
            for (int i = 0; i < CRC32CodesList[languageIndex].Count; i++)
            {
                string entryHash = BitConverter.ToString(CRC32CodesList[languageIndex][i]).Replace("-", "");
                if (entryHash == normalizedHash)
                {
                    listBox1.SelectedIndex = i;
                    return;
                }
            }

            MessageBox.Show("Couldn't find an entry with that hash.");
        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void saveFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool foundFile = false;
            for (int i = 0; i < FilePaths.Count; i++)
            {
                if (OpenedFile[i])
                {
                    foundFile = true;
                    SaveFile(i, FilePaths);
                }
                
            }
            if (!foundFile)
            {
                MessageBox.Show("No file loaded...");
            }
            else
            {
                MessageBox.Show("Files succsesfully saved!");
            }
        }
        public void SaveFile(int index, List<string> filePath)
        {
            if (filePath[index] != "")
            {
                if (File.Exists(filePath[index]))
                {
                    if (File.Exists(filePath[index] + ".backup"))
                    {
                        File.Delete(filePath[index] + ".backup");
                    }
                    File.Copy(filePath[index], filePath[index] + ".backup");
                }
                File.WriteAllBytes(filePath[index], ConvertToFile(index));
            }
        }
        public void SaveFilesAs(string basepath = "")
        {
            bool foundFile = false;
            for (int i = 0; i < OpenedFile.Count; i++)
            {
                if (OpenedFile[i])
                {
                    foundFile = true;
                }
            }
            if (!foundFile)
            {
                MessageBox.Show("No file loaded...");
            }
            else
            {
                FolderBrowserDialog s = new FolderBrowserDialog();
                if (basepath == "")
                    s.ShowDialog();
                else
                    s.SelectedPath = basepath;
                List<string> newPaths = new List<string>();
                for (int i = 0; i < OpenedFile.Count; i++)
                {
                    string path = "";
                    if (OpenedFile[i])
                    {
                        path = s.SelectedPath + "\\WIN64\\" + Program.LANG[i] + "\\messageInfo.bin.xfbin";
                        Directory.CreateDirectory(s.SelectedPath + "\\WIN64\\" + Program.LANG[i]);
                        newPaths.Add(path);
                        SaveFile(i, newPaths);
                    }
                    else
                    {
                        newPaths.Add("");
                    }
                }
                if (basepath == "")
                    MessageBox.Show("Files succsesfully saved!");
            }
        }
        public byte[] ConvertToFile(int ListIndex)
        {
            List<byte> file = new List<byte>();
            byte[] header = new byte[0];
            header = Main.b_AddBytes(header, FileBytesList[ListIndex], 0, 0, 300);
            for (int x4 = 0; x4 < header.Length; x4++)
            {
                file.Add(header[x4]);
            }
            for (int x3 = 0; x3 < EntryCounts[ListIndex] * 40; x3++)
            {
                file.Add(0);
            }

            List<int> MainTextPointer = new List<int>();
            List<int> ExtraTextPointer = new List<int>();

            for (int x2 = 0; x2 < EntryCounts[ListIndex]; x2++)
            {
                MainTextPointer.Add(file.Count);
                int nameLength3 = MainTextsList[ListIndex][x2].Length;
                if (Encoding.UTF8.GetString(MainTextsList[ListIndex][x2]) == "")
                {
                    nameLength3 = 0;
                }
                else
                {
                    for (int a17 = 0; a17 < nameLength3; a17++)
                    {
                        file.Add(MainTextsList[ListIndex][x2][a17]);
                    }

                    for (int a16 = 0; a16 < 1; a16++)
                    {
                        file.Add(0);
                    }
                }
                ExtraTextPointer.Add(file.Count);
                nameLength3 = ExtraTextsList[ListIndex][x2].Length;
                if (Encoding.UTF8.GetString(ExtraTextsList[ListIndex][x2]) == "")
                {
                    nameLength3 = 0;
                }
                else
                {
                    for (int a17 = 0; a17 < nameLength3; a17++)
                    {
                        file.Add(ExtraTextsList[ListIndex][x2][a17]);
                    }

                    for (int a16 = 0; a16 < 1; a16++)
                    {
                        file.Add(0);
                    }
                }
                int newPointer3 = MainTextPointer[x2] - 300 - 40 * x2 - 16;
                byte[] ptrBytes3 = BitConverter.GetBytes(newPointer3);
                if (Encoding.UTF8.GetString(MainTextsList[ListIndex][x2]) == "")
                {

                    for (int a7 = 0; a7 < 4; a7++)
                    {
                        file[300 + 40 * x2 + 16 + a7] = 0;
                    }
                }
                else
                {
                    newPointer3 = MainTextPointer[x2] - 300 - 40 * x2 - 16;
                    ptrBytes3 = BitConverter.GetBytes(newPointer3);
                    for (int a7 = 0; a7 < 4; a7++)
                    {
                        file[300 + 40 * x2 + 16 + a7] = ptrBytes3[a7];
                    }
                }

                //-----

                
                newPointer3 = ExtraTextPointer[x2] - 300 - 40 * x2 - 8;
                ptrBytes3 = BitConverter.GetBytes(newPointer3);
                if (Encoding.UTF8.GetString(ExtraTextsList[ListIndex][x2]) == "")
                {

                    for (int a7 = 0; a7 < 4; a7++)
                    {
                        file[300 + 40 * x2 + 8 + a7] = 0;
                    }
                }
                else
                {
                    newPointer3 = ExtraTextPointer[x2] - 300 - 40 * x2 - 8;
                    ptrBytes3 = BitConverter.GetBytes(newPointer3);
                    for (int a7 = 0; a7 < 4; a7++)
                    {
                        file[300 + 40 * x2 + 8 + a7] = ptrBytes3[a7];
                    }
                }




                // VALUES
                byte[] o_a = CRC32CodesList[ListIndex][x2];
                for (int a8 = 0; a8 < 4; a8++)
                {
                    file[300 + 40 * x2 + 0 + a8] = o_a[a8];
                }
                o_a = BitConverter.GetBytes(ACBFilesList[ListIndex][x2]);
                for (int a8 = 0; a8 < 2; a8++)
                {
                    file[300 + 40 * x2 + 30 + a8] = o_a[a8];
                }
                o_a = BitConverter.GetBytes(CueIDsList[ListIndex][x2]);
                for (int a8 = 0; a8 < 2; a8++)
                {
                    file[300 + 40 * x2 + 32 + a8] = o_a[a8];
                }
                file[300 + 40 * x2 + 34] = (byte)VoiceOnlysList[ListIndex][x2];
                TextSource textSource = GetTextSource(ListIndex, x2);
                o_a = BitConverter.GetBytes(textSource.SourceHash);
                for (int a8 = 0; a8 < 4; a8++)
                {
                    file[300 + 40 * x2 + 24 + a8] = o_a[a8];
                }
                o_a = BitConverter.GetBytes(textSource.TextSlot);
                for (int a8 = 0; a8 < 2; a8++)
                {
                    file[300 + 40 * x2 + 28 + a8] = o_a[a8];
                }
            }
            int FileSize3 = file.Count - 284;
            byte[] sizeBytes3 = BitConverter.GetBytes(FileSize3);
            byte[] sizeBytes2 = BitConverter.GetBytes(FileSize3 + 4);
            for (int a20 = 0; a20 < 4; a20++)
            {
                file[280 + a20] = sizeBytes3[3 - a20];
            }
            for (int a19 = 0; a19 < 4; a19++)
            {
                file[268 + a19] = sizeBytes2[3 - a19];
            }
            byte[] countBytes = BitConverter.GetBytes(EntryCounts[ListIndex]);
            for (int a18 = 0; a18 < 4; a18++)
            {
                file[288 + a18] = countBytes[a18];
            }
            byte[] finalBytes = new byte[20]
            {
                0x00,0x00,0x00,0x08,0x00,0x00,0x00,0x02,0x00,0x79,0x77,0x77,0x00,0x00,0x00,0x04,0x00,0x00,0x00,0x00
            };
            for (int x = 0; x < finalBytes.Length; x++)
            {
                file.Add(finalBytes[x]);
            }
            return file.ToArray();
        }

        private void saveFilesAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFilesAs();
        }

        private void closeFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearFiles();
        }

        private void Tool_MessageInfoEditor_Load(object sender, EventArgs e)
        {
            if (Directory.Exists(Main.messageInfoPath)) {
                OpenFilesStart(Main.messageInfoPath);
            }
        }
    }
}
