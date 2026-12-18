using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Tools
{
    public partial class Tool_CpuparamEditor : Form
    {
        private const string BinaryChunkType = "nuccChunkBinary";
        private const int ScriptEntrySize = 36;
        private const int StrengthEntrySize = 36;
        private const int ActionEntrySize = 48;
        private const int PlayerEntrySize = 264;

        private static readonly int[] PlayerStringSlotIndices =
        {
            0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17,
            19, 20, 21, 22, 23,
            25, 26, 27, 28, 29, 30, 31
        };

        private readonly Dictionary<CpuParamChunkKind, CpuParamChunkState> chunks = new Dictionary<CpuParamChunkKind, CpuParamChunkState>();
        private readonly List<string> characodeIds = new List<string>();
        private bool fileOpen;
        private string filePath = string.Empty;
        private string characodeReferencePath = string.Empty;
        private bool updatingUi;
        private bool scriptArgument0UsesEnum;
        private bool scriptArgument1UsesEnum;
        private bool scriptArgument2UsesEnum;
        private bool scriptArgument3UsesEnum;
        private CpuParamChunkKind currentKind = CpuParamChunkKind.Script;

        private sealed class EnumChoice
        {
            public int Value;
            public string Label = string.Empty;

            public override string ToString()
            {
                return Label;
            }
        }

        private static readonly string[] PlayerSlotLabels =
        {
            "00 - Category0Action",
            "01 - Category1Action",
            "02 - Skill_1",
            "03 - SkillAir_1",
            "04 - SkillReinforce_1",
            "05 - Skill_2",
            "06 - SkillAir_2",
            "07 - SkillReinforce_2",
            "08 - Skill_3",
            "09 - SkillAir_3",
            "10 - SkillReinforce_3",
            "11 - Skill_4",
            "12 - SkillAir_4",
            "13 - SkillReinforce_4",
            "14 - SpSkill_1",
            "15 - SpSkill_2",
            "16 - SpSkill_3",
            "17 - SpSkill_4",
            "19 - AwakeCategory0Action",
            "20 - AwakeCategory1Action",
            "21 - AwakeSkill",
            "22 - AwakeSkillAir",
            "23 - AwakeSkillReinforce",
            "25 - InstantAwakeCategory0Action",
            "26 - InstantAwakeCategory1Action",
            "27 - InstantAwakeSkill",
            "28 - InstantAwakeSkillAir",
            "29 - InstantAwakeSkillReinforce",
            "30 - SupportL",
            "31 - SupportR"
            
        };

        public Tool_CpuparamEditor()
        {
            InitializeComponent();
            InitializeEnumControls();
            InitializePlayerSlotGrid();
            ClearFileState();
            if (File.Exists(Main.chaPath))
                LoadCharacodeReferences(Main.chaPath, false);
            TryLoadConfiguredCpuParam();
        }

        private void TryLoadConfiguredCpuParam()
        {
            if (!File.Exists(Main.cpuParamPath))
                return;

            try
            {
                LoadFile(Main.cpuParamPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Could not open the configured cpuparam.xfbin." + Environment.NewLine + Environment.NewLine + ex.Message,
                    "CPU Param Editor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                SetStatus("Configured cpuparam.xfbin could not be opened.");
            }
        }

        private void InitializeEnumControls()
        {
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.CtrlIf, "0 - Control If");
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.NextProcessIf, "1 - Next Process If");
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.Skip2, "2 - Skip / Deprecated");
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.CtrlSwitch, "3 - Control Switch");
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.NextProcessSwitch, "4 - Next Process Switch");
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.Skip5, "5 - Skip / Deprecated");
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.CtrlJump, "6 - Control Jump");
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.Skip7, "7 - Skip / Deprecated");
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.End, "8 - End");
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.CtrlCommand, "9 - Control Command");
            AddChoice(scriptTypeComboBox, (int)CpuScriptType.Unknown10, "10 - Unknown");

            CopyChoices(scriptTypeComboBox, strengthTypeComboBox);

            AddChoice(scriptCommandComboBox, (int)CpuScriptCommand.SetProb, "0 - Set Probability");
            AddChoice(scriptCommandComboBox, (int)CpuScriptCommand.AddProb, "1 - Add Probability");
            AddChoice(scriptCommandComboBox, (int)CpuScriptCommand.JudgeGauge, "2 - Judge Gauge");
            AddChoice(scriptCommandComboBox, (int)CpuScriptCommand.JudgeSituation, "3 - Judge Situation");
            AddChoice(scriptCommandComboBox, (int)CpuScriptCommand.JudgeDistance, "4 - Judge Distance");
            AddChoice(scriptCommandComboBox, (int)CpuScriptCommand.SetParam, "5 - Set Parameter");
            AddChoice(scriptCommandComboBox, (int)CpuScriptCommand.JudgeAction, "6 - Judge Action");
            AddChoice(scriptCommandComboBox, (int)CpuScriptCommand.None, "65535 - None / Control Marker");

            CopyChoices(scriptCommandComboBox, strengthCommandComboBox);

            AddChoice(playerTypeComboBox, (int)CpuPlayerType.Normal, "0 - Normal");
            AddChoice(playerTypeComboBox, (int)CpuPlayerType.UnobservedType01, "1 - Script Group 1");
            AddChoice(playerTypeComboBox, (int)CpuPlayerType.ProjectileType, "2 - Projectile Type");
            AddChoice(playerTypeComboBox, (int)CpuPlayerType.UnobservedType03, "3 - Script Group 3");
            AddChoice(playerTypeComboBox, (int)CpuPlayerType.UnobservedType04, "4 - Unobserved / Possible Grounded Special");
            AddChoice(playerTypeComboBox, (int)CpuPlayerType.AwakenMoveset, "5 - Awaken Moveset");
            AddChoice(playerTypeComboBox, (int)CpuPlayerType.ProjectileAwakenType, "6 - Projectile Awaken Type");
            AddChoice(playerTypeComboBox, (int)CpuPlayerType.PuppetType, "7 - Puppet Type");
            AddChoice(playerTypeComboBox, (int)CpuPlayerType.UnobservedType08, "8 - Script Group 8");
            AddChoice(playerTypeComboBox, (int)CpuPlayerType.UnobservedType09, "9 - Script Group 9");
            AddChoice(playerTypeComboBox, (int)CpuPlayerType.UnobservedType10, "10 - Script Group 10");
        }

        private void InitializePlayerSlotGrid()
        {
            RefreshPlayerActionChoices();
            playerActionSlotsGrid.Rows.Clear();
            for (int i = 0; i < PlayerSlotLabels.Length; i++)
                playerActionSlotsGrid.Rows.Add(PlayerSlotLabels[i], string.Empty);
        }

        private void RefreshPlayerActionChoices()
        {
            List<string> currentCellValues = new List<string>();
            foreach (DataGridViewRow row in playerActionSlotsGrid.Rows)
            {
                string value = Convert.ToString(row.Cells[playerActionNameColumn.Index].Value);
                if (!string.IsNullOrWhiteSpace(value))
                    currentCellValues.Add(value);
            }

            playerActionNameColumn.Items.Clear();
            playerActionNameColumn.Items.Add(string.Empty);
            HashSet<string> addedNames = new HashSet<string>(StringComparer.Ordinal);

            CpuActionChunkState actionChunk = GetActionChunk();
            if (actionChunk != null)
            {
                foreach (CpuActionEntry entry in actionChunk.Entries)
                {
                    string name = entry.Name ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(name) && addedNames.Add(name))
                        playerActionNameColumn.Items.Add(name);
                }
            }

            CpuPlayerChunkState playerChunk = GetPlayerChunk();
            if (playerChunk != null)
            {
                foreach (CpuPlayerEntry entry in playerChunk.Entries)
                {
                    foreach (int slotIndex in PlayerStringSlotIndices)
                    {
                        string name = entry.ActionSlots[slotIndex] ?? string.Empty;
                        if (!string.IsNullOrWhiteSpace(name) && addedNames.Add(name))
                            playerActionNameColumn.Items.Add(name);
                    }
                }
            }

            foreach (string name in currentCellValues)
            {
                if (addedNames.Add(name))
                    playerActionNameColumn.Items.Add(name);
            }
        }

        private static void AddChoice(ComboBox comboBox, int value, string label)
        {
            comboBox.Items.Add(new EnumChoice { Value = value, Label = label });
        }

        private static void CopyChoices(ComboBox source, ComboBox target)
        {
            foreach (EnumChoice choice in source.Items)
                target.Items.Add(new EnumChoice { Value = choice.Value, Label = choice.Label });
        }

        private static void SelectChoice(ComboBox comboBox, int value)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                EnumChoice choice = comboBox.Items[i] as EnumChoice;
                if (choice != null && choice.Value == value)
                {
                    comboBox.SelectedIndex = i;
                    return;
                }
            }

            comboBox.Items.Add(new EnumChoice { Value = value, Label = value + " - Unknown" });
            comboBox.SelectedIndex = comboBox.Items.Count - 1;
        }

        private static int GetChoice(ComboBox comboBox)
        {
            EnumChoice choice = comboBox.SelectedItem as EnumChoice;
            if (choice == null)
                throw new InvalidOperationException("Select an enum value before applying the entry.");
            return choice.Value;
        }

        private void RefreshScriptArgumentDefinitions()
        {
            SyncScriptArgumentEnumValue(scriptArgument0UsesEnum, scriptArgument0EnumComboBox, scriptArgument0Value);
            SyncScriptArgumentEnumValue(scriptArgument1UsesEnum, scriptArgument1EnumComboBox, scriptArgument1Value);
            SyncScriptArgumentEnumValue(scriptArgument2UsesEnum, scriptArgument2EnumComboBox, scriptArgument2Value);
            SyncScriptArgumentEnumValue(scriptArgument3UsesEnum, scriptArgument3EnumComboBox, scriptArgument3Value);

            Label[] labels = GetScriptArgumentLabels();
            NumericUpDown[] numericControls = GetScriptArgumentControls();
            string[] toolTips = new string[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i].Text = "Argument " + i + ":";
                toolTips[i] = "Raw VM argument " + i + ". Its meaning is unknown or depends on the selected command.";
            }
            toolTips[7] = "Possible VM-flow metadata. Predicate records in supplied files commonly store 2 here.";

            scriptArgument0EnumComboBox.Visible = false;
            scriptArgument1EnumComboBox.Visible = false;
            scriptArgument2EnumComboBox.Visible = false;
            scriptArgument3EnumComboBox.Visible = false;
            scriptArgument0Value.Visible = true;
            scriptArgument1Value.Visible = true;
            scriptArgument2Value.Visible = true;
            scriptArgument3Value.Visible = true;
            scriptArgument0UsesEnum = false;
            scriptArgument1UsesEnum = false;
            scriptArgument2UsesEnum = false;
            scriptArgument3UsesEnum = false;

            EnumChoice commandChoice = scriptCommandComboBox.SelectedItem as EnumChoice;
            if (commandChoice != null)
            {
                switch ((CpuScriptCommand)commandChoice.Value)
                {
                    case CpuScriptCommand.SetProb:
                        labels[0].Text = "Probability ID:";
                        labels[1].Text = "Probability:";
                        toolTips[0] = "Probability-array ID whose value is assigned by SetProb.";
                        toolTips[1] = "Value assigned to the selected probability ID.";
                        break;
                    case CpuScriptCommand.AddProb:
                        labels[0].Text = "Probability ID:";
                        labels[1].Text = "Signed Delta:";
                        toolTips[0] = "Probability-array ID adjusted by AddProb.";
                        toolTips[1] = "Signed value added to the selected probability ID.";
                        break;
                    case CpuScriptCommand.JudgeGauge:
                        labels[0].Text = "Target:";
                        labels[1].Text = "Gauge:";
                        labels[2].Text = "Threshold %:";
                        labels[3].Text = "Comparison:";
                        toolTips[0] = "Character tested by JudgeGauge: Self or Enemy.";
                        toolTips[1] = "Gauge tested: Life, Chakra, Guard Power, or Team Power.";
                        toolTips[2] = "Percentage threshold used by the gauge comparison.";
                        toolTips[3] = "Comparison operation: equal, not equal, greater, greater/equal, less, or less/equal.";
                        ConfigureTargetEditor(scriptArgument0EnumComboBox, scriptArgument0Value);
                        ConfigureGaugeEditor(scriptArgument1EnumComboBox, scriptArgument1Value);
                        ConfigureComparisonEditor(scriptArgument3EnumComboBox, scriptArgument3Value);
                        scriptArgument0UsesEnum = true;
                        scriptArgument1UsesEnum = true;
                        scriptArgument3UsesEnum = true;
                        break;
                    case CpuScriptCommand.JudgeSituation:
                        labels[0].Text = "Target:";
                        labels[1].Text = "Situation:";
                        labels[2].Text = "Bit Test:";
                        toolTips[0] = "Character tested by JudgeSituation: Self or Enemy.";
                        toolTips[1] = "Named situation-state ID tested by JudgeSituation.";
                        toolTips[2] = "TRUE requires the situation bit to be set; FALSE requires it to be clear.";
                        ConfigureTargetEditor(scriptArgument0EnumComboBox, scriptArgument0Value);
                        ConfigureSituationEditor(scriptArgument1EnumComboBox, scriptArgument1Value);
                        ConfigureBitTestEditor(scriptArgument2EnumComboBox, scriptArgument2Value);
                        scriptArgument0UsesEnum = true;
                        scriptArgument1UsesEnum = true;
                        scriptArgument2UsesEnum = true;
                        break;
                    case CpuScriptCommand.JudgeDistance:
                        labels[0].Text = "Ignored:";
                        labels[1].Text = "Distance:";
                        labels[2].Text = "Comparison:";
                        toolTips[0] = "Ignored by the JudgeDistance command handler.";
                        toolTips[1] = "Distance threshold tested by JudgeDistance.";
                        toolTips[2] = "Comparison operation applied to the distance threshold.";
                        ConfigureComparisonEditor(scriptArgument2EnumComboBox, scriptArgument2Value);
                        scriptArgument2UsesEnum = true;
                        break;
                    case CpuScriptCommand.SetParam:
                        labels[0].Text = "Param ID:";
                        labels[1].Text = "Value:";
                        toolTips[0] = "CPU player parameter-array index written by SetParam.";
                        toolTips[1] = "Value written to the selected CPU player parameter.";
                        break;
                    case CpuScriptCommand.JudgeAction:
                        labels[0].Text = "Target:";
                        labels[1].Text = "Action State:";
                        labels[2].Text = "Bit Test:";
                        toolTips[0] = "Character tested by JudgeAction: Self or Enemy.";
                        toolTips[1] = "Named action-state ID tested by JudgeAction.";
                        toolTips[2] = "TRUE requires the action-state bit to be set; FALSE requires it to be clear.";
                        ConfigureTargetEditor(scriptArgument0EnumComboBox, scriptArgument0Value);
                        ConfigureActionEditor(scriptArgument1EnumComboBox, scriptArgument1Value);
                        ConfigureBitTestEditor(scriptArgument2EnumComboBox, scriptArgument2Value);
                        scriptArgument0UsesEnum = true;
                        scriptArgument1UsesEnum = true;
                        scriptArgument2UsesEnum = true;
                        break;
                }
            }

            for (int i = 0; i < labels.Length; i++)
            {
                cpuParamToolTip.SetToolTip(labels[i], toolTips[i]);
                cpuParamToolTip.SetToolTip(numericControls[i], toolTips[i]);
            }
            cpuParamToolTip.SetToolTip(scriptArgument0EnumComboBox, toolTips[0]);
            cpuParamToolTip.SetToolTip(scriptArgument1EnumComboBox, toolTips[1]);
            cpuParamToolTip.SetToolTip(scriptArgument2EnumComboBox, toolTips[2]);
            cpuParamToolTip.SetToolTip(scriptArgument3EnumComboBox, toolTips[3]);
        }

        private Label[] GetScriptArgumentLabels()
        {
            return new[]
            {
                scriptArgument0Label, scriptArgument1Label, scriptArgument2Label, scriptArgument3Label,
                scriptArgument4Label, scriptArgument5Label, scriptArgument6Label, scriptArgument7Label
            };
        }

        private static void SyncScriptArgumentEnumValue(bool usesEnum, ComboBox comboBox, NumericUpDown numericValue)
        {
            if (!usesEnum)
                return;

            EnumChoice choice = comboBox.SelectedItem as EnumChoice;
            if (choice != null)
                numericValue.Value = choice.Value;
        }

        private static void ConfigureTargetEditor(ComboBox comboBox, NumericUpDown numericValue)
        {
            comboBox.Items.Clear();
            AddChoice(comboBox, (int)CpuScriptTarget.Self, "0 - Self");
            AddChoice(comboBox, (int)CpuScriptTarget.Enemy, "1 - Enemy");
            ShowScriptArgumentEnum(comboBox, numericValue);
        }

        private static void ConfigureGaugeEditor(ComboBox comboBox, NumericUpDown numericValue)
        {
            comboBox.Items.Clear();
            AddChoice(comboBox, (int)CpuGaugeType.Life, "0 - Life");
            AddChoice(comboBox, (int)CpuGaugeType.Chakra, "1 - Chakra");
            AddChoice(comboBox, (int)CpuGaugeType.GuardPower, "2 - Guard Power");
            AddChoice(comboBox, (int)CpuGaugeType.TeamPower, "3 - Team Power");
            ShowScriptArgumentEnum(comboBox, numericValue);
        }

        private static void ConfigureSituationEditor(ComboBox comboBox, NumericUpDown numericValue)
        {
            comboBox.Items.Clear();
            AddChoice(comboBox, (int)CpuSituationId.Unused00, "0 - Unused 00");
            AddChoice(comboBox, (int)CpuSituationId.Unused01, "1 - Unused 01");
            AddChoice(comboBox, (int)CpuSituationId.Unused02, "2 - Unused 02");
            AddChoice(comboBox, (int)CpuSituationId.IsSupportSkillL, "3 - Is Support Skill L");
            AddChoice(comboBox, (int)CpuSituationId.IsSupportSkillR, "4 - Is Support Skill R");
            AddChoice(comboBox, (int)CpuSituationId.IsAttackTypeSupportL, "5 - Is Attack-Type Support L");
            AddChoice(comboBox, (int)CpuSituationId.IsAttackTypeSupportR, "6 - Is Attack-Type Support R");
            AddChoice(comboBox, (int)CpuSituationId.IsAwake, "7 - Is Awake");
            AddChoice(comboBox, (int)CpuSituationId.IsHugeAwake08, "8 - Is Huge Awake [8]");
            AddChoice(comboBox, (int)CpuSituationId.IsHugeAwake09, "9 - Is Huge Awake [9]");
            AddChoice(comboBox, (int)CpuSituationId.IsEnableConditionLifeDecrease, "10 - Enable Condition: Life Decrease");
            AddChoice(comboBox, (int)CpuSituationId.IsEnableConditionSleep, "11 - Enable Condition: Sleep");
            AddChoice(comboBox, (int)CpuSituationId.IsEnableConditionSeal, "12 - Enable Condition: Seal");
            AddChoice(comboBox, (int)CpuSituationId.IsEnableConditionAutoDodge, "13 - Enable Condition: Auto Dodge");
            AddChoice(comboBox, (int)CpuSituationId.Unused14, "14 - Unused 14");
            AddChoice(comboBox, (int)CpuSituationId.IsSuperArmor, "15 - Is Super Armor");
            AddChoice(comboBox, (int)CpuSituationId.Unused16, "16 - Unused 16");
            AddChoice(comboBox, (int)CpuSituationId.IsEnableChakraInfinity, "17 - Enable Chakra Infinity");
            AddChoice(comboBox, (int)CpuSituationId.IsInvincibleAbove30, "18 - Is Invincible Above 30");
            AddChoice(comboBox, (int)CpuSituationId.IsSpecialSupportL, "19 - Is Special Support L");
            AddChoice(comboBox, (int)CpuSituationId.IsSpecialSupportR, "20 - Is Special Support R");
            ShowScriptArgumentEnum(comboBox, numericValue);
        }

        private static void ConfigureActionEditor(ComboBox comboBox, NumericUpDown numericValue)
        {
            comboBox.Items.Clear();
            AddChoice(comboBox, (int)CpuActionId.IsActionFree, "0 - Is Action Free");
            AddChoice(comboBox, (int)CpuActionId.IsActionNinjaMove, "1 - Is Action Ninja Move");
            AddChoice(comboBox, (int)CpuActionId.IsActionGuard, "2 - Is Action Guard");
            AddChoice(comboBox, (int)CpuActionId.IsActionDamage, "3 - Is Action Damage");
            AddChoice(comboBox, (int)CpuActionId.IsActionDown, "4 - Is Action Down");
            AddChoice(comboBox, (int)CpuActionId.IsActionCharge, "5 - Is Action Charge");
            AddChoice(comboBox, (int)CpuActionId.IsActionAwake, "6 - Is Action Awake");
            AddChoice(comboBox, (int)CpuActionId.IsActionSkill, "7 - Is Action Skill");
            AddChoice(comboBox, (int)CpuActionId.IsActionDefenseless, "8 - Is Action Defenseless");
            AddChoice(comboBox, (int)CpuActionId.IsAwakeNow, "9 - Is Awake Now");
            ShowScriptArgumentEnum(comboBox, numericValue);
        }

        private static void ShowScriptArgumentEnum(ComboBox comboBox, NumericUpDown numericValue)
        {
            SelectChoice(comboBox, decimal.ToInt32(numericValue.Value));
            numericValue.Visible = false;
            comboBox.Visible = true;
        }

        private static void ConfigureComparisonEditor(ComboBox comboBox, NumericUpDown numericValue)
        {
            comboBox.Items.Clear();
            AddChoice(comboBox, (int)CpuCompareOperation.Equal, "0 - Equal (==)");
            AddChoice(comboBox, (int)CpuCompareOperation.NotEqual, "1 - Not Equal (!=)");
            AddChoice(comboBox, (int)CpuCompareOperation.Greater, "2 - Greater (>)");
            AddChoice(comboBox, (int)CpuCompareOperation.GreaterEqual, "3 - Greater or Equal (>=)");
            AddChoice(comboBox, (int)CpuCompareOperation.Less, "4 - Less (<)");
            AddChoice(comboBox, (int)CpuCompareOperation.LessEqual, "5 - Less or Equal (<=)");
            ShowScriptArgumentEnum(comboBox, numericValue);
        }

        private static void ConfigureBitTestEditor(ComboBox comboBox, NumericUpDown numericValue)
        {
            comboBox.Items.Clear();
            AddChoice(comboBox, (int)CpuBitTestMode.MustBeSet, "0 - TRUE (Bit Must Be Set)");
            AddChoice(comboBox, (int)CpuBitTestMode.MustBeClear, "1 - FALSE (Bit Must Be Clear)");
            ShowScriptArgumentEnum(comboBox, numericValue);
        }

        private void ClearFileState()
        {
            fileOpen = false;
            filePath = string.Empty;
            chunks.Clear();
            Text = "CPU Param Editor";
            RefreshAllEditors();
            SetStatus("Open cpuparam.xfbin to begin.");
        }

        private void OpenFile()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.DefaultExt = ".xfbin";
                dialog.Filter = "CPU Param XFBIN (*.xfbin)|*.xfbin|All files (*.*)|*.*";
                dialog.Title = "Open CPU Parameter XFBIN";
                if (File.Exists(Main.cpuParamPath))
                    dialog.FileName = Main.cpuParamPath;
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    LoadFile(dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Could not open CPU parameters", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetStatus("Open failed.");
                }
            }
        }

        private void OpenCharacodeReferences()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.DefaultExt = "xfbin";
                dialog.Filter = "Characode XFBIN (*.xfbin)|*.xfbin|All files (*.*)|*.*";
                dialog.Title = "Load characode.bin.xfbin";
                if (File.Exists(characodeReferencePath))
                    dialog.FileName = characodeReferencePath;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                LoadCharacodeReferences(dialog.FileName, true);
            }
        }

        private bool LoadCharacodeReferences(string sourcePath, bool showError)
        {
            try
            {
                List<string> parsedIds = null;
                string parseError = string.Empty;
                using (XfbinParserBackend backend = new XfbinParserBackend(sourcePath))
                {
                    List<XfbinBinaryChunkItem> chunksInFile = backend.GetBinaryChunks();
                    List<XfbinBinaryChunkItem> namedCandidates = chunksInFile.Where(IsCharacodeChunk).ToList();
                    IEnumerable<XfbinBinaryChunkItem> candidates = namedCandidates.Count > 0 ? namedCandidates : chunksInFile;
                    foreach (XfbinBinaryChunkItem item in candidates)
                    {
                        List<string> ids;
                        string error;
                        if (TryParseCharacodeChunk(item.BinaryData, out ids, out error))
                        {
                            parsedIds = ids;
                            break;
                        }
                        parseError = error;
                    }
                }

                if (parsedIds == null)
                    throw new InvalidDataException("No valid characode binary chunk was found. " + parseError);

                UpdatePlayerEntry(false);
                characodeIds.Clear();
                characodeIds.AddRange(parsedIds);
                characodeReferencePath = sourcePath;

                int selectedIndex = playerEntryListBox.SelectedIndex;
                RefreshPlayerEntries(selectedIndex);
                CpuPlayerChunkState playerChunk = GetPlayerChunk();
                int matchedEntries = playerChunk == null
                    ? 0
                    : playerChunk.Entries.Count(x => IsKnownCharacodeEntry(x.Characode));
                SetStatus(string.Format(
                    "Loaded {0} character IDs from {1}; resolved {2} player entries.",
                    characodeIds.Count,
                    Path.GetFileName(sourcePath),
                    matchedEntries));
                return true;
            }
            catch (Exception ex)
            {
                if (showError)
                {
                    MessageBox.Show(
                        this,
                        "Could not load characode references." + Environment.NewLine + Environment.NewLine + ex.Message,
                        "CPU Param Editor",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                return false;
            }
        }

        private static bool IsCharacodeChunk(XfbinBinaryChunkItem item)
        {
            string identity = (item.ChunkName ?? string.Empty) + "|" +
                              (item.ChunkPath ?? string.Empty) + "|" +
                              (item.FileName ?? string.Empty);
            return identity.IndexOf("characode", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool TryParseCharacodeChunk(byte[] bytes, out List<string> ids, out string error)
        {
            ids = new List<string>();
            error = string.Empty;
            if (bytes == null || bytes.Length < 8)
            {
                error = "The characode chunk is smaller than its 8-byte header.";
                return false;
            }

            uint declaredSize = ReadReferenceUInt32BE(bytes, 0);
            uint count = ReadReferenceUInt32LE(bytes, 4);
            long expectedLength = 8L + ((long)count * 8L);
            if (declaredSize != bytes.Length - 4 || expectedLength != bytes.Length)
            {
                error = "The characode size or entry count is invalid.";
                return false;
            }

            for (int i = 0; i < count; i++)
            {
                int offset = 8 + (i * 8);
                int length = 0;
                while (length < 8 && bytes[offset + length] != 0)
                    length++;
                ids.Add(Encoding.ASCII.GetString(bytes, offset, length));
            }
            return true;
        }

        private static uint ReadReferenceUInt32BE(byte[] bytes, int offset)
        {
            return ((uint)bytes[offset] << 24) |
                   ((uint)bytes[offset + 1] << 16) |
                   ((uint)bytes[offset + 2] << 8) |
                   bytes[offset + 3];
        }

        private static uint ReadReferenceUInt32LE(byte[] bytes, int offset)
        {
            return bytes[offset] |
                   ((uint)bytes[offset + 1] << 8) |
                   ((uint)bytes[offset + 2] << 16) |
                   ((uint)bytes[offset + 3] << 24);
        }

        private void LoadFile(string sourcePath)
        {
            Dictionary<CpuParamChunkKind, CpuParamChunkState> loadedChunks = new Dictionary<CpuParamChunkKind, CpuParamChunkState>();
            using (XfbinParserBackend backend = new XfbinParserBackend(sourcePath))
            {
                foreach (XfbinBinaryChunkItem item in backend.GetBinaryChunks())
                {
                    CpuParamChunkKind kind;
                    if (!TryGetChunkKind(item.ChunkName, item.ChunkPath, item.FileName, out kind))
                        continue;
                    if (loadedChunks.ContainsKey(kind))
                        throw new InvalidOperationException("The XFBIN contains more than one " + item.ChunkName + " chunk.");

                    CpuParamChunkState state;
                    try
                    {
                        state = Parse(kind, item.BinaryData);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException("The " + item.ChunkName + " chunk does not match cpuparam.bt: " + ex.Message, ex);
                    }

                    state.OriginalChunkName = item.ChunkName ?? string.Empty;
                    state.ChunkName = item.ChunkName ?? GetDefaultChunkName(kind);
                    state.ChunkPath = item.ChunkPath ?? GetDefaultChunkPath(kind);
                    state.ContainerVersion = item.Version;
                    state.ContainerVersionAttribute = item.VersionAttribute;
                    loadedChunks.Add(kind, state);
                }
            }

            if (loadedChunks.Count == 0)
                throw new InvalidOperationException("No cpuparam.bt binary chunks were found. Expected cpu_script, cpu_strength, cpuActionParam, or cpuPlayerParam.");

            chunks.Clear();
            foreach (KeyValuePair<CpuParamChunkKind, CpuParamChunkState> pair in loadedChunks)
                chunks.Add(pair.Key, pair.Value);
            fileOpen = true;
            filePath = sourcePath;
            Text = "CPU Param Editor - " + Path.GetFileName(sourcePath);
            RefreshAllEditors();
            SetStatus("Loaded " + loadedChunks.Count + " CPU parameter chunk(s) from " + Path.GetFileName(sourcePath) + ".");
        }

        private void SaveFile(bool saveAs)
        {
            if (!fileOpen)
            {
                MessageBox.Show(this, "No XFBIN is open.", "CPU Param Editor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string outputPath = filePath;
            if (saveAs)
            {
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.DefaultExt = ".xfbin";
                    dialog.Filter = "XFBIN files (*.xfbin)|*.xfbin";
                    dialog.FileName = Path.GetFileName(filePath);
                    dialog.Title = "Save CPU Parameter XFBIN As";
                    if (dialog.ShowDialog() != DialogResult.OK)
                        return;
                    outputPath = dialog.FileName;
                }
            }

            try
            {
                CommitActiveEntryIfSelected();

                using (XfbinParserBackend backend = new XfbinParserBackend(filePath))
                {
                    foreach (CpuParamChunkState state in chunks.Values.OrderBy(x => x.Kind))
                    {
                        byte[] chunkBytes = Build(state);
                        backend.UpsertChunk(
                            state.OriginalChunkName,
                            state.ChunkName,
                            BinaryChunkType,
                            state.ChunkPath,
                            ".binary",
                            chunkBytes,
                            state.ContainerVersion,
                            state.ContainerVersionAttribute);
                    }

                    backend.RepackTo(outputPath);
                }

                if (!File.Exists(outputPath))
                    throw new IOException("The XFBIN writer did not create the requested output file.");

                filePath = outputPath;
                foreach (CpuParamChunkState state in chunks.Values)
                    state.OriginalChunkName = state.ChunkName;
                Text = "CPU Param Editor - " + Path.GetFileName(outputPath);
                SetStatus("Saved " + chunks.Count + " CPU parameter chunk(s) to " + Path.GetFileName(outputPath) + ".");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not save CPU parameters", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Save failed.");
            }
        }

        private void RefreshAllEditors()
        {
            updatingUi = true;
            try
            {
                RefreshScriptGroups(0);
                RefreshStrengthGroups(0);
                RefreshActionEntries(0);
                RefreshPlayerEntries(0);
            }
            finally
            {
                updatingUi = false;
            }
            UpdateEditorEnabledStates();
        }

        private void UpdateEditorEnabledStates()
        {
            scriptRootPanel.Enabled = fileOpen && chunks.ContainsKey(CpuParamChunkKind.Script);
            strengthRootPanel.Enabled = fileOpen && chunks.ContainsKey(CpuParamChunkKind.Strength);
            actionRootPanel.Enabled = fileOpen && chunks.ContainsKey(CpuParamChunkKind.Action);
            playerRootPanel.Enabled = fileOpen && chunks.ContainsKey(CpuParamChunkKind.Player);
            saveToolStripMenuItem.Enabled = fileOpen;
            saveAsToolStripMenuItem.Enabled = fileOpen;
            closeToolStripMenuItem.Enabled = fileOpen;
        }

        private CpuScriptChunkState GetScriptChunk()
        {
            CpuParamChunkState state;
            return chunks.TryGetValue(CpuParamChunkKind.Script, out state) ? state as CpuScriptChunkState : null;
        }

        private CpuStrengthChunkState GetStrengthChunk()
        {
            CpuParamChunkState state;
            return chunks.TryGetValue(CpuParamChunkKind.Strength, out state) ? state as CpuStrengthChunkState : null;
        }

        private CpuActionChunkState GetActionChunk()
        {
            CpuParamChunkState state;
            return chunks.TryGetValue(CpuParamChunkKind.Action, out state) ? state as CpuActionChunkState : null;
        }

        private CpuPlayerChunkState GetPlayerChunk()
        {
            CpuParamChunkState state;
            return chunks.TryGetValue(CpuParamChunkKind.Player, out state) ? state as CpuPlayerChunkState : null;
        }

        private void RefreshScriptGroups(int requestedIndex)
        {
            scriptGroupListBox.BeginUpdate();
            scriptEntryListBox.BeginUpdate();
            try
            {
                CpuScriptChunkState chunk = GetScriptChunk();
                scriptGroupListBox.Items.Clear();
                if (chunk == null)
                {
                    scriptEntryListBox.Items.Clear();
                    ClearScriptEditor();
                    return;
                }
                for (int i = 0; i < chunk.Groups.Count; i++)
                    scriptGroupListBox.Items.Add("Group " + i + " (" + chunk.Groups[i].Instructions.Count + " instructions)");
                if (chunk.Groups.Count > 0)
                {
                    int selectedIndex = Math.Max(0, Math.Min(requestedIndex, chunk.Groups.Count - 1));
                    scriptGroupListBox.SelectedIndex = selectedIndex;
                    RefreshScriptEntries(selectedIndex, 0);
                }
                else
                    RefreshScriptEntries(-1, 0);
            }
            finally
            {
                scriptGroupListBox.EndUpdate();
                scriptEntryListBox.EndUpdate();
            }
        }

        private void RefreshScriptEntries(int groupIndex, int requestedIndex)
        {
            scriptEntryListBox.BeginUpdate();
            try
            {
                scriptEntryListBox.Items.Clear();
                CpuScriptChunkState chunk = GetScriptChunk();
                if (chunk == null || groupIndex < 0 || groupIndex >= chunk.Groups.Count)
                {
                    ClearScriptEditor();
                    return;
                }
                List<CpuScriptInstruction> entries = chunk.Groups[groupIndex].Instructions;
                for (int i = 0; i < entries.Count; i++)
                    scriptEntryListBox.Items.Add(BuildScriptEntryLabel(i, entries[i]));
                if (entries.Count > 0)
                {
                    scriptEntryListBox.SelectedIndex = Math.Max(0, Math.Min(requestedIndex, entries.Count - 1));
                    LoadSelectedScriptEntry();
                }
                else
                    ClearScriptEditor();
            }
            finally
            {
                scriptEntryListBox.EndUpdate();
            }
        }

        private static string DescribeInstruction(CpuScriptInstruction entry)
        {
            switch ((CpuScriptCommand)entry.CommandNumber)
            {
                case CpuScriptCommand.SetProb:
                    return "SetProb: Probability[" + entry.Arguments[0] + "] = " + entry.Arguments[1];
                case CpuScriptCommand.AddProb:
                    return "AddProb: Probability[" + entry.Arguments[0] + "] += " + entry.Arguments[1];
                case CpuScriptCommand.JudgeGauge:
                    return "JudgeGauge: " + DescribeTarget(entry.Arguments[0]) + "." + DescribeGauge(entry.Arguments[1]) + " " +
                           DescribeComparison(entry.Arguments[3]) + " " + entry.Arguments[2] + "%";
                case CpuScriptCommand.JudgeSituation:
                    return "JudgeSituation: " + DescribeTarget(entry.Arguments[0]) + "." + DescribeSituation(entry.Arguments[1]) +
                           " == " + DescribeBitTest(entry.Arguments[2]);
                case CpuScriptCommand.JudgeDistance:
                    return "JudgeDistance: distance " + DescribeComparison(entry.Arguments[2]) + " " + entry.Arguments[1];
                case CpuScriptCommand.SetParam:
                    return "SetParam: Param[" + entry.Arguments[0] + "] = " + entry.Arguments[1];
                case CpuScriptCommand.JudgeAction:
                    return "JudgeAction: " + DescribeTarget(entry.Arguments[0]) + "." + DescribeAction(entry.Arguments[1]) +
                           " == " + DescribeBitTest(entry.Arguments[2]);
                case CpuScriptCommand.None:
                    return "Control marker, type " + entry.Type;
                default:
                    return "Type " + entry.Type + ", Command " + entry.CommandNumber;
            }
        }

        private static string BuildScriptEntryLabel(int index, CpuScriptInstruction entry)
        {
            return index + ": Type " + entry.Type + " (" + DescribeScriptType(entry.Type) + ")" +
                   " | Command " + entry.CommandNumber + " (" + DescribeScriptCommand(entry.CommandNumber) + ")" +
                   " | " + DescribeInstruction(entry);
        }

        private static string DescribeScriptType(ushort value)
        {
            switch ((CpuScriptType)value)
            {
                case CpuScriptType.CtrlIf: return "Control If";
                case CpuScriptType.NextProcessIf: return "Next Process If";
                case CpuScriptType.Skip2: return "Skip / Deprecated";
                case CpuScriptType.CtrlSwitch: return "Control Switch";
                case CpuScriptType.NextProcessSwitch: return "Next Process Switch";
                case CpuScriptType.Skip5: return "Skip / Deprecated";
                case CpuScriptType.CtrlJump: return "Control Jump";
                case CpuScriptType.Skip7: return "Skip / Deprecated";
                case CpuScriptType.End: return "End";
                case CpuScriptType.CtrlCommand: return "Control Command";
                case CpuScriptType.Unknown10: return "Unknown";
                default: return "Unknown";
            }
        }

        private static string DescribeScriptCommand(ushort value)
        {
            switch ((CpuScriptCommand)value)
            {
                case CpuScriptCommand.SetProb: return "Set Probability";
                case CpuScriptCommand.AddProb: return "Add Probability";
                case CpuScriptCommand.JudgeGauge: return "Judge Gauge";
                case CpuScriptCommand.JudgeSituation: return "Judge Situation";
                case CpuScriptCommand.JudgeDistance: return "Judge Distance";
                case CpuScriptCommand.SetParam: return "Set Parameter";
                case CpuScriptCommand.JudgeAction: return "Judge Action";
                case CpuScriptCommand.None: return "None / Control Marker";
                default: return "Unknown";
            }
        }

        private static string DescribeComparison(int value)
        {
            switch ((CpuCompareOperation)value)
            {
                case CpuCompareOperation.Equal: return "==";
                case CpuCompareOperation.NotEqual: return "!=";
                case CpuCompareOperation.Greater: return ">";
                case CpuCompareOperation.GreaterEqual: return ">=";
                case CpuCompareOperation.Less: return "<";
                case CpuCompareOperation.LessEqual: return "<=";
                default: return "comparison " + value;
            }
        }

        private static string DescribeBitTest(int value)
        {
            switch ((CpuBitTestMode)value)
            {
                case CpuBitTestMode.MustBeSet: return "TRUE";
                case CpuBitTestMode.MustBeClear: return "FALSE";
                default: return "bit-test " + value;
            }
        }

        private static string DescribeTarget(int value)
        {
            switch ((CpuScriptTarget)value)
            {
                case CpuScriptTarget.Self: return "Self";
                case CpuScriptTarget.Enemy: return "Enemy";
                default: return "Target[" + value + "]";
            }
        }

        private static string DescribeGauge(int value)
        {
            switch ((CpuGaugeType)value)
            {
                case CpuGaugeType.Life: return "Life";
                case CpuGaugeType.Chakra: return "Chakra";
                case CpuGaugeType.GuardPower: return "GuardPower";
                case CpuGaugeType.TeamPower: return "TeamPower";
                default: return "Gauge[" + value + "]";
            }
        }

        private static string DescribeSituation(int value)
        {
            switch ((CpuSituationId)value)
            {
                case CpuSituationId.Unused00: return "Unused00";
                case CpuSituationId.Unused01: return "Unused01";
                case CpuSituationId.Unused02: return "Unused02";
                case CpuSituationId.IsSupportSkillL: return "IsSupportSkillL";
                case CpuSituationId.IsSupportSkillR: return "IsSupportSkillR";
                case CpuSituationId.IsAttackTypeSupportL: return "IsAttackTypeSupportL";
                case CpuSituationId.IsAttackTypeSupportR: return "IsAttackTypeSupportR";
                case CpuSituationId.IsAwake: return "IsAwake";
                case CpuSituationId.IsHugeAwake08: return "IsHugeAwake[8]";
                case CpuSituationId.IsHugeAwake09: return "IsHugeAwake[9]";
                case CpuSituationId.IsEnableConditionLifeDecrease: return "IsEnableConditionLifeDecrease";
                case CpuSituationId.IsEnableConditionSleep: return "IsEnableConditionSleep";
                case CpuSituationId.IsEnableConditionSeal: return "IsEnableConditionSeal";
                case CpuSituationId.IsEnableConditionAutoDodge: return "IsEnableConditionAutoDodge";
                case CpuSituationId.Unused14: return "Unused14";
                case CpuSituationId.IsSuperArmor: return "IsSuperArmor";
                case CpuSituationId.Unused16: return "Unused16";
                case CpuSituationId.IsEnableChakraInfinity: return "IsEnableChakraInfinity";
                case CpuSituationId.IsInvincibleAbove30: return "IsInvincibleAbove30";
                case CpuSituationId.IsSpecialSupportL: return "IsSpecialSupportL";
                case CpuSituationId.IsSpecialSupportR: return "IsSpecialSupportR";
                default: return "Situation[" + value + "]";
            }
        }

        private static string DescribeAction(int value)
        {
            switch ((CpuActionId)value)
            {
                case CpuActionId.IsActionFree: return "IsActionFree";
                case CpuActionId.IsActionNinjaMove: return "IsActionNinjaMove";
                case CpuActionId.IsActionGuard: return "IsActionGuard";
                case CpuActionId.IsActionDamage: return "IsActionDamage";
                case CpuActionId.IsActionDown: return "IsActionDown";
                case CpuActionId.IsActionCharge: return "IsActionCharge";
                case CpuActionId.IsActionAwake: return "IsActionAwake";
                case CpuActionId.IsActionSkill: return "IsActionSkill";
                case CpuActionId.IsActionDefenseless: return "IsActionDefenseless";
                case CpuActionId.IsAwakeNow: return "IsAwakeNow";
                default: return "Action[" + value + "]";
            }
        }

        private void LoadSelectedScriptEntry()
        {
            CpuScriptInstruction entry = GetSelectedScriptEntry();
            if (entry == null)
            {
                ClearScriptEditor();
                return;
            }
            SelectChoice(scriptTypeComboBox, entry.Type);
            SelectChoice(scriptCommandComboBox, entry.CommandNumber);
            NumericUpDown[] controls = GetScriptArgumentControls();
            for (int i = 0; i < controls.Length; i++)
                controls[i].Value = entry.Arguments[i];
            // The dropdowns still hold the previous entry's values; don't copy them over the values just loaded.
            scriptArgument0UsesEnum = false;
            scriptArgument1UsesEnum = false;
            scriptArgument2UsesEnum = false;
            scriptArgument3UsesEnum = false;
            RefreshScriptArgumentDefinitions();
            scriptEditorGroupBox.Enabled = true;
        }

        private CpuScriptInstruction GetSelectedScriptEntry()
        {
            CpuScriptChunkState chunk = GetScriptChunk();
            int groupIndex = scriptGroupListBox.SelectedIndex;
            int entryIndex = scriptEntryListBox.SelectedIndex;
            if (chunk == null || groupIndex < 0 || groupIndex >= chunk.Groups.Count)
                return null;
            if (entryIndex < 0 || entryIndex >= chunk.Groups[groupIndex].Instructions.Count)
                return null;
            return chunk.Groups[groupIndex].Instructions[entryIndex];
        }

        private CpuScriptInstruction BuildScriptEntryFromEditor()
        {
            CpuScriptInstruction entry = new CpuScriptInstruction
            {
                Type = checked((ushort)GetChoice(scriptTypeComboBox)),
                CommandNumber = checked((ushort)GetChoice(scriptCommandComboBox)),
                Arguments = new int[8]
            };
            NumericUpDown[] controls = GetScriptArgumentControls();
            for (int i = 0; i < controls.Length; i++)
                entry.Arguments[i] = decimal.ToInt32(controls[i].Value);
            if (scriptArgument0UsesEnum)
                entry.Arguments[0] = GetChoice(scriptArgument0EnumComboBox);
            if (scriptArgument1UsesEnum)
                entry.Arguments[1] = GetChoice(scriptArgument1EnumComboBox);
            if (scriptArgument2UsesEnum)
                entry.Arguments[2] = GetChoice(scriptArgument2EnumComboBox);
            if (scriptArgument3UsesEnum)
                entry.Arguments[3] = GetChoice(scriptArgument3EnumComboBox);
            return entry;
        }

        private NumericUpDown[] GetScriptArgumentControls()
        {
            return new[]
            {
                scriptArgument0Value, scriptArgument1Value, scriptArgument2Value, scriptArgument3Value,
                scriptArgument4Value, scriptArgument5Value, scriptArgument6Value, scriptArgument7Value
            };
        }

        private void ClearScriptEditor()
        {
            scriptEditorGroupBox.Enabled = false;
            scriptTypeComboBox.SelectedIndex = -1;
            scriptCommandComboBox.SelectedIndex = -1;
            foreach (NumericUpDown control in GetScriptArgumentControls())
                control.Value = -1;
            RefreshScriptArgumentDefinitions();
        }

        private void AddScriptGroup()
        {
            CpuScriptChunkState chunk = GetScriptChunk();
            chunk.Groups.Add(new CpuScriptGroup());
            RefreshScriptGroups(chunk.Groups.Count - 1);
        }

        private void DuplicateScriptGroup()
        {
            CpuScriptChunkState chunk = GetScriptChunk();
            int index = scriptGroupListBox.SelectedIndex;
            if (index < 0) return;
            chunk.Groups.Insert(index + 1, chunk.Groups[index].Clone());
            RefreshScriptGroups(index + 1);
        }

        private void DeleteScriptGroup()
        {
            CpuScriptChunkState chunk = GetScriptChunk();
            int index = scriptGroupListBox.SelectedIndex;
            if (index < 0) return;
            if (chunk.Groups.Count == 1)
            {
                MessageBox.Show(this, "cpu_script must keep at least one group.");
                return;
            }
            chunk.Groups.RemoveAt(index);
            RefreshScriptGroups(Math.Min(index, chunk.Groups.Count - 1));
        }

        private void AddScriptEntry()
        {
            CpuScriptChunkState chunk = GetScriptChunk();
            int groupIndex = scriptGroupListBox.SelectedIndex;
            if (groupIndex < 0) return;
            CpuScriptInstruction entry = new CpuScriptInstruction
            {
                Type = (ushort)CpuScriptType.CtrlCommand,
                CommandNumber = (ushort)CpuScriptCommand.None
            };
            chunk.Groups[groupIndex].Instructions.Add(entry);
            RefreshScriptGroups(groupIndex);
            scriptEntryListBox.SelectedIndex = chunk.Groups[groupIndex].Instructions.Count - 1;
        }

        private void DuplicateScriptEntry()
        {
            CpuScriptChunkState chunk = GetScriptChunk();
            int groupIndex = scriptGroupListBox.SelectedIndex;
            int entryIndex = scriptEntryListBox.SelectedIndex;
            CpuScriptInstruction entry = GetSelectedScriptEntry();
            if (entry == null) return;
            chunk.Groups[groupIndex].Instructions.Insert(entryIndex + 1, entry.Clone());
            RefreshScriptGroups(groupIndex);
            scriptEntryListBox.SelectedIndex = entryIndex + 1;
        }

        private void DeleteScriptEntry()
        {
            CpuScriptChunkState chunk = GetScriptChunk();
            int groupIndex = scriptGroupListBox.SelectedIndex;
            int entryIndex = scriptEntryListBox.SelectedIndex;
            if (GetSelectedScriptEntry() == null) return;
            chunk.Groups[groupIndex].Instructions.RemoveAt(entryIndex);
            RefreshScriptGroups(groupIndex);
            if (chunk.Groups[groupIndex].Instructions.Count > 0)
                scriptEntryListBox.SelectedIndex = Math.Min(entryIndex, chunk.Groups[groupIndex].Instructions.Count - 1);
        }

        private void UpdateScriptEntry(bool showMessage)
        {
            CpuScriptChunkState chunk = GetScriptChunk();
            int groupIndex = scriptGroupListBox.SelectedIndex;
            int entryIndex = scriptEntryListBox.SelectedIndex;
            if (GetSelectedScriptEntry() == null)
            {
                if (showMessage) MessageBox.Show(this, "Select a script instruction first.");
                return;
            }
            chunk.Groups[groupIndex].Instructions[entryIndex] = BuildScriptEntryFromEditor();
            scriptEntryListBox.Items[entryIndex] = BuildScriptEntryLabel(entryIndex, chunk.Groups[groupIndex].Instructions[entryIndex]);
        }

        private void RefreshStrengthGroups(int requestedIndex)
        {
            strengthGroupListBox.BeginUpdate();
            strengthEntryListBox.BeginUpdate();
            try
            {
                CpuStrengthChunkState chunk = GetStrengthChunk();
                strengthGroupListBox.Items.Clear();
                if (chunk == null)
                {
                    strengthEntryListBox.Items.Clear();
                    ClearStrengthEditor();
                    return;
                }
                for (int i = 0; i < chunk.Groups.Count; i++)
                    strengthGroupListBox.Items.Add("Strength level " + i + " (" + chunk.Groups[i].Entries.Count + " entries)");
                if (chunk.Groups.Count > 0)
                {
                    int selectedIndex = Math.Max(0, Math.Min(requestedIndex, chunk.Groups.Count - 1));
                    strengthGroupListBox.SelectedIndex = selectedIndex;
                    RefreshStrengthEntries(selectedIndex, 0);
                }
                else
                    RefreshStrengthEntries(-1, 0);
            }
            finally
            {
                strengthGroupListBox.EndUpdate();
                strengthEntryListBox.EndUpdate();
            }
        }

        private void RefreshStrengthEntries(int groupIndex, int requestedIndex)
        {
            strengthEntryListBox.BeginUpdate();
            try
            {
                strengthEntryListBox.Items.Clear();
                CpuStrengthChunkState chunk = GetStrengthChunk();
                if (chunk == null || groupIndex < 0 || groupIndex >= chunk.Groups.Count)
                {
                    ClearStrengthEditor();
                    return;
                }
                List<CpuStrengthEntry> entries = chunk.Groups[groupIndex].Entries;
                for (int i = 0; i < entries.Count; i++)
                    strengthEntryListBox.Items.Add(BuildStrengthEntryLabel(i, entries[i]));
                if (entries.Count > 0)
                {
                    strengthEntryListBox.SelectedIndex = Math.Max(0, Math.Min(requestedIndex, entries.Count - 1));
                    LoadSelectedStrengthEntry();
                }
                else
                    ClearStrengthEditor();
            }
            finally
            {
                strengthEntryListBox.EndUpdate();
            }
        }

        private CpuStrengthEntry GetSelectedStrengthEntry()
        {
            CpuStrengthChunkState chunk = GetStrengthChunk();
            int groupIndex = strengthGroupListBox.SelectedIndex;
            int entryIndex = strengthEntryListBox.SelectedIndex;
            if (chunk == null || groupIndex < 0 || groupIndex >= chunk.Groups.Count)
                return null;
            if (entryIndex < 0 || entryIndex >= chunk.Groups[groupIndex].Entries.Count)
                return null;
            return chunk.Groups[groupIndex].Entries[entryIndex];
        }

        private void LoadSelectedStrengthEntry()
        {
            CpuStrengthEntry entry = GetSelectedStrengthEntry();
            if (entry == null)
            {
                ClearStrengthEditor();
                return;
            }
            SelectChoice(strengthTypeComboBox, entry.Type);
            SelectChoice(strengthCommandComboBox, entry.CommandNumber);
            strengthParameterValue.Value = entry.ParamId;
            strengthValueValue.Value = entry.Value;
            NumericUpDown[] controls = GetStrengthUnusedArgumentControls();
            for (int i = 0; i < controls.Length; i++)
                controls[i].Value = entry.UnusedArguments[i];
            strengthEditorGroupBox.Enabled = true;
        }

        private CpuStrengthEntry BuildStrengthEntryFromEditor()
        {
            CpuStrengthEntry entry = new CpuStrengthEntry
            {
                Type = checked((ushort)GetChoice(strengthTypeComboBox)),
                CommandNumber = checked((ushort)GetChoice(strengthCommandComboBox)),
                ParamId = decimal.ToInt32(strengthParameterValue.Value),
                Value = decimal.ToInt32(strengthValueValue.Value),
                UnusedArguments = new int[6]
            };
            NumericUpDown[] controls = GetStrengthUnusedArgumentControls();
            for (int i = 0; i < controls.Length; i++)
                entry.UnusedArguments[i] = decimal.ToInt32(controls[i].Value);
            return entry;
        }

        private static string BuildStrengthEntryLabel(int index, CpuStrengthEntry entry)
        {
            return index + ": Type " + entry.Type + " (" + DescribeScriptType(entry.Type) + ")" +
                   " | Command " + entry.CommandNumber + " (" + DescribeScriptCommand(entry.CommandNumber) + ")" +
                   " | Param[" + entry.ParamId + "] = " + entry.Value;
        }

        private NumericUpDown[] GetStrengthUnusedArgumentControls()
        {
            return new[]
            {
                strengthUnused0Value, strengthUnused1Value, strengthUnused2Value,
                strengthUnused3Value, strengthUnused4Value, strengthUnused5Value
            };
        }

        private void ClearStrengthEditor()
        {
            strengthEditorGroupBox.Enabled = false;
            strengthTypeComboBox.SelectedIndex = -1;
            strengthCommandComboBox.SelectedIndex = -1;
            strengthParameterValue.Value = 0;
            strengthValueValue.Value = 0;
            foreach (NumericUpDown control in GetStrengthUnusedArgumentControls())
                control.Value = -1;
        }

        private void AddStrengthGroup()
        {
            CpuStrengthChunkState chunk = GetStrengthChunk();
            chunk.Groups.Add(new CpuStrengthGroup());
            RefreshStrengthGroups(chunk.Groups.Count - 1);
        }

        private void DuplicateStrengthGroup()
        {
            CpuStrengthChunkState chunk = GetStrengthChunk();
            int index = strengthGroupListBox.SelectedIndex;
            if (index < 0) return;
            chunk.Groups.Insert(index + 1, chunk.Groups[index].Clone());
            RefreshStrengthGroups(index + 1);
        }

        private void DeleteStrengthGroup()
        {
            CpuStrengthChunkState chunk = GetStrengthChunk();
            int index = strengthGroupListBox.SelectedIndex;
            if (index < 0) return;
            if (chunk.Groups.Count == 1)
            {
                MessageBox.Show(this, "cpu_strength must keep at least one group.");
                return;
            }
            chunk.Groups.RemoveAt(index);
            RefreshStrengthGroups(Math.Min(index, chunk.Groups.Count - 1));
        }

        private void AddStrengthEntry()
        {
            CpuStrengthChunkState chunk = GetStrengthChunk();
            int groupIndex = strengthGroupListBox.SelectedIndex;
            if (groupIndex < 0) return;
            chunk.Groups[groupIndex].Entries.Add(new CpuStrengthEntry());
            RefreshStrengthGroups(groupIndex);
            strengthEntryListBox.SelectedIndex = chunk.Groups[groupIndex].Entries.Count - 1;
        }

        private void DuplicateStrengthEntry()
        {
            CpuStrengthChunkState chunk = GetStrengthChunk();
            int groupIndex = strengthGroupListBox.SelectedIndex;
            int entryIndex = strengthEntryListBox.SelectedIndex;
            CpuStrengthEntry entry = GetSelectedStrengthEntry();
            if (entry == null) return;
            chunk.Groups[groupIndex].Entries.Insert(entryIndex + 1, entry.Clone());
            RefreshStrengthGroups(groupIndex);
            strengthEntryListBox.SelectedIndex = entryIndex + 1;
        }

        private void DeleteStrengthEntry()
        {
            CpuStrengthChunkState chunk = GetStrengthChunk();
            int groupIndex = strengthGroupListBox.SelectedIndex;
            int entryIndex = strengthEntryListBox.SelectedIndex;
            if (GetSelectedStrengthEntry() == null) return;
            chunk.Groups[groupIndex].Entries.RemoveAt(entryIndex);
            RefreshStrengthGroups(groupIndex);
            if (chunk.Groups[groupIndex].Entries.Count > 0)
                strengthEntryListBox.SelectedIndex = Math.Min(entryIndex, chunk.Groups[groupIndex].Entries.Count - 1);
        }

        private void UpdateStrengthEntry(bool showMessage)
        {
            CpuStrengthChunkState chunk = GetStrengthChunk();
            int groupIndex = strengthGroupListBox.SelectedIndex;
            int entryIndex = strengthEntryListBox.SelectedIndex;
            if (GetSelectedStrengthEntry() == null)
            {
                if (showMessage) MessageBox.Show(this, "Select a strength entry first.");
                return;
            }
            chunk.Groups[groupIndex].Entries[entryIndex] = BuildStrengthEntryFromEditor();
            CpuStrengthEntry entry = chunk.Groups[groupIndex].Entries[entryIndex];
            strengthEntryListBox.Items[entryIndex] = BuildStrengthEntryLabel(entryIndex, entry);
        }

        private void RefreshActionEntries(int requestedIndex)
        {
            actionEntryListBox.Items.Clear();
            CpuActionChunkState chunk = GetActionChunk();
            RefreshPlayerActionChoices();
            if (chunk == null)
            {
                ClearActionEditor();
                return;
            }
            for (int i = 0; i < chunk.Entries.Count; i++)
            {
                CpuActionEntry entry = chunk.Entries[i];
                actionEntryListBox.Items.Add(i + ": " + (string.IsNullOrWhiteSpace(entry.Name) ? "(unnamed)" : entry.Name));
            }
            if (chunk.Entries.Count > 0)
            {
                actionEntryListBox.SelectedIndex = Math.Max(0, Math.Min(requestedIndex, chunk.Entries.Count - 1));
                LoadSelectedActionEntry();
            }
            else
                ClearActionEditor();
        }

        private CpuActionEntry GetSelectedActionEntry()
        {
            CpuActionChunkState chunk = GetActionChunk();
            int index = actionEntryListBox.SelectedIndex;
            return chunk != null && index >= 0 && index < chunk.Entries.Count ? chunk.Entries[index] : null;
        }

        private void LoadSelectedActionEntry()
        {
            CpuActionEntry entry = GetSelectedActionEntry();
            if (entry == null)
            {
                ClearActionEditor();
                return;
            }
            actionNameTextBox.Text = entry.Name;
            NumericUpDown[] runtimeValueControls = GetActionRuntimeValueControls();
            ComboBox[] maskBitControls = GetActionMaskBitControls();
            int[] runtimeValues = GetActionRuntimeValues(entry);
            for (int i = 0; i < runtimeValueControls.Length; i++) runtimeValueControls[i].Value = runtimeValues[i];
            for (int i = 0; i < maskBitControls.Length; i++) SetAttributeValue(maskBitControls[i], entry.ActionMaskBitIndices[i]);
            actionEditorGroupBox.Enabled = true;
        }

        private CpuActionEntry BuildActionEntryFromEditor()
        {
            CpuActionEntry entry = new CpuActionEntry
            {
                Name = actionNameTextBox.Text,
                RuntimeValue08 = decimal.ToInt32(actionUnknown0Value.Value),
                RuntimeValue0C = decimal.ToInt32(actionUnknown1Value.Value),
                RuntimeValue10 = decimal.ToInt32(actionUnknown2Value.Value),
                RuntimeValue14 = decimal.ToInt32(actionUnknown3Value.Value),
                RuntimeValue18Base = decimal.ToInt32(actionUnknown4Value.Value),
                RuntimeValue18Addend = decimal.ToInt32(actionUnknown5Value.Value),
                ActionMaskBitIndices = new int[4]
            };
            ComboBox[] maskBitControls = GetActionMaskBitControls();
            for (int i = 0; i < maskBitControls.Length; i++)
                entry.ActionMaskBitIndices[i] = GetAttributeValue(maskBitControls[i]);
            return entry;
        }

        private static int[] GetActionRuntimeValues(CpuActionEntry entry)
        {
            return new[]
            {
                entry.RuntimeValue08, entry.RuntimeValue0C, entry.RuntimeValue10,
                entry.RuntimeValue14, entry.RuntimeValue18Base, entry.RuntimeValue18Addend
            };
        }

        private NumericUpDown[] GetActionRuntimeValueControls()
        {
            return new[] { actionUnknown0Value, actionUnknown1Value, actionUnknown2Value, actionUnknown3Value, actionUnknown4Value, actionUnknown5Value };
        }

        // Attribute dropdowns: item 0 = None (stored as 9999), item N + 1 = bit N. A value with no item is added as "Other value (N)" and kept in Tag.
        private const int AttributeNone = 9999;
        private const int AttributeItemCount = 33;

        private static void SetAttributeValue(ComboBox box, int value)
        {
            while (box.Items.Count > AttributeItemCount) box.Items.RemoveAt(AttributeItemCount);
            if (value == AttributeNone)
                box.SelectedIndex = 0;
            else if (value >= 0 && value < AttributeItemCount - 1)
                box.SelectedIndex = value + 1;
            else
            {
                box.Tag = value;
                box.SelectedIndex = box.Items.Add("Other value (" + value + ")");
            }
        }

        private static int GetAttributeValue(ComboBox box)
        {
            if (box.SelectedIndex <= 0) return AttributeNone;
            if (box.SelectedIndex < AttributeItemCount) return box.SelectedIndex - 1;
            return box.Tag is int other ? other : AttributeNone;
        }

        private ComboBox[] GetActionMaskBitControls()
        {
            return new[] { actionTag0Value, actionTag1Value, actionTag2Value, actionTag3Value };
        }

        private void ClearActionEditor()
        {
            actionEditorGroupBox.Enabled = false;
            actionNameTextBox.Text = string.Empty;
            foreach (NumericUpDown control in GetActionRuntimeValueControls()) control.Value = 0;
            foreach (ComboBox control in GetActionMaskBitControls()) SetAttributeValue(control, AttributeNone);
        }

        private string BuildNextActionName()
        {
            CpuActionChunkState chunk = GetActionChunk();
            HashSet<string> names = new HashSet<string>(chunk.Entries.Select(x => x.Name), StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < int.MaxValue; i++)
            {
                string candidate = "CAP_" + i.ToString("D3");
                if (!names.Contains(candidate)) return candidate;
            }
            return "CAP_NEW";
        }

        private void AddActionEntry()
        {
            CpuActionChunkState chunk = GetActionChunk();
            CpuActionEntry entry = new CpuActionEntry { Name = BuildNextActionName() };
            chunk.Entries.Add(entry);
            RefreshActionEntries(chunk.Entries.Count - 1);
        }

        private void DuplicateActionEntry()
        {
            CpuActionChunkState chunk = GetActionChunk();
            int index = actionEntryListBox.SelectedIndex;
            CpuActionEntry entry = GetSelectedActionEntry();
            if (entry == null) return;
            CpuActionEntry copy = entry.Clone();
            copy.Name = BuildNextActionName();
            chunk.Entries.Insert(index + 1, copy);
            RefreshActionEntries(index + 1);
        }

        private void DeleteActionEntry()
        {
            CpuActionChunkState chunk = GetActionChunk();
            int index = actionEntryListBox.SelectedIndex;
            if (GetSelectedActionEntry() == null) return;
            chunk.Entries.RemoveAt(index);
            RefreshActionEntries(Math.Min(index, chunk.Entries.Count - 1));
        }

        private void UpdateActionEntry(bool showMessage)
        {
            CpuActionChunkState chunk = GetActionChunk();
            int index = actionEntryListBox.SelectedIndex;
            if (GetSelectedActionEntry() == null)
            {
                if (showMessage) MessageBox.Show(this, "Select an action entry first.");
                return;
            }
            chunk.Entries[index] = BuildActionEntryFromEditor();
            actionEntryListBox.Items[index] = index + ": " + chunk.Entries[index].Name;
            RefreshPlayerActionChoices();
        }

        private void RefreshPlayerEntries(int requestedIndex)
        {
            playerEntryListBox.Items.Clear();
            CpuPlayerChunkState chunk = GetPlayerChunk();
            if (chunk == null)
            {
                ClearPlayerEditor();
                return;
            }
            for (int i = 0; i < chunk.Entries.Count; i++)
            {
                CpuPlayerEntry entry = chunk.Entries[i];
                playerEntryListBox.Items.Add(BuildPlayerEntryLabel(i, entry));
            }
            if (chunk.Entries.Count > 0)
            {
                playerEntryListBox.SelectedIndex = Math.Max(0, Math.Min(requestedIndex, chunk.Entries.Count - 1));
                LoadSelectedPlayerEntry();
            }
            else
                ClearPlayerEditor();
        }

        private static string GetPlayerTypeLabel(int value)
        {
            switch (value)
            {
                case (int)CpuPlayerType.Normal: return "Normal";
                case (int)CpuPlayerType.UnobservedType01: return "Group 1";
                case (int)CpuPlayerType.ProjectileType: return "Projectile Type";
                case (int)CpuPlayerType.UnobservedType03: return "Group 3";
                case (int)CpuPlayerType.UnobservedType04: return "Unobserved / Possible Grounded Special";
                case (int)CpuPlayerType.AwakenMoveset: return "Awaken Moveset";
                case (int)CpuPlayerType.ProjectileAwakenType: return "Projectile Awaken Type";
                case (int)CpuPlayerType.PuppetType: return "Puppet Type";
                case (int)CpuPlayerType.UnobservedType08: return "Group 8";
                case (int)CpuPlayerType.UnobservedType09: return "Group 9";
                case (int)CpuPlayerType.UnobservedType10: return "Group 10";
                default: return "Unknown " + value;
            }
        }

        private string BuildPlayerEntryLabel(int entryIndex, CpuPlayerEntry entry)
        {
            string characterId;
            string character = TryGetCharacodeId(entry.Characode, out characterId)
                ? "[Entry " + entry.Characode + "] " + characterId
                : "Characode Entry " + entry.Characode;
            return entryIndex + ": " + character + " | " + GetPlayerTypeLabel(entry.Type) +
                   " | Awakening Script " + entry.AwakeningScriptType +
                   " | Instant Awakening Script " + entry.InstantAwakeningScriptType;
        }

        private bool IsKnownCharacodeEntry(int characodeEntry)
        {
            string characterId;
            return TryGetCharacodeId(characodeEntry, out characterId);
        }

        private bool TryGetCharacodeId(int characodeEntry, out string characterId)
        {
            // cpuPlayerParam stores a one-based characode entry number. The parsed
            // characode ID list is zero-based, so entry 1 resolves to list position 0.
            if (characodeEntry > 0 && characodeEntry <= characodeIds.Count &&
                !string.IsNullOrWhiteSpace(characodeIds[characodeEntry - 1]))
            {
                characterId = characodeIds[characodeEntry - 1];
                return true;
            }

            characterId = string.Empty;
            return false;
        }

        private void RefreshSelectedCharacterId()
        {
            string characterId;
            int index = decimal.ToInt32(playerCharacodeValue.Value);
            if (TryGetCharacodeId(index, out characterId))
                playerCharacterIdTextBox.Text = characterId;
            else if (characodeIds.Count == 0)
                playerCharacterIdTextBox.Text = "Load characode reference";
            else
                playerCharacterIdTextBox.Text = "Entry not found";
        }

        private CpuPlayerEntry GetSelectedPlayerEntry()
        {
            CpuPlayerChunkState chunk = GetPlayerChunk();
            int index = playerEntryListBox.SelectedIndex;
            return chunk != null && index >= 0 && index < chunk.Entries.Count ? chunk.Entries[index] : null;
        }

        private void LoadSelectedPlayerEntry()
        {
            CpuPlayerEntry entry = GetSelectedPlayerEntry();
            if (entry == null)
            {
                ClearPlayerEditor();
                return;
            }
            playerCharacodeValue.Value = entry.Characode;
            RefreshSelectedCharacterId();
            SelectChoice(playerTypeComboBox, entry.Type);
            playerScriptGroupAValue.Value = entry.AwakeningScriptType;
            playerScriptGroupAFlagValue.Value = entry.AwakeningScriptTypeFlag;
            playerReservedGroupLikeIndexBValue.Value = entry.InstantAwakeningScriptType;
            playerReservedGroupLikeFlagBValue.Value = entry.InstantAwakeningScriptTypeFlag;
            for (int i = 0; i < PlayerStringSlotIndices.Length; i++)
                playerActionSlotsGrid.Rows[i].Cells[1].Value = entry.ActionSlots[PlayerStringSlotIndices[i]] ?? string.Empty;
            playerEditorGroupBox.Enabled = true;
        }

        private CpuPlayerEntry BuildPlayerEntryFromEditor()
        {
            playerActionSlotsGrid.EndEdit();
            CpuPlayerEntry entry = new CpuPlayerEntry
            {
                Characode = decimal.ToInt32(playerCharacodeValue.Value),
                Type = GetChoice(playerTypeComboBox),
                AwakeningScriptType = decimal.ToUInt32(playerScriptGroupAValue.Value),
                AwakeningScriptTypeFlag = decimal.ToUInt32(playerScriptGroupAFlagValue.Value),
                InstantAwakeningScriptType = decimal.ToUInt32(playerReservedGroupLikeIndexBValue.Value),
                InstantAwakeningScriptTypeFlag = decimal.ToUInt32(playerReservedGroupLikeFlagBValue.Value)
            };
            for (int i = 0; i < PlayerStringSlotIndices.Length; i++)
            {
                object value = playerActionSlotsGrid.Rows[i].Cells[1].Value;
                entry.ActionSlots[PlayerStringSlotIndices[i]] = value == null ? string.Empty : Convert.ToString(value);
            }
            return entry;
        }

        private void ClearPlayerEditor()
        {
            playerEditorGroupBox.Enabled = false;
            playerCharacodeValue.Value = 0;
            playerCharacterIdTextBox.Clear();
            playerTypeComboBox.SelectedIndex = -1;
            playerScriptGroupAValue.Value = 0;
            playerScriptGroupAFlagValue.Value = 0;
            playerReservedGroupLikeIndexBValue.Value = 0;
            playerReservedGroupLikeFlagBValue.Value = 0;
            for (int i = 0; i < playerActionSlotsGrid.Rows.Count; i++)
                playerActionSlotsGrid.Rows[i].Cells[1].Value = string.Empty;
        }

        private void AddPlayerEntry()
        {
            CpuPlayerChunkState chunk = GetPlayerChunk();
            chunk.Entries.Add(new CpuPlayerEntry());
            RefreshPlayerEntries(chunk.Entries.Count - 1);
        }

        private void DuplicatePlayerEntry()
        {
            CpuPlayerChunkState chunk = GetPlayerChunk();
            int index = playerEntryListBox.SelectedIndex;
            CpuPlayerEntry entry = GetSelectedPlayerEntry();
            if (entry == null) return;
            chunk.Entries.Insert(index + 1, entry.Clone());
            RefreshPlayerEntries(index + 1);
        }

        private void DeletePlayerEntry()
        {
            CpuPlayerChunkState chunk = GetPlayerChunk();
            int index = playerEntryListBox.SelectedIndex;
            if (GetSelectedPlayerEntry() == null) return;
            chunk.Entries.RemoveAt(index);
            RefreshPlayerEntries(Math.Min(index, chunk.Entries.Count - 1));
        }

        private void UpdatePlayerEntry(bool showMessage)
        {
            CpuPlayerChunkState chunk = GetPlayerChunk();
            int index = playerEntryListBox.SelectedIndex;
            if (GetSelectedPlayerEntry() == null)
            {
                if (showMessage) MessageBox.Show(this, "Select a player entry first.");
                return;
            }
            chunk.Entries[index] = BuildPlayerEntryFromEditor();
            CpuPlayerEntry entry = chunk.Entries[index];
            playerEntryListBox.Items[index] = BuildPlayerEntryLabel(index, entry);
        }

        private void NavigateToPlayerAction(string actionName)
        {
            if (string.IsNullOrWhiteSpace(actionName))
            {
                SetStatus("Select an Action Name before clicking Edit.");
                return;
            }

            CpuActionChunkState actionChunk = GetActionChunk();
            if (actionChunk == null)
            {
                SetStatus("The CPU Action Param chunk is not loaded.");
                return;
            }

            int actionIndex = actionChunk.Entries.FindIndex(x =>
                string.Equals(x.Name, actionName, StringComparison.Ordinal));
            if (actionIndex < 0)
            {
                SetStatus("No CPU Action Param entry named " + actionName + " was found.");
                return;
            }

            UpdatePlayerEntry(false);
            chunkTabControl.SelectedTab = actionTabPage;
            actionEntryListBox.SelectedIndex = actionIndex;
            LoadSelectedActionEntry();
            SetStatus("Opened CPU Action Param entry " + actionName + ".");
        }

        private void CommitActiveEntryIfSelected()
        {
            switch (currentKind)
            {
                case CpuParamChunkKind.Script: UpdateScriptEntry(false); break;
                case CpuParamChunkKind.Strength: UpdateStrengthEntry(false); break;
                case CpuParamChunkKind.Action: UpdateActionEntry(false); break;
                case CpuParamChunkKind.Player: UpdatePlayerEntry(false); break;
            }
        }

        private void SetStatus(string message)
        {
            statusLabel.Text = message;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e) { OpenFile(); }
        private void saveToolStripMenuItem_Click(object sender, EventArgs e) { SaveFile(false); }
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e) { SaveFile(true); }
        private void closeToolStripMenuItem_Click(object sender, EventArgs e) { ClearFileState(); }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) { Close(); }
        private void loadCharacodeReferenceToolStripMenuItem_Click(object sender, EventArgs e) { OpenCharacodeReferences(); }

        private void chunkTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (updatingUi) return;
            if (chunkTabControl.SelectedTab == scriptTabPage) currentKind = CpuParamChunkKind.Script;
            else if (chunkTabControl.SelectedTab == strengthTabPage) currentKind = CpuParamChunkKind.Strength;
            else if (chunkTabControl.SelectedTab == actionTabPage) currentKind = CpuParamChunkKind.Action;
            else if (chunkTabControl.SelectedTab == playerTabPage) currentKind = CpuParamChunkKind.Player;
        }

        private void scriptGroupListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!updatingUi) RefreshScriptEntries(scriptGroupListBox.SelectedIndex, 0);
        }
        private void scriptEntryListBox_SelectedIndexChanged(object sender, EventArgs e) { if (!updatingUi) LoadSelectedScriptEntry(); }
        private void scriptCommandComboBox_SelectedIndexChanged(object sender, EventArgs e) { RefreshScriptArgumentDefinitions(); }
        private void scriptAddGroupButton_Click(object sender, EventArgs e) { AddScriptGroup(); }
        private void scriptDuplicateGroupButton_Click(object sender, EventArgs e) { DuplicateScriptGroup(); }
        private void scriptDeleteGroupButton_Click(object sender, EventArgs e) { DeleteScriptGroup(); }
        private void scriptAddEntryButton_Click(object sender, EventArgs e) { AddScriptEntry(); }
        private void scriptDuplicateEntryButton_Click(object sender, EventArgs e) { DuplicateScriptEntry(); }
        private void scriptDeleteEntryButton_Click(object sender, EventArgs e) { DeleteScriptEntry(); }
        private void scriptApplyEntryButton_Click(object sender, EventArgs e) { UpdateScriptEntry(true); }

        private void strengthGroupListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!updatingUi) RefreshStrengthEntries(strengthGroupListBox.SelectedIndex, 0);
        }
        private void strengthEntryListBox_SelectedIndexChanged(object sender, EventArgs e) { if (!updatingUi) LoadSelectedStrengthEntry(); }
        private void strengthAddGroupButton_Click(object sender, EventArgs e) { AddStrengthGroup(); }
        private void strengthDuplicateGroupButton_Click(object sender, EventArgs e) { DuplicateStrengthGroup(); }
        private void strengthDeleteGroupButton_Click(object sender, EventArgs e) { DeleteStrengthGroup(); }
        private void strengthAddEntryButton_Click(object sender, EventArgs e) { AddStrengthEntry(); }
        private void strengthDuplicateEntryButton_Click(object sender, EventArgs e) { DuplicateStrengthEntry(); }
        private void strengthDeleteEntryButton_Click(object sender, EventArgs e) { DeleteStrengthEntry(); }
        private void strengthApplyEntryButton_Click(object sender, EventArgs e) { UpdateStrengthEntry(true); }

        private void actionEntryListBox_SelectedIndexChanged(object sender, EventArgs e) { if (!updatingUi) LoadSelectedActionEntry(); }
        private void actionAddEntryButton_Click(object sender, EventArgs e) { AddActionEntry(); }
        private void actionDuplicateEntryButton_Click(object sender, EventArgs e) { DuplicateActionEntry(); }
        private void actionDeleteEntryButton_Click(object sender, EventArgs e) { DeleteActionEntry(); }
        private void actionApplyEntryButton_Click(object sender, EventArgs e) { UpdateActionEntry(true); }

        private void playerEntryListBox_SelectedIndexChanged(object sender, EventArgs e) { if (!updatingUi) LoadSelectedPlayerEntry(); }
        private void playerCharacodeValue_ValueChanged(object sender, EventArgs e) { RefreshSelectedCharacterId(); }
        private void playerLoadCharacodeButton_Click(object sender, EventArgs e) { OpenCharacodeReferences(); }
        private void playerActionSlotsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != playerActionNameColumn.Index)
                return;

            playerActionSlotsGrid.BeginEdit(true);
            ComboBox comboBox = playerActionSlotsGrid.EditingControl as ComboBox;
            if (comboBox != null)
                comboBox.DroppedDown = true;
        }

        private void playerActionSlotsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != playerEditActionColumn.Index)
                return;

            string actionName = Convert.ToString(
                playerActionSlotsGrid.Rows[e.RowIndex].Cells[playerActionNameColumn.Index].Value);
            NavigateToPlayerAction(actionName);
        }

        private void playerAddEntryButton_Click(object sender, EventArgs e) { AddPlayerEntry(); }
        private void playerDuplicateEntryButton_Click(object sender, EventArgs e) { DuplicatePlayerEntry(); }
        private void playerDeleteEntryButton_Click(object sender, EventArgs e) { DeletePlayerEntry(); }
        private void playerApplyEntryButton_Click(object sender, EventArgs e) { UpdatePlayerEntry(true); }

        private void playerActionSlotsLabel_Click(object sender, EventArgs e)
        {

        }

        private static string GetDefaultChunkName(CpuParamChunkKind kind)
        {
            switch (kind)
            {
                case CpuParamChunkKind.Script: return "cpu_script";
                case CpuParamChunkKind.Strength: return "cpu_strength";
                case CpuParamChunkKind.Action: return "cpuActionParam";
                case CpuParamChunkKind.Player: return "cpuPlayerParam";
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        private static string GetDefaultChunkPath(CpuParamChunkKind kind)
        {
            switch (kind)
            {
                case CpuParamChunkKind.Script: return "Z:/param/cpu/cpu_script.bin";
                case CpuParamChunkKind.Strength: return "Z:/param/cpu/cpu_strength.bin";
                case CpuParamChunkKind.Action: return "Z:/param/cpu/ActionParam/bin_le/x64/cpuActionParam.bin";
                case CpuParamChunkKind.Player: return "Z:/param/cpu/PlayerAction/bin_le/x64/cpuPlayerParam.bin";
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        private static bool TryGetChunkKind(string chunkName, out CpuParamChunkKind kind)
        {
            foreach (CpuParamChunkKind candidate in Enum.GetValues(typeof(CpuParamChunkKind)))
            {
                if (string.Equals(chunkName, GetDefaultChunkName(candidate), StringComparison.OrdinalIgnoreCase))
                {
                    kind = candidate;
                    return true;
                }
            }

            kind = default(CpuParamChunkKind);
            return false;
        }

        private static bool TryGetChunkKind(string chunkName, string chunkPath, string fileName, out CpuParamChunkKind kind)
        {
            if (TryGetChunkKind(chunkName, out kind))
                return true;

            string combined = ((chunkName ?? string.Empty) + "|" + (chunkPath ?? string.Empty) + "|" + (fileName ?? string.Empty)).ToLowerInvariant();
            if (combined.Contains("cpuactionparam"))
            {
                kind = CpuParamChunkKind.Action;
                return true;
            }
            if (combined.Contains("cpuplayerparam"))
            {
                kind = CpuParamChunkKind.Player;
                return true;
            }
            if (combined.Contains("cpu_strength") || combined.Contains("cpustrength"))
            {
                kind = CpuParamChunkKind.Strength;
                return true;
            }
            if (combined.Contains("cpu_script") || combined.Contains("cpuscript"))
            {
                kind = CpuParamChunkKind.Script;
                return true;
            }

            kind = default(CpuParamChunkKind);
            return false;
        }

        private static CpuParamChunkState Parse(CpuParamChunkKind kind, byte[] bytes)
        {
            switch (kind)
            {
                case CpuParamChunkKind.Script: return ParseScript(bytes);
                case CpuParamChunkKind.Strength: return ParseStrength(bytes);
                case CpuParamChunkKind.Action: return ParseAction(bytes);
                case CpuParamChunkKind.Player: return ParsePlayer(bytes);
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        private static byte[] Build(CpuParamChunkState state)
        {
            if (state == null)
                throw new ArgumentNullException(nameof(state));

            switch (state.Kind)
            {
                case CpuParamChunkKind.Script: return BuildScript((CpuScriptChunkState)state);
                case CpuParamChunkKind.Strength: return BuildStrength((CpuStrengthChunkState)state);
                case CpuParamChunkKind.Action: return BuildAction((CpuActionChunkState)state);
                case CpuParamChunkKind.Player: return BuildPlayer((CpuPlayerChunkState)state);
                default: throw new ArgumentOutOfRangeException();
            }
        }

        private static CpuScriptChunkState ParseScript(byte[] bytes)
        {
            ValidatePayloadSize(bytes, 8, "cpu_script");
            uint groupCount = ReadUInt32LE(bytes, 4);
            int recordStart = CheckedTableStart(groupCount, bytes.Length, "cpu_script group table");
            uint[] counts = ReadCounts(bytes, groupCount, 8);
            ValidateFixedRecordTable(bytes.Length, recordStart, counts, ScriptEntrySize, "cpu_script");

            CpuScriptChunkState state = new CpuScriptChunkState { Kind = CpuParamChunkKind.Script };
            int offset = recordStart;
            foreach (uint count in counts)
            {
                CpuScriptGroup group = new CpuScriptGroup();
                for (uint i = 0; i < count; i++)
                {
                    CpuScriptInstruction instruction = new CpuScriptInstruction
                    {
                        Type = ReadUInt16LE(bytes, offset),
                        CommandNumber = ReadUInt16LE(bytes, offset + 2),
                        Arguments = new int[8]
                    };
                    for (int argument = 0; argument < 8; argument++)
                        instruction.Arguments[argument] = ReadInt32LE(bytes, offset + 4 + (argument * 4));
                    group.Instructions.Add(instruction);
                    offset += ScriptEntrySize;
                }
                state.Groups.Add(group);
            }
            return state;
        }

        private static CpuStrengthChunkState ParseStrength(byte[] bytes)
        {
            ValidatePayloadSize(bytes, 8, "cpu_strength");
            uint groupCount = ReadUInt32LE(bytes, 4);
            int recordStart = CheckedTableStart(groupCount, bytes.Length, "cpu_strength group table");
            uint[] counts = ReadCounts(bytes, groupCount, 8);
            ValidateFixedRecordTable(bytes.Length, recordStart, counts, StrengthEntrySize, "cpu_strength");

            CpuStrengthChunkState state = new CpuStrengthChunkState { Kind = CpuParamChunkKind.Strength };
            int offset = recordStart;
            foreach (uint count in counts)
            {
                CpuStrengthGroup group = new CpuStrengthGroup();
                for (uint i = 0; i < count; i++)
                {
                    CpuStrengthEntry entry = new CpuStrengthEntry
                    {
                        Type = ReadUInt16LE(bytes, offset),
                        CommandNumber = ReadUInt16LE(bytes, offset + 2),
                        ParamId = ReadInt32LE(bytes, offset + 4),
                        Value = ReadInt32LE(bytes, offset + 8),
                        UnusedArguments = new int[6]
                    };
                    for (int argument = 0; argument < 6; argument++)
                        entry.UnusedArguments[argument] = ReadInt32LE(bytes, offset + 12 + (argument * 4));
                    group.Entries.Add(entry);
                    offset += StrengthEntrySize;
                }
                state.Groups.Add(group);
            }
            return state;
        }

        private static CpuActionChunkState ParseAction(byte[] bytes)
        {
            ValidatePayloadSize(bytes, 20, "cpuActionParam");
            uint count = ReadUInt32LE(bytes, 8);
            int stringTableStart = CheckedEntryTableEnd(20, count, ActionEntrySize, bytes.Length, "cpuActionParam");
            CpuActionChunkState state = new CpuActionChunkState
            {
                Kind = CpuParamChunkKind.Action,
                FormatVersion = ReadUInt32LE(bytes, 4),
                PointerSize = ReadUInt32LE(bytes, 12),
                Reserved = ReadUInt32LE(bytes, 16)
            };
            ValidateStructuredHeader(state.FormatVersion, state.PointerSize, state.Reserved, "cpuActionParam");

            int nextExpectedString = stringTableStart;
            for (uint i = 0; i < count; i++)
            {
                int entryOffset = checked(20 + ((int)i * ActionEntrySize));
                CpuActionEntry entry = new CpuActionEntry();
                entry.Name = ReadSequentialRelativeString(bytes, entryOffset, stringTableStart, ref nextExpectedString, false, "cpuActionParam name");
                entry.RuntimeValue08 = ReadInt32LE(bytes, entryOffset + 8);
                entry.RuntimeValue0C = ReadInt32LE(bytes, entryOffset + 12);
                entry.RuntimeValue10 = ReadInt32LE(bytes, entryOffset + 16);
                entry.RuntimeValue14 = ReadInt32LE(bytes, entryOffset + 20);
                entry.RuntimeValue18Base = ReadInt32LE(bytes, entryOffset + 24);
                entry.RuntimeValue18Addend = ReadInt32LE(bytes, entryOffset + 28);
                for (int bit = 0; bit < 4; bit++)
                    entry.ActionMaskBitIndices[bit] = ReadInt32LE(bytes, entryOffset + 32 + (bit * 4));
                state.Entries.Add(entry);
            }

            if (nextExpectedString != bytes.Length)
                throw new InvalidOperationException("cpuActionParam contains unreferenced or out-of-order string data.");
            return state;
        }

        private static CpuPlayerChunkState ParsePlayer(byte[] bytes)
        {
            ValidatePayloadSize(bytes, 20, "cpuPlayerParam");
            uint count = ReadUInt32LE(bytes, 8);
            int stringTableStart = CheckedEntryTableEnd(20, count, PlayerEntrySize, bytes.Length, "cpuPlayerParam");
            CpuPlayerChunkState state = new CpuPlayerChunkState
            {
                Kind = CpuParamChunkKind.Player,
                FormatVersion = ReadUInt32LE(bytes, 4),
                PointerSize = ReadUInt32LE(bytes, 12),
                Reserved = ReadUInt32LE(bytes, 16)
            };
            ValidateStructuredHeader(state.FormatVersion, state.PointerSize, state.Reserved, "cpuPlayerParam");

            int nextExpectedString = stringTableStart;
            for (uint i = 0; i < count; i++)
            {
                int entryOffset = checked(20 + ((int)i * PlayerEntrySize));
                CpuPlayerEntry entry = new CpuPlayerEntry
                {
                    Characode = ReadInt32LE(bytes, entryOffset),
                    Type = ReadInt32LE(bytes, entryOffset + 4)
                };

                foreach (int slot in PlayerStringSlotIndices)
                {
                    int fieldOffset = GetPlayerStringFieldOffset(entryOffset, slot);
                    entry.ActionSlots[slot] = ReadSequentialRelativeString(bytes, fieldOffset, stringTableStart, ref nextExpectedString, true, "cpuPlayerParam action slot");
                }

                entry.AwakeningScriptType = ReadUInt32LE(bytes, entryOffset + 152);
                entry.AwakeningScriptTypeFlag = ReadUInt32LE(bytes, entryOffset + 156);
                entry.InstantAwakeningScriptType = ReadUInt32LE(bytes, entryOffset + 200);
                entry.InstantAwakeningScriptTypeFlag = ReadUInt32LE(bytes, entryOffset + 204);
                state.Entries.Add(entry);
            }

            if (nextExpectedString != bytes.Length)
                throw new InvalidOperationException("cpuPlayerParam contains unreferenced or out-of-order string data.");
            return state;
        }

        private static byte[] BuildScript(CpuScriptChunkState state)
        {
            if (state.Groups.Count == 0)
                throw new InvalidOperationException("cpu_script must contain at least one group.");

            int totalEntries = 0;
            foreach (CpuScriptGroup group in state.Groups)
                totalEntries = checked(totalEntries + group.Instructions.Count);
            int recordStart = checked(8 + (state.Groups.Count * 4));
            byte[] output = new byte[checked(recordStart + (totalEntries * ScriptEntrySize))];
            WriteUInt32BE(output, 0, checked((uint)(output.Length - 4)));
            WriteUInt32LE(output, 4, checked((uint)state.Groups.Count));

            int offset = recordStart;
            for (int groupIndex = 0; groupIndex < state.Groups.Count; groupIndex++)
            {
                CpuScriptGroup group = state.Groups[groupIndex];
                WriteUInt32LE(output, 8 + (groupIndex * 4), checked((uint)group.Instructions.Count));
                foreach (CpuScriptInstruction instruction in group.Instructions)
                {
                    ValidateArrayLength(instruction.Arguments, 8, "cpu_script arguments");
                    WriteUInt16LE(output, offset, instruction.Type);
                    WriteUInt16LE(output, offset + 2, instruction.CommandNumber);
                    for (int argument = 0; argument < 8; argument++)
                        WriteInt32LE(output, offset + 4 + (argument * 4), instruction.Arguments[argument]);
                    offset += ScriptEntrySize;
                }
            }
            return output;
        }

        private static byte[] BuildStrength(CpuStrengthChunkState state)
        {
            if (state.Groups.Count == 0)
                throw new InvalidOperationException("cpu_strength must contain at least one group.");

            int totalEntries = 0;
            foreach (CpuStrengthGroup group in state.Groups)
                totalEntries = checked(totalEntries + group.Entries.Count);
            int recordStart = checked(8 + (state.Groups.Count * 4));
            byte[] output = new byte[checked(recordStart + (totalEntries * StrengthEntrySize))];
            WriteUInt32BE(output, 0, checked((uint)(output.Length - 4)));
            WriteUInt32LE(output, 4, checked((uint)state.Groups.Count));

            int offset = recordStart;
            for (int groupIndex = 0; groupIndex < state.Groups.Count; groupIndex++)
            {
                CpuStrengthGroup group = state.Groups[groupIndex];
                WriteUInt32LE(output, 8 + (groupIndex * 4), checked((uint)group.Entries.Count));
                foreach (CpuStrengthEntry entry in group.Entries)
                {
                    ValidateArrayLength(entry.UnusedArguments, 6, "cpu_strength unused arguments");
                    WriteUInt16LE(output, offset, entry.Type);
                    WriteUInt16LE(output, offset + 2, entry.CommandNumber);
                    WriteInt32LE(output, offset + 4, entry.ParamId);
                    WriteInt32LE(output, offset + 8, entry.Value);
                    for (int argument = 0; argument < 6; argument++)
                        WriteInt32LE(output, offset + 12 + (argument * 4), entry.UnusedArguments[argument]);
                    offset += StrengthEntrySize;
                }
            }
            return output;
        }

        private static byte[] BuildAction(CpuActionChunkState state)
        {
            ValidateStructuredHeader(state.FormatVersion, state.PointerSize, state.Reserved, "cpuActionParam");
            List<byte[]> strings = new List<byte[]>();
            int stringBytesLength = 0;
            foreach (CpuActionEntry entry in state.Entries)
            {
                ValidateArrayLength(entry.ActionMaskBitIndices, 4, "cpuActionParam action mask bit indices");
                byte[] stringBytes = BuildNullTerminatedString(entry.Name, false, "Action name");
                strings.Add(stringBytes);
                stringBytesLength = checked(stringBytesLength + stringBytes.Length);
            }

            int stringStart = checked(20 + (state.Entries.Count * ActionEntrySize));
            byte[] output = new byte[checked(stringStart + stringBytesLength)];
            WriteStructuredHeader(output, state.FormatVersion, state.Entries.Count, state.PointerSize, state.Reserved);
            int nextString = stringStart;
            for (int i = 0; i < state.Entries.Count; i++)
            {
                CpuActionEntry entry = state.Entries[i];
                int entryOffset = 20 + (i * ActionEntrySize);
                WriteUInt64LE(output, entryOffset, checked((ulong)(nextString - entryOffset)));
                WriteInt32LE(output, entryOffset + 8, entry.RuntimeValue08);
                WriteInt32LE(output, entryOffset + 12, entry.RuntimeValue0C);
                WriteInt32LE(output, entryOffset + 16, entry.RuntimeValue10);
                WriteInt32LE(output, entryOffset + 20, entry.RuntimeValue14);
                WriteInt32LE(output, entryOffset + 24, entry.RuntimeValue18Base);
                WriteInt32LE(output, entryOffset + 28, entry.RuntimeValue18Addend);
                for (int bit = 0; bit < 4; bit++)
                    WriteInt32LE(output, entryOffset + 32 + (bit * 4), entry.ActionMaskBitIndices[bit]);
                Array.Copy(strings[i], 0, output, nextString, strings[i].Length);
                nextString += strings[i].Length;
            }
            return output;
        }

        private static byte[] BuildPlayer(CpuPlayerChunkState state)
        {
            ValidateStructuredHeader(state.FormatVersion, state.PointerSize, state.Reserved, "cpuPlayerParam");
            List<byte[]> strings = new List<byte[]>();
            int stringBytesLength = 0;
            foreach (CpuPlayerEntry entry in state.Entries)
            {
                ValidateArrayLength(entry.ActionSlots, 32, "cpuPlayerParam action slots");
                foreach (int slot in PlayerStringSlotIndices)
                {
                    string value = entry.ActionSlots[slot] ?? string.Empty;
                    if (value.Length == 0)
                    {
                        strings.Add(null);
                        continue;
                    }

                    byte[] stringBytes = BuildNullTerminatedString(value, true, "Player action name");
                    strings.Add(stringBytes);
                    stringBytesLength = checked(stringBytesLength + stringBytes.Length);
                }
            }

            int stringStart = checked(20 + (state.Entries.Count * PlayerEntrySize));
            byte[] output = new byte[checked(stringStart + stringBytesLength)];
            WriteStructuredHeader(output, state.FormatVersion, state.Entries.Count, state.PointerSize, state.Reserved);
            int nextString = stringStart;
            int stringIndex = 0;
            for (int i = 0; i < state.Entries.Count; i++)
            {
                CpuPlayerEntry entry = state.Entries[i];
                int entryOffset = 20 + (i * PlayerEntrySize);
                WriteInt32LE(output, entryOffset, entry.Characode);
                WriteInt32LE(output, entryOffset + 4, entry.Type);
                foreach (int slot in PlayerStringSlotIndices)
                {
                    int fieldOffset = GetPlayerStringFieldOffset(entryOffset, slot);
                    byte[] stringBytes = strings[stringIndex++];
                    if (stringBytes == null)
                    {
                        WriteUInt64LE(output, fieldOffset, 0);
                        continue;
                    }

                    WriteUInt64LE(output, fieldOffset, checked((ulong)(nextString - fieldOffset)));
                    Array.Copy(stringBytes, 0, output, nextString, stringBytes.Length);
                    nextString += stringBytes.Length;
                }

                WriteUInt32LE(output, entryOffset + 152, entry.AwakeningScriptType);
                WriteUInt32LE(output, entryOffset + 156, entry.AwakeningScriptTypeFlag);
                WriteUInt32LE(output, entryOffset + 200, entry.InstantAwakeningScriptType);
                WriteUInt32LE(output, entryOffset + 204, entry.InstantAwakeningScriptTypeFlag);
            }
            return output;
        }

        private static int GetPlayerStringFieldOffset(int entryOffset, int slot)
        {
            if (slot >= 0 && slot <= 17)
                return entryOffset + 8 + (slot * 8);
            if (slot >= 19 && slot <= 23)
                return entryOffset + 160 + ((slot - 19) * 8);
            if (slot >= 25 && slot <= 31)
                return entryOffset + 208 + ((slot - 25) * 8);
            throw new ArgumentOutOfRangeException(nameof(slot), "Slot 18 and slot 24 contain script group fields, not strings.");
        }

        private static void ValidatePayloadSize(byte[] bytes, int minimumLength, string formatName)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));
            if (bytes.Length < minimumLength)
                throw new InvalidOperationException(formatName + " is shorter than its header.");
            uint payloadSize = ReadUInt32BE(bytes, 0);
            if (payloadSize != bytes.Length - 4)
                throw new InvalidOperationException(formatName + " has an invalid big-endian payload size.");
        }

        private static int CheckedTableStart(uint count, int dataLength, string description)
        {
            long value = 8L + (count * 4L);
            if (count == 0 || value > dataLength || value > int.MaxValue)
                throw new InvalidOperationException(description + " is invalid.");
            return (int)value;
        }

        private static int CheckedEntryTableEnd(int headerSize, uint count, int entrySize, int dataLength, string description)
        {
            long value = headerSize + (count * (long)entrySize);
            if (value > dataLength || value > int.MaxValue)
                throw new InvalidOperationException(description + " entry table exceeds the payload.");
            return (int)value;
        }

        private static uint[] ReadCounts(byte[] bytes, uint count, int offset)
        {
            if (count > int.MaxValue)
                throw new InvalidOperationException("Group count is too large.");
            uint[] values = new uint[(int)count];
            for (int i = 0; i < values.Length; i++)
                values[i] = ReadUInt32LE(bytes, offset + (i * 4));
            return values;
        }

        private static void ValidateFixedRecordTable(int dataLength, int recordStart, uint[] counts, int entrySize, string formatName)
        {
            long totalCount = 0;
            foreach (uint count in counts)
                totalCount += count;
            long expectedLength = recordStart + (totalCount * entrySize);
            if (expectedLength != dataLength)
                throw new InvalidOperationException(formatName + " group counts do not match its payload length.");
        }

        private static void ValidateStructuredHeader(uint version, uint pointerSize, uint reserved, string formatName)
        {
            if (version != 1000)
                throw new InvalidOperationException(formatName + " format version must be 1000.");
            if (pointerSize != 8)
                throw new InvalidOperationException(formatName + " pointer size must be 8.");
            if (reserved != 0)
                throw new InvalidOperationException(formatName + " reserved header field must be zero.");
        }

        private static string ReadSequentialRelativeString(byte[] bytes, int fieldOffset, int stringTableStart, ref int nextExpectedString, bool allowNull, string description)
        {
            ulong relativeOffset = ReadUInt64LE(bytes, fieldOffset);
            if (relativeOffset == 0)
            {
                if (!allowNull)
                    throw new InvalidOperationException(description + " cannot be null.");
                return string.Empty;
            }

            ulong target = checked((ulong)fieldOffset + relativeOffset);
            if (target > int.MaxValue || target < (ulong)stringTableStart || target >= (ulong)bytes.Length)
                throw new InvalidOperationException(description + " has an invalid relative offset.");
            if ((int)target != nextExpectedString)
                throw new InvalidOperationException(description + " strings are not stored in template order.");

            int end = nextExpectedString;
            while (end < bytes.Length && bytes[end] != 0)
                end++;
            if (end >= bytes.Length)
                throw new InvalidOperationException(description + " is not null terminated.");
            string value = Encoding.UTF8.GetString(bytes, nextExpectedString, end - nextExpectedString);
            nextExpectedString = end + 1;
            return value;
        }

        private static byte[] BuildNullTerminatedString(string value, bool allowEmpty, string description)
        {
            value = value ?? string.Empty;
            if (!allowEmpty && value.Length == 0)
                throw new InvalidOperationException(description + " cannot be empty.");
            if (value.IndexOf('\0') >= 0)
                throw new InvalidOperationException(description + " cannot contain a null character.");
            byte[] encoded = Encoding.UTF8.GetBytes(value);
            byte[] output = new byte[encoded.Length + 1];
            Array.Copy(encoded, output, encoded.Length);
            return output;
        }

        private static void WriteStructuredHeader(byte[] output, uint version, int entryCount, uint pointerSize, uint reserved)
        {
            WriteUInt32BE(output, 0, checked((uint)(output.Length - 4)));
            WriteUInt32LE(output, 4, version);
            WriteUInt32LE(output, 8, checked((uint)entryCount));
            WriteUInt32LE(output, 12, pointerSize);
            WriteUInt32LE(output, 16, reserved);
        }

        private static void ValidateArrayLength(Array array, int expectedLength, string description)
        {
            if (array == null || array.Length != expectedLength)
                throw new InvalidOperationException(description + " must contain exactly " + expectedLength + " values.");
        }

        private static ushort ReadUInt16LE(byte[] bytes, int offset)
        {
            return (ushort)(bytes[offset] | (bytes[offset + 1] << 8));
        }

        private static uint ReadUInt32LE(byte[] bytes, int offset)
        {
            return (uint)(bytes[offset]
                | (bytes[offset + 1] << 8)
                | (bytes[offset + 2] << 16)
                | (bytes[offset + 3] << 24));
        }

        private static int ReadInt32LE(byte[] bytes, int offset)
        {
            return unchecked((int)ReadUInt32LE(bytes, offset));
        }

        private static ulong ReadUInt64LE(byte[] bytes, int offset)
        {
            uint low = ReadUInt32LE(bytes, offset);
            uint high = ReadUInt32LE(bytes, offset + 4);
            return low | ((ulong)high << 32);
        }

        private static uint ReadUInt32BE(byte[] bytes, int offset)
        {
            return (uint)((bytes[offset] << 24)
                | (bytes[offset + 1] << 16)
                | (bytes[offset + 2] << 8)
                | bytes[offset + 3]);
        }

        private static void WriteUInt16LE(byte[] bytes, int offset, ushort value)
        {
            bytes[offset] = (byte)value;
            bytes[offset + 1] = (byte)(value >> 8);
        }

        private static void WriteUInt32LE(byte[] bytes, int offset, uint value)
        {
            bytes[offset] = (byte)value;
            bytes[offset + 1] = (byte)(value >> 8);
            bytes[offset + 2] = (byte)(value >> 16);
            bytes[offset + 3] = (byte)(value >> 24);
        }

        private static void WriteInt32LE(byte[] bytes, int offset, int value)
        {
            WriteUInt32LE(bytes, offset, unchecked((uint)value));
        }

        private static void WriteUInt64LE(byte[] bytes, int offset, ulong value)
        {
            WriteUInt32LE(bytes, offset, (uint)value);
            WriteUInt32LE(bytes, offset + 4, (uint)(value >> 32));
        }

        private static void WriteUInt32BE(byte[] bytes, int offset, uint value)
        {
            bytes[offset] = (byte)(value >> 24);
            bytes[offset + 1] = (byte)(value >> 16);
            bytes[offset + 2] = (byte)(value >> 8);
            bytes[offset + 3] = (byte)value;
        }
    }

    internal enum CpuParamChunkKind
    {
        Script,
        Strength,
        Action,
        Player
    }

    internal enum CpuScriptType : ushort
    {
        CtrlIf = 0,
        NextProcessIf = 1,
        Skip2 = 2,
        CtrlSwitch = 3,
        NextProcessSwitch = 4,
        Skip5 = 5,
        CtrlJump = 6,
        Skip7 = 7,
        End = 8,
        CtrlCommand = 9,
        Unknown10 = 10
    }

    internal enum CpuScriptCommand : ushort
    {
        SetProb = 0,
        AddProb = 1,
        JudgeGauge = 2,
        JudgeSituation = 3,
        JudgeDistance = 4,
        SetParam = 5,
        JudgeAction = 6,
        None = ushort.MaxValue
    }

    internal enum CpuScriptTarget
    {
        Self = 0,
        Enemy = 1
    }

    internal enum CpuGaugeType
    {
        Life = 0,
        Chakra = 1,
        GuardPower = 2,
        TeamPower = 3
    }

    internal enum CpuSituationId
    {
        Unused00 = 0,
        Unused01 = 1,
        Unused02 = 2,
        IsSupportSkillL = 3,
        IsSupportSkillR = 4,
        IsAttackTypeSupportL = 5,
        IsAttackTypeSupportR = 6,
        IsAwake = 7,
        IsHugeAwake08 = 8,
        IsHugeAwake09 = 9,
        IsEnableConditionLifeDecrease = 10,
        IsEnableConditionSleep = 11,
        IsEnableConditionSeal = 12,
        IsEnableConditionAutoDodge = 13,
        Unused14 = 14,
        IsSuperArmor = 15,
        Unused16 = 16,
        IsEnableChakraInfinity = 17,
        IsInvincibleAbove30 = 18,
        IsSpecialSupportL = 19,
        IsSpecialSupportR = 20
    }

    internal enum CpuActionId
    {
        IsActionFree = 0,
        IsActionNinjaMove = 1,
        IsActionGuard = 2,
        IsActionDamage = 3,
        IsActionDown = 4,
        IsActionCharge = 5,
        IsActionAwake = 6,
        IsActionSkill = 7,
        IsActionDefenseless = 8,
        IsAwakeNow = 9
    }

    internal enum CpuCompareOperation
    {
        Equal = 0,
        NotEqual = 1,
        Greater = 2,
        GreaterEqual = 3,
        Less = 4,
        LessEqual = 5
    }

    internal enum CpuBitTestMode
    {
        MustBeSet = 0,
        MustBeClear = 1
    }

    internal enum CpuPlayerType
    {
        Normal = 0,
        UnobservedType01 = 1,
        ProjectileType = 2,
        UnobservedType03 = 3,
        UnobservedType04 = 4,
        AwakenMoveset = 5,
        ProjectileAwakenType = 6,
        PuppetType = 7,
        UnobservedType08 = 8,
        UnobservedType09 = 9,
        UnobservedType10 = 10
    }

    internal abstract class CpuParamChunkState
    {
        public CpuParamChunkKind Kind;
        public string OriginalChunkName = string.Empty;
        public string ChunkName = string.Empty;
        public string ChunkPath = string.Empty;
        public int ContainerVersion;
        public int ContainerVersionAttribute;
    }

    internal sealed class CpuScriptChunkState : CpuParamChunkState
    {
        public readonly List<CpuScriptGroup> Groups = new List<CpuScriptGroup>();
    }

    internal sealed class CpuStrengthChunkState : CpuParamChunkState
    {
        public readonly List<CpuStrengthGroup> Groups = new List<CpuStrengthGroup>();
    }

    internal sealed class CpuActionChunkState : CpuParamChunkState
    {
        public uint FormatVersion = 1000;
        public uint PointerSize = 8;
        public uint Reserved;
        public readonly List<CpuActionEntry> Entries = new List<CpuActionEntry>();
    }

    internal sealed class CpuPlayerChunkState : CpuParamChunkState
    {
        public uint FormatVersion = 1000;
        public uint PointerSize = 8;
        public uint Reserved;
        public readonly List<CpuPlayerEntry> Entries = new List<CpuPlayerEntry>();
    }

    internal sealed class CpuScriptGroup
    {
        public readonly List<CpuScriptInstruction> Instructions = new List<CpuScriptInstruction>();

        public CpuScriptGroup Clone()
        {
            CpuScriptGroup copy = new CpuScriptGroup();
            foreach (CpuScriptInstruction instruction in Instructions)
                copy.Instructions.Add(instruction.Clone());
            return copy;
        }
    }

    internal sealed class CpuStrengthGroup
    {
        public readonly List<CpuStrengthEntry> Entries = new List<CpuStrengthEntry>();

        public CpuStrengthGroup Clone()
        {
            CpuStrengthGroup copy = new CpuStrengthGroup();
            foreach (CpuStrengthEntry entry in Entries)
                copy.Entries.Add(entry.Clone());
            return copy;
        }
    }

    internal sealed class CpuScriptInstruction
    {
        public ushort Type;
        public ushort CommandNumber;
        public int[] Arguments = CreateFilledIntArray(8, -1);

        public CpuScriptInstruction Clone()
        {
            return new CpuScriptInstruction
            {
                Type = Type,
                CommandNumber = CommandNumber,
                Arguments = (int[])Arguments.Clone()
            };
        }

        private static int[] CreateFilledIntArray(int count, int value)
        {
            int[] result = new int[count];
            for (int i = 0; i < result.Length; i++)
                result[i] = value;
            return result;
        }
    }

    internal sealed class CpuStrengthEntry
    {
        public ushort Type = (ushort)CpuScriptType.CtrlCommand;
        public ushort CommandNumber = (ushort)CpuScriptCommand.SetParam;
        public int ParamId;
        public int Value;
        public int[] UnusedArguments = CreateFilledIntArray(6, -1);

        public CpuStrengthEntry Clone()
        {
            return new CpuStrengthEntry
            {
                Type = Type,
                CommandNumber = CommandNumber,
                ParamId = ParamId,
                Value = Value,
                UnusedArguments = (int[])UnusedArguments.Clone()
            };
        }

        private static int[] CreateFilledIntArray(int count, int value)
        {
            int[] result = new int[count];
            for (int i = 0; i < result.Length; i++)
                result[i] = value;
            return result;
        }
    }

    internal sealed class CpuActionEntry
    {
        public string Name = string.Empty;
        public int RuntimeValue08;
        public int RuntimeValue0C;
        public int RuntimeValue10;
        public int RuntimeValue14;
        public int RuntimeValue18Base;
        public int RuntimeValue18Addend;
        public int[] ActionMaskBitIndices = CreateFilledIntArray(4, 9999);

        public CpuActionEntry Clone()
        {
            return new CpuActionEntry
            {
                Name = Name,
                RuntimeValue08 = RuntimeValue08,
                RuntimeValue0C = RuntimeValue0C,
                RuntimeValue10 = RuntimeValue10,
                RuntimeValue14 = RuntimeValue14,
                RuntimeValue18Base = RuntimeValue18Base,
                RuntimeValue18Addend = RuntimeValue18Addend,
                ActionMaskBitIndices = (int[])ActionMaskBitIndices.Clone()
            };
        }

        private static int[] CreateFilledIntArray(int count, int value)
        {
            int[] result = new int[count];
            for (int i = 0; i < result.Length; i++)
                result[i] = value;
            return result;
        }
    }

    internal sealed class CpuPlayerEntry
    {
        public int Characode;
        public int Type;
        public string[] ActionSlots = CreateStringArray(32);
        public uint AwakeningScriptType;
        public uint AwakeningScriptTypeFlag;
        public uint InstantAwakeningScriptType;
        public uint InstantAwakeningScriptTypeFlag;

        public CpuPlayerEntry Clone()
        {
            return new CpuPlayerEntry
            {
                Characode = Characode,
                Type = Type,
                ActionSlots = (string[])ActionSlots.Clone(),
                AwakeningScriptType = AwakeningScriptType,
                AwakeningScriptTypeFlag = AwakeningScriptTypeFlag,
                InstantAwakeningScriptType = InstantAwakeningScriptType,
                InstantAwakeningScriptTypeFlag = InstantAwakeningScriptTypeFlag
            };
        }

        private static string[] CreateStringArray(int count)
        {
            string[] result = new string[count];
            for (int i = 0; i < result.Length; i++)
                result[i] = string.Empty;
            return result;
        }
    }
}
