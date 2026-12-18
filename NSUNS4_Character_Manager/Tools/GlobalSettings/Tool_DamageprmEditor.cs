using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Tools {
    public partial class Tool_DamageprmEditor : Form {
        public Tool_DamageprmEditor() {
            InitializeComponent();
            MapControls();
        }
        public bool FileOpen = false;
        public string FilePath = "";
        public int EntryCount = 0;

        public List<string> DamagePrm_NameID_List = new List<string>();
        public List<byte[]> DamagePrm_Values_List = new List<byte[]>();
        // Bytes between the last entry and the end of the chunk (the stock file has 508 zero bytes there); written back unchanged.
        private byte[] TrailingBytes = new byte[0];
        private void Tool_damageprmEditor_Load(object sender, EventArgs e) {
            if (File.Exists(Main.damageprmPath)) {
                OpenFile(Main.damageprmPath);
            }
        }
        public void ClearFile() {
            EntryCount = 0;
            DamagePrm_NameID_List = new List<string>();
            DamagePrm_Values_List = new List<byte[]>();
            TrailingBytes = new byte[0];
            listBox1.Items.Clear();
            nameTextBox.Text = "";
            SetAttribute(0);
            attributeInfoLabel.Text = "Click a flag to see what it does.";
        }
        public void OpenFile(string basepath = "") {
            listBox1.BeginUpdate();
            try
            {
    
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
            if (!(o.FileName != "") || !File.Exists(o.FileName)) {
                return;
            }
            ClearFile();
            FileOpen = true;
            FilePath = o.FileName;
            byte[] FileBytes = File.ReadAllBytes(FilePath);
            EntryCount = Main.b_ReadInt(FileBytes,0x124);
            int entriesEnd = 296 + 0xA0 * EntryCount;
            int chunkEnd = 0x124 + Main.b_ReadIntRev(FileBytes, 0x120);
            if (chunkEnd > entriesEnd && chunkEnd <= FileBytes.Length)
                TrailingBytes = Main.b_ReadByteArray(FileBytes, entriesEnd, chunkEnd - entriesEnd);

            for (int x2 = 0; x2 < EntryCount; x2++) {
                long _ptr = 296 + 0xA0 * x2;
                string DamageName = Main.b_ReadString2(FileBytes, (int)_ptr);
                byte[] DamageValues = Main.b_ReadByteArray(FileBytes, (int)_ptr + 0x40, 0x60);
                if (DamageName != "") {
                    DamagePrm_NameID_List.Add(DamageName);
                    DamagePrm_Values_List.Add(DamageValues);
                }

            }
            EntryCount = DamagePrm_NameID_List.Count;
            for (int x = 0; x < EntryCount; x++) {
                string NewItem = DamagePrm_NameID_List[x];
                listBox1.Items.Add(NewItem);
            }

            }
            finally
            {
                listBox1.EndUpdate();
            }
        }
        public void SaveFile() {
            if (FilePath != "") {
                if (File.Exists(FilePath + ".backup")) {
                    File.Delete(FilePath + ".backup");
                }
                File.Copy(FilePath, FilePath + ".backup");
                File.WriteAllBytes(FilePath, ConvertToFile());
                if (this.Visible) MessageBox.Show("File saved to " + FilePath + ".");
            } else {
                SaveFileAs();
            }
        }

        public void SaveFileAs(string basepath = "") {
            SaveFileDialog s = new SaveFileDialog();
            {
                s.DefaultExt = ".xfbin";
                s.Filter = "*.xfbin|*.xfbin";
            }
            if (basepath != "")
                s.FileName = basepath;
            else
                s.ShowDialog();
            if (!(s.FileName != "")) {
                return;
            }
            if (s.FileName == FilePath) {
                if (File.Exists(FilePath + ".backup")) {
                    File.Delete(FilePath + ".backup");
                }
                File.Copy(FilePath, FilePath + ".backup");
            } else {
                FilePath = s.FileName;
            }
            File.WriteAllBytes(FilePath, ConvertToFile());
            if (basepath == "")
                MessageBox.Show("File saved to " + FilePath + ".");
        }
        public byte[] ConvertToFile() {
            List<byte> file = new List<byte>();
            byte[] header = new byte[296]
            {
                0x4E,0x55,0x43,0x43,0x00,0x00,0x00,0x63,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0xEC,0x00,0x00,0x00,0x03,0x00,0x63,0x40,0x00,0x00,0x00,0x00,0x04,0x00,0x00,0x00,0x3B,0x00,0x00,0x00,0x02,0x00,0x00,0x00,0x31,0x00,0x00,0x00,0x04,0x00,0x00,0x00,0x17,0x00,0x00,0x00,0x04,0x00,0x00,0x00,0x30,0x00,0x00,0x00,0x04,0x00,0x00,0x00,0x00,0x6E,0x75,0x63,0x63,0x43,0x68,0x75,0x6E,0x6B,0x4E,0x75,0x6C,0x6C,0x00,0x6E,0x75,0x63,0x63,0x43,0x68,0x75,0x6E,0x6B,0x42,0x69,0x6E,0x61,0x72,0x79,0x00,0x6E,0x75,0x63,0x63,0x43,0x68,0x75,0x6E,0x6B,0x50,0x61,0x67,0x65,0x00,0x6E,0x75,0x63,0x63,0x43,0x68,0x75,0x6E,0x6B,0x49,0x6E,0x64,0x65,0x78,0x00,0x00,0x44,0x3A,0x2F,0x4E,0x53,0x57,0x2F,0x70,0x61,0x72,0x61,0x6D,0x2F,0x70,0x6C,0x61,0x79,0x65,0x72,0x2F,0x43,0x6F,0x6E,0x76,0x65,0x72,0x74,0x65,0x72,0x2F,0x62,0x69,0x6E,0x2F,0x64,0x61,0x6D,0x61,0x67,0x65,0x70,0x72,0x6D,0x2E,0x62,0x69,0x6E,0x00,0x00,0x64,0x61,0x6D,0x61,0x67,0x65,0x70,0x72,0x6D,0x00,0x50,0x61,0x67,0x65,0x30,0x00,0x69,0x6E,0x64,0x65,0x78,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x02,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x02,0x00,0x00,0x00,0x03,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x03,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x02,0x00,0x00,0x00,0x03,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x63,0x42,0x00,0x00,0x03,0x33,0x84,0x00,0x00,0x00,0x01,0x00,0x63,0x42,0x00,0x00,0x03,0x33,0x80,0x1C,0x05,0x00,0x00
            };
            for (int x4 = 0; x4 < header.Length; x4++) {
                file.Add(header[x4]);
            }
            for (int x3 = 0; x3 < DamagePrm_NameID_List.Count * 0xA0; x3++) {
                file.Add(0);
            }

            for (int x2 = 0; x2 < DamagePrm_NameID_List.Count; x2++) {
                
                if (DamagePrm_NameID_List[x2] != "") {
                    for (int a17 = 0; a17 < DamagePrm_NameID_List[x2].Length; a17++) {
                        file[296 + 0xA0 * x2 + a17] = (byte)DamagePrm_NameID_List[x2][a17];
                    }
                    for (int x = 0; x<0x60; x++) {
                        file[296 + 0xA0 * x2 + 0x40 + x] = DamagePrm_Values_List[x2][x];
                    }
                }
            }
            file.AddRange(TrailingBytes);
            int FileSize3 = (DamagePrm_NameID_List.Count * 0xA0) + 0x04 + TrailingBytes.Length;
            byte[] sizeBytes3 = BitConverter.GetBytes(FileSize3);
            byte[] sizeBytes2 = BitConverter.GetBytes(FileSize3 + 4);
            for (int a20 = 0; a20 < 4; a20++) {
                file[0x120 + a20] = sizeBytes3[3 - a20];
            }
            for (int a19 = 0; a19 < 4; a19++) {
                file[0x114 + a19] = sizeBytes2[3 - a19];
            }
            byte[] countBytes = BitConverter.GetBytes(DamagePrm_NameID_List.Count);
            for (int a18 = 0; a18 < 4; a18++) {
                file[0x124 + a18] = countBytes[a18];
            }
            byte[] finalBytes = new byte[20]
            {
                0x00,0x00,0x00,0x08,0x00,0x00,0x00,0x02,0x00,0x63,0x19,0x00,0x00,0x00,0x00,0x04,0x00,0x00,0x00,0x00
            };
            for (int x = 0; x < finalBytes.Length; x++) {
                file.Add(finalBytes[x]);
            }
            return file.ToArray();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e) {
            OpenFile();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e) {
            if (FileOpen) SaveFile();
            else MessageBox.Show("No file loaded...");
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e) {
            if (FileOpen) SaveFileAs();
            else MessageBox.Show("No file loaded...");
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e) {
            if (!FileOpen) { MessageBox.Show("No file loaded..."); return; }
            if (MessageBox.Show("Are you sure you want to close this file?", "", MessageBoxButtons.OKCancel) == DialogResult.OK) {
                ClearFile();
                FileOpen = false;
                FilePath = "";
            }
        }

        // ---- Record layout: a 0x40-byte name, then 0x60 bytes of values. Offsets are relative to
        // the record start. Names come from the Storm 4 type ccDamageParam::Data; meanings were
        // traced in the Storm 4  executable. All controls are declared in the designer.
        private const int AttributeOffset = 0x88;
        private enum NumberKind { Float, Int, UInt }
        private struct NumberField { public int Offset; public NumberKind Kind; public NumericUpDown Box; }
        private struct ChoiceField { public int Offset; public ComboBox Box; public int[] Values; }
        private NumberField[] numberFields;
        private ChoiceField[] choiceFields;

        private void MapControls() {
            numberFields = new NumberField[] {
                new NumberField { Offset = 0x40, Kind = NumberKind.Float, Box = horizontalVelocityUpDown },
                new NumberField { Offset = 0x44, Kind = NumberKind.Float, Box = verticalVelocityUpDown },
                new NumberField { Offset = 0x48, Kind = NumberKind.UInt, Box = gravityResetUpDown },
                new NumberField { Offset = 0x4C, Kind = NumberKind.Float, Box = healthDamageUpDown },
                new NumberField { Offset = 0x54, Kind = NumberKind.Float, Box = chakraShaveUpDown },
                new NumberField { Offset = 0x58, Kind = NumberKind.Float, Box = maxChakraShaveUpDown },
                new NumberField { Offset = 0x5C, Kind = NumberKind.Float, Box = chakraStealUpDown },
                new NumberField { Offset = 0x60, Kind = NumberKind.Float, Box = guardDamageUpDown },
                new NumberField { Offset = 0x64, Kind = NumberKind.Float, Box = awakeRepeatScaleUpDown },
                new NumberField { Offset = 0x68, Kind = NumberKind.Int, Box = invincibilityUpDown },
                new NumberField { Offset = 0x6C, Kind = NumberKind.UInt, Box = conditionIdUpDown },
                new NumberField { Offset = 0x70, Kind = NumberKind.Int, Box = conditionDurationUpDown },
                new NumberField { Offset = 0x74, Kind = NumberKind.Float, Box = conditionValueUpDown },
                new NumberField { Offset = 0x78, Kind = NumberKind.Float, Box = awakeDamageMultUpDown },
                new NumberField { Offset = 0x80, Kind = NumberKind.Int, Box = hitHistoryUpDown },
                new NumberField { Offset = 0x84, Kind = NumberKind.Int, Box = unusedUpDown },
                new NumberField { Offset = 0x98, Kind = NumberKind.UInt, Box = hitPriorityUpDown },
                new NumberField { Offset = 0x9C, Kind = NumberKind.UInt, Box = hitEffectUpDown },
            };
            int[] reactionValues = new int[reactionComboBox.Items.Count];
            for (int i = 0; i < reactionValues.Length; i++) reactionValues[i] = i;
            choiceFields = new ChoiceField[] {
                // Chakra damage check: 1 = none while the attacker is awakened, 2 and 3 = none while not awakened.
                new ChoiceField { Offset = 0x50, Box = chakraCheckComboBox, Values = new int[] { 0, 1, 2, 3 } },
                // Giant awakening hit animation: 1 = projectile hit (PL_ANM_DMG_PRJ), 2 = normal hit (PL_ANM_DMG_CMN).
                new ChoiceField { Offset = 0x7C, Box = awakeHitAnimComboBox, Values = new int[] { 0, 1, 2 } },
                new ChoiceField { Offset = 0x90, Box = reactionComboBox, Values = reactionValues },
                // Reaction attribute: a single value compared in ccPlayer::GetDamageReactionAnm (not a bit mask).
                new ChoiceField { Offset = 0x94, Box = reactionDirectionComboBox, Values = new int[] { 0, 1, 2, 4, 8, 0x10, 0x20, 0x40, 0x80, 0x100 } },
            };
            foreach (ChoiceField c in choiceFields) c.Box.Tag = c.Box.Items.Count; // number of fixed items
        }

        // What each hit flag (Attribute bit) does, in list order.
        private static readonly string[] AttributeDescriptions = {
            "Counts as jutsu damage, can still land during a jutsu cinematic, and isn't multiplied by 2.5 when used as a throw.",
            "Goes through guard.",
            "The target plays the first damage animation of the attacker's jutsu cinematic.",
            "The target plays the second damage animation of the attacker's jutsu cinematic.",
            "The target plays the third damage animation of the attacker's jutsu cinematic.",
            "Damage is reduced for each earlier hit of this damage the target still remembers.",
            "The attacker gets an active hit when this hits a leader.",
            "Support characters ignore this hit.",
            "A substitution doesn't dodge it.",
            "Can hit an opponent who is lying down (up to the game's down-hit limit).",
            "The target doesn't get invincibility after a Smash Up or Smash Side reaction.",
            "The target can't recover out of the reaction.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Normally damage during a cinematic can't KO; this allows it.",
            "The hit can't take the last of the target's health.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Counts as a projectile.",
            "Breaks the target's guard when it hits a guard.",
            "The stagger lasts the whole animation.",
            "The Condition ID is applied even when the hit is guarded.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Plays the combo-finisher hit sound.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Also goes through guard.",
            "The game only checks this flag when it adds it itself, so setting it here does nothing.",
            "Marks the attack as a multi-hit attack.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "The hit doesn't vibrate the controller.",
            "Uses the big crash when the target hits the ground.",
            "Counts as a partner's direct attack for substitution.",
            "The game sets this itself while the attacker is awakened. No code reading it was found.",
            "Loses hit-priority ties and changes how super armor treats the hit.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "On a downed target, uses the normal reaction instead of the down-again one.",
            "Plays an extra hit effect when it lands.",
            "Ignores the player who is the opponent of the targeted player.",
            "The target isn't counted as smashed for support calls.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "The hit isn't recorded as a cause of death.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
            "Unknown flag: no code reading it was found. Saved as entered.",
        };

        private void ShowEntry(int x) {
            byte[] data = DamagePrm_Values_List[x];
            nameTextBox.Text = DamagePrm_NameID_List[x];
            foreach (NumberField f in numberFields) {
                int i = f.Offset - 0x40;
                decimal v;
                if (f.Kind == NumberKind.Float) {
                    float fv = BitConverter.ToSingle(data, i);
                    v = (float.IsNaN(fv) || float.IsInfinity(fv)) ? 0 : (decimal)fv;
                } else if (f.Kind == NumberKind.Int) {
                    v = BitConverter.ToInt32(data, i);
                } else {
                    v = BitConverter.ToUInt32(data, i);
                }
                f.Box.Value = Math.Max(f.Box.Minimum, Math.Min(f.Box.Maximum, v));
            }
            foreach (ChoiceField c in choiceFields) {
                int value = BitConverter.ToInt32(data, c.Offset - 0x40);
                int fixedCount = (int)c.Box.Tag;
                while (c.Box.Items.Count > fixedCount) c.Box.Items.RemoveAt(c.Box.Items.Count - 1);
                int index = Array.IndexOf(c.Values, value);
                if (index < 0) {
                    // Keep values the list doesn't know so they save unchanged.
                    c.Box.Items.Add("Other value (" + value + ")");
                    index = c.Box.Items.Count - 1;
                }
                c.Box.SelectedIndex = index;
            }
            SetAttribute(BitConverter.ToUInt64(data, AttributeOffset - 0x40));
        }

        private void SetAttribute(ulong value) {
            for (int i = 0; i < 64; i++) attributeList.SetItemChecked(i, ((value >> i) & 1) != 0);
        }

        private ulong GetAttribute() {
            ulong v = 0;
            for (int i = 0; i < 64; i++) if (attributeList.GetItemChecked(i)) v |= 1UL << i;
            return v;
        }

        private byte[] ReadControls(byte[] original) {
            byte[] data = (byte[])original.Clone();
            foreach (NumberField f in numberFields) {
                int i = f.Offset - 0x40;
                byte[] bytes;
                if (f.Kind == NumberKind.Float) {
                    // Keep the original bits when the shown value wasn't changed, so values the box rounds stay exact.
                    float old = BitConverter.ToSingle(original, i);
                    decimal shown = (float.IsNaN(old) || float.IsInfinity(old)) ? 0 : Math.Round(Math.Max(f.Box.Minimum, Math.Min(f.Box.Maximum, (decimal)old)), f.Box.DecimalPlaces);
                    bytes = f.Box.Value == shown ? BitConverter.GetBytes(old) : BitConverter.GetBytes((float)f.Box.Value);
                } else if (f.Kind == NumberKind.Int) {
                    bytes = BitConverter.GetBytes((int)f.Box.Value);
                } else {
                    bytes = BitConverter.GetBytes((uint)f.Box.Value);
                }
                Array.Copy(bytes, 0, data, i, 4);
            }
            foreach (ChoiceField c in choiceFields) {
                int index = c.Box.SelectedIndex;
                if (index >= 0 && index < c.Values.Length) {
                    Array.Copy(BitConverter.GetBytes(c.Values[index]), 0, data, c.Offset - 0x40, 4);
                } // otherwise "Other value" is selected: keep the original value
            }
            Array.Copy(BitConverter.GetBytes(GetAttribute()), 0, data, AttributeOffset - 0x40, 8);
            return data;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) {
            int x = listBox1.SelectedIndex;
            if (x < 0 || x >= DamagePrm_Values_List.Count) return;
            ShowEntry(x);
        }

        private void attributeList_SelectedIndexChanged(object sender, EventArgs e) {
            int i = attributeList.SelectedIndex;
            attributeInfoLabel.Text = i < 0 ? "" : attributeList.Items[i] + ": " + AttributeDescriptions[i];
        }

        private bool CheckName(string name) {
            if (name.Length == 0 || name.Length > 63) { MessageBox.Show("The name must be 1 to 63 characters long."); return false; }
            if (name.Any(ch => ch < 0x20 || ch > 0x7E)) { MessageBox.Show("The name can only use plain English letters, numbers and symbols."); return false; }
            return true;
        }

        private void saveEntryButton_Click(object sender, EventArgs e) {
            int x = listBox1.SelectedIndex;
            if (x < 0) { MessageBox.Show("No entry selected..."); return; }
            string name = nameTextBox.Text.Trim();
            if (!CheckName(name)) return;
            int dup = DamagePrm_NameID_List.IndexOf(name);
            if (dup >= 0 && dup != x) { MessageBox.Show("Another entry already uses the name " + name + "."); return; }
            DamagePrm_NameID_List[x] = name;
            DamagePrm_Values_List[x] = ReadControls(DamagePrm_Values_List[x]);
            listBox1.Items[x] = name;
            MessageBox.Show("Entry saved.");
        }

        private void copyEntryButton_Click(object sender, EventArgs e) {
            int x = listBox1.SelectedIndex;
            if (x < 0) { MessageBox.Show("No entry selected..."); return; }
            string baseName = DamagePrm_NameID_List[x];
            string name = baseName + "_COPY";
            for (int n = 2; DamagePrm_NameID_List.Contains(name); n++) name = baseName + "_COPY" + n;
            if (name.Length > 63) { MessageBox.Show("The copied name would be longer than 63 characters. Rename the entry first."); return; }
            DamagePrm_NameID_List.Add(name);
            DamagePrm_Values_List.Add(ReadControls(DamagePrm_Values_List[x]));
            EntryCount = DamagePrm_NameID_List.Count;
            listBox1.Items.Add(name);
            listBox1.SelectedIndex = listBox1.Items.Count - 1;
        }

        private void deleteEntryButton_Click(object sender, EventArgs e) {
            int x = listBox1.SelectedIndex;
            if (x < 0) { MessageBox.Show("No entry selected..."); return; }
            if (MessageBox.Show("Delete " + DamagePrm_NameID_List[x] + "? Moves that use this damage ID by name will stop finding it.", "", MessageBoxButtons.OKCancel) != DialogResult.OK) return;
            DamagePrm_NameID_List.RemoveAt(x);
            DamagePrm_Values_List.RemoveAt(x);
            EntryCount = DamagePrm_NameID_List.Count;
            listBox1.Items.RemoveAt(x);
            if (listBox1.Items.Count > 0) listBox1.SelectedIndex = Math.Min(x, listBox1.Items.Count - 1);
        }

        private void searchButton_Click(object sender, EventArgs e) {
            string q = searchTextBox.Text.Trim();
            if (q == "") return;
            int start = listBox1.SelectedIndex + 1;
            for (int k = 0; k < listBox1.Items.Count; k++) {
                int i = (start + k) % listBox1.Items.Count;
                if (DamagePrm_NameID_List[i].IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) { listBox1.SelectedIndex = i; return; }
            }
            MessageBox.Show("No entry found.");
        }

        private void searchTextBox_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter) { searchButton_Click(sender, e); e.SuppressKeyPress = true; }
        }

        private void reactionComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
