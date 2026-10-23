using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Tools
{
    public partial class Tool_appearenceAnmEditor : Form
    {
		public bool FileOpen = false;
		public string FilePath = "";
		public byte[] FileBytes;
		public List<byte[]> CharacodeList = new List<byte[]>();
		public List<string> MeshList = new List<string>();
		public List<List<bool>> SlotList = new List<List<bool>>();
		public List<bool> OneSlotList = new List<bool>();
		public List<bool> TypeSectionList = new List<bool>();
		public List<bool> EnableDisableList = new List<bool>();
		public List<bool> NormalStateList = new List<bool>();
 		public List<byte> AwakeningStateList = new List<byte>();
		[Flags]
		private enum AwakeningStateFlags : byte
		{
			None = 0,
			Base = 0x01,                  // Bit 0
			Awake = 0x02,                 // Bit 1
			InstantAwakening = 0x04       // Bit 2
		}
		private const byte AWAKENING_STATE_KNOWN_MASK = (byte)(AwakeningStateFlags.Base | AwakeningStateFlags.Awake | AwakeningStateFlags.InstantAwakening);
		public List<bool> ReverseSectionList = new List<bool>();
		public List<bool> EnableDisableCutNCList = new List<bool>();
		public List<bool> EnableDisableUltList = new List<bool>();
		public List<bool> EnableDisableWinList = new List<bool>();
		public List<bool> EnableDisableArmorBreakList = new List<bool>();
		public List<int> TimingAwakeList = new List<int>();
		public List<float> TransparenceList = new List<float>();
		public List<int> SpSkillIndexList = new List<int>();
		public List<int> PairSpSkillIndexList = new List<int>();
		public List<int> DisableEyeLightList = new List<int>();
		public List<bool> OverrideBoneOpacityList = new List<bool>();
		public List<float> BoneOpacityList = new List<float>();
		public List<int> Reserved04List = new List<int>();
		public int EntryCount = 0;
		private bool isUpdatingSelection = false;
		private readonly List<int> visibleEntryIndices = new List<int>();
		private int? searchCharacode;

		public Tool_appearenceAnmEditor()
        {
            InitializeComponent();
			sortToolStripButton.Enabled = false;
        }

		private string BuildListItem(int index)
		{
			return "Characode: " + Main.b_byteArrayToInt(CharacodeList[index]).ToString("X4")
				+ ", Target: " + MeshList[index]
				+ (TypeSectionList[index] ? ", Material blend" : "")
				+ (OverrideBoneOpacityList[index] ? ", Bone opacity" : "");
		}

		private int SelectedEntryIndex
		{
			get
			{
				int row = listBox1.SelectedIndex;
				return row >= 0 && row < visibleEntryIndices.Count ? visibleEntryIndices[row] : -1;
			}
		}

		private void RefreshEntryList(int selectedIndex = -1)
		{
			listBox1.BeginUpdate();
			try
			{
				listBox1.Items.Clear();
				visibleEntryIndices.Clear();
				sortToolStripButton.Enabled = FileOpen && EntryCount > 0;
				for (int x = 0; x < EntryCount; x++)
				{
					if (searchCharacode.HasValue && Main.b_byteArrayToInt(CharacodeList[x]) != searchCharacode.Value)
						continue;
					visibleEntryIndices.Add(x);
					listBox1.Items.Add(BuildListItem(x));
				}
				int row = visibleEntryIndices.IndexOf(selectedIndex);
				listBox1.SelectedIndex = row >= 0 ? row : (visibleEntryIndices.Count > 0 ? 0 : -1);
			}
			finally
			{
				listBox1.EndUpdate();
			}
		}

		private void ReorderList<T>(List<T> list, List<int> order)
		{
			List<T> reordered = new List<T>(order.Count);
			for (int i = 0; i < order.Count; i++)
			{
				reordered.Add(list[order[i]]);
			}

			list.Clear();
			list.AddRange(reordered);
		}

		private void SortEntriesByCharacode()
		{
			if (!FileOpen || EntryCount <= 1)
			{
				return;
			}

			int selectedIndex = SelectedEntryIndex;
			List<int> order = new List<int>();
			for (int i = 0; i < EntryCount; i++)
			{
				order.Add(i);
			}

			order.Sort((left, right) =>
			{
				int leftCode = Main.b_byteArrayToInt(CharacodeList[left]);
				int rightCode = Main.b_byteArrayToInt(CharacodeList[right]);
				int comparison = leftCode.CompareTo(rightCode);
				// Entries for the same character execute in file order.
				return comparison != 0 ? comparison : left.CompareTo(right);
			});

			int newSelectedIndex = selectedIndex >= 0 ? order.IndexOf(selectedIndex) : -1;

			ReorderList(CharacodeList, order);
			ReorderList(MeshList, order);
			ReorderList(SlotList, order);
			ReorderList(TypeSectionList, order);
			ReorderList(EnableDisableList, order);
			ReorderList(NormalStateList, order);
			ReorderList(AwakeningStateList, order);
			ReorderList(ReverseSectionList, order);
			ReorderList(EnableDisableCutNCList, order);
			ReorderList(EnableDisableUltList, order);
			ReorderList(EnableDisableWinList, order);
			ReorderList(EnableDisableArmorBreakList, order);
			ReorderList(TimingAwakeList, order);
			ReorderList(TransparenceList, order);
			ReorderList(SpSkillIndexList, order);
			ReorderList(PairSpSkillIndexList, order);
			ReorderList(DisableEyeLightList, order);
			ReorderList(OverrideBoneOpacityList, order);
			ReorderList(BoneOpacityList, order);
			ReorderList(Reserved04List, order);

			RefreshEntryList(newSelectedIndex);
		}

		public void CloseFile()
		{
			ClearFile();
			FileOpen = false;
			FilePath = "";
		}
		public void ClearFile()
		{
			FileBytes = new byte[0];
			CharacodeList = new List<byte[]>();
			MeshList = new List<string>();
			SlotList = new List<List<bool>>();
			OneSlotList = new List<bool>();
			TypeSectionList = new List<bool>();
			EnableDisableList = new List<bool>();
			NormalStateList = new List<bool>();
			AwakeningStateList = new List<byte>();
			ReverseSectionList = new List<bool>();
			EnableDisableCutNCList = new List<bool>();
			EnableDisableUltList = new List<bool>();
			EnableDisableWinList = new List<bool>();
			EnableDisableArmorBreakList = new List<bool>();
			TimingAwakeList = new List<int>();
			TransparenceList = new List<float>();
			SpSkillIndexList = new List<int>();
			PairSpSkillIndexList = new List<int>();
			DisableEyeLightList = new List<int>();
			OverrideBoneOpacityList = new List<bool>();
			BoneOpacityList = new List<float>();
			Reserved04List = new List<int>();
			isUpdatingSelection = false;
			EntryCount = 0;
			searchCharacode = null;
			listBox1.Items.Clear();
			visibleEntryIndices.Clear();
		}

		private bool HasValidEntryIndex(int index)
		{
			return FileOpen && index >= 0 && index < EntryCount;
		}

		private bool TryReadAppearanceValues(out float materialBlendRate, out float boneOpacity)
		{
			if (!float.TryParse(Transparence_v.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out materialBlendRate))
			{
				boneOpacity = 0;
				MessageBox.Show("Enter a valid material blend amount (use a decimal point or scientific notation).");
				Transparence_v.Focus();
				return false;
			}
			if (!float.TryParse(BoneOpacity_v.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out boneOpacity))
			{
				MessageBox.Show("Enter a valid bone opacity (use a decimal point or scientific notation).");
				BoneOpacity_v.Focus();
				return false;
			}
			return true;
		}

		private bool SaveEntryFromUi(int index)
		{
			if (!HasValidEntryIndex(index))
			{
				return false;
			}
			float materialBlendRate;
			float boneOpacity;
			if (!TryReadAppearanceValues(out materialBlendRate, out boneOpacity))
			{
				return false;
			}

			CharacodeList[index] = BitConverter.GetBytes((int)Characode_v1.Value);
			MeshList[index] = MeshName_tb.Text;
			SlotList[index] = new List<bool>(20)
			{
				Slot_1_cb.Checked,
				Slot_2_cb.Checked,
				Slot_3_cb.Checked,
				Slot_4_cb.Checked,
				Slot_5_cb.Checked,
				Slot_6_cb.Checked,
				Slot_7_cb.Checked,
				Slot_8_cb.Checked,
				Slot_9_cb.Checked,
				Slot_10_cb.Checked,
				Slot_11_cb.Checked,
				Slot_12_cb.Checked,
				Slot_13_cb.Checked,
				Slot_14_cb.Checked,
				Slot_15_cb.Checked,
				Slot_16_cb.Checked,
				Slot_17_cb.Checked,
				Slot_18_cb.Checked,
				Slot_19_cb.Checked,
				Slot_20_cb.Checked
			};

			bool isMaterial = Type_cb.SelectedIndex == 1;
			TypeSectionList[index] = isMaterial;
			EnableDisableList[index] = checkBox23.Checked;
			NormalStateList[index] = ApplyWhenNormal_v.Checked;
			AwakeningStateList[index] = ComposeAwakeningStateFlagsForCurrentSelection(AwakeningStateList[index]);
			ReverseSectionList[index] = Reverse_v.Checked;
			EnableDisableCutNCList[index] = CutNC_v.Checked;
			EnableDisableUltList[index] = Ult_v.Checked;
			EnableDisableWinList[index] = Win_v.Checked;
			EnableDisableArmorBreakList[index] = ArmorBreak_v.Checked;
			TimingAwakeList[index] = (int)Timing_v.Value;
			TransparenceList[index] = materialBlendRate;
			SpSkillIndexList[index] = (int)SpSkillIndex_v.Value;
			PairSpSkillIndexList[index] = (int)PairSpSkillIndex_v.Value;
			DisableEyeLightList[index] = DisableEyeLight_v.Checked ? (DisableEyeLightList[index] != 0 ? DisableEyeLightList[index] : 1) : 0;
			OverrideBoneOpacityList[index] = OverrideBoneOpacity_v.Checked;
			BoneOpacityList[index] = boneOpacity;

			RefreshEntryList(index);
			return true;
		}

		private bool SaveSelectedEntryFromUi()
		{
			return SaveEntryFromUi(SelectedEntryIndex);
		}

		private void LoadEntryToUi(int index)
		{
			if (!HasValidEntryIndex(index))
			{
				return;
			}

			isUpdatingSelection = true;
			try
			{
				Characode_v1.Value = Main.b_byteArrayToInt(CharacodeList[index]);
				MeshName_tb.Text = MeshList[index];
				if (TypeSectionList[index] == false)
                {
					Type_cb.SelectedIndex = 0;
					Transparence_v.Enabled = false;
				}
				else
                {
					Type_cb.SelectedIndex = 1;
					Transparence_v.Enabled = true;
				}
				Transparence_v.Text = TransparenceList[index].ToString("R", CultureInfo.InvariantCulture);
				OverrideBoneOpacity_v.Checked = OverrideBoneOpacityList[index];
				BoneOpacity_v.Text = BoneOpacityList[index].ToString("R", CultureInfo.InvariantCulture);
				ApplyWhenNormal_v.Checked = NormalStateList[index];
				SpSkillIndex_v.Value = SpSkillIndexList[index];
				PairSpSkillIndex_v.Value = PairSpSkillIndexList[index];
				DisableEyeLight_v.Checked = DisableEyeLightList[index] != 0;
				Slot_1_cb.Checked = SlotList[index][0];
				Slot_2_cb.Checked = SlotList[index][1];
				Slot_3_cb.Checked = SlotList[index][2];
				Slot_4_cb.Checked = SlotList[index][3];
				Slot_5_cb.Checked = SlotList[index][4];
				Slot_6_cb.Checked = SlotList[index][5];
				Slot_7_cb.Checked = SlotList[index][6];
				Slot_8_cb.Checked = SlotList[index][7];
				Slot_9_cb.Checked = SlotList[index][8];
				Slot_10_cb.Checked = SlotList[index][9];
				Slot_11_cb.Checked = SlotList[index][10];
				Slot_12_cb.Checked = SlotList[index][11];
				Slot_13_cb.Checked = SlotList[index][12];
				Slot_14_cb.Checked = SlotList[index][13];
				Slot_15_cb.Checked = SlotList[index][14];
				Slot_16_cb.Checked = SlotList[index][15];
				Slot_17_cb.Checked = SlotList[index][16];
				Slot_18_cb.Checked = SlotList[index][17];
				Slot_19_cb.Checked = SlotList[index][18];
				Slot_20_cb.Checked = SlotList[index][19];
				checkBox23.Checked = EnableDisableList[index];
 				SetAwakeningStateFromFlags(AwakeningStateList[index]);
				Timing_v.Value = TimingAwakeList[index];
				Reverse_v.Checked = ReverseSectionList[index];
				CutNC_v.Checked = EnableDisableCutNCList[index];
				Ult_v.Checked = EnableDisableUltList[index];
				Win_v.Checked = EnableDisableWinList[index];
				ArmorBreak_v.Checked = EnableDisableArmorBreakList[index];
			}
			finally
			{
				isUpdatingSelection = false;
			}
		}
		private byte GetAwakeningStateFlagsFromUi()
		{
			AwakeningStateFlags flags = AwakeningStateFlags.None;
			if (checkBox21.Checked)
			{
				flags |= AwakeningStateFlags.Base;
			}
			if (checkBox22.Checked)
			{
				flags |= AwakeningStateFlags.Awake;
			}
			if (checkBox25.Checked)
			{
				flags |= AwakeningStateFlags.InstantAwakening;
			}
			return (byte)flags;
		}

		private void SetAwakeningStateFromFlags(byte flags)
		{
			AwakeningStateFlags state = (AwakeningStateFlags)flags;
			checkBox21.Checked = (state & AwakeningStateFlags.Base) != 0;
			checkBox22.Checked = (state & AwakeningStateFlags.Awake) != 0;
			checkBox25.Checked = (state & AwakeningStateFlags.InstantAwakening) != 0;
		}

		private byte ComposeAwakeningStateFlagsForCurrentSelection(byte originalFlags)
		{
			return (byte)((originalFlags & (byte)(~AWAKENING_STATE_KNOWN_MASK & 0xFF)) | GetAwakeningStateFlagsFromUi());
		}
		private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
			if (FileOpen)
			{
				DialogResult msg = MessageBox.Show("Are you sure you want to open another file?", "", MessageBoxButtons.OKCancel);
				if (msg == DialogResult.OK)
				{
					CloseFile();
					OpenFile();
				}
			}
			else
			{
				CloseFile();
				OpenFile();
			}
		}
		public void OpenFile(string basepath = "")
		{
			OpenFileDialog o = new OpenFileDialog();
			{
				o.DefaultExt = ".xfbin";
				o.Filter = "*.xfbin|*.xfbin";
			}

			if (basepath != "")
			{
				o.FileName = basepath;
			}
			else
			{
				o.ShowDialog();
			}

			if (!(o.FileName != "") || !File.Exists(o.FileName))
			{
				return;
			}

			ClearFile();
			FileOpen = true;
			FilePath = o.FileName;

			FileBytes = File.ReadAllBytes(FilePath);
			sortToolStripButton.Enabled = true;
			EntryCount = FileBytes[292] + FileBytes[293] * 0x100 + FileBytes[294] * 0x10000 + FileBytes[295] * 0x1000000;
			for (int x2 = 0; x2 < EntryCount; x2++)
			{
				long _ptr = 304 + 0xA0 * x2;
				byte[] CharacodeID = new byte[4]
				{
					FileBytes[_ptr],
					FileBytes[_ptr + 1],
					FileBytes[_ptr + 2],
					FileBytes[_ptr + 3]
				};
				bool EnableDisableBool =Convert.ToBoolean(Main.b_ReadInt(FileBytes, (int)_ptr + 0x10));
				bool EnableDisableNormalStateBool = Convert.ToBoolean(Main.b_ReadInt(FileBytes, (int)_ptr + 0x14));
				int Timing = FileBytes[_ptr + 24] + FileBytes[_ptr + 25] * 0x100 + FileBytes[_ptr + 26] * 0x10000 + FileBytes[_ptr + 27] * 0x1000000;
 				byte AwakeningStateFlags = (byte)(Main.b_ReadInt(FileBytes, (int)_ptr + 0x1C) & 0xFF);
				bool ReverseSectionBool = Convert.ToBoolean(Main.b_ReadInt(FileBytes, (int)_ptr + 0x20));
				bool EnableDisableCutNCBool = Convert.ToBoolean(Main.b_ReadInt(FileBytes, (int)_ptr + 0x24));
				bool EnableDisableUltBool = Convert.ToBoolean(Main.b_ReadInt(FileBytes, (int)_ptr + 0x28));
				bool TypeMesh = Convert.ToBoolean(Main.b_ReadInt(FileBytes, (int)_ptr + 0x34));
				float Transparence = Main.b_ReadFloat(FileBytes, (int)_ptr + 0x38);
				bool EnableDisableWinBool = Convert.ToBoolean(Main.b_ReadInt(FileBytes, (int)_ptr + 0x3C));
				bool EnableDisableArmorBreakBool = Convert.ToBoolean(Main.b_ReadInt(FileBytes, (int)_ptr + 0x4C));
				string MeshMaterialName = "";
				long _ptrCharacter3 = BitConverter.ToInt64(FileBytes, (int)_ptr + 8);
				for (long a3 = _ptr + 8 + _ptrCharacter3; a3 >= 0 && a3 < FileBytes.Length; a3++)
				{
					if (FileBytes[a3] != 0)
					{
						string str = MeshMaterialName;
						char c = (char)FileBytes[a3];
						MeshMaterialName = str + c;
					}
					else
					{
						break;
					}
				}
				OneSlotList = new List<bool>();
				for (int i=0; i<20; i++)
                {
					bool SlotBool = Convert.ToBoolean(Main.b_ReadInt(FileBytes, (int)_ptr + 0x50 + (4*i)));
					OneSlotList.Add(SlotBool);
				}
				SlotList.Add(OneSlotList);
				CharacodeList.Add(CharacodeID);
				MeshList.Add(MeshMaterialName);
				TypeSectionList.Add(TypeMesh);
				EnableDisableList.Add(EnableDisableBool);
				NormalStateList.Add(EnableDisableNormalStateBool);
 				AwakeningStateList.Add(AwakeningStateFlags);
				ReverseSectionList.Add(ReverseSectionBool);
				EnableDisableCutNCList.Add(EnableDisableCutNCBool);
				EnableDisableUltList.Add(EnableDisableUltBool);
				EnableDisableWinList.Add(EnableDisableWinBool);
				EnableDisableArmorBreakList.Add(EnableDisableArmorBreakBool);
				TimingAwakeList.Add(Timing);
				TransparenceList.Add(Transparence);
				SpSkillIndexList.Add(Main.b_ReadInt(FileBytes, (int)_ptr + 0x2C));
				PairSpSkillIndexList.Add(Main.b_ReadInt(FileBytes, (int)_ptr + 0x30));
				DisableEyeLightList.Add(Main.b_ReadInt(FileBytes, (int)_ptr + 0x48));
				OverrideBoneOpacityList.Add(Main.b_ReadInt(FileBytes, (int)_ptr + 0x40) != 0);
				BoneOpacityList.Add(Main.b_ReadFloat(FileBytes, (int)_ptr + 0x44));
				Reserved04List.Add(Main.b_ReadInt(FileBytes, (int)_ptr + 0x04));
			}
			RefreshEntryList();
		}

        private void Tool_appearenceAnmEditor_Load(object sender, EventArgs e)
        {
			if (File.Exists(Main.appearanceAnmPath)) {
				OpenFile(Main.appearanceAnmPath);
			}
		}

        private void numericUpDown6_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown7_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
			if (isUpdatingSelection)
			{
				return;
			}

			int x = SelectedEntryIndex;
			if (!HasValidEntryIndex(x))
			{
				return;
			}

			// The switch controls application; retain the stored blend amount.
			Transparence_v.Enabled = Type_cb.SelectedIndex == 1;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
			int x = SelectedEntryIndex;
			if (isUpdatingSelection)
			{
				return;
			}

			LoadEntryToUi(x);
		}

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
			if (FileOpen)
			{
				if (listBox1.SelectedIndex != -1)
				{
					if (SaveSelectedEntryFromUi())
						MessageBox.Show("Entry saved.");
				}
				else
				{
					MessageBox.Show("Select section before duplicating it");
				}
			}
			else
			{
				MessageBox.Show("Open file before duplicating section");
			}
			
		}

        private void button2_Click(object sender, EventArgs e)
        {
			if (FileOpen)
            {
				if (listBox1.SelectedIndex != -1)
				{
					int i = SelectedEntryIndex;
					float materialBlendRate;
					float boneOpacity;
					if (!TryReadAppearanceValues(out materialBlendRate, out boneOpacity))
						return;

					byte[] Characode_new = BitConverter.GetBytes((int)Characode_v1.Value);
					bool[] Slot_new = new bool[20];
					SlotList[i].CopyTo(Slot_new, 0);
					List<bool> Slot_newList = new List<bool>();
					for (int x=0; x<20;x++)
                    {
						Slot_newList.Add(Slot_new[x]);
					}
					CharacodeList.Add(Characode_new);
					MeshList.Add(MeshName_tb.Text);
					SlotList.Add(Slot_newList);
					if (Type_cb.SelectedIndex == 0)
						TypeSectionList.Add(false);		
					else
						TypeSectionList.Add(true);
					EnableDisableList.Add(checkBox23.Checked);
					NormalStateList.Add(ApplyWhenNormal_v.Checked);
					AwakeningStateList.Add(ComposeAwakeningStateFlagsForCurrentSelection(AwakeningStateList[i]));
					ReverseSectionList.Add(Reverse_v.Checked);
					EnableDisableCutNCList.Add(CutNC_v.Checked);
					EnableDisableUltList.Add(Ult_v.Checked);
					EnableDisableWinList.Add(Win_v.Checked);
					EnableDisableArmorBreakList.Add(ArmorBreak_v.Checked);
					TimingAwakeList.Add((int)Timing_v.Value);
					TransparenceList.Add(materialBlendRate);
					SpSkillIndexList.Add((int)SpSkillIndex_v.Value);
					PairSpSkillIndexList.Add((int)PairSpSkillIndex_v.Value);
					DisableEyeLightList.Add(DisableEyeLight_v.Checked ? (DisableEyeLightList[i] != 0 ? DisableEyeLightList[i] : 1) : 0);
					OverrideBoneOpacityList.Add(OverrideBoneOpacity_v.Checked);
					BoneOpacityList.Add(boneOpacity);
					Reserved04List.Add(Reserved04List[i]);
					EntryCount++;
					RefreshEntryList(EntryCount - 1);
					MessageBox.Show("Entry added.");
				}
				else
				{
					MessageBox.Show("Select section before duplicating it");
				}
			}				
			else
            {
				MessageBox.Show("Open file before duplicating section");
			}

		}

        private void button3_Click(object sender, EventArgs e)
        {
			if (FileOpen)
			{
				RemoveID(SelectedEntryIndex);
			}
			else
			{
				MessageBox.Show("No file loaded...");
			}
		}

		private void RemoveID(int Index)
        {
			if (HasValidEntryIndex(Index))
			{
				CharacodeList.RemoveAt(Index);
				MeshList.RemoveAt(Index);
				SlotList.RemoveAt(Index);
				TypeSectionList.RemoveAt(Index);
				EnableDisableList.RemoveAt(Index);
				NormalStateList.RemoveAt(Index);
				AwakeningStateList.RemoveAt(Index);
				ReverseSectionList.RemoveAt(Index);
				EnableDisableCutNCList.RemoveAt(Index);
				EnableDisableUltList.RemoveAt(Index);
				EnableDisableWinList.RemoveAt(Index);
				EnableDisableArmorBreakList.RemoveAt(Index);
				TimingAwakeList.RemoveAt(Index);
				TransparenceList.RemoveAt(Index);
				SpSkillIndexList.RemoveAt(Index);
				PairSpSkillIndexList.RemoveAt(Index);
				DisableEyeLightList.RemoveAt(Index);
				OverrideBoneOpacityList.RemoveAt(Index);
				BoneOpacityList.RemoveAt(Index);
				Reserved04List.RemoveAt(Index);
				EntryCount--;
				RefreshEntryList(Math.Min(Index, EntryCount - 1));

				MessageBox.Show("Entry deleted.");
			}
			else
			{
				MessageBox.Show("No item to delete...");
			}
		}

        private void button4_Click(object sender, EventArgs e)
        {
			Slot_1_cb.Checked = true;
			Slot_2_cb.Checked = true;
			Slot_3_cb.Checked = true;
			Slot_4_cb.Checked = true;
			Slot_5_cb.Checked = true;
			Slot_6_cb.Checked = true;
			Slot_7_cb.Checked = true;
			Slot_8_cb.Checked = true;
			Slot_9_cb.Checked = true;
			Slot_10_cb.Checked = true;
			Slot_11_cb.Checked = true;
			Slot_12_cb.Checked = true;
			Slot_13_cb.Checked = true;
			Slot_14_cb.Checked = true;
			Slot_15_cb.Checked = true;
			Slot_16_cb.Checked = true;
			Slot_17_cb.Checked = true;
			Slot_18_cb.Checked = true;
			Slot_19_cb.Checked = true;
			Slot_20_cb.Checked = true;
		}

        private void button5_Click(object sender, EventArgs e)
        {
			Slot_1_cb.Checked = false;
			Slot_2_cb.Checked = false;
			Slot_3_cb.Checked = false;
			Slot_4_cb.Checked = false;
			Slot_5_cb.Checked = false;
			Slot_6_cb.Checked = false;
			Slot_7_cb.Checked = false;
			Slot_8_cb.Checked = false;
			Slot_9_cb.Checked = false;
			Slot_10_cb.Checked = false;
			Slot_11_cb.Checked = false;
			Slot_12_cb.Checked = false;
			Slot_13_cb.Checked = false;
			Slot_14_cb.Checked = false;
			Slot_15_cb.Checked = false;
			Slot_16_cb.Checked = false;
			Slot_17_cb.Checked = false;
			Slot_18_cb.Checked = false;
			Slot_19_cb.Checked = false;
			Slot_20_cb.Checked = false;
		}

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
			if (FileOpen)
			{
				DialogResult msg = MessageBox.Show("Are you sure you want to close this file?", "", MessageBoxButtons.OKCancel);
				if (msg == DialogResult.OK)
				{
					CloseFile();
				}
			}
			else
			{
				MessageBox.Show("No file loaded...");
			}
		}

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
			if (FileOpen)
			{
				SaveFile();
			}
			else
			{
				MessageBox.Show("No file loaded...");
			}
		}

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
			if (FileOpen)
			{
				SaveFileAs();
			}
			else
			{
				MessageBox.Show("No file loaded...");
			}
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
				if (this.Visible) MessageBox.Show("File saved to " + FilePath + ".");
			}
			else
			{
				SaveFileAs();
			}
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
		public byte[] ConvertToFile()
		{
			List<byte> file = new List<byte>();
			byte[] header = new byte[304]
			{
				0x4E, 0x55, 0x43, 0x43, 0x00, 0x00, 0x00, 0x79, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xDC, 0x00, 0x00, 0x00, 0x03, 0x00, 0x79, 0x00, 0x00, 0x00, 0x00, 0x00, 0x04, 0x00, 0x00, 0x00, 0x3B, 0x00, 0x00, 0x00, 0x02, 0x00, 0x00, 0x00, 0x1E, 0x00, 0x00, 0x00, 0x04, 0x00, 0x00, 0x00, 0x1B, 0x00, 0x00, 0x00, 0x04, 0x00, 0x00, 0x00, 0x30, 0x00, 0x00, 0x00, 0x04, 0x00, 0x00, 0x00, 0x00, 0x6E, 0x75, 0x63, 0x63, 0x43, 0x68, 0x75, 0x6E, 0x6B, 0x4E, 0x75, 0x6C, 0x6C, 0x00, 0x6E, 0x75, 0x63, 0x63, 0x43, 0x68, 0x75, 0x6E, 0x6B, 0x42, 0x69, 0x6E, 0x61, 0x72, 0x79, 0x00, 0x6E, 0x75, 0x63, 0x63, 0x43, 0x68, 0x75, 0x6E, 0x6B, 0x50, 0x61, 0x67, 0x65, 0x00, 0x6E, 0x75, 0x63, 0x63, 0x43, 0x68, 0x75, 0x6E, 0x6B, 0x49, 0x6E, 0x64, 0x65, 0x78, 0x00, 0x00, 0x62, 0x69, 0x6E, 0x5F, 0x6C, 0x65, 0x2F, 0x78, 0x36, 0x34, 0x2F, 0x61, 0x70, 0x70, 0x65, 0x61, 0x72, 0x61, 0x6E, 0x63, 0x65, 0x41, 0x6E, 0x6D, 0x2E, 0x62, 0x69, 0x6E, 0x00, 0x00, 0x61, 0x70, 0x70, 0x65, 0x61, 0x72, 0x61, 0x6E, 0x63, 0x65, 0x41, 0x6E, 0x6D, 0x00, 0x50, 0x61, 0x67, 0x65, 0x30, 0x00, 0x69, 0x6E, 0x64, 0x65, 0x78, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x02, 0x00, 0x00, 0x00, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x02, 0x00, 0x00, 0x00, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x79, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x79, 0x00, 0x00, 0x00, 0x00, 0xA4, 0x1C, 0x00, 0x00, 0x00, 0x01, 0x00, 0x79, 0x00, 0x00, 0x00, 0x00, 0xA4, 0x18, 0xE9, 0x03, 0x00, 0x00, 0xED, 0x00, 0x00, 0x00, 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
			};
			for (int x4 = 0; x4 < header.Length; x4++)
			{
				file.Add(header[x4]);
			}
			for (int x3 = 0; x3 < EntryCount * 160; x3++)
			{
				file.Add(0);
			}
			List<int> MeshNamePointer = new List<int>();
			for (int x2 = 0; x2 < EntryCount; x2++)
			{
				MeshNamePointer.Add(file.Count);
				int nameLength3 = MeshList[x2].Length;
				if (MeshList[x2] == "")
				{
					nameLength3 = 0;
				}
				else
				{
					for (int a17 = 0; a17 < nameLength3; a17++)
					{
						file.Add((byte)MeshList[x2][a17]);
					}
				}
				for (int a16 = nameLength3; a16 < nameLength3+1; a16++)
				{
					file.Add(0);
				}
				
				int newPointer3 = MeshNamePointer[x2] - 304 - 160 * x2 - 8;
				byte[] ptrBytes3 = BitConverter.GetBytes(newPointer3);
				if (MeshList[x2] == "")
				{

					for (int a7 = 0; a7 < 4; a7++)
					{
						file[304 + 160 * x2 + 8 + a7] = 0;
					}
				}
				else
				{
					for (int a7 = 0; a7 < 4; a7++)
					{
						file[304 + 160 * x2 + 8 + a7] = ptrBytes3[a7];
					}
				}
				// VALUES
				byte[] o_a = CharacodeList[x2];
				byte[] reserved04 = BitConverter.GetBytes(Reserved04List[x2]);
				for (int a8 = 0; a8 < 4; a8++)
				{
					file[304 + 160 * x2 + a8] = o_a[a8];
					file[304 + 160 * x2 + 0x04 + a8] = reserved04[a8];
				}
				

				byte o_c = Convert.ToByte(EnableDisableList[x2]);
				file[304 + 160 * x2 + 16] = o_c;
				o_c = Convert.ToByte(NormalStateList[x2]);
				file[304 + 160 * x2 + 20] = o_c;
				byte[] o_d = BitConverter.GetBytes(TimingAwakeList[x2]);
				for (int a8 = 0; a8 < 4; a8++)
				{
					file[304 + 160 * x2 + 24 + a8] = o_d[a8];
				}
 				o_c = AwakeningStateList[x2];
				file[304 + 160 * x2 + 28] = o_c;
				byte[] spSkillIndex = BitConverter.GetBytes(SpSkillIndexList[x2]);
				byte[] pairSpSkillIndex = BitConverter.GetBytes(PairSpSkillIndexList[x2]);
				byte[] disableEyeLight = BitConverter.GetBytes(DisableEyeLightList[x2]);
				for (int a8 = 0; a8 < 4; a8++)
				{
					file[304 + 160 * x2 + 0x2C + a8] = spSkillIndex[a8];
					file[304 + 160 * x2 + 0x30 + a8] = pairSpSkillIndex[a8];
					file[304 + 160 * x2 + 0x48 + a8] = disableEyeLight[a8];
				}
				o_c = Convert.ToByte(ReverseSectionList[x2]);
				file[304 + 160 * x2 + 32] = o_c;
				o_c = Convert.ToByte(EnableDisableCutNCList[x2]);
				file[304 + 160 * x2 + 36] = o_c;
				o_c = Convert.ToByte(EnableDisableUltList[x2]);
				file[304 + 160 * x2 + 40] = o_c;
				o_c = Convert.ToByte(TypeSectionList[x2]);
				file[304 + 160 * x2 + 52] = o_c; 
				o_d = BitConverter.GetBytes(TransparenceList[x2]);
				for (int a8 = 0; a8 < 4; a8++)
				{
					file[304 + 160 * x2 + 56 + a8] = o_d[a8];
				}
				o_c = Convert.ToByte(EnableDisableWinList[x2]);
				file[304 + 160 * x2 + 60] = o_c;
				file[304 + 160 * x2 + 0x40] = Convert.ToByte(OverrideBoneOpacityList[x2]);
				byte[] boneOpacity = BitConverter.GetBytes(BoneOpacityList[x2]);
				for (int a8 = 0; a8 < 4; a8++)
				{
					file[304 + 160 * x2 + 0x44 + a8] = boneOpacity[a8];
				}
				o_c = Convert.ToByte(EnableDisableArmorBreakList[x2]);
				file[304 + 160 * x2 + 76] = o_c;
				byte[] o_b;
				for (int j = 0; j < 20; j++)
				{
					if (SlotList[x2][j])
						o_b = new byte[4] { 1, 0, 0, 0 };
					else
						o_b = new byte[4] { 0, 0, 0, 0 };
					for (int a8 = 0; a8 < 4; a8++)
					{
						file[304 + 160 * x2 + 80 + (4 * j) + a8] = o_b[a8];
					}
				}
			}
			int FileSize3 = file.Count - 288;
			byte[] sizeBytes3 = BitConverter.GetBytes(FileSize3);
			byte[] sizeBytes2 = BitConverter.GetBytes(FileSize3 + 4);
			for (int a20 = 0; a20 < 4; a20++)
			{
				file[284 + a20] = sizeBytes3[3 - a20];
			}
			for (int a19 = 0; a19 < 4; a19++)
			{
				file[272 + a19] = sizeBytes2[3 - a19];
			}
			byte[] countBytes = BitConverter.GetBytes(EntryCount);
			for (int a18 = 0; a18 < 4; a18++)
			{
				file[292 + a18] = countBytes[a18];
			}
			byte[] finalBytes = new byte[20]
			{
				0,
				0,
				0,
				8,
				0,
				0,
				0,
				2,
				0,
				121,
				24,
				0,
				0,
				0,
				0,
				4,
				0,
				0,
				0,
				0
			};
			for (int x = 0; x < finalBytes.Length; x++)
			{
				file.Add(finalBytes[x]);
			}
			return file.ToArray();
		}
		public static int SearchSlotIndex(List<byte[]> CharacodeList, int CharacodeID_f, int Count) {
			byte[] char_code = BitConverter.GetBytes(CharacodeID_f);
			int value = 0;
			for (int x = 0; x < Count; x++) {
				if ((CharacodeList[x][0] == char_code[0]) && (CharacodeList[x][1] == char_code[1])) {
					for (int z = x; z < Count; z++) {
						if (Main.b_byteArrayToInt(CharacodeList[z]) == CharacodeID_f) {
							return z;
						} else {
							value = -1;
						}
					}
					return value;
				} else {
					value = -1;
				}
			}
			return value;
		}
		private void Characode1_cb_TextChanged(object sender, EventArgs e)
		{
			if (!FileOpen)
				return;

			string input = Characode1_cb.Text.Trim();
			int code;
			if (input.Length == 0)
				searchCharacode = null;
			else if (int.TryParse(input, System.Globalization.NumberStyles.HexNumber,
				System.Globalization.CultureInfo.InvariantCulture, out code))
				searchCharacode = code;
			else
				return;

			RefreshEntryList(SelectedEntryIndex);
		}

		private void checkBox25_CheckedChanged(object sender, EventArgs e)
        {

        }

		private void sortToolStripButton_Click(object sender, EventArgs e)
		{
			SortEntriesByCharacode();
		}
    }
}
