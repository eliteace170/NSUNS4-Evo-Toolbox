using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for meDecalParam.bin.xfbin (data/spc/WIN64): decals that character animations place on the ground.
	//
	// Loader ccDecalMotionEventParamHeader::CreateFileData, users sub_1404B93E4 (lookup by ID) and sub_140571ECC
	// in the Storm 4 executable. Entry layout (48 bytes, little endian):
	//   +0x00 u32  decal ID (animations refer to it)
	//   +0x04 u32  padding, never read
	//   +0x08 u64  relative pointer to the texture xfbin path
	//   +0x10 u64  relative pointer to the texture name inside it
	//   +0x18 f32  offset X, Y, Z from the character or bone, turned by the character's facing
	//   +0x24 f32  width, +0x28 f32 height
	//   +0x2C f32  rotation in degrees
	// Strings follow the table: each entry's path then name, each ended with 0 and padded to 8 bytes.
	public partial class Tool_MeDecalParamEditor : Form
	{
		public class DecalEntry
		{
			public uint Id;
			public uint Padding;
			public string File = "";
			public string Name = "";
			public float[] Values = new float[6]; // offset X, Y, Z, width, height, rotation

			public DecalEntry Clone()
			{
				DecalEntry e = (DecalEntry)MemberwiseClone();
				e.Values = (float[])Values.Clone();
				return e;
			}
		}

		private const int EntrySize = 48;
		private const int FormatVersion = 1000;

		public bool FileOpen = false;
		public string FilePath = "";
		public List<DecalEntry> Entries = new List<DecalEntry>();
		private byte[] fileBytes = new byte[0];
		private int dataStart;
		private NumericUpDown[] valueBoxes;
		private readonly decimal[] shownValues = new decimal[6];

		public Tool_MeDecalParamEditor()
		{
			InitializeComponent();
			valueBoxes = new[] { offsetXBox, offsetYBox, offsetZBox, widthBox, heightBox, rotationBox };
			UpdateState();
		}

		private void Tool_MeDecalParamEditor_Load(object sender, EventArgs e)
		{
			if (File.Exists(Main.meDecalParamPath)) OpenFile(Main.meDecalParamPath);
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
				using (OpenFileDialog o = new OpenFileDialog { DefaultExt = ".xfbin", Filter = "meDecalParam (*.xfbin)|*.xfbin" })
				{
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			if (!File.Exists(path)) return;

			byte[] bytes = File.ReadAllBytes(path);
			List<DecalEntry> entries = new List<DecalEntry>();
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
					DecalEntry e = new DecalEntry { Id = BitConverter.ToUInt32(bytes, o), Padding = BitConverter.ToUInt32(bytes, o + 4) };
					long p = BitConverter.ToInt64(bytes, o + 8);
					if (p != 0) e.File = ReadString(bytes, o + 8 + (int)p);
					p = BitConverter.ToInt64(bytes, o + 16);
					if (p != 0) e.Name = ReadString(bytes, o + 16 + (int)p);
					for (int v = 0; v < 6; v++) e.Values[v] = BitConverter.ToSingle(bytes, o + 24 + v * 4);
					entries.Add(e);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("This does not look like a meDecalParam file.\n\n" + ex.Message, "Open failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

		// Original container header, the table and its strings, the chunk sizes, then the original end of the container.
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
				DecalEntry e = Entries[i];
				int o = table + i * EntrySize;
				Put(data, o, BitConverter.GetBytes(e.Id));
				Put(data, o + 4, BitConverter.GetBytes(e.Padding));
				Put(data, o + 8, BitConverter.GetBytes(AddString(data, e.File) - (long)(o + 8)));
				Put(data, o + 16, BitConverter.GetBytes(AddString(data, e.Name) - (long)(o + 16)));
				for (int v = 0; v < 6; v++) Put(data, o + 24 + v * 4, BitConverter.GetBytes(e.Values[v]));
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

		// Appends the text, a 0 and padding to 8 bytes; returns where it starts.
		private static int AddString(List<byte> data, string text)
		{
			int at = data.Count;
			data.AddRange(Encoding.ASCII.GetBytes(text));
			data.Add(0);
			while (data.Count % 8 != 0) data.Add(0);
			return at;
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
			Entries = new List<DecalEntry>();
			RefreshList(-1);
		}

		// ---------------------------------------------------------------- list

		private string EntryLabel(int i)
		{
			DecalEntry e = Entries[i];
			return e.Id + (e.Name != "" ? "   —   " + e.Name : "");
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
			entryGroup.Enabled = saveEntryButton.Enabled = duplicateButton.Enabled = deleteButton.Enabled = selected;
			addButton.Enabled = FileOpen;
			countLabel.Text = FileOpen ? Entries.Count + " decals" : "No file open";
			Text = "Decal Param Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
		}

		private void entryList_SelectedIndexChanged(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i >= 0 && i < Entries.Count) ShowEntry(Entries[i]);
			UpdateState();
		}

		// ---------------------------------------------------------------- fields

		private static decimal Fit(NumericUpDown box, decimal value)
		{
			return Math.Max(box.Minimum, Math.Min(box.Maximum, Math.Round(value, box.DecimalPlaces)));
		}

		private void ShowEntry(DecalEntry e)
		{
			idBox.Value = Fit(idBox, e.Id);
			fileBox.Text = e.File;
			nameBox.Text = e.Name;
			for (int v = 0; v < 6; v++)
			{
				decimal d = float.IsNaN(e.Values[v]) || float.IsInfinity(e.Values[v]) ? 0 : (decimal)e.Values[v];
				valueBoxes[v].Value = Fit(valueBoxes[v], d);
				shownValues[v] = valueBoxes[v].Value;
			}
		}

		// A number box left as shown keeps the original value bit for bit.
		private void ReadFields(DecalEntry target)
		{
			target.Id = (uint)idBox.Value;
			target.File = fileBox.Text;
			target.Name = nameBox.Text;
			for (int v = 0; v < 6; v++)
				if (valueBoxes[v].Value != shownValues[v]) target.Values[v] = (float)valueBoxes[v].Value;
		}

		private string CheckText()
		{
			foreach (char c in fileBox.Text + nameBox.Text)
				if (c < 0x20 || c > 0x7E) return "Use plain English letters, numbers and symbols in the file and texture names.";
			return null;
		}

		private bool DuplicateId(uint id, int except)
		{
			for (int i = 0; i < Entries.Count; i++) if (i != except && Entries[i].Id == id) return true;
			return false;
		}

		private void saveEntryButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			string problem = CheckText();
			if (problem != null) { MessageBox.Show(problem); return; }
			ReadFields(Entries[i]);
			ShowEntry(Entries[i]);
			entryList.Items[i] = EntryLabel(i);
			statusLabel.Text = DuplicateId(Entries[i].Id, i) ? "Entry saved, but another decal has the same ID. The game keeps only one." : "Entry saved. Save the file to keep it.";
		}

		private void addButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen) return;
			string problem = CheckText();
			if (problem != null && entryList.SelectedIndex >= 0) { MessageBox.Show(problem); return; }
			DecalEntry entry = entryList.SelectedIndex >= 0 ? Entries[entryList.SelectedIndex].Clone() : new DecalEntry();
			if (entryList.SelectedIndex >= 0) ReadFields(entry);
			uint id = 0;
			foreach (DecalEntry d in Entries) id = Math.Max(id, d.Id + 1);
			entry.Id = id;
			Entries.Add(entry);
			RefreshList(Entries.Count - 1);
			statusLabel.Text = "Decal " + id + " added. Save the file to keep it.";
		}

		private void duplicateButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			Entries.Add(Entries[i].Clone());
			RefreshList(Entries.Count - 1);
			statusLabel.Text = "Decal duplicated. Change its ID before saving the file.";
		}

		private void deleteButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			Entries.RemoveAt(i);
			RefreshList(Math.Min(i, Entries.Count - 1));
			statusLabel.Text = "Decal deleted. Save the file to keep the change.";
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
