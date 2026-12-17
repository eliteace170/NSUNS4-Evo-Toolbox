using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for situationVoice.bin.xfbin (data/spc/WIN64): voice lines during boss battles and story fights.
	//
	// From ccBossBattleSituationVoice in the Storm 4 executable (loader sub_14042B420, trigger check sub_14042B654,
	// playback sub_14042BE0C, script trigger sub_14042C2DC). Entry layout (48 bytes, little endian):
	//   +0x00 s32  battle number of the first line of a battle; 9999 = belongs to the battle above
	//   +0x04 s32  part of that battle (read only on a first line)
	//   +0x08 s32  trigger (0 = follow-up line, played after the line above)
	//   +0x0C s32  option: 1 wait Value frames before speaking, 26 player support 2 leaves after the line,
	//              28 jutsu number must equal Value (triggers 9/10)
	//   +0x10 s32  value (frames, health, animation or jutsu number, depending on the trigger)
	//   +0x14 s32  characode ID the trigger checks (0 = any)
	//   +0x18 u64  relative pointer to the message ID (subtitle and voice)
	//   +0x20 s32  display: 0 = 100 frames, other = 120 frames
	//   +0x24 s32  line mode passed to the subtitle system (plus 1)
	//   +0x28 s32  priority
	//   +0x2C s32  played flag, set by the game at run time
	// Message IDs follow the table in entry order, each ended with 0 and padded to 8 bytes.
	public partial class Tool_SituationVoiceEditor : Form
	{
		public class VoiceLine
		{
			public int Battle = ContinueMarker;
			public int Part;
			public int Trigger;
			public int Option;
			public int Value;
			public int Character;
			public string Message = "";
			public int Display;
			public int Mode;
			public int Priority;
			public int Played;

			public VoiceLine Clone() { return (VoiceLine)MemberwiseClone(); }
		}

		private const int EntrySize = 48;
		private const int FormatVersion = 1000;
		private const int ContinueMarker = 9999;
		private static readonly int[] OptionValues = { 0, 1, 26, 28 };

		public bool FileOpen = false;
		public string FilePath = "";
		public List<VoiceLine> Entries = new List<VoiceLine>();
		private byte[] fileBytes = new byte[0];
		private int dataStart;
		private readonly List<string> characodeNames = new List<string>();
		private int knownTriggers, knownDisplays;

		public Tool_SituationVoiceEditor()
		{
			InitializeComponent();
			knownTriggers = triggerCombo.Items.Count;
			knownDisplays = displayCombo.Items.Count;
			UpdateState();
		}

		private void Tool_SituationVoiceEditor_Load(object sender, EventArgs e)
		{
			if (File.Exists(Main.chaPath))
			{
				using (Tool_CharacodeEditor cc = new Tool_CharacodeEditor())
				{
					cc.OpenFile(Main.chaPath);
					characodeNames.AddRange(cc.CharacterList);
				}
			}
			if (File.Exists(Main.situationVoicePath)) OpenFile(Main.situationVoicePath);
		}

		// ---------------------------------------------------------------- file

		private static string ReadString(byte[] b, int at)
		{
			int end = at;
			while (end < b.Length && b[end] != 0) end++;
			return Encoding.ASCII.GetString(b, at, end - at);
		}

		public void OpenFile(string basepath = "")
		{
			string path = basepath;
			if (path == "")
			{
				using (OpenFileDialog o = new OpenFileDialog { DefaultExt = ".xfbin", Filter = "situationVoice (*.xfbin)|*.xfbin" })
				{
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			if (!File.Exists(path)) return;

			byte[] bytes = File.ReadAllBytes(path);
			List<VoiceLine> entries = new List<VoiceLine>();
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
					VoiceLine e = new VoiceLine
					{
						Battle = BitConverter.ToInt32(bytes, o),
						Part = BitConverter.ToInt32(bytes, o + 4),
						Trigger = BitConverter.ToInt32(bytes, o + 8),
						Option = BitConverter.ToInt32(bytes, o + 12),
						Value = BitConverter.ToInt32(bytes, o + 16),
						Character = BitConverter.ToInt32(bytes, o + 20),
						Display = BitConverter.ToInt32(bytes, o + 32),
						Mode = BitConverter.ToInt32(bytes, o + 36),
						Priority = BitConverter.ToInt32(bytes, o + 40),
						Played = BitConverter.ToInt32(bytes, o + 44)
					};
					long p = BitConverter.ToInt64(bytes, o + 24);
					if (p != 0) e.Message = ReadString(bytes, o + 24 + (int)p);
					entries.Add(e);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("This does not look like a situationVoice file.\n\n" + ex.Message, "Open failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

		// Original container header, the table and its message IDs, the chunk sizes, then the original end of the container.
		public byte[] ConvertToFile()
		{
			List<byte> data = new List<byte>();
			data.AddRange(BitConverter.GetBytes(FormatVersion));
			data.AddRange(BitConverter.GetBytes(Entries.Count));
			data.AddRange(BitConverter.GetBytes(8L));
			int table = data.Count;
			data.AddRange(new byte[Entries.Count * EntrySize]);
			for (int i = 0; i < Entries.Count; i++)
			{
				VoiceLine e = Entries[i];
				int o = table + i * EntrySize;
				int[] head = { e.Battle, e.Part, e.Trigger, e.Option, e.Value, e.Character };
				for (int k = 0; k < 6; k++) Put(data, o + k * 4, BitConverter.GetBytes(head[k]));
				int at = data.Count;
				data.AddRange(Encoding.ASCII.GetBytes(e.Message));
				data.Add(0);
				while (data.Count % 8 != 0) data.Add(0);
				Put(data, o + 24, BitConverter.GetBytes((long)(at - (o + 24))));
				int[] tail = { e.Display, e.Mode, e.Priority, e.Played };
				for (int k = 0; k < 4; k++) Put(data, o + 32 + k * 4, BitConverter.GetBytes(tail[k]));
			}

			int oldSize = Main.b_byteArrayToIntRev(Main.b_ReadByteArray(fileBytes, dataStart - 4, 4));
			int tailStart = dataStart + oldSize;
			byte[] result = new byte[dataStart + data.Count + (fileBytes.Length - tailStart)];
			Array.Copy(fileBytes, 0, result, 0, dataStart);
			data.CopyTo(result, dataStart);
			Array.Copy(fileBytes, tailStart, result, dataStart + data.Count, fileBytes.Length - tailStart);
			PutBigEndian(result, dataStart - 4, data.Count);
			PutBigEndian(result, dataStart - 0x10, data.Count + 4);
			return result;
		}

		private static void Put(List<byte> data, int at, byte[] value)
		{
			for (int i = 0; i < value.Length; i++) data[at + i] = value[i];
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
			Entries = new List<VoiceLine>();
			RefreshList(-1);
		}

		// ---------------------------------------------------------------- list

		private string TriggerName(int trigger)
		{
			if (trigger >= 0 && trigger < knownTriggers)
			{
				string text = (string)triggerCombo.Items[trigger];
				return text.Substring(text.IndexOf(" - ", StringComparison.Ordinal) + 3);
			}
			return "Trigger " + trigger;
		}

		// First lines of a battle start a block; the lines after them are indented.
		private string EntryLabel(int i)
		{
			VoiceLine e = Entries[i];
			string text = (e.Message != "" ? e.Message : "(no message)") + "   ·   " + TriggerName(e.Trigger);
			if (e.Battle != ContinueMarker) return "■ Battle " + e.Battle + ", part " + e.Part + "   " + text;
			return (e.Trigger == 0 ? "            " : "      ") + text;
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
			entryGroup.Enabled = unusedGroup.Enabled = saveEntryButton.Enabled = deleteButton.Enabled = upButton.Enabled = downButton.Enabled = selected;
			addButton.Enabled = FileOpen;
			int battles = 0;
			foreach (VoiceLine e in Entries) if (e.Battle != ContinueMarker) battles++;
			countLabel.Text = FileOpen ? Entries.Count + " voice lines in " + battles + " battles" : "No file open";
			Text = "Situation Voice Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
		}

		private void entryList_SelectedIndexChanged(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i >= 0 && i < Entries.Count) ShowEntry(Entries[i]);
			UpdateState();
		}

		// ---------------------------------------------------------------- fields

		private static decimal Fit(NumericUpDown box, int value)
		{
			return Math.Max(box.Minimum, Math.Min(box.Maximum, value));
		}

		// Selects a list item; a value the list does not know is shown as "Other value (N)" and kept.
		private static void ShowChoice(ComboBox combo, int known, int index, int value)
		{
			while (combo.Items.Count > known) combo.Items.RemoveAt(combo.Items.Count - 1);
			if (index >= 0 && index < known) { combo.SelectedIndex = index; return; }
			combo.Items.Add("Other value (" + value + ")");
			combo.SelectedIndex = combo.Items.Count - 1;
		}

		private void ShowEntry(VoiceLine e)
		{
			groupStartCheck.Checked = e.Battle != ContinueMarker;
			battleBox.Value = e.Battle != ContinueMarker ? Fit(battleBox, e.Battle) : 0;
			partBox.Value = Fit(partBox, e.Part);
			groupStartCheck_CheckedChanged(null, EventArgs.Empty);
			ShowChoice(triggerCombo, knownTriggers, e.Trigger, e.Trigger);
			ShowChoice(optionCombo, OptionValues.Length, Array.IndexOf(OptionValues, e.Option), e.Option);
			ShowChoice(displayCombo, knownDisplays, e.Display, e.Display);
			valueBox.Value = Fit(valueBox, e.Value);
			characterBox.Value = Fit(characterBox, e.Character);
			characterBox_ValueChanged(null, EventArgs.Empty);
			messageBox.Text = e.Message;
			modeBox.Value = Fit(modeBox, e.Mode);
			priorityBox.Value = Fit(priorityBox, e.Priority);
			playedBox.Value = Fit(playedBox, e.Played);
		}

		private void groupStartCheck_CheckedChanged(object sender, EventArgs e)
		{
			battleBox.Enabled = partBox.Enabled = groupStartCheck.Checked;
		}

		private void characterBox_ValueChanged(object sender, EventArgs e)
		{
			int id = (int)characterBox.Value;
			characterNameLabel.Text = id == 0 ? "Any character" : id <= characodeNames.Count ? characodeNames[id - 1] : "Not in characode.bin.xfbin";
		}

		private void saveEntryButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			foreach (char c in messageBox.Text)
				if (c < 0x20 || c > 0x7E) { MessageBox.Show("Use plain English letters, numbers and symbols in the message ID."); return; }
			VoiceLine line = Entries[i];
			line.Battle = groupStartCheck.Checked ? (int)battleBox.Value : ContinueMarker;
			if (groupStartCheck.Checked) line.Part = (int)partBox.Value;
			if (triggerCombo.SelectedIndex >= 0 && triggerCombo.SelectedIndex < knownTriggers) line.Trigger = triggerCombo.SelectedIndex;
			if (optionCombo.SelectedIndex >= 0 && optionCombo.SelectedIndex < OptionValues.Length) line.Option = OptionValues[optionCombo.SelectedIndex];
			if (displayCombo.SelectedIndex >= 0 && displayCombo.SelectedIndex < knownDisplays) line.Display = displayCombo.SelectedIndex;
			line.Value = (int)valueBox.Value;
			line.Character = (int)characterBox.Value;
			line.Message = messageBox.Text;
			line.Mode = (int)modeBox.Value;
			line.Priority = (int)priorityBox.Value;
			line.Played = (int)playedBox.Value;
			entryList.Items[i] = EntryLabel(i);
			UpdateState();
			statusLabel.Text = "Line saved. Save the file to keep it.";
		}

		private void addButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen) return;
			int i = entryList.SelectedIndex;
			VoiceLine line = i >= 0 ? Entries[i].Clone() : new VoiceLine { Trigger = 26 };
			line.Battle = ContinueMarker; // a copy joins the battle above instead of starting a new one
			Entries.Insert(i + 1, line);
			RefreshList(i + 1);
			statusLabel.Text = "Line added. Edit it, then click Save entry.";
		}

		private void deleteButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			Entries.RemoveAt(i);
			RefreshList(Math.Min(i, Entries.Count - 1));
			statusLabel.Text = "Line deleted. Save the file to keep the change.";
		}

		private void MoveEntry(int by)
		{
			int i = entryList.SelectedIndex, j = i + by;
			if (i < 0 || j < 0 || j >= Entries.Count) return;
			VoiceLine line = Entries[i];
			Entries[i] = Entries[j];
			Entries[j] = line;
			RefreshList(j);
		}

		private void upButton_Click(object sender, EventArgs e) { MoveEntry(-1); }
		private void downButton_Click(object sender, EventArgs e) { MoveEntry(1); }

		private void findButton_Click(object sender, EventArgs e)
		{
			string text = searchBox.Text.Trim();
			if (!FileOpen || text == "" || Entries.Count == 0) return;
			for (int k = 1; k <= Entries.Count; k++)
			{
				int i = (entryList.SelectedIndex + k) % Entries.Count;
				if (Entries[i].Message.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0) { entryList.SelectedIndex = i; return; }
			}
			statusLabel.Text = "No line matches \"" + text + "\".";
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
