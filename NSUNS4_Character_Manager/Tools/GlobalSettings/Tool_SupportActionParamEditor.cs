using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for supportActionParam.xfbin (data/spc/WIN64): which support actions each character can do.
	//
	// Loader ccPlayerSupportActionParamManager::CreateParam stores entries in a map keyed by characode ID.
	// ccSupportActionParamManager::IsSupportActionType(id, type) checks whether any of the 5 slots holds the type,
	// so slot order does not matter. Entry layout (24 bytes, little endian):
	//   +0x00 s32     characode ID
	//   +0x04 s32 x5  support action types (-1 = empty)
	// Types (names from GetSupportActionNameMessageId): 0 normal support attack, 1/2 support entry, 3 Strike Back,
	// 4 Dash Cut, 5 Secret Technique Substitution, 6 Charge Guard, 7 Cover Fire, 8 Combo Support,
	// 9 Falling Substitute, 10 Counterattack Substitute, 11 Break Guard, 12 Charge Assist.
	public partial class Tool_SupportActionParamEditor : Form
	{
		public class SupportEntry
		{
			public int CharacterId;
			public int[] Actions = { -1, -1, -1, -1, -1 };

			public SupportEntry Clone()
			{
				SupportEntry e = (SupportEntry)MemberwiseClone();
				e.Actions = (int[])Actions.Clone();
				return e;
			}
		}

		private const int EntrySize = 24;
		private const int FormatVersion = 1001;
		private const int KnownActionCount = 13; // types 0-12; combo item 0 is "None" (-1)

		public bool FileOpen = false;
		public string FilePath = "";
		public List<SupportEntry> Entries = new List<SupportEntry>();
		private byte[] fileBytes = new byte[0];
		private int dataStart;
		private ComboBox[] slotCombos;
		private readonly List<string> characodeNames = new List<string>();

		public Tool_SupportActionParamEditor()
		{
			InitializeComponent();
			slotCombos = new[] { slot1Combo, slot2Combo, slot3Combo, slot4Combo, slot5Combo };
			UpdateState();
		}

		private void Tool_SupportActionParamEditor_Load(object sender, EventArgs e)
		{
			if (File.Exists(Main.chaPath))
			{
				using (Tool_CharacodeEditor cc = new Tool_CharacodeEditor())
				{
					cc.OpenFile(Main.chaPath);
					characodeNames.AddRange(cc.CharacterList);
				}
			}
			if (File.Exists(Main.supportActionParamPath)) OpenFile(Main.supportActionParamPath);
		}

		private string CharacterName(int id)
		{
			return id >= 1 && id <= characodeNames.Count ? characodeNames[id - 1] : "";
		}

		// ---------------------------------------------------------------- file

		public void OpenFile(string basepath = "")
		{
			string path = basepath;
			if (path == "")
			{
				using (OpenFileDialog o = new OpenFileDialog { DefaultExt = ".xfbin", Filter = "supportActionParam (*.xfbin)|*.xfbin" })
				{
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			if (!File.Exists(path)) return;

			byte[] bytes = File.ReadAllBytes(path);
			List<SupportEntry> entries = new List<SupportEntry>();
			int start;
			try
			{
				start = XfbinParser.GetFileSectionIndex(bytes) + 0x28;
				if (BitConverter.ToInt32(bytes, start) != FormatVersion) throw new InvalidDataException("Unexpected version " + BitConverter.ToInt32(bytes, start) + ".");
				int count = BitConverter.ToInt32(bytes, start + 4);
				int first = start + 8 + (int)BitConverter.ToInt64(bytes, start + 8);
				if (count < 0 || first + (long)count * EntrySize > bytes.Length) throw new InvalidDataException("Entry table is outside the file.");
				for (int i = 0; i < count; i++)
				{
					int o = first + i * EntrySize;
					SupportEntry e = new SupportEntry { CharacterId = BitConverter.ToInt32(bytes, o) };
					for (int s = 0; s < 5; s++) e.Actions[s] = BitConverter.ToInt32(bytes, o + 4 + s * 4);
					entries.Add(e);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("This does not look like a supportActionParam file.\n\n" + ex.Message, "Open failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

		// Original container header, the entry table, the chunk sizes, then the original end of the container.
		public byte[] ConvertToFile()
		{
			int oldSize = Main.b_byteArrayToIntRev(Main.b_ReadByteArray(fileBytes, dataStart - 4, 4));
			int tailStart = dataStart + oldSize;
			int dataSize = 16 + Entries.Count * EntrySize;
			byte[] result = new byte[dataStart + dataSize + (fileBytes.Length - tailStart)];
			Array.Copy(fileBytes, 0, result, 0, dataStart);
			Array.Copy(BitConverter.GetBytes(FormatVersion), 0, result, dataStart, 4);
			Array.Copy(BitConverter.GetBytes(Entries.Count), 0, result, dataStart + 4, 4);
			Array.Copy(BitConverter.GetBytes(8L), 0, result, dataStart + 8, 8);
			for (int i = 0; i < Entries.Count; i++)
			{
				int o = dataStart + 16 + i * EntrySize;
				Array.Copy(BitConverter.GetBytes(Entries[i].CharacterId), 0, result, o, 4);
				for (int s = 0; s < 5; s++) Array.Copy(BitConverter.GetBytes(Entries[i].Actions[s]), 0, result, o + 4 + s * 4, 4);
			}
			Array.Copy(fileBytes, tailStart, result, dataStart + dataSize, fileBytes.Length - tailStart);
			PutBigEndian(result, dataStart - 4, dataSize);
			PutBigEndian(result, dataStart - 0x10, dataSize + 4);
			return result;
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
			if (path == FilePath) { SaveFile(); return; }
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
			Entries = new List<SupportEntry>();
			RefreshList(-1);
		}

		// ---------------------------------------------------------------- list

		private string EntryLabel(int i)
		{
			int id = Entries[i].CharacterId;
			string name = CharacterName(id);
			return name != "" ? name + "   (" + id + ")" : "ID " + id;
		}

		private void RefreshList(int select)
		{
			entryList.BeginUpdate();
			entryList.Items.Clear();
			for (int i = 0; i < Entries.Count; i++) entryList.Items.Add(EntryLabel(i));
			entryList.EndUpdate();
			if (select >= 0 && select < Entries.Count) entryList.SelectedIndex = select;
			UpdateState();
		}

		private void UpdateState()
		{
			bool selected = FileOpen && entryList.SelectedIndex != -1;
			entryGroup.Enabled = saveEntryButton.Enabled = deleteButton.Enabled = selected;
			addButton.Enabled = FileOpen;
			countLabel.Text = FileOpen ? Entries.Count + " characters" : "No file open";
			Text = "Support Action Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
		}

		private void entryList_SelectedIndexChanged(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i >= 0 && i < Entries.Count) ShowEntry(Entries[i]);
			UpdateState();
		}

		// ---------------------------------------------------------------- fields

		private void characterBox_ValueChanged(object sender, EventArgs e)
		{
			string name = CharacterName((int)characterBox.Value);
			characterNameLabel.Text = name != "" ? name : "Not in characode.bin.xfbin";
		}

		private static void ShowAction(ComboBox combo, int value)
		{
			// Drop an "Other value" item left over from a previous entry.
			while (combo.Items.Count > KnownActionCount + 1) combo.Items.RemoveAt(combo.Items.Count - 1);
			if (value >= -1 && value < KnownActionCount) { combo.SelectedIndex = value + 1; return; }
			combo.Items.Add("Other value (" + value + ")");
			combo.SelectedIndex = combo.Items.Count - 1;
		}

		private static int ReadAction(ComboBox combo, int original)
		{
			int i = combo.SelectedIndex;
			return i >= 0 && i <= KnownActionCount ? i - 1 : original;
		}

		private void ShowEntry(SupportEntry e)
		{
			characterBox.Value = Math.Max(characterBox.Minimum, Math.Min(characterBox.Maximum, e.CharacterId));
			characterBox_ValueChanged(null, EventArgs.Empty);
			for (int s = 0; s < 5; s++) ShowAction(slotCombos[s], e.Actions[s]);
		}

		private bool DuplicateId(int id, int except)
		{
			for (int i = 0; i < Entries.Count; i++) if (i != except && Entries[i].CharacterId == id) return true;
			return false;
		}

		private void saveEntryButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			SupportEntry entry = Entries[i];
			entry.CharacterId = (int)characterBox.Value;
			for (int s = 0; s < 5; s++) entry.Actions[s] = ReadAction(slotCombos[s], entry.Actions[s]);
			entryList.Items[i] = EntryLabel(i);
			statusLabel.Text = DuplicateId(entry.CharacterId, i) ? "Entry saved, but this character already has another entry. The game keeps only one." : "Entry saved. Save the file to keep it.";
		}

		private void addButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen) return;
			SupportEntry entry = entryList.SelectedIndex >= 0 ? Entries[entryList.SelectedIndex].Clone() : new SupportEntry { CharacterId = 1 };
			Entries.Add(entry);
			RefreshList(Entries.Count - 1);
			statusLabel.Text = "Entry added. Set its characode ID, then click Save entry.";
		}

		private void deleteButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			Entries.RemoveAt(i);
			RefreshList(Math.Min(i, Entries.Count - 1));
			statusLabel.Text = "Entry deleted. Save the file to keep the change.";
		}

		private void findButton_Click(object sender, EventArgs e)
		{
			string text = searchBox.Text.Trim();
			if (!FileOpen || text == "" || Entries.Count == 0) return;
			int number;
			bool isNumber = int.TryParse(text, out number);
			for (int k = 1; k <= Entries.Count; k++)
			{
				int i = (entryList.SelectedIndex + k) % Entries.Count;
				if (isNumber ? Entries[i].CharacterId == number : CharacterName(Entries[i].CharacterId).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					entryList.SelectedIndex = i;
					return;
				}
			}
			statusLabel.Text = "No character matches \"" + text + "\".";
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
