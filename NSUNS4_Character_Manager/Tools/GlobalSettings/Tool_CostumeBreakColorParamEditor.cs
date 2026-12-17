using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for costumeBreakColorParam.xfbin: the colour of the armor (costume) break flash per costume.
	//
	// Entry layout (36 bytes, little endian), from ccPlayerCostumeBreakColorParamManager::CreateParam
	// and its lookup sub_14056E594 in the Storm 4 executable:
	//   +0x00 s32  costume preset ID (playerSettingParam); the game looks the colour up by it
	//   +0x04 s32  normal colour red, green, blue (0-255, divided by 255)
	//   +0x10 s32  unused 4th value
	//   +0x14 s32  alternate texture colour red, green, blue (used when texture 1 is worn)
	//   +0x20 s32  unused 4th value
	// Every caller only uses red, green and blue. A costume with no entry gets purple (191, 0, 191).
	public partial class Tool_CostumeBreakColorParamEditor : Form
	{
		public class ColorEntry
		{
			public int PresetId;
			public int[] Normal = new int[4];
			public int[] Alternate = new int[4];

			public ColorEntry Clone()
			{
				ColorEntry e = (ColorEntry)MemberwiseClone();
				e.Normal = (int[])Normal.Clone();
				e.Alternate = (int[])Alternate.Clone();
				return e;
			}
		}

		private const int EntrySize = 36;
		private const int FormatVersion = 1000;

		public bool FileOpen = false;
		public string FilePath = "";
		public List<ColorEntry> Entries = new List<ColorEntry>();
		private byte[] fileBytes = new byte[0];
		private int dataStart;
		private readonly Dictionary<int, string> presetNames = new Dictionary<int, string>();
		private bool showing;

		public Tool_CostumeBreakColorParamEditor()
		{
			InitializeComponent();
			UpdateState();
		}

		private void Tool_CostumeBreakColorParamEditor_Load(object sender, EventArgs e)
		{
			LoadPresetNames();
			if (File.Exists(Main.costumeBreakColorParamPath)) OpenFile(Main.costumeBreakColorParamPath);
		}

		// Character code of each costume preset, from playerSettingParam, to label the entries.
		private void LoadPresetNames()
		{
			presetNames.Clear();
			if (!File.Exists(Main.pspPath)) return;
			using (Tool_PlayerSettingParamEditor psp = new Tool_PlayerSettingParamEditor())
			{
				psp.OpenFile(Main.pspPath);
				for (int i = 0; i < psp.EntryCount; i++)
				{
					int id = Main.b_byteArrayToInt(psp.PresetList[i]);
					if (!presetNames.ContainsKey(id)) presetNames[id] = psp.CharacterList[i];
				}
			}
		}

		private string PresetName(int id)
		{
			string name;
			return presetNames.TryGetValue(id, out name) ? name : "";
		}

		// ---------------------------------------------------------------- file

		public void OpenFile(string basepath = "")
		{
			string path = basepath;
			if (path == "")
			{
				using (OpenFileDialog o = new OpenFileDialog { DefaultExt = ".xfbin", Filter = "costumeBreakColorParam (*.xfbin)|*.xfbin" })
				{
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			if (!File.Exists(path)) return;

			byte[] bytes = File.ReadAllBytes(path);
			List<ColorEntry> entries = new List<ColorEntry>();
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
					ColorEntry e = new ColorEntry { PresetId = BitConverter.ToInt32(bytes, o) };
					for (int c = 0; c < 4; c++)
					{
						e.Normal[c] = BitConverter.ToInt32(bytes, o + 4 + c * 4);
						e.Alternate[c] = BitConverter.ToInt32(bytes, o + 20 + c * 4);
					}
					entries.Add(e);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("This does not look like a costumeBreakColorParam file.\n\n" + ex.Message, "Open failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
				Array.Copy(BitConverter.GetBytes(Entries[i].PresetId), 0, result, o, 4);
				for (int c = 0; c < 4; c++)
				{
					Array.Copy(BitConverter.GetBytes(Entries[i].Normal[c]), 0, result, o + 4 + c * 4, 4);
					Array.Copy(BitConverter.GetBytes(Entries[i].Alternate[c]), 0, result, o + 20 + c * 4, 4);
				}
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
			Entries = new List<ColorEntry>();
			RefreshList(-1);
		}

		// ---------------------------------------------------------------- list

		private string EntryLabel(int i)
		{
			ColorEntry e = Entries[i];
			string name = PresetName(e.PresetId);
			return e.PresetId + (name != "" ? "   —   " + name : "");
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
			entryGroup.Enabled = duplicateButton.Enabled = deleteButton.Enabled = selected;
			addButton.Enabled = FileOpen;
			countLabel.Text = FileOpen ? Entries.Count + " costumes" : "No file open";
			Text = "Costume Break Color Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
		}

		private void entryList_SelectedIndexChanged(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			ShowEntry(i >= 0 && i < Entries.Count ? Entries[i] : null);
			UpdateState();
		}

		// ---------------------------------------------------------------- fields
		// Edits apply to the selected entry straight away; the 4th values are kept unchanged.

		private ColorEntry Selected { get { int i = entryList.SelectedIndex; return FileOpen && i >= 0 && i < Entries.Count ? Entries[i] : null; } }

		private static Color ToColor(int[] c) { return Color.FromArgb(Math.Max(0, Math.Min(255, c[0])), Math.Max(0, Math.Min(255, c[1])), Math.Max(0, Math.Min(255, c[2]))); }

		private void ShowEntry(ColorEntry e)
		{
			showing = true;
			if (e == null)
			{
				presetNameLabel.Text = "";
				normalSwatch.BackColor = altSwatch.BackColor = SystemColors.Control;
			}
			else
			{
				presetBox.Value = Math.Max(presetBox.Minimum, Math.Min(presetBox.Maximum, e.PresetId));
				presetNameLabel.Text = PresetName(e.PresetId);
				normalSwatch.BackColor = ToColor(e.Normal);
				altSwatch.BackColor = ToColor(e.Alternate);
			}
			showing = false;
		}

		private void presetBox_ValueChanged(object sender, EventArgs e)
		{
			presetNameLabel.Text = PresetName((int)presetBox.Value);
			ColorEntry entry = Selected;
			if (showing || entry == null) return;
			entry.PresetId = (int)presetBox.Value;
			int i = entryList.SelectedIndex;
			entryList.Items[i] = EntryLabel(i);
			statusLabel.Text = DuplicateId(entry.PresetId, i) ? "Another entry already uses this preset ID. The game keeps only one." : "Preset ID changed. Save the file to keep it.";
		}

		private void PickColor(int[] rgb, Panel swatch)
		{
			colorDialog1.Color = ToColor(rgb);
			if (colorDialog1.ShowDialog(this) != DialogResult.OK) return;
			rgb[0] = colorDialog1.Color.R;
			rgb[1] = colorDialog1.Color.G;
			rgb[2] = colorDialog1.Color.B;
			swatch.BackColor = ToColor(rgb);
			statusLabel.Text = "Colour changed. Save the file to keep it.";
		}

		private void normalSwatch_Click(object sender, EventArgs e) { if (Selected != null) PickColor(Selected.Normal, normalSwatch); }
		private void altSwatch_Click(object sender, EventArgs e) { if (Selected != null) PickColor(Selected.Alternate, altSwatch); }

		// The game keeps one colour per preset ID: a second entry with the same ID replaces the first.
		private bool DuplicateId(int id, int except)
		{
			for (int i = 0; i < Entries.Count; i++) if (i != except && Entries[i].PresetId == id) return true;
			return false;
		}

		private void addButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen) return;
			int id = 0;
			foreach (ColorEntry c in Entries) id = Math.Max(id, c.PresetId + 1);
			Entries.Add(new ColorEntry { PresetId = id, Normal = new[] { 191, 0, 191, 0 }, Alternate = new[] { 191, 0, 191, 0 } });
			RefreshList(Entries.Count - 1);
			statusLabel.Text = "Entry added. Set its preset ID and colours, then save the file.";
		}

		private void duplicateButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			Entries.Add(Entries[i].Clone());
			RefreshList(Entries.Count - 1);
			statusLabel.Text = "Entry duplicated. Change its preset ID before saving the file.";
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
			for (int k = 1; k <= Entries.Count; k++)
			{
				int i = (entryList.SelectedIndex + k) % Entries.Count;
				string label = (string)entryList.Items[i];
				if (label.StartsWith(text + " ") || label == text || label.IndexOf(text, StringComparison.OrdinalIgnoreCase) > 0) { entryList.SelectedIndex = i; return; }
			}
			statusLabel.Text = "No entry matches \"" + text + "\".";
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
