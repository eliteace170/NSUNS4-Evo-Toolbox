using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for <character>_anmofs.xfbin (data/spc): how far the opponent is moved during this character's
	// grabs and ultimates, per opponent.
	//
	// ccPlayerAnmOffsetManager::Create loads data/spc/<code>_anmofs.xfbin and takes the nuccChunkBinary chunks named
	// "*_<opponent code>". Chunk data (little endian, after a big-endian size of the rest):
	//   +0x04 char[64] animation name     +0x44 char[16] opponent code     +0x54 s32 row count
	//   +0x58 rows, 36 bytes each: s32 type (0 position, 1 rotation), s32 first frame, s32 last frame,
	//         f32 x3 offset at the first frame, f32 x3 offset at the last frame
	//   then 4 bytes the game never reads (kept unchanged).
	// The names come from the developers' sources (data/no_release/anm_offset/xml: frameMin, frameMax,
	// offsetMin, offsetMax, offsetType OFFSET_TYPE_POS / OFFSET_TYPE_ROT).
	// Each entry is its own chunk named "<animation>_<opponent>" on its own page; adding, deleting or renaming
	// entries repacks the container through XfbinParserBackend, other saves only replace the chunk bodies.
	public partial class Tool_AnmOffsetEditor : Form
	{
		public class OffsetRow
		{
			public int Type;
			public int FrameMin { get; set; }
			public int FrameMax { get; set; }
			public float StartX { get; set; }
			public float StartY { get; set; }
			public float StartZ { get; set; }
			public float EndX { get; set; }
			public float EndY { get; set; }
			public float EndZ { get; set; }

			public string TypeText
			{
				get { return Type == 0 ? "Position" : Type == 1 ? "Rotation" : "Other value (" + Type + ")"; }
				set { if (value == "Position") Type = 0; else if (value == "Rotation") Type = 1; }
			}

			public OffsetRow Clone() { return (OffsetRow)MemberwiseClone(); }
		}

		public class OffsetChunk
		{
			internal XfbinBinaryChunkItem Item; // null for entries added in this session
			public byte[] Header = new byte[0x50]; // +0x04..+0x53: the two names, kept byte for byte unless renamed
			public byte[] Tail = new byte[4];      // bytes after the rows
			public BindingList<OffsetRow> Rows = new BindingList<OffsetRow>();
			public string Animation = "";
			public string Opponent = "";
			public bool Renamed;                   // names changed in the editor: the chunk is renamed on save

			public string ChunkName { get { return Animation + "_" + Opponent; } }
		}

		private const int RowsStart = 0x58;
		private const int RowSize = 36;
		private const string ClipboardPrefix = "NSUNS4EvoToolbox.AnmOffsetEntry:";

		public bool FileOpen = false;
		public string FilePath = "";
		public List<OffsetChunk> Entries = new List<OffsetChunk>();
		private XfbinParserBackend backend;
		private readonly List<XfbinBinaryChunkItem> removedItems = new List<XfbinBinaryChunkItem>();
		private readonly BindingList<OffsetRow> emptyRows = new BindingList<OffsetRow>();

		public Tool_AnmOffsetEditor()
		{
			InitializeComponent();
			rowsGrid.AutoGenerateColumns = false;
			rowsGrid.DataSource = emptyRows;
			FormClosed += (s, e) => { if (backend != null) backend.Dispose(); };
			UpdateState();
		}

		// ---------------------------------------------------------------- chunk data

		private static void PutBigEndian(byte[] b, int at, int value)
		{
			b[at] = (byte)(value >> 24);
			b[at + 1] = (byte)(value >> 16);
			b[at + 2] = (byte)(value >> 8);
			b[at + 3] = (byte)value;
		}

		private static string ReadName(byte[] b, int at, int max)
		{
			int end = at;
			while (end < at + max && b[end] != 0) end++;
			return Encoding.ASCII.GetString(b, at, end - at);
		}

		// Reads one offset chunk; returns null when the data is not an animation offset entry.
		private static OffsetChunk ParseChunk(byte[] d)
		{
			if (d == null || d.Length < RowsStart + 4) return null;
			int size = (d[0] << 24) | (d[1] << 16) | (d[2] << 8) | d[3];
			if (size != d.Length - 4) return null;
			int count = BitConverter.ToInt32(d, 0x54);
			if (count < 0 || RowsStart + (long)count * RowSize > d.Length) return null;
			OffsetChunk c = new OffsetChunk();
			Array.Copy(d, 4, c.Header, 0, 0x50);
			c.Animation = ReadName(d, 0x04, 64);
			c.Opponent = ReadName(d, 0x44, 16);
			for (int r = 0; r < count; r++)
			{
				int at = RowsStart + r * RowSize;
				c.Rows.Add(new OffsetRow
				{
					Type = BitConverter.ToInt32(d, at),
					FrameMin = BitConverter.ToInt32(d, at + 4),
					FrameMax = BitConverter.ToInt32(d, at + 8),
					StartX = BitConverter.ToSingle(d, at + 12),
					StartY = BitConverter.ToSingle(d, at + 16),
					StartZ = BitConverter.ToSingle(d, at + 20),
					EndX = BitConverter.ToSingle(d, at + 24),
					EndY = BitConverter.ToSingle(d, at + 28),
					EndZ = BitConverter.ToSingle(d, at + 32)
				});
			}
			int tailAt = RowsStart + count * RowSize;
			c.Tail = new byte[d.Length - tailAt];
			Array.Copy(d, tailAt, c.Tail, 0, c.Tail.Length);
			return c;
		}

		private static byte[] BuildChunkData(OffsetChunk c)
		{
			byte[] d = new byte[RowsStart + c.Rows.Count * RowSize + c.Tail.Length];
			PutBigEndian(d, 0, d.Length - 4);
			Array.Copy(c.Header, 0, d, 4, 0x50);
			Array.Copy(BitConverter.GetBytes(c.Rows.Count), 0, d, 0x54, 4);
			for (int r = 0; r < c.Rows.Count; r++)
			{
				OffsetRow row = c.Rows[r];
				int at = RowsStart + r * RowSize;
				int[] ints = { row.Type, row.FrameMin, row.FrameMax };
				float[] floats = { row.StartX, row.StartY, row.StartZ, row.EndX, row.EndY, row.EndZ };
				for (int k = 0; k < 3; k++) Array.Copy(BitConverter.GetBytes(ints[k]), 0, d, at + k * 4, 4);
				for (int k = 0; k < 6; k++) Array.Copy(BitConverter.GetBytes(floats[k]), 0, d, at + 12 + k * 4, 4);
			}
			Array.Copy(c.Tail, 0, d, d.Length - c.Tail.Length, c.Tail.Length);
			return d;
		}

		// Writes the two names into the header (zero filled), as the game's files store them.
		private static void SetNames(OffsetChunk c, string animation, string opponent)
		{
			if (animation == c.Animation && opponent == c.Opponent) return;
			Array.Clear(c.Header, 0, 0x50);
			byte[] a = Encoding.ASCII.GetBytes(animation), o = Encoding.ASCII.GetBytes(opponent);
			Array.Copy(a, 0, c.Header, 0, Math.Min(a.Length, 63));
			Array.Copy(o, 0, c.Header, 0x40, Math.Min(o.Length, 15));
			c.Animation = animation;
			c.Opponent = opponent;
			c.Renamed = true;
		}

		// ---------------------------------------------------------------- file

		public void OpenFile(string basepath = "")
		{
			string path = basepath;
			if (path == "")
			{
				using (OpenFileDialog o = new OpenFileDialog { DefaultExt = ".xfbin", Filter = "Animation offsets (*_anmofs.xfbin)|*_anmofs.xfbin|All xfbin files (*.xfbin)|*.xfbin" })
				{
					string folder = Path.Combine(Main.datawin32Path ?? "", "spc");
					if (Directory.Exists(folder)) o.InitialDirectory = folder;
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			if (!File.Exists(path)) return;

			XfbinParserBackend opened = null;
			List<OffsetChunk> entries = new List<OffsetChunk>();
			try
			{
				opened = new XfbinParserBackend(path, true);
				foreach (XfbinBinaryChunkItem item in opened.GetBinaryChunks())
				{
					OffsetChunk c = ParseChunk(item.BinaryData);
					if (c == null) continue;
					c.Item = item;
					entries.Add(c);
				}
				if (entries.Count == 0) throw new InvalidDataException("No animation offsets were found in this file.");
			}
			catch (Exception ex)
			{
				if (opened != null) opened.Dispose();
				MessageBox.Show("This does not look like an _anmofs file.\n\n" + ex.Message, "Open failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (backend != null) backend.Dispose();
			backend = opened;
			removedItems.Clear();
			Entries = entries;
			FilePath = path;
			FileOpen = true;
			RefreshList(0);
			statusLabel.Text = "Opened " + Path.GetFileName(path) + ".";
		}

		private bool StructureChanged()
		{
			return removedItems.Count > 0 || Entries.Any(c => c.Item == null || c.Renamed);
		}

		private static string ChunkPathFor(OffsetChunk c, string template)
		{
			string folder = string.IsNullOrEmpty(template) ? "" : template.Substring(0, template.LastIndexOf('/') + 1);
			return folder + c.ChunkName + ".bin";
		}

		private void WriteTo(string outputPath)
		{
			if (!StructureChanged())
			{
				Dictionary<XfbinBinaryChunkItem, byte[]> edits = new Dictionary<XfbinBinaryChunkItem, byte[]>();
				foreach (OffsetChunk c in Entries)
				{
					byte[] data = BuildChunkData(c);
					if (!data.SequenceEqual(c.Item.BinaryData)) edits.Add(c.Item, data);
				}
				backend.SaveBinaryChunkEditsTo(outputPath, edits);
				return;
			}

			XfbinBinaryChunkItem template = Entries.Select(c => c.Item).Concat(removedItems).FirstOrDefault(i => i != null);
			using (XfbinParserBackend repack = backend.ForkOriginal())
			{
				var original = repack.GetBinaryChunks().ToDictionary(i => Tuple.Create(i.PageIndex, i.ChunkIndex));
				Func<XfbinBinaryChunkItem, XfbinBinaryChunkItem> mine = i => original[Tuple.Create(i.PageIndex, i.ChunkIndex)];
				foreach (XfbinBinaryChunkItem item in removedItems) repack.RemoveBinaryChunk(mine(item));
				List<XfbinBinaryChunkItem> ordered = new List<XfbinBinaryChunkItem>();
				foreach (OffsetChunk c in Entries)
				{
					byte[] data = BuildChunkData(c);
					if (c.Item == null)
					{
						ordered.Add(repack.AddBinaryChunkPage(c.ChunkName, ChunkPathFor(c, template != null ? template.ChunkPath : ""), data,
							template != null ? template.Version : 121, template != null ? template.VersionAttribute : 0));
						continue;
					}
					XfbinBinaryChunkItem item = mine(c.Item);
					repack.ReplaceChunkData(item, data);
					if (c.Renamed) repack.RenameBinaryChunk(item, c.ChunkName, ChunkPathFor(c, c.Item.ChunkPath));
					ordered.Add(item);
				}
				repack.ReorderBinaryChunkPages(ordered);
				repack.RepackTo(outputPath);
			}
		}

		private bool Save(string path, bool backup)
		{
			rowsGrid.EndEdit();
			string temp = path + ".tmp";
			try
			{
				WriteTo(temp);
				if (backup && File.Exists(path))
				{
					if (File.Exists(path + ".backup")) File.Delete(path + ".backup");
					File.Copy(path, path + ".backup");
				}
				if (File.Exists(path)) File.Delete(path);
				File.Move(temp, path);
			}
			catch (Exception ex)
			{
				if (File.Exists(temp)) File.Delete(temp);
				MessageBox.Show("Could not save the file.\n\n" + ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}
			// Reload so the next save starts from what is now on disk.
			int selected = entryList.SelectedIndex;
			OpenFile(path);
			if (selected >= 0 && selected < Entries.Count) entryList.SelectedIndex = selected;
			statusLabel.Text = "Saved " + Path.GetFileName(path) + ".";
			if (Visible) MessageBox.Show("File saved to " + path + ".");
			return true;
		}

		public void SaveFile()
		{
			if (FilePath == "") { SaveFileAs(); return; }
			Save(FilePath, true);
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
			Save(path, false);
		}

		public void CloseFile()
		{
			if (backend != null) backend.Dispose();
			backend = null;
			removedItems.Clear();
			FileOpen = false;
			FilePath = "";
			Entries = new List<OffsetChunk>();
			RefreshList(-1);
		}

		// ---------------------------------------------------------------- list

		private string EntryLabel(int i)
		{
			OffsetChunk c = Entries[i];
			return c.Animation + "   →   " + c.Opponent + "   (" + c.Rows.Count + (c.Rows.Count == 1 ? " row)" : " rows)");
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
			rowsGrid.Enabled = addRowButton.Enabled = animationBox.Enabled = opponentBox.Enabled = saveEntryButton.Enabled = selected;
			deleteButton.Enabled = copyButton.Enabled = selected;
			addButton.Enabled = pasteButton.Enabled = FileOpen;
			deleteRowButton.Enabled = selected && rowsGrid.Rows.Count > 0;
			countLabel.Text = FileOpen ? Entries.Count + " animation / opponent pairs" : "No file open";
			Text = "Animation Offset Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
		}

		private void entryList_SelectedIndexChanged(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			ShowEntry(i >= 0 && i < Entries.Count ? Entries[i] : null);
			UpdateState();
		}

		private void ShowEntry(OffsetChunk c)
		{
			rowsGrid.DataSource = c != null ? c.Rows : emptyRows;
			animationBox.Text = c != null ? c.Animation : "";
			opponentBox.Text = c != null ? c.Opponent : "";
		}

		private int FindPair(string animation, string opponent, OffsetChunk except)
		{
			return Entries.FindIndex(c => c != except && c.Animation == animation && c.Opponent == opponent);
		}

		private static bool PlainName(string s)
		{
			foreach (char ch in s) if (ch < 0x21 || ch > 0x7E || ch == '/' || ch == '\\' || ch == '*') return false;
			return s.Length > 0;
		}

		// ---------------------------------------------------------------- entries

		private void saveEntryButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			string animation = animationBox.Text.Trim(), opponent = opponentBox.Text.Trim();
			if (!PlainName(animation) || !PlainName(opponent))
			{
				MessageBox.Show("Use plain English letters, numbers and _ for the animation and opponent (no spaces).");
				return;
			}
			if (FindPair(animation, opponent, Entries[i]) >= 0)
			{
				MessageBox.Show("This file already has an entry for " + animation + " → " + opponent + ".");
				return;
			}
			SetNames(Entries[i], animation, opponent);
			entryList.Items[i] = EntryLabel(i);
			statusLabel.Text = "Entry saved. Save the file to keep it.";
		}

		private void addButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen) return;
			int i = entryList.SelectedIndex;
			string animation = i >= 0 ? Entries[i].Animation : Entries.Count > 0 ? Entries[0].Animation : "anm";
			string opponent = "new";
			for (int n = 2; FindPair(animation, opponent, null) >= 0; n++) opponent = "new" + n;
			OffsetChunk c = new OffsetChunk();
			SetNames(c, animation, opponent);
			c.Rows.Add(new OffsetRow());
			Entries.Insert(i + 1, c);
			RefreshList(i + 1);
			opponentBox.Focus();
			opponentBox.SelectAll();
			statusLabel.Text = "Entry added. Type the opponent's character code, then click Save entry.";
		}

		private void deleteButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			if (Entries.Count == 1) { MessageBox.Show("The file needs at least one entry."); return; }
			if (Entries[i].Item != null) removedItems.Add(Entries[i].Item);
			Entries.RemoveAt(i);
			RefreshList(Math.Min(i, Entries.Count - 1));
			statusLabel.Text = "Entry deleted. Save the file to keep the change.";
		}

		private void copyButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			rowsGrid.EndEdit();
			Clipboard.SetText(ClipboardPrefix + Convert.ToBase64String(BuildChunkData(Entries[i])));
			statusLabel.Text = "Copied " + Entries[i].Animation + " → " + Entries[i].Opponent + " to the clipboard.";
		}

		private void pasteButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen) return;
			string text = Clipboard.ContainsText() ? Clipboard.GetText() : "";
			OffsetChunk pasted = null;
			if (text.StartsWith(ClipboardPrefix, StringComparison.Ordinal))
			{
				try { pasted = ParseChunk(Convert.FromBase64String(text.Substring(ClipboardPrefix.Length))); }
				catch (FormatException) { pasted = null; }
			}
			if (pasted == null)
			{
				MessageBox.Show("No animation offset entry found on the clipboard.");
				return;
			}

			int existing = FindPair(pasted.Animation, pasted.Opponent, null);
			if (existing >= 0)
			{
				// Same animation and opponent: take the pasted rows, keep the existing chunk.
				Entries[existing].Rows = pasted.Rows;
				Entries[existing].Tail = pasted.Tail;
				RefreshList(existing);
				statusLabel.Text = "Pasted over " + pasted.Animation + " → " + pasted.Opponent + ". Save the file to keep it.";
				return;
			}
			int i = entryList.SelectedIndex;
			Entries.Insert(i + 1, pasted);
			RefreshList(i + 1);
			statusLabel.Text = "Pasted " + pasted.Animation + " → " + pasted.Opponent + " as a new entry. Save the file to keep it.";
		}

		// ---------------------------------------------------------------- rows

		private void rowsGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
		{
			if (rowsGrid.IsCurrentCellDirty && rowsGrid.CurrentCell is DataGridViewComboBoxCell) rowsGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
		}

		private void rowsGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0) statusLabel.Text = "Row changed. Save the file to keep it.";
		}

		private void rowsGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
		{
			statusLabel.Text = e.ColumnIndex == fromColumn.Index || e.ColumnIndex == toColumn.Index ? "Frames are whole numbers." : "Type a number, e.g. -65 or 2.5.";
			e.Cancel = true;
		}

		private void addRowButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0) return;
			BindingList<OffsetRow> rows = Entries[i].Rows;
			int at = rowsGrid.CurrentRow != null ? rowsGrid.CurrentRow.Index : rows.Count - 1;
			OffsetRow row = at >= 0 && at < rows.Count ? rows[at].Clone() : new OffsetRow();
			rows.Insert(at + 1, row);
			entryList.Items[i] = EntryLabel(i);
			rowsGrid.CurrentCell = rowsGrid.Rows[at + 1].Cells[fromColumn.Index];
			UpdateState();
			statusLabel.Text = "Row added. Save the file to keep it.";
		}

		private void deleteRowButton_Click(object sender, EventArgs e)
		{
			int i = entryList.SelectedIndex;
			if (i < 0 || rowsGrid.CurrentRow == null) return;
			Entries[i].Rows.RemoveAt(rowsGrid.CurrentRow.Index);
			entryList.Items[i] = EntryLabel(i);
			UpdateState();
			statusLabel.Text = "Row deleted. Save the file to keep the change.";
		}

		private void findButton_Click(object sender, EventArgs e)
		{
			string text = searchBox.Text.Trim();
			if (!FileOpen || text == "" || Entries.Count == 0) return;
			for (int k = 1; k <= Entries.Count; k++)
			{
				int i = (entryList.SelectedIndex + k) % Entries.Count;
				if (Entries[i].Animation.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || Entries[i].Opponent.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					entryList.SelectedIndex = i;
					return;
				}
			}
			statusLabel.Text = "Nothing matches \"" + text + "\".";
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
