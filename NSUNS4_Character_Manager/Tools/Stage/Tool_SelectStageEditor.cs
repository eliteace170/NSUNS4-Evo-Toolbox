using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for ui/max/select/select_stage.xfbin: the stages on the free battle stage select screen.
	// The file holds one XML document in a nuccChunkBinary chunk (big-endian text length, then the text):
	//   <_root>
	//     <stage id="1" nameid="c_sta_73" stageid="STAGE_SD62B" hell="0"/>
	// The text between the stage lines (line breaks) is kept as it was, so an unchanged file saves back the same.
	public partial class Tool_SelectStageEditor : Form
	{
		public class StageSlot
		{
			public int Id { get; set; }
			public string NameId { get; set; } = "";
			public string StageId { get; set; } = "";
			public int HellValue;
			public string Separator = "\r\n\t"; // text after this stage line in the file

			public bool Hell
			{
				get { return HellValue != 0; }
				set { HellValue = value ? 1 : 0; }
			}

			public StageSlot Clone() { return (StageSlot)MemberwiseClone(); }
		}

		private class RawChunk
		{
			public byte[] Header;
			public byte[] Data;
		}

		private static readonly Regex StageLine = new Regex("<stage id=\"(-?\\d+)\" nameid=\"([^\"]*)\" stageid=\"([^\"]*)\" hell=\"(-?\\d+)\"/>");

		public bool FileOpen = false;
		public string FilePath = "";
		public BindingList<StageSlot> Stages = new BindingList<StageSlot>();
		private byte[] prefix = new byte[0];
		private List<RawChunk> rawChunks = new List<RawChunk>();
		private int xmlChunk = -1;
		private string textBefore = "", textAfter = "";

		public Tool_SelectStageEditor()
		{
			InitializeComponent();
			stagesGrid.AutoGenerateColumns = false;
			stagesGrid.DataSource = Stages;
			UpdateState();
		}

		private void Tool_SelectStageEditor_Load(object sender, EventArgs e)
		{
			if (File.Exists(Main.selectStagePath)) OpenFile(Main.selectStagePath);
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

		public void OpenFile(string basepath = "")
		{
			string path = basepath;
			if (path == "")
			{
				using (OpenFileDialog o = new OpenFileDialog { DefaultExt = ".xfbin", Filter = "select_stage (*.xfbin)|*.xfbin" })
				{
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			if (!File.Exists(path)) return;

			byte[] bytes = File.ReadAllBytes(path);
			List<RawChunk> chunks = new List<RawChunk>();
			BindingList<StageSlot> stages = new BindingList<StageSlot>();
			int start, found = -1;
			string before, after;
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
					if (found < 0 && size > 9 && Encoding.ASCII.GetString(raw.Data, 4, 5) == "<?xml") found = chunks.Count;
					chunks.Add(raw);
					o += 12 + size;
				}
				if (found < 0) throw new InvalidDataException("No stage list was found in this file.");

				byte[] d = chunks[found].Data;
				int length = ReadBigEndian(d, 0);
				if (length < 0 || 4 + length > d.Length) throw new InvalidDataException("The stage list's length is wrong.");
				string text = Encoding.UTF8.GetString(d, 4, length);
				MatchCollection matches = StageLine.Matches(text);
				if (matches.Count == 0) throw new InvalidDataException("No <stage> lines were found.");
				before = text.Substring(0, matches[0].Index);
				for (int i = 0; i < matches.Count; i++)
				{
					Match m = matches[i];
					int next = i + 1 < matches.Count ? matches[i + 1].Index : -1;
					string gap = next >= 0 ? text.Substring(m.Index + m.Length, next - m.Index - m.Length) : "";
					if (next >= 0 && gap.Trim().Length != 0) throw new InvalidDataException("Unexpected text between stage lines: " + gap.Trim());
					stages.Add(new StageSlot
					{
						Id = int.Parse(m.Groups[1].Value),
						NameId = m.Groups[2].Value,
						StageId = m.Groups[3].Value,
						HellValue = int.Parse(m.Groups[4].Value),
						Separator = next >= 0 ? gap : "\r\n\t"
					});
				}
				Match last = matches[matches.Count - 1];
				after = text.Substring(last.Index + last.Length);
			}
			catch (Exception ex)
			{
				MessageBox.Show("This does not look like a select_stage file.\n\n" + ex.Message, "Open failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			prefix = new byte[start];
			Array.Copy(bytes, prefix, start);
			rawChunks = chunks;
			xmlChunk = found;
			textBefore = before;
			textAfter = after;
			Stages = stages;
			stagesGrid.DataSource = Stages;
			FilePath = path;
			FileOpen = true;
			UpdateState();
			statusLabel.Text = "Opened " + Path.GetFileName(path) + ".";
		}

		private string BuildText()
		{
			StringBuilder s = new StringBuilder(textBefore);
			for (int i = 0; i < Stages.Count; i++)
			{
				StageSlot st = Stages[i];
				s.Append("<stage id=\"").Append(st.Id).Append("\" nameid=\"").Append(st.NameId).Append("\" stageid=\"").Append(st.StageId)
					.Append("\" hell=\"").Append(st.HellValue).Append("\"/>");
				if (i + 1 < Stages.Count) s.Append(st.Separator);
			}
			s.Append(textAfter);
			return s.ToString();
		}

		// The file's header and the other chunks are kept as they are; only the stage list chunk is rebuilt.
		public byte[] ConvertToFile()
		{
			byte[] text = Encoding.UTF8.GetBytes(BuildText());
			byte[] d = new byte[4 + text.Length];
			PutBigEndian(d, 0, text.Length);
			Array.Copy(text, 0, d, 4, text.Length);
			rawChunks[xmlChunk].Data = d;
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

		private bool CheckText()
		{
			foreach (StageSlot st in Stages)
				foreach (string v in new[] { st.NameId, st.StageId })
					foreach (char c in v)
						if (c < 0x20 || c > 0x7E || c == '"' || c == '<' || c == '>' || c == '&')
						{
							MessageBox.Show("Slot " + st.Id + " has a character that can't be saved (" + c + "). Use letters, numbers and _ only.");
							return false;
						}
			return true;
		}

		public void SaveFile()
		{
			if (FilePath == "") { SaveFileAs(); return; }
			stagesGrid.EndEdit();
			if (!CheckText()) return;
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
			stagesGrid.EndEdit();
			if (!CheckText()) return;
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
			Stages = new BindingList<StageSlot>();
			stagesGrid.DataSource = Stages;
			UpdateState();
		}

		// ---------------------------------------------------------------- grid

		private void UpdateState()
		{
			bool any = FileOpen && Stages.Count > 0;
			stagesGrid.Enabled = addButton.Enabled = FileOpen;
			deleteButton.Enabled = upButton.Enabled = downButton.Enabled = any;
			countLabel.Text = FileOpen ? Stages.Count + " stages on the stage select screen" : "No file open";
			Text = "Stage Select Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
		}

		private int SelectedRow()
		{
			return stagesGrid.CurrentCell != null ? stagesGrid.CurrentCell.RowIndex : -1;
		}

		private void SelectRow(int row)
		{
			if (row >= 0 && row < stagesGrid.Rows.Count)
				stagesGrid.CurrentCell = stagesGrid.Rows[row].Cells[stagesGrid.CurrentCell != null ? stagesGrid.CurrentCell.ColumnIndex : nameColumn.Index];
		}

		private void stagesGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
		{
			if (stagesGrid.IsCurrentCellDirty && stagesGrid.CurrentCell is DataGridViewCheckBoxCell) stagesGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
		}

		private void stagesGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0) statusLabel.Text = "Stage changed. Save the file to keep it.";
		}

		private void stagesGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
		{
			statusLabel.Text = "Slot is a whole number.";
			e.Cancel = true;
		}

		private void addButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen) return;
			int row = SelectedRow();
			int next = 0;
			foreach (StageSlot st in Stages) next = Math.Max(next, st.Id);
			StageSlot copy = row >= 0 ? Stages[row].Clone() : new StageSlot { NameId = "c_sta_00", StageId = "STAGE_SD01A" };
			copy.Id = next + 1;
			if (row >= 0 && row + 1 == Stages.Count) copy.Separator = Stages[row].Separator;
			Stages.Insert(row + 1, copy);
			SelectRow(row + 1);
			UpdateState();
			statusLabel.Text = "Stage added as slot " + copy.Id + ". Save the file to keep it.";
		}

		private void deleteButton_Click(object sender, EventArgs e)
		{
			int row = SelectedRow();
			if (row < 0) return;
			Stages.RemoveAt(row);
			SelectRow(Math.Min(row, Stages.Count - 1));
			UpdateState();
			statusLabel.Text = "Stage deleted. Save the file to keep the change.";
		}

		private void MoveEntry(int by)
		{
			int row = SelectedRow(), to = row + by;
			if (row < 0 || to < 0 || to >= Stages.Count) return;
			stagesGrid.EndEdit();
			StageSlot a = Stages[row], b = Stages[to];
			// The line breaks belong to the position in the file, not to the stage.
			string sa = a.Separator;
			a.Separator = b.Separator;
			b.Separator = sa;
			Stages[row] = b;
			Stages[to] = a;
			SelectRow(to);
			statusLabel.Text = "Stage moved. Save the file to keep the new order.";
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
