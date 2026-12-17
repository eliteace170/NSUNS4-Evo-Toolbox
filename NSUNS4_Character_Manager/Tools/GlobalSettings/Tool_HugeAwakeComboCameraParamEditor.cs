using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for hugeAwakeComboCameraParam.xfbin (data/spc/WIN64): the combo camera for huge awakening characters.
	//
	// Read by sub_140525E04 into a map keyed by characode ID; used by ccCameraOperatorDuelComboHugeAwake
	// (Activated / Ctrl) in the Storm 4 executable. Entry layout (44 bytes, little endian):
	//   +0x00 s32  characode ID
	//   +0x04 f32  x5  camera when this character performs the combo
	//   +0x18 f32  x5  camera when this character is hit by the combo
	// Each camera: distance from the attacker, camera height, look-at height, angle (degrees), field of view.
	// The attacker's entry is used when the attacker is in huge awakening, otherwise the defender's.
	public partial class Tool_HugeAwakeComboCameraParamEditor : Form
	{
		public class CameraEntry
		{
			public int CharacterId;
			public float[] Values = new float[10];

			public CameraEntry Clone()
			{
				CameraEntry e = (CameraEntry)MemberwiseClone();
				e.Values = (float[])Values.Clone();
				return e;
			}
		}

		private const int EntrySize = 44;
		private const int FormatVersion = 1001;

		public bool FileOpen = false;
		public string FilePath = "";
		public List<CameraEntry> Entries = new List<CameraEntry>();
		private byte[] fileBytes = new byte[0];
		private int dataStart;
		private NumericUpDown[] valueBoxes;
		private readonly decimal[] shownValues = new decimal[10];
		private readonly List<string> characodeNames = new List<string>();

		public Tool_HugeAwakeComboCameraParamEditor()
		{
			InitializeComponent();
			valueBoxes = new[] { attackDistanceBox, attackHeightBox, attackLookAtBox, attackAngleBox, attackFovBox,
				hitDistanceBox, hitHeightBox, hitLookAtBox, hitAngleBox, hitFovBox };
			UpdateState();
		}

		private void Tool_HugeAwakeComboCameraParamEditor_Load(object sender, EventArgs e)
		{
			LoadCharacterNames();
			if (File.Exists(Main.hugeAwakeComboCameraParamPath)) OpenFile(Main.hugeAwakeComboCameraParamPath);
		}

		// Characode ID n is entry n-1 of characode.bin.xfbin.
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
		}

		private string CharacterText(int id)
		{
			return id >= 1 && id <= characodeNames.Count ? characodeNames[id - 1] + "   (" + id + ")" : "ID " + id;
		}

		// ---------------------------------------------------------------- file

		public void OpenFile(string basepath = "")
		{
			string path = basepath;
			if (path == "")
			{
				using (OpenFileDialog o = new OpenFileDialog { DefaultExt = ".xfbin", Filter = "hugeAwakeComboCameraParam (*.xfbin)|*.xfbin" })
				{
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			if (!File.Exists(path)) return;

			byte[] bytes = File.ReadAllBytes(path);
			List<CameraEntry> entries = new List<CameraEntry>();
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
					CameraEntry e = new CameraEntry { CharacterId = BitConverter.ToInt32(bytes, o) };
					for (int v = 0; v < 10; v++) e.Values[v] = BitConverter.ToSingle(bytes, o + 4 + v * 4);
					entries.Add(e);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("This does not look like a hugeAwakeComboCameraParam file.\n\n" + ex.Message, "Open failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
				for (int v = 0; v < 10; v++) Array.Copy(BitConverter.GetBytes(Entries[i].Values[v]), 0, result, o + 4 + v * 4, 4);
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
			Entries = new List<CameraEntry>();
			RefreshList(-1);
		}

		// ---------------------------------------------------------------- list

		private void RefreshList(int select)
		{
			entryList.BeginUpdate();
			entryList.Items.Clear();
			foreach (CameraEntry e in Entries) entryList.Items.Add(CharacterText(e.CharacterId));
			entryList.EndUpdate();
			if (select >= 0 && select < Entries.Count) entryList.SelectedIndex = select;
			UpdateState();
		}

		private void UpdateState()
		{
			bool selected = FileOpen && entryList.SelectedIndex != -1;
			characterPanel.Enabled = cameraPanel.Enabled = saveEntryButton.Enabled = deleteButton.Enabled = selected;
			addButton.Enabled = FileOpen;
			countLabel.Text = FileOpen ? Entries.Count + " characters" : "No file open";
			Text = "Huge Awakening Combo Camera Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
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
			int id = (int)characterBox.Value;
			characterNameLabel.Text = id >= 1 && id <= characodeNames.Count ? characodeNames[id - 1] : "Not in characode.bin.xfbin";
		}

		private void ShowEntry(CameraEntry e)
		{
			characterBox.Value = Math.Max(characterBox.Minimum, Math.Min(characterBox.Maximum, e.CharacterId));
			characterBox_ValueChanged(null, EventArgs.Empty);
			for (int v = 0; v < 10; v++)
			{
				NumericUpDown box = valueBoxes[v];
				decimal d = float.IsNaN(e.Values[v]) || float.IsInfinity(e.Values[v]) ? 0 : (decimal)e.Values[v];
				box.Value = Math.Max(box.Minimum, Math.Min(box.Maximum, Math.Round(d, box.DecimalPlaces)));
				shownValues[v] = box.Value;
			}
		}

		// A number box left as shown keeps the original value bit for bit.
		private void ReadFields(CameraEntry target)
		{
			target.CharacterId = (int)characterBox.Value;
			for (int v = 0; v < 10; v++)
				if (valueBoxes[v].Value != shownValues[v]) target.Values[v] = (float)valueBoxes[v].Value;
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
			ReadFields(Entries[i]);
			ShowEntry(Entries[i]);
			entryList.Items[i] = CharacterText(Entries[i].CharacterId);
			statusLabel.Text = DuplicateId(Entries[i].CharacterId, i) ? "Entry saved, but this character already has another entry. The game keeps only one." : "Entry saved. Save the file to keep it.";
		}

		private void addButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen) return;
			CameraEntry entry = entryList.SelectedIndex >= 0 ? Entries[entryList.SelectedIndex].Clone() : new CameraEntry { CharacterId = 1 };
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
