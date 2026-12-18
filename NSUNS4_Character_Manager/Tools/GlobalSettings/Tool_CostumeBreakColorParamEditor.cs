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

		// ---------------------------------------------------------------- grid
		// One row per entry. The colour cells are painted with the entry's colour; the Alpha
		// columns show the 4th value stored with each colour.

		private static Color ToColor(int[] c) { return Color.FromArgb(Math.Max(0, Math.Min(255, c[0])), Math.Max(0, Math.Min(255, c[1])), Math.Max(0, Math.Min(255, c[2]))); }

		private int SelectedIndex { get { return FileOpen && colorGrid.CurrentRow != null ? colorGrid.CurrentRow.Index : -1; } }
		private ColorEntry Selected { get { int i = SelectedIndex; return i >= 0 && i < Entries.Count ? Entries[i] : null; } }

		private int[] copiedNormal;
		private int[] copiedAlternate;

		private void RefreshList(int select)
		{
			colorGrid.Rows.Clear();
			if (Entries.Count > 0) colorGrid.Rows.Add(Entries.Count);
			for (int i = 0; i < Entries.Count; i++) FillRow(i);
			MarkDuplicates();
			SelectRow(select);
			UpdateState();
		}

		private void FillRow(int i)
		{
			DataGridViewRow row = colorGrid.Rows[i];
			ColorEntry e = Entries[i];
			row.Cells[0].Value = FormatNumber(e.PresetId);
			row.Cells[1].Value = PresetName(e.PresetId);
			PaintCell(row.Cells[2], e.Normal);
			row.Cells[3].Value = FormatNumber(e.Normal[3]);
			PaintCell(row.Cells[4], e.Alternate);
			row.Cells[5].Value = FormatNumber(e.Alternate[3]);
		}

		private static void PaintCell(DataGridViewCell cell, int[] rgb)
		{
			Color c = ToColor(rgb);
			cell.Style.BackColor = c;
			cell.Style.SelectionBackColor = c;
		}

		// The game keeps one colour per preset ID: a second entry with the same ID replaces the first.
		private bool DuplicateId(int id, int except)
		{
			for (int i = 0; i < Entries.Count; i++) if (i != except && Entries[i].PresetId == id) return true;
			return false;
		}

		private void MarkDuplicates()
		{
			Dictionary<int, int> counts = new Dictionary<int, int>();
			foreach (ColorEntry e in Entries) { int n; counts.TryGetValue(e.PresetId, out n); counts[e.PresetId] = n + 1; }
			for (int i = 0; i < Entries.Count; i++)
			{
				DataGridViewCell cell = colorGrid.Rows[i].Cells[0];
				bool dup = counts[Entries[i].PresetId] > 1;
				cell.Style.ForeColor = dup ? Color.Firebrick : Color.Empty;
				cell.ToolTipText = dup ? "Another entry uses this preset ID. The game keeps only one of them." : "";
			}
		}

		private void SelectRow(int i)
		{
			if (i < 0 || i >= colorGrid.Rows.Count) return;
			colorGrid.CurrentCell = colorGrid.Rows[i].Cells[0];
			if (i < colorGrid.FirstDisplayedScrollingRowIndex || i >= colorGrid.FirstDisplayedScrollingRowIndex + colorGrid.DisplayedRowCount(false))
				colorGrid.FirstDisplayedScrollingRowIndex = i;
		}

		private void UpdateState()
		{
			bool selected = SelectedIndex != -1;
			duplicateButton.Enabled = deleteButton.Enabled = selected;
			addButton.Enabled = findButton.Enabled = searchBox.Enabled = FileOpen;
			countLabel.Text = FileOpen ? Entries.Count + " costumes" : "No file open";
			Text = "Costume Break Color Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
		}

		private void colorGrid_SelectionChanged(object sender, EventArgs e) { UpdateState(); }

		private void colorGrid_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
		{
			if ((e.ColumnIndex != 0 && e.ColumnIndex != 3 && e.ColumnIndex != 5) || !colorGrid.IsCurrentCellInEditMode) return;
			int value;
			bool alpha = e.ColumnIndex != 0;
			if (!TryParseNumber(Convert.ToString(e.FormattedValue), out value) || (alpha && (value < 0 || value > 255)))
			{
				colorGrid.Rows[e.RowIndex].ErrorText = alpha ? (hexMode ? "Enter a hex number from 0 to FF." : "Enter a number from 0 to 255.") : (hexMode ? "Enter a hex number." : "Enter a whole number.");
				e.Cancel = true;
			}
		}

		private void colorGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0 || e.RowIndex >= Entries.Count) return;
			colorGrid.Rows[e.RowIndex].ErrorText = "";
			if (e.ColumnIndex == 3 || e.ColumnIndex == 5)
			{
				int[] target = e.ColumnIndex == 3 ? Entries[e.RowIndex].Normal : Entries[e.RowIndex].Alternate;
				int alpha;
				bool valid = TryParseNumber(Convert.ToString(colorGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value), out alpha) && alpha >= 0 && alpha <= 255;
				if (valid) target[3] = alpha;
				FillRow(e.RowIndex);
				statusLabel.Text = valid ? "Alpha changed. Save the file to keep it." : "Alpha must be a number from 0 to 255.";
				return;
			}
			if (e.ColumnIndex != 0) return;
			int id;
			if (!TryParseNumber(Convert.ToString(colorGrid.Rows[e.RowIndex].Cells[0].Value), out id)) id = Entries[e.RowIndex].PresetId;
			Entries[e.RowIndex].PresetId = id;
			FillRow(e.RowIndex);
			MarkDuplicates();
			statusLabel.Text = DuplicateId(id, e.RowIndex) ? "Another entry already uses this preset ID. The game keeps only one." : "Preset ID changed. Save the file to keep it.";
		}

		private void colorGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0 || e.RowIndex >= Entries.Count || (e.ColumnIndex != 2 && e.ColumnIndex != 4)) return;
			int[] rgb = e.ColumnIndex == 2 ? Entries[e.RowIndex].Normal : Entries[e.RowIndex].Alternate;
			colorDialog1.Color = ToColor(rgb);
			if (colorDialog1.ShowDialog(this) != DialogResult.OK) return;
			rgb[0] = colorDialog1.Color.R;
			rgb[1] = colorDialog1.Color.G;
			rgb[2] = colorDialog1.Color.B;
			PaintCell(colorGrid.Rows[e.RowIndex].Cells[e.ColumnIndex], rgb);
			statusLabel.Text = "Colour changed. Save the file to keep it.";
		}

		private void colorGrid_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right && e.RowIndex >= 0) colorGrid.CurrentCell = colorGrid.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
		}

		private void gridMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
		{
			bool selected = SelectedIndex != -1;
			addMenuItem.Enabled = FileOpen;
			copyColorsMenuItem.Enabled = duplicateMenuItem.Enabled = deleteMenuItem.Enabled = selected;
			pasteColorsMenuItem.Enabled = selected && copiedNormal != null;
		}

		private void copyColorsMenuItem_Click(object sender, EventArgs e)
		{
			ColorEntry s = Selected;
			if (s == null) return;
			copiedNormal = (int[])s.Normal.Clone();
			copiedAlternate = (int[])s.Alternate.Clone();
			statusLabel.Text = "Colours of preset " + s.PresetId + " copied.";
		}

		private void pasteColorsMenuItem_Click(object sender, EventArgs e)
		{
			ColorEntry s = Selected;
			if (s == null || copiedNormal == null) return;
			for (int c = 0; c < 4; c++) { s.Normal[c] = copiedNormal[c]; s.Alternate[c] = copiedAlternate[c]; }
			FillRow(SelectedIndex);
			statusLabel.Text = "Colours pasted. Save the file to keep them.";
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
			int i = SelectedIndex;
			if (i < 0) return;
			Entries.Insert(i + 1, Entries[i].Clone());
			RefreshList(i + 1);
			statusLabel.Text = "Entry duplicated. Change its preset ID before saving the file.";
		}

		private void deleteButton_Click(object sender, EventArgs e)
		{
			int i = SelectedIndex;
			if (i < 0) return;
			Entries.RemoveAt(i);
			RefreshList(Math.Min(i, Entries.Count - 1));
			statusLabel.Text = "Entry deleted. Save the file to keep the change.";
		}

		private void findButton_Click(object sender, EventArgs e)
		{
			string text = searchBox.Text.Trim();
			if (!FileOpen || text == "" || Entries.Count == 0) return;
			int start = Math.Max(SelectedIndex, -1);
			for (int k = 1; k <= Entries.Count; k++)
			{
				int i = (start + k) % Entries.Count;
				if (Entries[i].PresetId.ToString() == text || FormatNumber(Entries[i].PresetId).Equals(text, StringComparison.OrdinalIgnoreCase) || PresetName(Entries[i].PresetId).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					SelectRow(i);
					statusLabel.Text = "";
					return;
				}
			}
			statusLabel.Text = "No entry matches \"" + text + "\".";
		}

		private void searchBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			findButton_Click(sender, e);
		}

		// ---------------------------------------------------------------- number display
		// View menu: Preset ID and Alpha shown (and typed) in decimal or hex.

		private bool hexMode;

		private string FormatNumber(int value) { return hexMode ? "0x" + value.ToString("X") : value.ToString(); }

		// A "0x" prefix always means hex; otherwise the current view mode decides.
		private bool TryParseNumber(string text, out int value)
		{
			text = (text ?? "").Trim();
			bool hex = hexMode;
			if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) { hex = true; text = text.Substring(2); }
			return hex ? int.TryParse(text, System.Globalization.NumberStyles.AllowHexSpecifier, null, out value) : int.TryParse(text, out value);
		}

		private void SetHexMode(bool hex)
		{
			if (colorGrid.IsCurrentCellInEditMode) colorGrid.CancelEdit();
			hexMode = hex;
			hexMenuItem.Checked = hex;
			decimalMenuItem.Checked = !hex;
			for (int i = 0; i < Entries.Count; i++) FillRow(i);
		}

		private void decimalMenuItem_Click(object sender, EventArgs e) { SetHexMode(false); }
		private void hexMenuItem_Click(object sender, EventArgs e) { SetHexMode(true); }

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
