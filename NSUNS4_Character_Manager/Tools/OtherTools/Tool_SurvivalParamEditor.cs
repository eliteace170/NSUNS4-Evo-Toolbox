using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for data/duel/WIN64/survivalParam.xfbin: the survival mode courses.
	//
	// From ccSurvivalParamManager::CreateParam and ccSurvivalManager in the Storm 4 1.07 executable. Version 1000,
	// 144-byte entries (little endian, string pointers relative to the field):
	//   +0x00 s32  rank 1-4 (rank 1 open from the start; clearing a rank opens the next; rank 4 plays the
	//              BATTLE_ULTIMATE_ adventure battles instead of its own list)
	//   +0x04 s32  never read
	//   +0x08 ptr  course ID (hashed as the key)
	//   +0x10 ptr  name message ID (course list; ??? while locked)
	//   +0x18 ptr  x12 battle IDs (ccAdvBattleParam), played in order; the list ends at the first empty one
	//   +0x78 s32  list order inside the rank (sorted on this)
	//   +0x7C s32  clear flag (save data bit for this course)
	//   +0x80 s32  copied, never read          +0x84 s32 never read
	//   +0x88 ptr  special rule: duel setting ID applied to every battle and shown in the list (null = none)
	// Strings follow the table in entry order, each ended with 0 and padded to 8 bytes.
	public partial class Tool_SurvivalParamEditor : Form
	{
		public class Course
		{
			public int Rank = 1;
			public int Unused1;
			public string Id = "";
			public string Name = "";
			public string[] Battles = new string[BattleSlots];
			public int Order;
			public int ClearFlag;
			public int Unused2;
			public int Unused3;
			public string Rule = "";

			public Course Clone()
			{
				Course c = (Course)MemberwiseClone();
				c.Battles = (string[])Battles.Clone();
				return c;
			}

			public int BattleCount
			{
				get { int n = 0; while (n < BattleSlots && !string.IsNullOrEmpty(Battles[n])) n++; return n; }
			}
		}

		private class RawChunk
		{
			public byte[] Header;
			public byte[] Data;
		}

		private const int EntrySize = 144;
		private const int BattleSlots = 12;
		private const int FormatVersion = 1000;

		public bool FileOpen = false;
		public string FilePath = "";
		public List<Course> Entries = new List<Course>();
		private byte[] prefix = new byte[0];
		private List<RawChunk> rawChunks = new List<RawChunk>();
		private int paramChunk = -1;
		private int knownRanks;
		private TextBox[] battleBoxes;

		public Tool_SurvivalParamEditor()
		{
			InitializeComponent();
			knownRanks = rankCombo.Items.Count;
			battleBoxes = new[] { battleBox1, battleBox2, battleBox3, battleBox4, battleBox5, battleBox6, battleBox7, battleBox8, battleBox9, battleBox10, battleBox11, battleBox12 };
			UpdateState();
		}

		private void Tool_SurvivalParamEditor_Load(object sender, EventArgs e)
		{
			if (File.Exists(Main.survivalParamPath)) OpenFile(Main.survivalParamPath);
		}

		// ---------------------------------------------------------------- file

		private static int ReadBigEndian(byte[] b, int at)
		{
			return (b[at] << 24) | (b[at + 1] << 16) | (b[at + 2] << 8) | b[at + 3];
		}

		private static void PutBigEndian(byte[] b, int at, int value)
		{
			b[at] = (byte)(value >> 24);
			b[at + 1] = (byte)(value >> 16);
			b[at + 2] = (byte)(value >> 8);
			b[at + 3] = (byte)value;
		}

		// Reads the string a relative pointer at "at" points to; null pointers read as empty.
		private static string ReadPointedString(byte[] d, int at)
		{
			long p = BitConverter.ToInt64(d, at);
			if (p == 0) return "";
			int start = at + (int)p, end = start;
			while (end < d.Length && d[end] != 0) end++;
			return Encoding.ASCII.GetString(d, start, end - start);
		}

		public void OpenFile(string basepath = "")
		{
			string path = basepath;
			if (path == "")
			{
				using (OpenFileDialog o = new OpenFileDialog { DefaultExt = ".xfbin", Filter = "survivalParam (*.xfbin)|*.xfbin" })
				{
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			if (!File.Exists(path)) return;

			byte[] bytes = File.ReadAllBytes(path);
			List<RawChunk> chunks = new List<RawChunk>();
			List<Course> entries = new List<Course>();
			int start, found = -1;
			try
			{
				if (bytes.Length < 0x1C || Encoding.ASCII.GetString(bytes, 0, 4) != "NUCC") throw new InvalidDataException("Not an xfbin file.");
				start = 0x1C + ReadBigEndian(bytes, 0x10);
				int o = start;
				while (o + 12 <= bytes.Length)
				{
					int size = ReadBigEndian(bytes, o);
					if (size < 0 || o + 12 + size > bytes.Length) throw new InvalidDataException("A chunk runs past the end of the file.");
					RawChunk raw = new RawChunk { Header = new byte[12], Data = new byte[size] };
					Array.Copy(bytes, o, raw.Header, 0, 12);
					Array.Copy(bytes, o + 12, raw.Data, 0, size);
					if (found < 0 && size >= 20 && BitConverter.ToInt32(raw.Data, 4) == FormatVersion) found = chunks.Count;
					chunks.Add(raw);
					o += 12 + size;
				}
				if (found < 0) throw new InvalidDataException("No survival courses were found in this file.");

				byte[] d = chunks[found].Data;
				int count = BitConverter.ToInt32(d, 8);
				int first = 12 + (int)BitConverter.ToInt64(d, 12);
				if (count < 0 || first + (long)count * EntrySize > d.Length) throw new InvalidDataException("The course table is outside the file. This editor reads the Storm 4 (64-bit) layout.");
				for (int i = 0; i < count; i++)
				{
					int e = first + i * EntrySize;
					Course c = new Course
					{
						Rank = BitConverter.ToInt32(d, e),
						Unused1 = BitConverter.ToInt32(d, e + 4),
						Id = ReadPointedString(d, e + 8),
						Name = ReadPointedString(d, e + 16),
						Order = BitConverter.ToInt32(d, e + 0x78),
						ClearFlag = BitConverter.ToInt32(d, e + 0x7C),
						Unused2 = BitConverter.ToInt32(d, e + 0x80),
						Unused3 = BitConverter.ToInt32(d, e + 0x84),
						Rule = ReadPointedString(d, e + 0x88)
					};
					for (int k = 0; k < BattleSlots; k++) c.Battles[k] = ReadPointedString(d, e + 24 + k * 8);
					entries.Add(c);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("This does not look like a Storm 4 survivalParam file.\n\n" + ex.Message, "Open failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			prefix = new byte[start];
			Array.Copy(bytes, prefix, start);
			rawChunks = chunks;
			paramChunk = found;
			Entries = entries;
			FilePath = path;
			FileOpen = true;
			RefreshList(0);
			statusLabel.Text = "Opened " + Path.GetFileName(path) + ".";
		}

		private static void Put(List<byte> data, int at, byte[] value)
		{
			for (int i = 0; i < value.Length; i++) data[at + i] = value[i];
		}

		// Writes a string after the table (8-byte aligned, counted after the size prefix) and points the field at it.
		private static void PutString(List<byte> data, int field, string text)
		{
			if (string.IsNullOrEmpty(text)) return; // pointer stays 0
			int at = data.Count;
			data.AddRange(Encoding.ASCII.GetBytes(text));
			data.Add(0);
			while ((data.Count - 4) % 8 != 0) data.Add(0);
			Put(data, field, BitConverter.GetBytes((long)(at - field)));
		}

		private byte[] BuildChunkData()
		{
			List<byte> data = new List<byte>();
			data.AddRange(new byte[4]); // big-endian size of the rest
			data.AddRange(BitConverter.GetBytes(FormatVersion));
			data.AddRange(BitConverter.GetBytes(Entries.Count));
			data.AddRange(BitConverter.GetBytes(8L));
			int table = data.Count;
			data.AddRange(new byte[Entries.Count * EntrySize]);
			for (int i = 0; i < Entries.Count; i++)
			{
				Course c = Entries[i];
				int e = table + i * EntrySize;
				Put(data, e, BitConverter.GetBytes(c.Rank));
				Put(data, e + 4, BitConverter.GetBytes(c.Unused1));
				Put(data, e + 0x78, BitConverter.GetBytes(c.Order));
				Put(data, e + 0x7C, BitConverter.GetBytes(c.ClearFlag));
				Put(data, e + 0x80, BitConverter.GetBytes(c.Unused2));
				Put(data, e + 0x84, BitConverter.GetBytes(c.Unused3));
				PutString(data, e + 8, c.Id);
				PutString(data, e + 16, c.Name);
				for (int k = 0; k < BattleSlots && !string.IsNullOrEmpty(c.Battles[k]); k++) PutString(data, e + 24 + k * 8, c.Battles[k]);
				PutString(data, e + 0x88, c.Rule);
			}
			byte[] result = data.ToArray();
			PutBigEndian(result, 0, result.Length - 4);
			return result;
		}

		// The file's header and the other chunks are kept as they are; only the course chunk is rebuilt.
		public byte[] ConvertToFile()
		{
			rawChunks[paramChunk].Data = BuildChunkData();
			using (MemoryStream m = new MemoryStream())
			{
				m.Write(prefix, 0, prefix.Length);
				foreach (RawChunk raw in rawChunks)
				{
					PutBigEndian(raw.Header, 0, raw.Data.Length);
					m.Write(raw.Header, 0, 12);
					m.Write(raw.Data, 0, raw.Data.Length);
				}
				return m.ToArray();
			}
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
			File.WriteAllBytes(path, ConvertToFile());
			statusLabel.Text = "Saved " + Path.GetFileName(path) + ".";
			if (Visible) MessageBox.Show("File saved to " + path + ".");
		}

		public void CloseFile()
		{
			FileOpen = false;
			FilePath = "";
			prefix = new byte[0];
			rawChunks = new List<RawChunk>();
			Entries = new List<Course>();
			RefreshList(-1);
		}

		// ---------------------------------------------------------------- list

		private string EntryLabel(int i)
		{
			Course c = Entries[i];
			string rank = c.Rank == 4 ? "Ultimate" : "Rank " + c.Rank;
			int n = c.BattleCount;
			return rank + "  ·  " + (c.Id != "" ? c.Id : "(no ID)") + (c.Rank == 4 ? "" : "  (" + n + (n == 1 ? " battle)" : " battles)"));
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
			courseGroup.Enabled = battlesGroup.Enabled = unusedGroup.Enabled = saveEntryButton.Enabled = deleteButton.Enabled = upButton.Enabled = downButton.Enabled = selected;
			addButton.Enabled = FileOpen;
			countLabel.Text = FileOpen ? Entries.Count + " survival courses" : "No file open";
			Text = "Survival Course Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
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

		private void ShowEntry(Course c)
		{
			idBox.Text = c.Id;
			nameBox.Text = c.Name;
			while (rankCombo.Items.Count > knownRanks) rankCombo.Items.RemoveAt(rankCombo.Items.Count - 1);
			if (c.Rank >= 0 && c.Rank < knownRanks) rankCombo.SelectedIndex = c.Rank;
			else { rankCombo.Items.Add("Other value (" + c.Rank + ")"); rankCombo.SelectedIndex = rankCombo.Items.Count - 1; }
			orderBox.Value = Fit(orderBox, c.Order);
			flagBox.Value = Fit(flagBox, c.ClearFlag);
			ruleCombo.Text = c.Rule;
			for (int k = 0; k < BattleSlots; k++) battleBoxes[k].Text = c.Battles[k];
			unused1Box.Value = Fit(unused1Box, c.Unused1);
			unused2Box.Value = Fit(unused2Box, c.Unused2);
			unused3Box.Value = Fit(unused3Box, c.Unused3);
		}

		private static bool PlainText(string s)
		{
			foreach (char ch in s) if (ch < 0x21 || ch > 0x7E) return false;
			return true;
		}

		private void saveEntryButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			List<string> texts = new List<string> { idBox.Text, nameBox.Text, ruleCombo.Text };
			foreach (TextBox b in battleBoxes) texts.Add(b.Text);
			foreach (string t in texts)
				if (!PlainText(t)) { MessageBox.Show("Use plain English letters, numbers and _ (no spaces) in IDs."); return; }
			if (idBox.Text == "") { MessageBox.Show("The course needs an ID."); return; }
			for (int j = 0; j < Entries.Count; j++)
				if (j != i && Entries[j].Id == idBox.Text) { MessageBox.Show("Another course already uses the ID " + idBox.Text + "."); return; }

			Course c = Entries[i];
			c.Id = idBox.Text;
			c.Name = nameBox.Text;
			if (rankCombo.SelectedIndex >= 0 && rankCombo.SelectedIndex < knownRanks) c.Rank = rankCombo.SelectedIndex;
			c.Order = (int)orderBox.Value;
			c.ClearFlag = (int)flagBox.Value;
			c.Rule = ruleCombo.Text;
			// Battles are packed to the front: the game stops at the first empty slot.
			List<string> battles = new List<string>();
			foreach (TextBox b in battleBoxes) if (b.Text != "") battles.Add(b.Text);
			for (int k = 0; k < BattleSlots; k++) c.Battles[k] = k < battles.Count ? battles[k] : "";
			c.Unused1 = (int)unused1Box.Value;
			c.Unused2 = (int)unused2Box.Value;
			c.Unused3 = (int)unused3Box.Value;
			entryList.Items[i] = EntryLabel(i);
			ShowEntry(c);

			string warning = "";
			for (int j = 0; j < Entries.Count; j++)
				if (j != i && Entries[j].ClearFlag == c.ClearFlag) warning = " Warning: " + Entries[j].Id + " uses the same clear flag.";
			statusLabel.Text = "Course saved. Save the file to keep it." + warning;
		}

		private void addButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen) return;
			int i = entryList.SelectedIndex;
			Course c = i >= 0 ? Entries[i].Clone() : new Course();
			int flag = 0, order = 0;
			foreach (Course x in Entries) { flag = Math.Max(flag, x.ClearFlag + 1); if (x.Rank == c.Rank) order = Math.Max(order, x.Order + 1); }
			c.ClearFlag = flag;
			c.Order = order;
			int n = Entries.Count + 1;
			string id;
			do id = "SURVIVAL_" + (n++).ToString("000"); while (Entries.Exists(x => x.Id == id));
			c.Id = id;
			Entries.Insert(i + 1, c);
			RefreshList(i + 1);
			statusLabel.Text = "Course " + id + " added. Edit it, then click Save entry.";
		}

		private void deleteButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			Entries.RemoveAt(i);
			RefreshList(Math.Min(i, Entries.Count - 1));
			statusLabel.Text = "Course deleted. Save the file to keep the change.";
		}

		private void MoveEntry(int by)
		{
			int i = entryList.SelectedIndex, j = i + by;
			if (i < 0 || j < 0 || j >= Entries.Count) return;
			Course c = Entries[i];
			Entries[i] = Entries[j];
			Entries[j] = c;
			RefreshList(j);
		}

		private void upButton_Click(object sender, EventArgs e) { MoveEntry(-1); }
		private void downButton_Click(object sender, EventArgs e) { MoveEntry(1); }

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
