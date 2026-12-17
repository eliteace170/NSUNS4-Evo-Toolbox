using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for pairSpSkillCombinationParam.xfbin: which teams can use which team (pair) ultimate.
	//
	// Entry layout (0x70 bytes, little endian), from ccPairSpSkillCombinationManager::CreateBinData
	// and its readers in the Storm 4 executable:
	//   +0x00 u64  relative pointer to the name message ID (pause menu move list)
	//   +0x08 u32  ultimate: index into the game's fixed table of 47 team ultimates
	//   +0x0C f32  unused (copied, never read)
	//   +0x10 f32  unused (copied, never read)
	//   +0x14 u32  team size the entry matches (2 or 3)
	//   +0x18 u32  support members animate (only with the shared animation file)
	//   +0x1C u32  use the shared animation file data/spc/<ultimate>_spl1.xfbin
	//   +0x20 u32[20] characode IDs allowed in the team (0 = empty)
	// The game refers to an entry by its position in the file.
	public partial class Tool_PairSpSkillCombinationParamEditor : Form
	{
		public class PairEntry
		{
			public string Name = "";
			public int Ultimate;
			public float Unused1 = 30f;
			public float Unused2 = 30f;
			public int TeamSize = 2;
			public int SupportAnimate;
			public int SharedAnimation;
			public int[] Members = new int[MemberSlots];

			public PairEntry Clone()
			{
				PairEntry e = (PairEntry)MemberwiseClone();
				e.Members = (int[])Members.Clone();
				return e;
			}
		}

		private const int EntrySize = 0x70;
		private const int MemberSlots = 20;
		private const int FormatVersion = 1001;

		// DLC id (-1 = base game) and minimum startup version for each built-in team
		// ultimate, from s_SpSkillParamTbl in the executable. Shown for information only.
		private static readonly string[] UltimateNames = { "2nrt3ssk", "2itc4ssi", "3ssk3itc", "2nrt2hnt", "2nrt2fou3ksn", "2kks2guy", "1nrt1ssk1skr", "2hdn2kzu", "2gar2knk2tmr", "2ddr2sco", "2rkg2klb", "2pea2knn", "2tnd2orc2jry", "2nrt3khm3irk", "4nrt3ssk2skr", "3hsm3mdr", "3mdr3obt", "2ino2sik2tyo", "4nrt3mnt", "2kkx2obt2fou", "3hsm1sec1hkg", "2kks3obt", "2nej2roc2ten", "5nrt5ssk", "1zbzseven", "5nrtbiju", "2orctaka", "2nej2hnt6hnb", "2nrt2sai3ssk", "2asm2sik", "6nrt6ssk", "2kkx2obt4rin", "1zbz1hak", "2nrt2hntspl2", "2akti", "5nrt5ssk2skr", "4oto", "2kib2sin2hnt", "5ssk2itc", "4hkg", "2roc2guy", "7brt7sld", "7nrt7brt", "7nrt7ssk", "7brn7sln7mtk", "7nrn7ssx", "7brt7sld" };
		private static readonly int[] UltimateDlc = { -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, 6, -1, 7, -1, -1, -1, -1, 5, -1, -1, 7, -1, 8, -1, 7, 5, 6, 5, 6, 0, 5, 6, 9, 9, 9 };
		private static readonly int[] UltimateVersion = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 5, 0, 0, 0, 0, 3, 0, 0, 5, 0, 3, 0, 5, 3, 4, 3, 4, 1, 3, 4, 7, 7, 7 };

		public bool FileOpen = false;
		public string FilePath = "";
		public List<PairEntry> Entries = new List<PairEntry>();
		private byte[] fileBytes = new byte[0];
		private int dataStart;
		private readonly List<string> characodeNames = new List<string>();

		public Tool_PairSpSkillCombinationParamEditor()
		{
			InitializeComponent();
			UpdateState();
		}

		private void Tool_PairSpSkillCombinationParamEditor_Load(object sender, EventArgs e)
		{
			LoadCharacterNames();
			if (File.Exists(Main.pairSpSkillCombinationParamPath)) OpenFile(Main.pairSpSkillCombinationParamPath);
		}

		// Character names for the member list: characode ID n is entry n-1 of characode.bin.xfbin.
		private void LoadCharacterNames()
		{
			characodeNames.Clear();
			if (File.Exists(Main.chaPath))
			{
				using (Tool_CharacodeEditor cc = new Tool_CharacodeEditor())
				{
					cc.OpenFile(Main.chaPath);
					characodeNames.AddRange(cc.CharacterList);
				}
			}
			memberCombo.BeginUpdate();
			memberCombo.Items.Clear();
			for (int i = 0; i < characodeNames.Count; i++) memberCombo.Items.Add(MemberText(i + 1));
			memberCombo.EndUpdate();
		}

		private string MemberText(int id)
		{
			return id >= 1 && id <= characodeNames.Count ? characodeNames[id - 1] + "   (" + id + ")" : "ID " + id;
		}

		// ---------------------------------------------------------------- file

		public void OpenFile(string basepath = "")
		{
			string path = basepath;
			if (path == "")
			{
				using (OpenFileDialog o = new OpenFileDialog { DefaultExt = ".xfbin", Filter = "pairSpSkillCombinationParam (*.xfbin)|*.xfbin" })
				{
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			if (!File.Exists(path)) return;

			byte[] bytes = File.ReadAllBytes(path);
			List<PairEntry> entries;
			int start;
			try
			{
				start = XfbinParser.GetFileSectionIndex(bytes) + 0x28;
				entries = Parse(bytes, start);
			}
			catch (Exception ex)
			{
				MessageBox.Show("This does not look like a pairSpSkillCombinationParam file.\n\n" + ex.Message, "Open failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			fileBytes = bytes;
			dataStart = start;
			Entries = entries;
			FilePath = path;
			FileOpen = true;
			RefreshList(0);
			statusLabel.Text = "Opened " + Path.GetFileName(path) + ".";
		}

		private static List<PairEntry> Parse(byte[] b, int start)
		{
			if (BitConverter.ToInt32(b, start) != FormatVersion) throw new InvalidDataException("Unexpected version " + BitConverter.ToInt32(b, start) + ".");
			int count = BitConverter.ToInt32(b, start + 4);
			int first = start + 8 + (int)BitConverter.ToInt64(b, start + 8);
			if (count < 0 || first + (long)count * EntrySize > b.Length) throw new InvalidDataException("Entry table is outside the file.");
			List<PairEntry> list = new List<PairEntry>();
			for (int i = 0; i < count; i++)
			{
				int o = first + i * EntrySize;
				PairEntry e = new PairEntry();
				long ptr = BitConverter.ToInt64(b, o);
				e.Name = ptr == 0 ? "" : ReadString(b, o + (int)ptr);
				e.Ultimate = BitConverter.ToInt32(b, o + 0x08);
				e.Unused1 = BitConverter.ToSingle(b, o + 0x0C);
				e.Unused2 = BitConverter.ToSingle(b, o + 0x10);
				e.TeamSize = BitConverter.ToInt32(b, o + 0x14);
				e.SupportAnimate = BitConverter.ToInt32(b, o + 0x18);
				e.SharedAnimation = BitConverter.ToInt32(b, o + 0x1C);
				for (int m = 0; m < MemberSlots; m++) e.Members[m] = BitConverter.ToInt32(b, o + 0x20 + m * 4);
				list.Add(e);
			}
			return list;
		}

		private static string ReadString(byte[] b, int offset)
		{
			int end = offset;
			while (end < b.Length && b[end] != 0) end++;
			return Encoding.ASCII.GetString(b, offset, end - offset);
		}

		// Rebuilds the file: the original container header up to the data, the entry table,
		// one name string per entry in entry order (as the game files store them), the chunk
		// sizes, then the original end of the container. A stock file saves back byte-identical.
		public byte[] ConvertToFile()
		{
			int oldSize = Main.b_byteArrayToIntRev(Main.b_ReadByteArray(fileBytes, dataStart - 4, 4));
			int tailStart = dataStart + oldSize;

			List<byte> data = new List<byte>();
			data.AddRange(BitConverter.GetBytes(FormatVersion));
			data.AddRange(BitConverter.GetBytes(Entries.Count));
			data.AddRange(BitConverter.GetBytes(8L));
			int tableStart = data.Count;
			data.AddRange(new byte[Entries.Count * EntrySize]);
			for (int i = 0; i < Entries.Count; i++)
			{
				PairEntry e = Entries[i];
				int o = tableStart + i * EntrySize;
				Put(data, o, BitConverter.GetBytes((long)(data.Count - o)));
				data.AddRange(Encoding.ASCII.GetBytes(e.Name));
				data.Add(0);
				Put(data, o + 0x08, BitConverter.GetBytes(e.Ultimate));
				Put(data, o + 0x0C, BitConverter.GetBytes(e.Unused1));
				Put(data, o + 0x10, BitConverter.GetBytes(e.Unused2));
				Put(data, o + 0x14, BitConverter.GetBytes(e.TeamSize));
				Put(data, o + 0x18, BitConverter.GetBytes(e.SupportAnimate));
				Put(data, o + 0x1C, BitConverter.GetBytes(e.SharedAnimation));
				for (int m = 0; m < MemberSlots; m++) Put(data, o + 0x20 + m * 4, BitConverter.GetBytes(e.Members[m]));
			}

			List<byte> file = new List<byte>(fileBytes.Length + data.Count);
			for (int i = 0; i < dataStart; i++) file.Add(fileBytes[i]);
			file.AddRange(data);
			for (int i = tailStart; i < fileBytes.Length; i++) file.Add(fileBytes[i]);
			byte[] result = file.ToArray();
			PutBigEndian(result, dataStart - 4, data.Count);
			PutBigEndian(result, dataStart - 0x10, data.Count + 4);
			return result;
		}

		private static void Put(List<byte> list, int offset, byte[] value)
		{
			for (int i = 0; i < value.Length; i++) list[offset + i] = value[i];
		}

		private static void PutBigEndian(byte[] b, int offset, int value)
		{
			b[offset] = (byte)(value >> 24);
			b[offset + 1] = (byte)(value >> 16);
			b[offset + 2] = (byte)(value >> 8);
			b[offset + 3] = (byte)value;
		}

		public void SaveFile()
		{
			if (FilePath == "") { SaveFileAs(); return; }
			if (File.Exists(FilePath + ".backup")) File.Delete(FilePath + ".backup");
			if (File.Exists(FilePath)) File.Copy(FilePath, FilePath + ".backup");
			WriteFile(FilePath);
		}

		public void SaveFileAs(string basepath = "")
		{
			string path = basepath;
			if (path == "")
			{
				using (SaveFileDialog s = new SaveFileDialog { DefaultExt = ".xfbin", Filter = "*.xfbin|*.xfbin", FileName = Path.GetFileName(FilePath) })
				{
					if (s.ShowDialog() != DialogResult.OK) return;
					path = s.FileName;
				}
			}
			if (path == FilePath)
			{
				SaveFile();
				return;
			}
			WriteFile(path);
			FilePath = path;
			UpdateState();
		}

		private void WriteFile(string path)
		{
			byte[] bytes = ConvertToFile();
			File.WriteAllBytes(path, bytes);
			fileBytes = bytes;
			statusLabel.Text = "Saved " + Path.GetFileName(path) + ".";
			if (Visible) MessageBox.Show("File saved to " + path + ".");
		}

		public void CloseFile()
		{
			FileOpen = false;
			FilePath = "";
			fileBytes = new byte[0];
			Entries = new List<PairEntry>();
			RefreshList(-1);
		}

		// ---------------------------------------------------------------- list

		private string EntryLabel(int i)
		{
			PairEntry e = Entries[i];
			string ult = e.Ultimate >= 0 && e.Ultimate < UltimateNames.Length ? UltimateNames[e.Ultimate] : "ultimate " + e.Ultimate;
			return i + ".  " + e.Name + "   —   " + ult;
		}

		private void RefreshList(int select)
		{
			entryList.BeginUpdate();
			entryList.Items.Clear();
			for (int i = 0; i < Entries.Count; i++) entryList.Items.Add(EntryLabel(i));
			entryList.EndUpdate();
			if (select >= 0 && select < Entries.Count) entryList.SelectedIndex = select;
			else ShowEntry(null);
			UpdateState();
		}

		private void UpdateState()
		{
			bool selected = FileOpen && entryList.SelectedIndex != -1;
			ultimateGroup.Enabled = membersGroup.Enabled = unusedGroup.Enabled = saveEntryButton.Enabled = selected;
			addButton.Enabled = FileOpen;
			duplicateButton.Enabled = deleteButton.Enabled = upButton.Enabled = downButton.Enabled = selected;
			countLabel.Text = FileOpen ? Entries.Count + " entries" : "No file open";
			Text = "Pair Ultimate Combination Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
		}

		private void entryList_SelectedIndexChanged(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			ShowEntry(i >= 0 && i < Entries.Count ? Entries[i] : null);
			UpdateState();
		}

		// ---------------------------------------------------------------- fields

		// Puts a value in a fixed dropdown; values not in the list show as "Other value (N)" and are kept.
		private static void SelectCode(ComboBox box, int value, int firstValue)
		{
			for (int i = box.Items.Count - 1; i >= 0; i--)
				if (((string)box.Items[i]).StartsWith("Other value")) box.Items.RemoveAt(i);
			int index = value - firstValue;
			if (index >= 0 && index < box.Items.Count) box.SelectedIndex = index;
			else box.SelectedIndex = box.Items.Add("Other value (" + value + ")");
		}

		private static int ReadCode(ComboBox box, int firstValue, int current)
		{
			string text = (string)box.SelectedItem;
			if (text == null || text.StartsWith("Other value")) return current;
			return box.SelectedIndex + firstValue;
		}

		private void ShowEntry(PairEntry e)
		{
			if (e == null)
			{
				nameBox.Clear();
				memberList.Items.Clear();
				requirementLabel.Text = "";
				return;
			}
			nameBox.Text = e.Name;
			ultimateNumber.Maximum = Math.Max(UltimateNames.Length - 1, e.Ultimate);
			ultimateNumber.Minimum = Math.Min(0, e.Ultimate);
			ultimateNumber.Value = e.Ultimate;
			ultimateNumber_ValueChanged(ultimateNumber, EventArgs.Empty);
			SelectCode(teamSizeCombo, e.TeamSize, 2);
			sharedAnimCheck.Checked = e.SharedAnimation != 0;
			supportAnimCheck.Checked = e.SupportAnimate != 0;
			unused1Box.Value = Clamp(unused1Box, e.Unused1);
			unused2Box.Value = Clamp(unused2Box, e.Unused2);
			memberList.BeginUpdate();
			memberList.Items.Clear();
			foreach (int id in e.Members) if (id != 0) memberList.Items.Add(MemberText(id));
			memberList.EndUpdate();
		}

		private static decimal Clamp(NumericUpDown box, float value)
		{
			decimal v = float.IsNaN(value) ? 0m : (decimal)Math.Max((double)box.Minimum, Math.Min((double)box.Maximum, value));
			return Math.Round(v, box.DecimalPlaces);
		}

		private void ultimateNumber_ValueChanged(object sender, EventArgs e)
		{
			int u = (int)ultimateNumber.Value;
			if (u < 0 || u >= UltimateNames.Length) { requirementLabel.Text = "Not one of the game's 47 team ultimates"; return; }
			requirementLabel.Text = UltimateNames[u] + "   ·   " + (UltimateDlc[u] < 0 ? "Base game" : "Needs DLC " + UltimateDlc[u] + ", game version " + UltimateVersion[u] + "+");
		}

		// Copies the fields into `target`. Checkboxes and decimals only overwrite the stored
		// value when they were changed, so unusual stock values stay exact.
		private void ReadFields(PairEntry target)
		{
			target.Name = nameBox.Text;
			target.Ultimate = (int)ultimateNumber.Value;
			target.TeamSize = ReadCode(teamSizeCombo, 2, target.TeamSize);
			if (sharedAnimCheck.Checked != (target.SharedAnimation != 0)) target.SharedAnimation = sharedAnimCheck.Checked ? 1 : 0;
			if (supportAnimCheck.Checked != (target.SupportAnimate != 0)) target.SupportAnimate = supportAnimCheck.Checked ? 1 : 0;
			if (unused1Box.Value != Clamp(unused1Box, target.Unused1)) target.Unused1 = (float)unused1Box.Value;
			if (unused2Box.Value != Clamp(unused2Box, target.Unused2)) target.Unused2 = (float)unused2Box.Value;
			int[] members = new int[MemberSlots];
			int n = 0;
			foreach (string item in memberList.Items) members[n++] = ParseMemberId(item);
			target.Members = members;
		}

		// Reads a characode ID from "2nrt   (1)", "ID 300", "1" or a character code like "2nrt".
		private int ParseMemberId(string text)
		{
			text = (text ?? "").Trim();
			int id;
			int open = text.LastIndexOf('('), close = text.LastIndexOf(')');
			if (open >= 0 && close > open && int.TryParse(text.Substring(open + 1, close - open - 1), out id)) return id;
			if (text.StartsWith("ID ") && int.TryParse(text.Substring(3), out id)) return id;
			if (int.TryParse(text, out id)) return id;
			int index = characodeNames.FindIndex(n => string.Equals(n, text, StringComparison.OrdinalIgnoreCase));
			return index >= 0 ? index + 1 : -1;
		}

		private bool ValidName()
		{
			foreach (char c in nameBox.Text)
			{
				if (c < 0x20 || c > 0x7E)
				{
					MessageBox.Show("The name message ID can only use plain English letters, numbers and symbols.");
					return false;
				}
			}
			return true;
		}

		private void saveEntryButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0 || !ValidName()) return;
			ReadFields(Entries[i]);
			entryList.Items[i] = EntryLabel(i);
			statusLabel.Text = "Entry saved. Save the file to keep it.";
		}

		private void addMemberButton_Click(object sender, EventArgs e)
		{
			int id = ParseMemberId(memberCombo.Text);
			if (id <= 0) { statusLabel.Text = "Pick a character or type its characode ID."; return; }
			if (memberList.Items.Count >= MemberSlots) { statusLabel.Text = "An entry holds at most 20 characters."; return; }
			foreach (string item in memberList.Items)
				if (ParseMemberId(item) == id) { statusLabel.Text = MemberText(id) + " is already in the list."; return; }
			memberList.Items.Add(MemberText(id));
			statusLabel.Text = "Character added. Click Save entry to keep it.";
		}

		private void removeMemberButton_Click(object sender, EventArgs e)
		{
			int i = memberList.SelectedIndex;
			if (i < 0) return;
			memberList.Items.RemoveAt(i);
			if (memberList.Items.Count > 0) memberList.SelectedIndex = Math.Min(i, memberList.Items.Count - 1);
			statusLabel.Text = "Character removed. Click Save entry to keep it.";
		}

		// ---------------------------------------------------------------- entry buttons

		private void addButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen || !ValidName()) return;
			PairEntry entry = entryList.SelectedIndex >= 0 ? Entries[entryList.SelectedIndex].Clone() : new PairEntry();
			ReadFields(entry);
			Entries.Add(entry);
			RefreshList(Entries.Count - 1);
			statusLabel.Text = "Entry added. Save the file to keep it.";
		}

		private void duplicateButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			Entries.Add(Entries[i].Clone());
			RefreshList(Entries.Count - 1);
			statusLabel.Text = "Entry duplicated. Save the file to keep it.";
		}

		private void deleteButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			Entries.RemoveAt(i);
			RefreshList(Math.Min(i, Entries.Count - 1));
			statusLabel.Text = "Entry deleted. Save the file to keep the change.";
		}

		private void upButton_Click(object sender, EventArgs e) { MoveEntry(-1); }
		private void downButton_Click(object sender, EventArgs e) { MoveEntry(1); }

		private void MoveEntry(int step)
		{
			int i = entryList.SelectedIndex, j = i + step;
			if (i < 0 || j < 0 || j >= Entries.Count) return;
			PairEntry t = Entries[i];
			Entries[i] = Entries[j];
			Entries[j] = t;
			RefreshList(j);
		}

		private void findButton_Click(object sender, EventArgs e)
		{
			string text = searchBox.Text.Trim();
			if (!FileOpen || text == "") return;
			for (int k = 1; k <= Entries.Count; k++)
			{
				int i = (entryList.SelectedIndex + k) % Entries.Count;
				if (((string)entryList.Items[i]).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0) { entryList.SelectedIndex = i; return; }
			}
			statusLabel.Text = "No entry contains \"" + text + "\".";
		}

		private void searchBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			findButton_Click(sender, e);
		}

		// ---------------------------------------------------------------- menu

		private bool ConfirmIfOpen(string question)
		{
			return !FileOpen || MessageBox.Show(question, "", MessageBoxButtons.OKCancel) == DialogResult.OK;
		}

		private void openMenuItem_Click(object sender, EventArgs e) { if (ConfirmIfOpen("Open another file? Unsaved changes are lost.")) OpenFile(); }
		private void saveMenuItem_Click(object sender, EventArgs e) { if (FileOpen) SaveFile(); else MessageBox.Show("No file loaded..."); }
		private void saveAsMenuItem_Click(object sender, EventArgs e) { if (FileOpen) SaveFileAs(); else MessageBox.Show("No file loaded..."); }
		private void closeMenuItem_Click(object sender, EventArgs e) { if (FileOpen && ConfirmIfOpen("Close this file? Unsaved changes are lost.")) CloseFile(); }
	}
}
