using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for ccAdjustParamAT_Data.xfbin and ccAdjustParamPG_Data.xfbin (data/system/WIN64).
	//
	// Both files are a table of 24-byte settings, read by ccAdjustParamBase::LoadDataUseBIN:
	//   +0x00 u32  CRC-32 (BZIP2) hash of the setting's internal name
	//   +0x04 u32  type: 0 decimal, 1 whole number, 2 positive whole number, 3/4 on/off,
	//              5 text (+0x08 is then a relative pointer to 128 bytes), 6 list choice
	//   +0x08 f32  value; every type except text is stored as a decimal
	//   +0x0C      12 bytes the game does not read (kept unchanged)
	// The game looks settings up by hash, so their order in the file does not matter.
	public partial class Tool_CcAdjustParamEditor : Form
	{
		public class AdjustRow
		{
			public uint Hash;
			public byte[] Raw = new byte[EntrySize];
			public string Group { get; set; } = "";
			public string Setting { get; set; } = "";
			public string InternalName { get; set; } = "";
			public bool ReadByGame;

			public int Type
			{
				get { return BitConverter.ToInt32(Raw, 4); }
				set { Array.Copy(BitConverter.GetBytes(value), 0, Raw, 4, 4); }
			}

			public float Value
			{
				get { return BitConverter.ToSingle(Raw, 8); }
				set { Array.Copy(BitConverter.GetBytes(value), 0, Raw, 8, 4); }
			}

			public string TypeText
			{
				get { return Type >= 0 && Type < TypeNames.Length ? TypeNames[Type] : "Other (" + Type + ")"; }
				set
				{
					int t = Array.IndexOf(TypeNames, value);
					if (t >= 0 && t != Type && t != 5) Type = t;
				}
			}

			public string ValueText
			{
				get { return FormatValue(Type, Value); }
				set
				{
					if (value == null || value == ValueText) return;
					float parsed;
					if (!TryParseValue(Type, value, out parsed)) throw new FormatException();
					Value = parsed;
				}
			}

			public string ReadText { get { return ReadByGame ? "Yes" : "No"; } }
		}

		private static readonly string[] TypeNames = { "Decimal", "Whole number", "Positive whole number", "On/off", "On/off (option)", "Text", "List choice" };
		private const int EntrySize = 24;
		private const int FormatVersion = 1000;

		public bool FileOpen = false;
		public string FilePath = "";
		public List<AdjustRow> Rows = new List<AdjustRow>();
		private readonly BindingList<AdjustRow> shownRows = new BindingList<AdjustRow>();
		private readonly Dictionary<uint, string[]> known = new Dictionary<uint, string[]>();
		private byte[] fileBytes = new byte[0];
		private int dataStart;

		public Tool_CcAdjustParamEditor()
		{
			InitializeComponent();
			foreach (string[] s in CcAdjustParamNames.Settings) known[uint.Parse(s[0], NumberStyles.HexNumber)] = s;
			settingsGrid.AutoGenerateColumns = false;
			settingsGrid.DataSource = shownRows;
			UpdateState();
		}

		private void Tool_CcAdjustParamEditor_Load(object sender, EventArgs e)
		{
			if (File.Exists(Main.ccAdjustParamPath)) OpenFile(Main.ccAdjustParamPath);
		}

		// ---------------------------------------------------------------- values

		private static string FormatValue(int type, float value)
		{
			switch (type)
			{
				case 1:
				case 2:
				case 6: return ((long)value).ToString(CultureInfo.InvariantCulture);
				case 3:
				case 4: return value != 0f ? "On" : "Off";
				case 5: return "(text)";
				default: return value.ToString("R", CultureInfo.InvariantCulture);
			}
		}

		private static bool TryParseValue(int type, string text, out float value)
		{
			text = text.Trim();
			value = 0f;
			if (type == 5) return false;
			if (type == 3 || type == 4)
			{
				if (text.Equals("on", StringComparison.OrdinalIgnoreCase) || text == "1" || text.Equals("yes", StringComparison.OrdinalIgnoreCase)) { value = 1f; return true; }
				if (text.Equals("off", StringComparison.OrdinalIgnoreCase) || text == "0" || text.Equals("no", StringComparison.OrdinalIgnoreCase)) { value = 0f; return true; }
				return false;
			}
			if (type == 1 || type == 2 || type == 6)
			{
				long whole;
				if (!long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out whole)) return false;
				if (type == 2 && whole < 0) return false;
				value = whole;
				return true;
			}
			return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
		}

		// CRC-32 (BZIP2), as Nucc::CalcHashFromStr computes it.
		public static uint HashName(string name)
		{
			uint crc = 0xFFFFFFFF;
			foreach (byte b in Encoding.ASCII.GetBytes(name))
			{
				crc ^= (uint)b << 24;
				for (int i = 0; i < 8; i++) crc = (crc & 0x80000000) != 0 ? (crc << 1) ^ 0x04C11DB7 : crc << 1;
			}
			return ~crc;
		}

		private void Describe(AdjustRow row)
		{
			string[] s;
			if (known.TryGetValue(row.Hash, out s))
			{
				row.Group = s[1];
				row.Setting = s[2];
				row.InternalName = s[3];
				row.ReadByGame = s[4] == "1";
			}
			else
			{
				row.Group = "Not read by the game";
				row.Setting = "";
				row.ReadByGame = false;
			}
		}

		// ---------------------------------------------------------------- file

		public void OpenFile(string basepath = "")
		{
			string path = basepath;
			if (path == "")
			{
				using (OpenFileDialog o = new OpenFileDialog { DefaultExt = ".xfbin", Filter = "ccAdjustParam (*.xfbin)|*.xfbin" })
				{
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			if (!File.Exists(path)) return;

			byte[] bytes = File.ReadAllBytes(path);
			List<AdjustRow> rows = new List<AdjustRow>();
			int start;
			try
			{
				start = XfbinParser.GetFileSectionIndex(bytes) + 0x28;
				if (BitConverter.ToInt32(bytes, start) != FormatVersion) throw new InvalidDataException("Unexpected version " + BitConverter.ToInt32(bytes, start) + ".");
				int count = BitConverter.ToInt32(bytes, start + 4);
				int first = start + 8 + (int)BitConverter.ToInt64(bytes, start + 8);
				if (count < 0 || first + (long)count * EntrySize > bytes.Length) throw new InvalidDataException("Settings table is outside the file.");
				for (int i = 0; i < count; i++)
				{
					AdjustRow row = new AdjustRow();
					Array.Copy(bytes, first + i * EntrySize, row.Raw, 0, EntrySize);
					row.Hash = BitConverter.ToUInt32(row.Raw, 0);
					if (row.Type == 5) throw new InvalidDataException("The file has text settings, which this editor cannot save yet.");
					rows.Add(row);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("This does not look like a ccAdjustParam file this editor can open.\n\n" + ex.Message, "Open failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			fileBytes = bytes;
			dataStart = start;
			FilePath = path;
			FileOpen = true;
			Rows = rows;
			int unread = 0, unnamed = 0;
			foreach (AdjustRow row in Rows)
			{
				Describe(row);
				if (row.Setting != "") continue;
				if (!row.ReadByGame) row.Setting = "Unused setting " + (++unread);
				else row.Setting = "Unnamed setting " + (++unnamed);
			}
			FillGroups();
			ApplyFilter();
			statusLabel.Text = "Opened " + Path.GetFileName(path) + ".";
		}

		// Original container header, the settings table, the chunk sizes, then the original end of the container.
		public byte[] ConvertToFile()
		{
			int oldSize = Main.b_byteArrayToIntRev(Main.b_ReadByteArray(fileBytes, dataStart - 4, 4));
			int tailStart = dataStart + oldSize;
			int dataSize = 16 + Rows.Count * EntrySize;
			byte[] result = new byte[dataStart + dataSize + (fileBytes.Length - tailStart)];
			Array.Copy(fileBytes, 0, result, 0, dataStart);
			Array.Copy(BitConverter.GetBytes(FormatVersion), 0, result, dataStart, 4);
			Array.Copy(BitConverter.GetBytes(Rows.Count), 0, result, dataStart + 4, 4);
			Array.Copy(BitConverter.GetBytes(8L), 0, result, dataStart + 8, 8);
			for (int i = 0; i < Rows.Count; i++) Array.Copy(Rows[i].Raw, 0, result, dataStart + 16 + i * EntrySize, EntrySize);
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
			settingsGrid.EndEdit();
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
			settingsGrid.EndEdit();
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
			Rows = new List<AdjustRow>();
			FillGroups();
			ApplyFilter();
		}

		// ---------------------------------------------------------------- list

		private void FillGroups()
		{
			string current = groupCombo.SelectedItem as string;
			groupCombo.BeginUpdate();
			groupCombo.Items.Clear();
			groupCombo.Items.Add("All groups");
			foreach (string g in Rows.Select(r => r.Group).Distinct().OrderBy(g => g == "Not read by the game" ? "~" : g)) groupCombo.Items.Add(g);
			groupCombo.EndUpdate();
			int i = current == null ? -1 : groupCombo.Items.IndexOf(current);
			groupCombo.SelectedIndex = i >= 0 ? i : 0;
		}

		private void ApplyFilter()
		{
			string text = searchBox.Text.Trim();
			string group = groupCombo.SelectedIndex > 0 ? (string)groupCombo.SelectedItem : null;
			shownRows.RaiseListChangedEvents = false;
			shownRows.Clear();
			foreach (AdjustRow row in Rows.OrderBy(r => r.ReadByGame ? 0 : 1).ThenBy(r => r.Group).ThenBy(r => r.Setting))
			{
				if (!unreadCheck.Checked && !row.ReadByGame) continue;
				if (group != null && row.Group != group) continue;
				if (text != "" && row.Setting.IndexOf(text, StringComparison.OrdinalIgnoreCase) < 0 && row.InternalName.IndexOf(text, StringComparison.OrdinalIgnoreCase) < 0) continue;
				shownRows.Add(row);
			}
			shownRows.RaiseListChangedEvents = true;
			shownRows.ResetBindings();
			UpdateState();
		}

		private void UpdateState()
		{
			settingsGrid.Enabled = addButton.Enabled = deleteButton.Enabled = FileOpen;
			int read = Rows.Count(r => r.ReadByGame);
			countLabel.Text = FileOpen ? Rows.Count + " settings (" + read + " read by the game), " + shownRows.Count + " shown" : "No file open";
			Text = "Adjust Param Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
		}

		private void filter_Changed(object sender, EventArgs e)
		{
			if (FileOpen) ApplyFilter();
		}

		// ---------------------------------------------------------------- grid

		private void settingsGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
		{
			if (settingsGrid.IsCurrentCellDirty && settingsGrid.CurrentCell is DataGridViewComboBoxCell) settingsGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
		}

		private void settingsGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;
			settingsGrid.InvalidateRow(e.RowIndex);
			statusLabel.Text = "Setting changed. Save the file to keep it.";
		}

		private void settingsGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
		{
			if (e.ColumnIndex == valueColumn.Index)
			{
				AdjustRow row = shownRows[e.RowIndex];
				statusLabel.Text = row.Type == 3 || row.Type == 4 ? "Type On or Off." : row.Type == 1 || row.Type == 6 ? "Type a whole number." : row.Type == 2 ? "Type a whole number of 0 or more." : "Type a number, e.g. 1.5.";
			}
			e.Cancel = true;
		}

		private void settingsGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.RowIndex < 0 || e.RowIndex >= shownRows.Count) return;
			if (!shownRows[e.RowIndex].ReadByGame) e.CellStyle.ForeColor = System.Drawing.SystemColors.GrayText;
		}

		private void settingsGrid_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
		{
			if (e.RowIndex < 0 || e.RowIndex >= shownRows.Count) return;
			AdjustRow row = shownRows[e.RowIndex];
			if (!row.ReadByGame) e.ToolTipText = "The game never looks this setting up, so changing it has no effect.";
			else if (row.InternalName == "" && e.ColumnIndex <= internalNameColumn.Index) e.ToolTipText = "The game reads this setting, but its internal name is not known yet.";
		}

		// ---------------------------------------------------------------- add / delete

		private void addButton_Click(object sender, EventArgs e)
		{
			string name = newNameBox.Text.Trim();
			if (!FileOpen || name == "") { statusLabel.Text = "Type the setting's internal name first."; return; }
			if (name.Any(c => c < 0x21 || c > 0x7E)) { statusLabel.Text = "Internal names use plain English letters, numbers and symbols only."; return; }
			uint hash = HashName(name);
			AdjustRow existing = Rows.FirstOrDefault(r => r.Hash == hash);
			if (existing == null)
			{
				existing = new AdjustRow { Hash = hash };
				Array.Copy(BitConverter.GetBytes(hash), 0, existing.Raw, 0, 4);
				Describe(existing);
				if (existing.InternalName == "") existing.InternalName = name;
				if (!existing.ReadByGame) existing.Setting = name;
				Rows.Add(existing);
				FillGroups();
				statusLabel.Text = existing.ReadByGame ? "Setting added. Save the file to keep it." : "Setting added, but the game never reads a setting with this name.";
			}
			else statusLabel.Text = "That setting is already in the file.";
			searchBox.Text = "";
			groupCombo.SelectedIndex = 0;
			ApplyFilter();
			int index = shownRows.IndexOf(existing);
			if (index >= 0) settingsGrid.CurrentCell = settingsGrid.Rows[index].Cells[valueColumn.Index];
		}

		private void deleteButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen || settingsGrid.CurrentRow == null) return;
			int index = settingsGrid.CurrentRow.Index;
			if (index < 0 || index >= shownRows.Count) return;
			AdjustRow row = shownRows[index];
			Rows.Remove(row);
			ApplyFilter();
			if (shownRows.Count > 0) settingsGrid.CurrentCell = settingsGrid.Rows[Math.Min(index, shownRows.Count - 1)].Cells[settingColumn.Index];
			statusLabel.Text = "Setting deleted. Save the file to keep the change.";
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
