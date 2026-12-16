using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Editor for characterSelectParam.xfbin: roster slots plus each slot's
	// select-screen model positions, rotations and lighting (42 floats).
	public partial class Tool_CharacterSelectParamEditor : Form
	{
		public bool FileOpen = false;
		public byte[] fileBytes = new byte[] { };
		public string FilePath = "";
		public int EntryCount = 0;

		public List<string> CharacterList = new List<string>();
		public List<int> PageList = new List<int>();
		public List<int> PositionList = new List<int>();
		public List<int> CostumeList = new List<int>();
		public List<string> ChaList = new List<string>();
		public List<string> AccessoryList = new List<string>();
		public List<string> NewIdList = new List<string>();
		// Per slot: 42 floats (positions, rotations, lighting), 168 bytes.
		public List<byte[]> GibberishBytes = new List<byte[]>();

		private const int ModelValueCount = 42;
		// The six grid rows (P1/P2 x Not selected/Selected/VS loading), bound to modelGrid.
		private readonly BindingList<ModelRow> modelRows = new BindingList<ModelRow>();

		public Tool_CharacterSelectParamEditor()
		{
			InitializeComponent();
			string[] states = { "Not selected", "Selected", "VS loading" };
			for (int row = 0; row < 6; row++) modelRows.Add(new ModelRow("P" + (row % 2 + 1) + "  " + states[row / 2], row / 2, row % 2));
			modelRows.AllowNew = modelRows.AllowRemove = false;
			modelGrid.AutoGenerateColumns = false;
			modelGrid.DataSource = modelRows;
			UpdateState();
		}

		public static int SearchSlotIndex(List<int> PageList, List<int> PositionList, List<int> CostumeList, int Page, int Pos, int Costume, int Count)
		{
			int value = 0;
			for (int x=0;x<Count; x++)
            {
				if(PageList[x]==Page)
                {
					for (int y=x; y< Count; y++)
                    {
						if (PageList[y] == Page && PositionList[y]==Pos)
                        {
							for (int z= y; z<Count; z++)
                            {
								if (PageList[z] == Page && PositionList[z] == Pos && CostumeList[z]==Costume)
                                {
									return z;
                                }
								else
								{
									value = -1;
								}
							}
							return value;
						}
						else
						{
							value = -1;
						}
					}
					return value;
				}
                else
                {
					value = -1;
				}
			}
			return value;
		}
		public void NewFile()
		{
			FilePath = "";
			FileOpen = true;
			fileBytes = new byte[] { };
			EntryCount = 0;
			CharacterList = new List<string>();
			PageList = new List<int>();
			PositionList = new List<int>();
			CostumeList = new List<int>();
			ChaList = new List<string>();
			AccessoryList = new List<string>();
			NewIdList = new List<string>();
			GibberishBytes = new List<byte[]>();
			ListBox1.ClearSelected();
			ListBox1.Items.Clear();
			t_accs.Clear();
			t_charid.Clear();
			t_chaid.Clear();
			t_unkid.Clear();
			t_costid.Value = 0m;
			t_positionroster.Value = 0m;
			t_rosterpage.Value = 0m;
			ShowModelValues(new byte[ModelValueCount * 4]);
			UpdateState();
		}

		public void OpenFile(string basepath = "")
		{
			NewFile();
			FileOpen = false;
			OpenFileDialog o = new OpenFileDialog();
			o.DefaultExt = "xfbin";
			o.Filter = "characterSelectParam (*.xfbin)|*.xfbin";
			if (basepath != "") o.FileName = basepath;
			else o.ShowDialog();

			if (o.FileName != "" && File.Exists(o.FileName))
			{
				FilePath = o.FileName;
				FileOpen = true;
				byte[] FileBytes = File.ReadAllBytes(FilePath);
				fileBytes = FileBytes;
				EntryCount = BitConverter.ToInt16(Main.b_ReadByteArray(FileBytes, 308, 4), 0);
				ListBox1.BeginUpdate();
				for (int x = 0; x < EntryCount; x++)
				{
					int NamePointer2 = Main.b_byteArrayToInt(Main.b_ReadByteArray(FileBytes, 0x140 + 0xD8 * x, 4));
					string Name = Main.b_ReadString(FileBytes, NamePointer2 + 0xD8 * x + 320);
					int PageCount = Main.b_byteArrayToInt(Main.b_ReadByteArray(FileBytes, 0x140 + 0xD8 * x + 8, 4));
					int Position = Main.b_byteArrayToInt(Main.b_ReadByteArray(FileBytes, 0x140 + 0xD8 * x + 12, 4));
					int CostumeID = Main.b_byteArrayToInt(Main.b_ReadByteArray(FileBytes, 0x140 + 0xD8 * x + 16, 4));
					int ChaPointer = Main.b_byteArrayToInt(Main.b_ReadByteArray(FileBytes, 0x140 + 0xD8 * x + 24, 4));
					string Cha = Main.b_ReadString(FileBytes, ChaPointer + 0xD8 * x + 0x140 + 24);
					NamePointer2 = Main.b_byteArrayToInt(Main.b_ReadByteArray(FileBytes, 0x140 + 0xD8 * x + 32, 4));
					string Accessory = Main.b_ReadString(FileBytes, NamePointer2 + 0x20 + 0x140 + 0xD8 * x);
					NamePointer2 = Main.b_byteArrayToInt(Main.b_ReadByteArray(FileBytes, 0x140 + 0xD8 * x + 40, 4));
					string NewId = Main.b_ReadString(FileBytes, NamePointer2 + 0x28 + 0x140 + 0xD8 * x);
					byte[] gib = Main.b_ReadByteArray(FileBytes, 0x140 + 0xD8 * x + 48, 168);
					CharacterList.Add(Name);
					PageList.Add(PageCount);
					PositionList.Add(Position);
					CostumeList.Add(CostumeID);
					ChaList.Add(Cha);
					AccessoryList.Add(Accessory);
					NewIdList.Add(NewId);
					GibberishBytes.Add(gib);
					ListBox1.Items.Add(SlotLabel(x));
				}
				ListBox1.EndUpdate();
				if (EntryCount > 0) ListBox1.SelectedIndex = 0;
			}
			UpdateState();
		}

		private string SlotLabel(int x)
		{
			return "Page " + PageList[x] + "  Pos " + PositionList[x] + "  Costume " + CostumeList[x] + "   " + CharacterList[x];
		}

        // Zero bytes to add after a string: pads to `size`, but always leaves at least one zero so the string ends.
        private static int StringPadding(string value, int size)
        {
            return Math.Max(size, value.Length + 1) - value.Length;
        }

        public byte[] ConvertToFile()
        {
            byte[] actual = new byte[] { };

            int fileStart = XfbinParser.GetFileSectionIndex(fileBytes) + 0x28;
            actual = Main.b_AddBytes(actual, fileBytes, 0, 0, fileStart + 0x10);
            actual = Main.b_AddBytes(actual, new byte[0xD8 * EntryCount]);

            for(int x = 0; x < EntryCount; x++)
            {
                int entryIndex = fileStart + 0x10 + (x * 0xD8);
                actual = Main.b_ReplaceBytes(actual, BitConverter.GetBytes(actual.Length - entryIndex), entryIndex);
                actual = Main.b_AddString(actual, CharacterList[x]);
                actual = Main.b_AddBytes(actual, new byte[StringPadding(CharacterList[x], 0x8)]);
                
                if(ChaList[x] != "")
                {
                    int entryChaIndex = entryIndex + 0x18;
                    actual = Main.b_ReplaceBytes(actual, BitConverter.GetBytes(actual.Length - entryChaIndex), entryChaIndex);
                    actual = Main.b_AddString(actual, ChaList[x]);
                    actual = Main.b_AddBytes(actual, new byte[StringPadding(ChaList[x], 0x10)]);
                }

                if(AccessoryList[x] != "")
                {
                    int entryAccIndex = entryIndex + 0x20;
                    actual = Main.b_ReplaceBytes(actual, BitConverter.GetBytes(actual.Length - entryAccIndex), entryAccIndex);
                    actual = Main.b_AddString(actual, AccessoryList[x]);
                    actual = Main.b_AddBytes(actual, new byte[StringPadding(AccessoryList[x], 0x10)]);
                }

                if(NewIdList[x] != "")
                {
                    int entryIdIndex = entryIndex + 0x28;
                    actual = Main.b_ReplaceBytes(actual, BitConverter.GetBytes(actual.Length - entryIdIndex), entryIdIndex);
                    actual = Main.b_AddString(actual, NewIdList[x]);
                    actual = Main.b_AddBytes(actual, new byte[StringPadding(NewIdList[x], 0x8)]);
                }

                actual = Main.b_ReplaceBytes(actual, BitConverter.GetBytes(PageList[x]), entryIndex + 8);
                actual = Main.b_ReplaceBytes(actual, BitConverter.GetBytes(PositionList[x]), entryIndex + 12);
                actual = Main.b_ReplaceBytes(actual, BitConverter.GetBytes(CostumeList[x]), entryIndex + 16);

                // Model positions, rotations and lighting (42 floats)
                actual = Main.b_ReplaceBytes(actual, GibberishBytes[x], entryIndex + 48);
            }

            int totalSize = actual.Length - fileStart;

            // Add EOF
            actual = Main.b_AddBytes(actual, new byte[] { 0x00, 0x00, 0x00, 0x08, 0x00, 0x00, 0x00, 0x02, 0x00, 0x79, 0x18, 0x00, 0x00, 0x00, 0x00, 0x04, 0x00, 0x00, 0x00, 0x00 });

            // Fix sizes
            actual = Main.b_ReplaceBytes(actual, BitConverter.GetBytes((short)(EntryCount)), fileStart + 0x2C - 0x28);
            actual = Main.b_ReplaceBytes(actual, BitConverter.GetBytes(totalSize), fileStart + 0x24 - 0x28, 1);
            actual = Main.b_ReplaceBytes(actual, BitConverter.GetBytes(totalSize + 4), fileStart + 0x18 - 0x28, 1);

            return actual;
        }

		public void SaveFile()
		{
			if (FilePath != "")
			{
				if (File.Exists(FilePath + ".backup"))
				{
					File.Delete(FilePath + ".backup");
				}
				File.Copy(FilePath, FilePath + ".backup");
				File.WriteAllBytes(FilePath, ConvertToFile());
				if(this.Visible) MessageBox.Show("File saved to " + FilePath + ".");
			}
			else
			{
				SaveFileAs();
			}
		}

		public void CloseFile()
		{
			NewFile();
			FileOpen = false;
		}

		public void SaveFileAs(string basepath = "")
		{
			SaveFileDialog s = new SaveFileDialog();
			{
				s.DefaultExt = ".xfbin";
				s.Filter = "*.xfbin|*.xfbin";
			}
			if (basepath != "")
				s.FileName = basepath;
			else
				s.ShowDialog();
			if (!(s.FileName != ""))
			{
				return;
			}
			if (s.FileName == FilePath)
			{
				if (File.Exists(FilePath + ".backup"))
				{
					File.Delete(FilePath + ".backup");
				}
				File.Copy(FilePath, FilePath + ".backup");
			}
			else
			{
				FilePath = s.FileName;
			}
			File.WriteAllBytes(FilePath, ConvertToFile());
			if (basepath == "")
				MessageBox.Show("File saved to " + FilePath + ".");
		}

		// Adds a slot built from the fields on screen (the selected slot's values,
		// plus any unsaved edits), including its model positions.
		public void AddEntry()
		{
			byte[] baseModel = ListBox1.SelectedIndex != -1 ? GibberishBytes[ListBox1.SelectedIndex] : new byte[ModelValueCount * 4];
			CharacterList.Add(t_charid.Text);
			PageList.Add((int)t_rosterpage.Value);
			PositionList.Add((int)t_positionroster.Value);
			CostumeList.Add((int)t_costid.Value);
			ChaList.Add(t_chaid.Text);
			AccessoryList.Add(t_accs.Text);
			NewIdList.Add(t_unkid.Text);
			GibberishBytes.Add(ReadModelValues(baseModel));
			EntryCount++;
			ListBox1.Items.Add(SlotLabel(EntryCount - 1));
			ListBox1.SelectedIndex = EntryCount - 1;
			statusLabel.Text = "Slot added. Save the file to keep it.";
			UpdateState();
		}

		public void RemoveEntry(int Index)
		{
			if (Index == -1) return;
			CharacterList.RemoveAt(Index);
			PageList.RemoveAt(Index);
			PositionList.RemoveAt(Index);
			CostumeList.RemoveAt(Index);
			ChaList.RemoveAt(Index);
			AccessoryList.RemoveAt(Index);
			NewIdList.RemoveAt(Index);
			GibberishBytes.RemoveAt(Index);
			ListBox1.Items.RemoveAt(Index);
			EntryCount--;
			if (EntryCount > 0) ListBox1.SelectedIndex = Math.Min(Index, EntryCount - 1);
			statusLabel.Text = "Slot deleted. Save the file to keep the change.";
			UpdateState();
		}

		public void EditEntry(int x)
		{
			if (x == -1) return;
			CharacterList[x] = t_charid.Text;
			PageList[x] = (int)t_rosterpage.Value;
			PositionList[x] = (int)t_positionroster.Value;
			CostumeList[x] = (int)t_costid.Value;
			ChaList[x] = t_chaid.Text;
			AccessoryList[x] = t_accs.Text;
			NewIdList[x] = t_unkid.Text;
			GibberishBytes[x] = ReadModelValues(GibberishBytes[x]);
			ShowModelValues(GibberishBytes[x]);
			ListBox1.Items[x] = SlotLabel(x);
			statusLabel.Text = "Slot saved. Save the file to keep it.";
		}

		// Shows a slot's 42 floats in the grid with one repaint. The rows hold the
		// exact floats, so a value the user does not edit is written back unchanged.
		private void ShowModelValues(byte[] data)
		{
			foreach (ModelRow row in modelRows) row.Load(data);
			modelRows.ResetBindings();
		}

		// Returns `original` with every edited grid value written over it.
		private byte[] ReadModelValues(byte[] original)
		{
			modelGrid.EndEdit();
			byte[] result = (byte[])original.Clone();
			foreach (ModelRow row in modelRows) row.Store(original, result);
			return result;
		}

		private void modelGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
		{
			statusLabel.Text = "Enter a number, e.g. -78.88.";
			e.Cancel = true;
		}

		private void UpdateState()
		{
			bool selected = FileOpen && ListBox1.SelectedIndex != -1;
			slotPanel.Enabled = modelGrid.Enabled = FileOpen;
			saveSlotButton.Enabled = deleteSlotButton.Enabled = selected;
			addSlotButton.Enabled = FileOpen;
			countLabel.Text = FileOpen ? EntryCount + " slots" : "No file open";
			Text = "Character Select Param Editor" + (FilePath != "" ? " - " + Path.GetFileName(FilePath) : "");
			if (!FileOpen) statusLabel.Text = "Open characterSelectParam.xfbin to begin.";
		}

		private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			int x = ListBox1.SelectedIndex;
			if (x > -1 && x < CharacterList.Count)
			{
				t_charid.Text = CharacterList[x];
				t_rosterpage.Value = Math.Max(t_rosterpage.Minimum, Math.Min(t_rosterpage.Maximum, PageList[x]));
				t_positionroster.Value = Math.Max(t_positionroster.Minimum, Math.Min(t_positionroster.Maximum, PositionList[x]));
				t_costid.Value = Math.Max(t_costid.Minimum, Math.Min(t_costid.Maximum, CostumeList[x]));
				t_chaid.Text = ChaList[x];
				t_accs.Text = AccessoryList[x];
				t_unkid.Text = NewIdList[x];
				ShowModelValues(GibberishBytes[x]);
			}
			UpdateState();
		}

		private bool ConfirmIfOpen(string question)
		{
			return !FileOpen || MessageBox.Show(question, "", MessageBoxButtons.OKCancel) == DialogResult.OK;
		}

		private void openToolStripMenuItem_Click(object sender, EventArgs e) { if (ConfirmIfOpen("Open another file? Unsaved changes are lost.")) OpenFile(); }
		private void newToolStripMenuItem_Click(object sender, EventArgs e) { if (ConfirmIfOpen("Create a new file? Unsaved changes are lost.")) NewFile(); }
		private void saveToolStripMenuItem_Click(object sender, EventArgs e) { if (FileOpen) SaveFile(); else MessageBox.Show("No file loaded..."); }
		private void saveAsToolStripMenuItem_Click(object sender, EventArgs e) { if (FileOpen) SaveFileAs(); else MessageBox.Show("No file loaded..."); }
		private void closeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (FileOpen && ConfirmIfOpen("Close this file? Unsaved changes are lost.")) { CloseFile(); UpdateState(); }
		}
		// Sorts slots by page, then position, then costume. Slots with the same
		// page, position and costume keep their current order.
		private void sortToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (!FileOpen || EntryCount < 2) return;
			int selected = ListBox1.SelectedIndex;
			List<int> order = new List<int>();
			for (int i = 0; i < EntryCount; i++) order.Add(i);
			order = order.OrderBy(i => PageList[i]).ThenBy(i => PositionList[i]).ThenBy(i => CostumeList[i]).ToList();
			CharacterList = order.Select(i => CharacterList[i]).ToList();
			PageList = order.Select(i => PageList[i]).ToList();
			PositionList = order.Select(i => PositionList[i]).ToList();
			CostumeList = order.Select(i => CostumeList[i]).ToList();
			ChaList = order.Select(i => ChaList[i]).ToList();
			AccessoryList = order.Select(i => AccessoryList[i]).ToList();
			NewIdList = order.Select(i => NewIdList[i]).ToList();
			GibberishBytes = order.Select(i => GibberishBytes[i]).ToList();
			ListBox1.BeginUpdate();
			ListBox1.Items.Clear();
			for (int i = 0; i < EntryCount; i++) ListBox1.Items.Add(SlotLabel(i));
			ListBox1.EndUpdate();
			ListBox1.SelectedIndex = selected < 0 ? 0 : order.IndexOf(selected);
			statusLabel.Text = "Sorted by page, position and costume. Save the file to keep the order.";
		}

		private void saveSlotButton_Click(object sender, EventArgs e) { EditEntry(ListBox1.SelectedIndex); }
		private void addSlotButton_Click(object sender, EventArgs e) { if (FileOpen) AddEntry(); }
		private void deleteSlotButton_Click(object sender, EventArgs e) { RemoveEntry(ListBox1.SelectedIndex); }

		private void searchButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen || Search_TB.Text == "") return;
			int found = Main.SearchStringIndex(CharacterList, Search_TB.Text, EntryCount, ListBox1.SelectedIndex);
			if (found == -1) found = Main.SearchStringIndex(CharacterList, Search_TB.Text, EntryCount, -1);
			if (found != -1) ListBox1.SelectedIndex = found;
			else statusLabel.Text = "No slot with \"" + Search_TB.Text + "\" in its character ID.";
		}

		private void Search_TB_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			searchButton_Click(sender, e);
		}

		private void findSlotButton_Click(object sender, EventArgs e)
		{
			if (!FileOpen) return;
			int found = SearchSlotIndex(PageList, PositionList, CostumeList, (int)Page_cb.Value, (int)Pos_cb.Value, (int)costume_cb.Value, EntryCount);
			if (found != -1) ListBox1.SelectedIndex = found;
			else statusLabel.Text = "No slot at page " + Page_cb.Value + ", position " + Pos_cb.Value + ", costume " + costume_cb.Value + ".";
		}

		private void Tool_CharacterSelectParamEditor_Load(object sender, EventArgs e)
		{
			if (File.Exists(Main.cspPath)) OpenFile(Main.cspPath);
		}

        private void rowHead1_Click(object sender, EventArgs e)
        {

        }

        private void countLabel_Click(object sender, EventArgs e)
        {

        }
    }

	// One row of the select screen model grid: one player in one screen state.
	public class ModelRow
	{
		// File order of the 42 values: X/Y/Z per state and player (0-17),
		// rotation per state and player (18-23), lights A/B/C per state and player (24-41).
		private readonly int[] index = new int[7];
		private readonly float[] values = new float[7];

		public ModelRow(string model, int state, int player)
		{
			Model = model;
			for (int axis = 0; axis < 3; axis++) index[axis] = state * 6 + player * 3 + axis;
			index[3] = 18 + state * 2 + player;
			for (int light = 0; light < 3; light++) index[4 + light] = 24 + state * 6 + player * 3 + light;
		}

		public string Model { get; }
		public float X { get { return values[0]; } set { values[0] = value; } }
		public float Y { get { return values[1]; } set { values[1] = value; } }
		public float Z { get { return values[2]; } set { values[2] = value; } }
		public float Rotation { get { return values[3]; } set { values[3] = value; } }
		public float LightA { get { return values[4]; } set { values[4] = value; } }
		public float LightB { get { return values[5]; } set { values[5] = value; } }
		public float LightC { get { return values[6]; } set { values[6] = value; } }

		public void Load(byte[] data)
		{
			for (int i = 0; i < 7; i++) values[i] = BitConverter.ToSingle(data, index[i] * 4);
		}

		// Writes only values that differ from `original`, so untouched bits stay exact.
		public void Store(byte[] original, byte[] result)
		{
			for (int i = 0; i < 7; i++)
			{
				if (values[i] == BitConverter.ToSingle(original, index[i] * 4)) continue;
				Array.Copy(BitConverter.GetBytes(values[i]), 0, result, index[i] * 4, 4);
			}
		}
	}
}
