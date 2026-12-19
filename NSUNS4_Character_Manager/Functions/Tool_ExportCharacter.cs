using NSUNS4_Character_Manager.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Functions {
    public partial class Tool_ExportCharacter : Form {
        public Tool_ExportCharacter() {
            InitializeComponent();
        }
        public string SaveDirectory = "";
        public string SaveCharacode = "";
        public List<string> CharacterMessageIds = new List<string>();
        
        // Characters as listed in the data folder's characode; a character's ID is its
        // position in that file (index + 1).
        public List<string> CharacodeList = new List<string>();
        public string CharacodeSource = "";

        // The characode to read: the data folder's own, else the one picked in settings, else stock.
        public static string GameCharacodePath() {
            string gameCharacode = Path.Combine(Main.datawin32Path, "spc", "characode.bin.xfbin");
            if (File.Exists(gameCharacode))
                return gameCharacode;
            if (File.Exists(Main.chaPath))
                return Main.chaPath;
            return Main.SystemFilesDir + "\\characode.bin.xfbin";
        }

        private void Tool_ExportCharacter_Load(object sender, EventArgs e) {
            CharacodeSource = GameCharacodePath();
            Tool_CharacodeEditor CharacodeFile = new Tool_CharacodeEditor();
            CharacodeFile.OpenFile(CharacodeSource);
            CharacodeList = new List<string>(CharacodeFile.CharacterList);
            listBox1.Items.Clear();
            for (int x = 0; x < CharacodeList.Count; x++) {
                listBox1.Items.Add((x + 1) + ": " + CharacodeList[x]);
            }
            Text = "Export Character - " + CharacodeList.Count + " characters from " + CharacodeSource;
        }

        private void button1_Click(object sender, EventArgs e) {
            List<int> selected = listBox1.SelectedIndices.Cast<int>().Where(i => i < CharacodeList.Count).OrderBy(i => i).ToList();
            if (selected.Count == 0)
                return;
            if (!File.Exists(Main.dppPath) || !File.Exists(Main.pspPath)) {
                Tool_CharacodeEditor StockCharacode = new Tool_CharacodeEditor();
                StockCharacode.OpenFile(Main.SystemFilesDir + "\\characode.bin.xfbin");
                List<string> notStock = selected.Select(i => CharacodeList[i]).Where(c => !StockCharacode.CharacterList.Contains(c)).ToList();
                if (notStock.Count > 0) {
                    MessageBox.Show("Unable to export " + string.Join(", ", notStock) + ": not stock characters, so the game's duelPlayerParam and playerSettingParam files are needed. Set the data folder first.");
                    return;
                }
            }
            RunExport(selected);
        }

        // Asks once where to save, exports every selected character into that folder
        // (each in its own "<code> - MOD" folder) and reports the results.
        private void RunExport(List<int> selected) {
            FolderBrowserDialog f = new FolderBrowserDialog();
            f.Description = selected.Count == 1
                ? "Choose the folder to save \"" + CharacodeList[selected[0]] + " - MOD\" in"
                : "Choose the folder to save the " + selected.Count + " characters in";
            if (f.ShowDialog() != DialogResult.OK || string.IsNullOrEmpty(f.SelectedPath))
                return;
            // Grouped: every character's package goes into one "Characters - MOD" folder.
            string groupRoot = null;
            if (selected.Count > 1 && GroupOutput_CB.Checked) {
                groupRoot = Path.Combine(f.SelectedPath, "Characters - MOD");
                for (int k = 2; Directory.Exists(groupRoot); k++)
                    groupRoot = Path.Combine(f.SelectedPath, "Characters (" + k + ") - MOD");
            }
            List<string> results = new List<string>();
            List<string> exportedCodes = new List<string>();
            SetBusy(true);
            ProgressTotal = selected.Count;
            try {
                for (int n = 0; n < selected.Count; n++) {
                    ProgressIndex = n;
                    ProgressStep = 0;
                    SaveCharacode = CharacodeList[selected[n]];
                    try {
                        results.Add(ExportCharacter(selected[n] + 1, f.SelectedPath, IncludeFiles_CB.Checked, groupRoot));
                        exportedCodes.Add(SaveCharacode);
                    } catch (Exception ex) {
                        results.Add("Export of " + SaveCharacode + " failed:\n" + ex.Message);
                    }
                }
            } finally {
                SetBusy(false);
                Export_PB.Value = Export_PB.Maximum;
                Status_LB.Text = "Finished " + selected.Count + " character" + (selected.Count == 1 ? "" : "s");
            }
            if (groupRoot != null && Directory.Exists(groupRoot))
                File.WriteAllText(Path.Combine(groupRoot, "Description.txt"), "Characters: " + string.Join(", ", exportedCodes));
            string message = string.Join("\n\n", results);
            if (groupRoot != null)
                message = "Exported " + exportedCodes.Count + " of " + selected.Count + " characters into one package:\n" + groupRoot + "\n\n" + string.Join("\n\n", results.Select(r => r.Split(new[] { "\n\nTo install it" }, StringSplitOptions.None)[0]))
                    + "\n\nTo install them, use Tools > Import character and pick the \"" + Path.GetFileName(groupRoot) + "\" folder: every character in it is loaded at once.";
            else if (selected.Count > 1)
                message = "Exported " + selected.Count + " characters to:\n" + f.SelectedPath + "\n\n" + string.Join("\n\n", results.Select(r => r.Split(new[] { "\n\nTo install it" }, StringSplitOptions.None)[0]))
                    + "\n\nTo install them, use Tools > Import character and pick each character's folder.";
            MessageBox.Show(message, "Export Character");
        }

        // Progress: each character is split into ProgressStepsPerCharacter steps.
        const int ProgressStepsPerCharacter = 20;
        int ProgressTotal = 1, ProgressIndex = 0, ProgressStep = 0;

        void SetBusy(bool busy) {
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            listBox1.Enabled = button1.Enabled = Search.Enabled = Search_TB.Enabled = checkBox1.Enabled = IncludeFiles_CB.Enabled = GroupOutput_CB.Enabled = IncludeMessages_CB.Enabled = !busy;
            if (busy) {
                Export_PB.Minimum = 0;
                Export_PB.Maximum = Math.Max(1, ProgressTotal) * ProgressStepsPerCharacter;
                Export_PB.Value = 0;
            }
        }

        // Moves the progress bar one step and keeps the window responsive.
        void Progress(string what) {
            if (ProgressStep < ProgressStepsPerCharacter - 1)
                ProgressStep++;
            int value = ProgressIndex * ProgressStepsPerCharacter + ProgressStep;
            Export_PB.Value = Math.Min(Export_PB.Maximum, Math.Max(Export_PB.Minimum, value));
            Status_LB.Text = (ProgressTotal > 1 ? "(" + (ProgressIndex + 1) + "/" + ProgressTotal + ") " : "") + SaveCharacode + ": " + what;
            Application.DoEvents();
        }

        // Keeps the window responsive during long loops without moving the bar.
        void KeepAlive() {
            Application.DoEvents();
        }

        // Shared game files that are never packed, even when a prm_load lists them.
        public static readonly HashSet<string> ExcludedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "spc\\1cmnbod1.xfbin",
            "spc\\1cmnprm.bin.xfbin",
        };

        public static bool IsExcludedFile(string relativePath) {
            return ExcludedFiles.Contains(relativePath.Replace('/', '\\').TrimStart('\\'));
        }

        // Path of a file relative to a root folder, e.g. "spc\\1nrtbod1.xfbin".
        public static string RelativeTo(string root, string full) {
            string r = Path.GetFullPath(root).TrimEnd('\\') + "\\";
            string f = Path.GetFullPath(full);
            if (f.StartsWith(r, StringComparison.OrdinalIgnoreCase))
                return f.Substring(r.Length);
            return Path.GetFileName(f);
        }

        // Exports the character's game param entries into "<outputRoot>\<code> - MOD".
        // includeFiles also copies the character's own files (models, animations, effects,
        // sounds, icons, moveset and ModdingAPI cpks).
        public string ExportCharacter(int CharacodeID, string outputRoot, bool includeFiles, string groupRoot = null) {
            Progress("Reading the data folder");
            CopiedFiles.Clear();
            PrmLoadFound.Clear();
            PrmLoadMissing.Clear();
            PrmLoadUnresolved.Clear();
            string modRoot = groupRoot ?? Path.Combine(outputRoot, SaveCharacode + " - MOD");
            string packageDir = Path.Combine(modRoot, SaveCharacode);
            string modApiOut = Path.Combine(packageDir, "moddingapi", "mods", SaveCharacode);
            SaveDirectory = Path.Combine(packageDir, "data_win32");
            Directory.CreateDirectory(SaveDirectory);

            DirectoryInfo d = new DirectoryInfo(Main.datawin32Path);
            string dataWinFolder = d.Name + "\\";
            int dataWinFolderLength = dataWinFolder.Length;
            FileInfo[] Files = d.GetFiles("*.xfbin", SearchOption.AllDirectories);

            CharacterMessageIds.Clear();

            //DirectoryInfo icon_d = new DirectoryInfo(Main.datawin32Path+"\\ui\\flash\\OTHER\\");
            //FileInfo[] icon_Files = icon_d.GetFiles("*.xfbin", SearchOption.AllDirectories);
            bool prmExist = false;
            bool prmLoadExist = false;
            bool dppExist = false;
            bool pspExist = false;
            bool cspExist = false;
            bool skillCustomizeExist = false;
            bool spskillCustomizeExist = false;
            bool iconExist = false;
            bool awakeAuraExist = false;
            bool appearanceAnmExist = false;
            bool afterAttachObjectExist = false;
            bool cmnparamExist = false;
            bool damageeffExist = false;
            bool effectprmExist = false;
            bool damageprmExist = false;
            bool btlcmnExist = false;
            bool evExist = false;
            bool ev_splExist = false;
            bool spTypeSupportParamExist = false;
            List<bool> messageFolderExist = new List<bool>();
            string prmPath = "";
            string prmLoadPath = "";
            string dppPath = "";
            string cspPath = "";
            string pspPath = "";
            string skillCustomizePath = "";
            string spskillCustomizePath = "";
            string awakeAuraPath = "";
            string iconPath = "";
            string appearanceAnmPath = "";
            string afterAttachObjectPath = "";
            string cmnparamPath = "";
            string damageeffPath = "";
            string effectprmPath = "";
            string damageprmPath = "";
            string btlcmnPath = "";
            string evPath = "";
            string ev_splPath = "";
            string spTypeSupportParamPath = "";
            List<string> messageFolderPath = new List<string>();
            string moddingAPIPath = Path.Combine(Directory.GetParent(Main.datawin32Path.TrimEnd('\\')).FullName, "moddingapi", "mods");

            

            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spcload\\" + SaveCharacode + "prm_load.bin.xfbin")) {
                    prmLoadExist = true;
                    prmLoadPath = file.FullName;
                    break;
                } 
                else {
                    prmLoadExist = false;
                    prmLoadPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains(SaveCharacode + "prm.bin.xfbin")) {
                    prmExist = true;
                    prmPath = file.FullName;
                    break;
                } else {
                    prmExist = false;
                    prmPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains(SaveCharacode + "_ev.xfbin")) {
                    evExist = true;
                    evPath = file.FullName;
                    break;
                } else {
                    evExist = false;
                    evPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains(SaveCharacode + "_ev_spl.xfbin")) {
                    ev_splExist = true;
                    ev_splPath = file.FullName;
                    break;
                } else {
                    ev_splExist = false;
                    ev_splPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spcload\\" + SaveCharacode + "prm_load.bin.xfbin")) {
                    prmLoadExist = true;
                    prmLoadPath = file.FullName;
                    break;
                } else {
                    prmLoadExist = false;
                    prmLoadPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\duelPlayerParam.xfbin")) {
                    dppExist = true;
                    dppPath = file.FullName;
                    break;
                } else {
                    dppExist = false;
                    dppPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\damageeff.bin.xfbin")) {
                    damageeffExist = true;
                    damageeffPath = file.FullName;
                    break;
                } else {
                    damageeffExist = false;
                    damageeffPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\effectprm.bin.xfbin")) {
                    effectprmExist = true;
                    effectprmPath = file.FullName;
                    break;
                } else {
                    effectprmExist = false;
                    effectprmPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("ui\\max\\select\\WIN64\\characterSelectParam.xfbin")) {
                    cspExist = true;
                    cspPath = file.FullName;
                    break;
                } else {
                    cspExist = false;
                    cspPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\WIN64\\playerSettingParam.bin.xfbin")) {
                    pspExist = true;
                    pspPath = file.FullName;
                    break;
                } else {
                    pspExist = false;
                    pspPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\WIN64\\skillCustomizeParam.xfbin")) {
                    skillCustomizeExist = true;
                    skillCustomizePath = file.FullName;
                    break;
                } else {
                    skillCustomizeExist = false;
                    skillCustomizePath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\WIN64\\spSkillCustomizeParam.xfbin")) {
                    spskillCustomizeExist = true;
                    spskillCustomizePath = file.FullName;
                    break;
                } else {
                    spskillCustomizeExist = false;
                    spskillCustomizePath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\WIN64\\player_icon.xfbin")) {
                    iconExist = true;
                    iconPath = file.FullName;
                    break;
                } else {
                    iconExist = false;
                    iconPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\WIN64\\awakeAura.xfbin")) {
                    awakeAuraExist = true;
                    awakeAuraPath = file.FullName;
                    break;
                } else {
                    awakeAuraExist = false;
                    awakeAuraPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\WIN64\\appearanceAnm.xfbin")) {
                    appearanceAnmExist = true;
                    appearanceAnmPath = file.FullName;
                    break;
                } else {
                    appearanceAnmExist = false;
                    appearanceAnmPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\WIN64\\afterAttachObject.xfbin")) {
                    afterAttachObjectExist = true;
                    afterAttachObjectPath = file.FullName;
                    break;
                } else {
                    afterAttachObjectExist = false;
                    afterAttachObjectPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("sound\\cmnparam.xfbin")) {
                    cmnparamExist = true;
                    cmnparamPath = file.FullName;
                    break;
                } else {
                    cmnparamExist = false;
                    cmnparamPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\damageprm.bin.xfbin")) {
                    damageprmExist = true;
                    damageprmPath = file.FullName;
                    break;
                } else {
                    damageprmExist = false;
                    damageprmPath = "";
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("sound\\PC\\btlcmn.xfbin")) {
                    btlcmnExist = true;
                    btlcmnPath = file.FullName;
                    break;
                } else {
                    btlcmnExist = false;
                    btlcmnPath = "";
                }
            }
            for (int l = 0; l < Program.LANG.Length; l++) {
                messageFolderExist.Add(false);
                messageFolderPath.Add("");
            }
            for (int l = 0; l<Program.LANG.Length; l++) {
                foreach (FileInfo file in Files) {
                    if (file.FullName.Contains("message\\WIN64\\" + Program.LANG[l] + "\\messageInfo.bin.xfbin")) {
                        messageFolderExist[l] = true;
                        messageFolderPath[l] = file.FullName;
                        break;
                    }
                    else {
                        messageFolderExist[l] = false;
                        messageFolderPath[l] = "";
                    }
                }
            }
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("spc\\WIN64\\spTypeSupportParam.xfbin")) {
                    spTypeSupportParamExist = true;
                    spTypeSupportParamPath = file.FullName;
                    break;
                } else {
                    spTypeSupportParamExist = false;
                    spTypeSupportParamPath = "";
                }
            }
            Progress("Moveset (prm)");
            if (prmExist) {
                Tool_MovesetCoder PrmFile = new Tool_MovesetCoder();
                PrmFile.OpenFile(prmPath);
                if (damageeffExist) {
                    Tool_DamageeffEditor damageEffOriginalFile = new Tool_DamageeffEditor();
                    damageEffOriginalFile.OpenFile(Main.SystemFilesDir + "\\damageeff.bin.xfbin");
                    Tool_DamageeffEditor damageEffModFile = new Tool_DamageeffEditor();
                    damageEffModFile.OpenFile(damageeffPath);
                    List<int> HitId_List = new List<int>();
                    List<int> ExtraHitId_List = new List<int>();
                    List<int> ExtraSoundId_List = new List<int>();
                    List<int> EffectPrmId_List = new List<int>();
                    List<int> SoundId_List = new List<int>();
                    List<int> Unknown1_List = new List<int>();
                    List<int> Unknown2_List = new List<int>();
                    List<int> ExtraEffectPrmId_List = new List<int>();
                    List<int> ExtraSoundTableId_List = new List<int>();
                    for (int k1 = 0; k1 < PrmFile.movementList.Count; k1++) {
                        for (int k2 = 0; k2 < PrmFile.movementList[k1].Count; k2++) {
                            for (int k3 = 0; k3 < PrmFile.movementList[k1][k2].Count; k3++) {
                                if (PrmFile.movementList[k1][k2][k3].Length > 0x40) {
                                    int selectedhit = Main.b_ReadIntFromTwoBytes(PrmFile.movementList[k1][k2][k3], 0x82);
                                    if (!damageEffOriginalFile.HitId_List.Contains(selectedhit)) {
                                        for (int c = 0; c < damageEffModFile.EntryCount; c++) {
                                            if (damageEffModFile.HitId_List[c] == selectedhit && !HitId_List.Contains(selectedhit)) {
                                                HitId_List.Add(damageEffModFile.HitId_List[c]);
                                                ExtraHitId_List.Add(damageEffModFile.ExtraHitId_List[c]);
                                                ExtraSoundId_List.Add(damageEffModFile.ExtraSoundId_List[c]);
                                                EffectPrmId_List.Add(damageEffModFile.EffectPrmId_List[c]);
                                                SoundId_List.Add(damageEffModFile.SoundId_List[c]);
                                                Unknown1_List.Add(damageEffModFile.Unknown1_List[c]);
                                                Unknown2_List.Add(damageEffModFile.Unknown2_List[c]);
                                                ExtraEffectPrmId_List.Add(damageEffModFile.ExtraEffectPrmId_List[c]);
                                                ExtraSoundTableId_List.Add(damageEffModFile.ExtraSoundTableId_List[c]);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    damageEffModFile.HitId_List = HitId_List;
                    damageEffModFile.ExtraHitId_List = ExtraHitId_List;
                    damageEffModFile.ExtraSoundId_List = ExtraSoundId_List;
                    damageEffModFile.EffectPrmId_List = EffectPrmId_List;
                    damageEffModFile.SoundId_List = SoundId_List;
                    damageEffModFile.Unknown1_List = Unknown1_List;
                    damageEffModFile.Unknown2_List = Unknown2_List;
                    damageEffModFile.ExtraEffectPrmId_List = ExtraEffectPrmId_List;
                    damageEffModFile.ExtraSoundTableId_List = ExtraSoundTableId_List;
                    damageEffModFile.EntryCount = HitId_List.Count;
                    if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\"))) {
                        Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\"));
                    }
                    damageEffModFile.SaveFileAs(SaveDirectory + "\\spc\\damageeff.bin.xfbin");
                    if (effectprmExist) {
                        List<int> EffectPrmID_List = new List<int>();
                        List<int> EffectPrmType_List = new List<int>();
                        List<string> EffectPrmPath_List = new List<string>();
                        List<string> EffectPrmAnm_List = new List<string>();
                        Tool_EffectprmEditor EffectPrmModFile = new Tool_EffectprmEditor();
                        EffectPrmModFile.OpenFile(effectprmPath);

                        for (int c = 0; c < EffectPrmModFile.EntryCount; c++) {
                            for (int j = 0; j < damageEffModFile.EntryCount; j++) {
                                if (damageEffModFile.EffectPrmId_List[j] == EffectPrmModFile.EffectPrmID_List[c] && !EffectPrmID_List.Contains(damageEffModFile.EffectPrmId_List[j])) {
                                    EffectPrmID_List.Add(EffectPrmModFile.EffectPrmID_List[c]);
                                    EffectPrmType_List.Add(EffectPrmModFile.EffectPrmType_List[c]);
                                    EffectPrmPath_List.Add(EffectPrmModFile.EffectPrmPath_List[c]);
                                    EffectPrmAnm_List.Add(EffectPrmModFile.EffectPrmAnm_List[c]);
                                }
                            }

                        }
                        EffectPrmModFile.EffectPrmID_List = EffectPrmID_List;
                        EffectPrmModFile.EffectPrmType_List = EffectPrmType_List;
                        EffectPrmModFile.EffectPrmPath_List = EffectPrmPath_List;
                        EffectPrmModFile.EffectPrmAnm_List = EffectPrmAnm_List;
                        EffectPrmModFile.EntryCount = EffectPrmID_List.Count;
                        if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\"))) {
                            Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\"));
                        }
                        EffectPrmModFile.SaveFileAs(SaveDirectory + "\\spc\\effectprm.bin.xfbin");
                    }
                }
                for (int k1 = 0; k1<PrmFile.movementList.Count; k1++) {
                    for (int k2 = 0; k2 < PrmFile.movementList[k1].Count; k2++) {
                        for (int k3 = 0; k3 < PrmFile.movementList[k1][k2].Count; k3++) {
                            int function = PrmFile.movementList[k1][k2][k3][0x22] * 0x1 + PrmFile.movementList[k1][k2][k3][0x23] * 0x100;
                            if (function == 0x96) {
                                CharacterMessageIds.Add(Main.b_ReadString2(PrmFile.movementList[k1][k2][k3],0));
                            }
                        }
                    }
                }
            }
            Progress("Sounds (btlcmn)");
            if (btlcmnExist) {
                List<string> UsedSoundList = new List<string>();
                if (evExist) {
                    byte[] evFile = File.ReadAllBytes(evPath);
                    List<int> UsedSound_ev_List = Main.b_FindBytesList(evFile, new byte[3] { 0x00, 0x53, 0x5F });
                    for (int i = 0; i < UsedSound_ev_List.Count; i++) {
                        UsedSoundList.Add(Main.b_ReadString(evFile, UsedSound_ev_List[i] + 1));
                    }
                }
                if (ev_splExist) {
                    byte[] ev_spl_File = File.ReadAllBytes(ev_splPath);
                    List<int> UsedSound_ev_spl_List = Main.b_FindBytesList(ev_spl_File, new byte[3] { 0x00, 0x53, 0x5F });
                    for (int i = 0; i < UsedSound_ev_spl_List.Count; i++) {
                        UsedSoundList.Add(Main.b_ReadString(ev_spl_File, UsedSound_ev_spl_List[i] + 1));
                    }
                }
                if ((ev_splExist || evExist) && UsedSoundList.Count > 0) {
                    Misc.Tool_nus3bankEditor_v2 btlcmnFile = new Misc.Tool_nus3bankEditor_v2();
                    btlcmnFile.OpenFile(btlcmnPath);
                    List<int> TONE_SectionType_List = new List<int>();
                    List<byte[]> TONE_SectionTypeValues_List = new List<byte[]>();
                    List<string> TONE_SoundName_List = new List<string>();
                    List<int> TONE_SoundPos_List = new List<int>();
                    List<int> TONE_SoundSize_List = new List<int>();
                    List<float> TONE_MainVolume_List = new List<float>();
                    List<byte[]> TONE_SoundSettings_List = new List<byte[]>();
                    List<byte[]> TONE_SoundData_List = new List<byte[]>();
                    List<int> TONE_RandomizerType_List = new List<int>();
                    List<int> TONE_RandomizerLength_List = new List<int>();
                    List<int> TONE_RandomizerUnk1_List = new List<int>();
                    List<int> TONE_RandomizerSectionCount_List = new List<int>();
                    List<List<int>> TONE_RandomizerOneSection_ID_List = new List<List<int>>();
                    List<List<int>> TONE_RandomizerOneSection_unk_List = new List<List<int>>();
                    List<List<float>> TONE_RandomizerOneSection_PlayChance_List = new List<List<float>>();
                    List<List<int>> TONE_RandomizerOneSection_SoundID_List = new List<List<int>>();
                    List<float> TONE_RandomizerUnk2_List = new List<float>();
                    List<float> TONE_RandomizerUnk3_List = new List<float>();
                    List<float> TONE_RandomizerUnk4_List = new List<float>();
                    List<float> TONE_RandomizerUnk5_List = new List<float>();
                    List<float> TONE_RandomizerUnk6_List = new List<float>();
                    List<bool> TONE_OverlaySound_List = new List<bool>();
                    if (btlcmnFile.TONE_SoundName_List.Count > 3000) {
                        for (int z = 3000; z < btlcmnFile.TONE_SoundName_List.Count; z++) {
                            for (int c = 0; c < UsedSoundList.Count; c++) {
                                if (btlcmnFile.TONE_SoundName_List[z] == UsedSoundList[c] && btlcmnFile.TONE_SoundData_List[z].Length != 0 && btlcmnFile.TONE_SectionType_List[z] == 0) {
                                    TONE_SectionType_List.Add(btlcmnFile.TONE_SectionType_List[z]);
                                    TONE_SectionTypeValues_List.Add(btlcmnFile.TONE_SectionTypeValues_List[z]);
                                    TONE_SoundName_List.Add(btlcmnFile.TONE_SoundName_List[z]);
                                    TONE_SoundPos_List.Add(btlcmnFile.TONE_SoundPos_List[z]);
                                    TONE_SoundSize_List.Add(btlcmnFile.TONE_SoundSize_List[z]);
                                    TONE_MainVolume_List.Add(btlcmnFile.TONE_MainVolume_List[z]);
                                    TONE_SoundSettings_List.Add(btlcmnFile.TONE_SoundSettings_List[z]);
                                    TONE_SoundData_List.Add(btlcmnFile.TONE_SoundData_List[z]);
                                    TONE_RandomizerType_List.Add(btlcmnFile.TONE_RandomizerType_List[z]);
                                    TONE_RandomizerLength_List.Add(btlcmnFile.TONE_RandomizerLength_List[z]);
                                    TONE_RandomizerUnk1_List.Add(btlcmnFile.TONE_RandomizerUnk1_List[z]);
                                    TONE_RandomizerSectionCount_List.Add(btlcmnFile.TONE_RandomizerSectionCount_List[z]);
                                    TONE_RandomizerOneSection_ID_List.Add(btlcmnFile.TONE_RandomizerOneSection_ID_List[z]);
                                    TONE_RandomizerOneSection_unk_List.Add(btlcmnFile.TONE_RandomizerOneSection_unk_List[z]);
                                    TONE_RandomizerOneSection_PlayChance_List.Add(btlcmnFile.TONE_RandomizerOneSection_PlayChance_List[z]);
                                    TONE_RandomizerOneSection_SoundID_List.Add(btlcmnFile.TONE_RandomizerOneSection_SoundID_List[z]);
                                    TONE_RandomizerUnk2_List.Add(btlcmnFile.TONE_RandomizerUnk2_List[z]);
                                    TONE_RandomizerUnk3_List.Add(btlcmnFile.TONE_RandomizerUnk3_List[z]);
                                    TONE_RandomizerUnk4_List.Add(btlcmnFile.TONE_RandomizerUnk4_List[z]);
                                    TONE_RandomizerUnk5_List.Add(btlcmnFile.TONE_RandomizerUnk5_List[z]);
                                    TONE_RandomizerUnk6_List.Add(btlcmnFile.TONE_RandomizerUnk6_List[z]);
                                    TONE_OverlaySound_List.Add(btlcmnFile.TONE_OverlaySound_List[z]);
                                }

                            }
                        }
                        btlcmnFile.TONE_SectionType_List = TONE_SectionType_List;
                        btlcmnFile.TONE_SectionTypeValues_List = TONE_SectionTypeValues_List;
                        btlcmnFile.TONE_SoundName_List = TONE_SoundName_List;
                        btlcmnFile.TONE_SoundPos_List = TONE_SoundPos_List;
                        btlcmnFile.TONE_SoundSize_List = TONE_SoundSize_List;
                        btlcmnFile.TONE_MainVolume_List = TONE_MainVolume_List;
                        btlcmnFile.TONE_SoundSettings_List = TONE_SoundSettings_List;
                        btlcmnFile.TONE_SoundData_List = TONE_SoundData_List;
                        btlcmnFile.TONE_RandomizerType_List = TONE_RandomizerType_List;
                        btlcmnFile.TONE_RandomizerLength_List = TONE_RandomizerLength_List;
                        btlcmnFile.TONE_RandomizerUnk1_List = TONE_RandomizerUnk1_List;
                        btlcmnFile.TONE_RandomizerSectionCount_List = TONE_RandomizerSectionCount_List;
                        btlcmnFile.TONE_RandomizerOneSection_ID_List = TONE_RandomizerOneSection_ID_List;
                        btlcmnFile.TONE_RandomizerOneSection_unk_List = TONE_RandomizerOneSection_unk_List;
                        btlcmnFile.TONE_RandomizerOneSection_PlayChance_List = TONE_RandomizerOneSection_PlayChance_List;
                        btlcmnFile.TONE_RandomizerOneSection_SoundID_List = TONE_RandomizerOneSection_SoundID_List;
                        btlcmnFile.TONE_RandomizerUnk2_List = TONE_RandomizerUnk2_List;
                        btlcmnFile.TONE_RandomizerUnk3_List = TONE_RandomizerUnk3_List;
                        btlcmnFile.TONE_RandomizerUnk4_List = TONE_RandomizerUnk4_List;
                        btlcmnFile.TONE_RandomizerUnk5_List = TONE_RandomizerUnk5_List;
                        btlcmnFile.TONE_RandomizerUnk6_List = TONE_RandomizerUnk6_List;
                        btlcmnFile.TONE_OverlaySound_List = TONE_OverlaySound_List;
                        if (btlcmnFile.TONE_SoundName_List.Count != 0) {
                            if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\sound\\PC\\"))) {
                                Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\sound\\PC\\"));
                            }
                            btlcmnFile.SaveFileAs(SaveDirectory + "\\sound\\PC\\btlcmn.xfbin");

                        }
                    }
                }
            }
            Progress("Files listed in prm_load");
            if (prmLoadExist && includeFiles) {
                string prmLoadTarget = Path.Combine(SaveDirectory, RelativeTo(Main.datawin32Path, prmLoadPath));
                CopyFiles(Path.GetDirectoryName(prmLoadTarget), prmLoadPath, prmLoadTarget);
                Tool_SpcloadEditor SpcloadFile = new Tool_SpcloadEditor();
                SpcloadFile.OpenFile(prmLoadPath);
                PrmLoadTokens tokens = GetPrmLoadTokens(SaveCharacode);
                for (int i = 0; i < SpcloadFile.entryCount; i++) {
                    List<string> unknown = new List<string>();
                    List<string> names = ExpandPrmLoadName(SpcloadFile.nameList[i], tokens, unknown);
                    if (unknown.Count > 0) {
                        string listed = SpcloadFile.pathList[i] + "\\" + SpcloadFile.nameList[i];
                        if (!PrmLoadUnresolved.Contains(listed))
                            PrmLoadUnresolved.Add(listed);
                        continue;
                    }
                    bool found = false;
                    List<string> tried = new List<string>();
                    foreach (string entryName in names) {
                        string fileName = entryName.EndsWith(".xfbin", StringComparison.OrdinalIgnoreCase) ? entryName : entryName + ".xfbin";
                        string relative = Path.Combine(SpcloadFile.pathList[i], fileName);
                        if (IsExcludedFile(relative)) {
                            found = true;
                            continue;
                        }
                        string source = Path.Combine(Main.datawin32Path, relative);
                        tried.Add(fileName);
                        if (File.Exists(source)) {
                            CopyFiles(Path.GetDirectoryName(Path.Combine(SaveDirectory, relative)), source, Path.Combine(SaveDirectory, relative));
                            if (!PrmLoadFound.Contains(relative))
                                PrmLoadFound.Add(relative);
                            found = true;
                        }
                    }
                    if (!found) {
                        string listed = tried.Count == 1
                            ? Path.Combine(SpcloadFile.pathList[i], tried[0])
                            : SpcloadFile.pathList[i] + "\\" + SpcloadFile.nameList[i] + " (tried " + string.Join(", ", tried) + ")";
                        if (!PrmLoadMissing.Contains(listed))
                            PrmLoadMissing.Add(listed);
                    }
                }
            }
            Progress("damageprm");
            if (damageprmExist) {
                Tool_DamageprmEditor damageprmOriginalFile = new Tool_DamageprmEditor();
                damageprmOriginalFile.OpenFile(Main.SystemFilesDir + "\\damageprm.bin.xfbin");
                Tool_DamageprmEditor damageprmSaveFile = new Tool_DamageprmEditor();
                damageprmSaveFile.OpenFile(Main.SystemFilesDir + "\\damageprm.bin.empty.xfbin");
                Tool_DamageprmEditor damageprmFile = new Tool_DamageprmEditor();
                damageprmFile.OpenFile(damageprmPath);
                HashSet<string> damageprmDupNames = new HashSet<string>();
                for (int i = 0; i< damageprmFile.EntryCount; i++) {
                    if (!damageprmOriginalFile.DamagePrm_NameID_List.Contains(damageprmFile.DamagePrm_NameID_List[i])) {
                        damageprmSaveFile.DamagePrm_NameID_List.Add(damageprmFile.DamagePrm_NameID_List[i]);
                        damageprmSaveFile.DamagePrm_Values_List.Add(damageprmFile.DamagePrm_Values_List[i]);
                        damageprmSaveFile.EntryCount++;
                    }
                    else {
                        if (BitConverter.ToString(damageprmOriginalFile.DamagePrm_Values_List[damageprmOriginalFile.DamagePrm_NameID_List.IndexOf(damageprmFile.DamagePrm_NameID_List[i])]) != BitConverter.ToString(damageprmFile.DamagePrm_Values_List[i])) {
                            if (checkBox1.Checked) {
                                // A name the stock file repeats: write all of the mod's sections with that name,
                                // in order, so import can match them section by section.
                                string dupName = damageprmFile.DamagePrm_NameID_List[i];
                                if (damageprmOriginalFile.DamagePrm_NameID_List.Count(x => x == dupName) > 1) {
                                    if (damageprmDupNames.Add(dupName)) {
                                        for (int k = 0; k < damageprmFile.EntryCount; k++) {
                                            if (damageprmFile.DamagePrm_NameID_List[k] == dupName) {
                                                damageprmSaveFile.DamagePrm_NameID_List.Add(dupName);
                                                damageprmSaveFile.DamagePrm_Values_List.Add(damageprmFile.DamagePrm_Values_List[k]);
                                                damageprmSaveFile.EntryCount++;
                                            }
                                        }
                                    }
                                } else {
                                    damageprmSaveFile.DamagePrm_NameID_List.Add(damageprmFile.DamagePrm_NameID_List[i]);
                                    damageprmSaveFile.DamagePrm_Values_List.Add(damageprmFile.DamagePrm_Values_List[i]);
                                    damageprmSaveFile.EntryCount++;
                                }
                            }
                            else {
                                int Count = 0;
                                for (int u = 0; u< damageprmOriginalFile.EntryCount; u++) {
                                    if (damageprmOriginalFile.DamagePrm_NameID_List[u] == damageprmFile.DamagePrm_NameID_List[i])
                                        Count++;
                                }
                                if (Count == 1) {
                                    damageprmSaveFile.DamagePrm_NameID_List.Add(damageprmFile.DamagePrm_NameID_List[i]);
                                    damageprmSaveFile.DamagePrm_Values_List.Add(damageprmFile.DamagePrm_Values_List[i]);
                                    damageprmSaveFile.EntryCount++;
                                }
                            }
                        }
                    }
                    
                }
                if (damageprmSaveFile.EntryCount != 0) {
                    if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\"))) {
                        Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\"));
                    }
                    damageprmSaveFile.SaveFileAs(SaveDirectory + "\\spc\\damageprm.bin.xfbin");
                }
            }
            Progress("duelPlayerParam");
            if (dppExist) {
                Tool_DuelPlayerParamEditor DppFile = new Tool_DuelPlayerParamEditor();
                DppFile.OpenFile(dppPath);
                // Keep only this character's entry (saving rebuilds the file from Entries).
                DppFile.Entries.RemoveAll(entry => entry.CharacterId != SaveCharacode && !entry.BinName.StartsWith(SaveCharacode + "prm", StringComparison.Ordinal));
                DppFile.EntryCount = DppFile.Entries.Count;
                if (DppFile.EntryCount != 0) {
                    if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\"))) {
                        Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\"));
                    }
                    DppFile.SaveFileAs(SaveDirectory + "\\spc\\duelPlayerParam.xfbin");
                    if (!prmLoadExist && includeFiles) {
                        for (int cos = 0; cos < DppFile.CostumeList[0].Length; cos++) {
                            if (DppFile.CostumeList[0][cos] != "" && File.Exists(Main.datawin32Path + "\\spc\\" + DppFile.CostumeList[0][cos] + "bod1.xfbin"))
                                CopyFiles(SaveDirectory + "\\spc\\", Main.datawin32Path + "\\spc\\" + DppFile.CostumeList[0][cos] + "bod1.xfbin", SaveDirectory + "\\spc\\" + DppFile.CostumeList[0][cos] + "bod1.xfbin");
                            if (DppFile.AwkCostumeList[0][cos] != "" && File.Exists(Main.datawin32Path + "\\spc\\" + DppFile.AwkCostumeList[0][cos] + "bod1.xfbin"))
                                CopyFiles(SaveDirectory + "\\spc\\", Main.datawin32Path + "\\spc\\" + DppFile.AwkCostumeList[0][cos] + "bod1.xfbin", SaveDirectory + "\\spc\\" + DppFile.AwkCostumeList[0][cos] + "bod1.xfbin");

                        }
                    }
                    

                }
            }
            Progress("playerSettingParam");
            if (pspExist) {
                Tool_PlayerSettingParamEditor PspFile = new Tool_PlayerSettingParamEditor();
                PspFile.OpenFile(pspPath);
                // Keep only this character's entries, across every per-entry field. Entry 0 is the
                // file's "none" placeholder: it stays first, because the editor never writes the
                // c_cha names of entry 0 and the character's first preset would lose them.
                EntryCopier.KeepEntries(PspFile, i => i == 0 || Main.b_byteArrayToInt(PspFile.CharacodeList[i]) == CharacodeID, "EntryCount");
                for (int i = 1; i < PspFile.EntryCount; i++) {
                    CharacterMessageIds.Add(PspFile.c_cha_a_List[i]);
                    CharacterMessageIds.Add(PspFile.c_cha_b_List[i]);
                }
                if (PspFile.EntryCount > 1) {
                    if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"))) {
                        Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"));
                    }
                    PspFile.SaveFileAs(SaveDirectory + "\\spc\\WIN64\\playerSettingParam.bin.xfbin");
                }
                
            }
            Progress("characterSelectParam");
            if (cspExist) {
                Tool_CharacterSelectParamEditor CspFile = new Tool_CharacterSelectParamEditor();
                Tool_PlayerSettingParamEditor PspFile = new Tool_PlayerSettingParamEditor();
                CspFile.OpenFile(cspPath);
                if (pspExist)
                    PspFile.OpenFile(SaveDirectory + "\\spc\\WIN64\\playerSettingParam.bin.xfbin");
                else
                    PspFile.OpenFile(Main.SystemFilesDir + "\\playerSettingParam.bin.xfbin");
                List<string> CharacterList = new List<string>();
                List<int> PageList = new List<int>();
                List<int> PositionList = new List<int>();
                List<int> CostumeCspList = new List<int>();
                List<string> ChaList = new List<string>();
                List<string> AccessoryList = new List<string>();
                List<string> NewIdList = new List<string>();
                List<byte[]> GibberishBytes = new List<byte[]>();
                for (int x = 0; x < PspFile.EntryCount; x++) {
                    for (int i = 0; i < CspFile.EntryCount; i++) {
                        if (PspFile.CharacterList[x] == CspFile.CharacterList[i] && Main.b_byteArrayToInt(PspFile.CharacodeList[x]) == CharacodeID) {
                            CharacterList.Add(CspFile.CharacterList[i]);
                            PageList.Add(CspFile.PageList[i]);
                            PositionList.Add(CspFile.PositionList[i]);
                            CostumeCspList.Add(CspFile.CostumeList[i]);
                            ChaList.Add(CspFile.ChaList[i]);
                            AccessoryList.Add(CspFile.AccessoryList[i]);
                            NewIdList.Add(CspFile.NewIdList[i]);
                            GibberishBytes.Add(CspFile.GibberishBytes[i]);
                        }

                    }
                }
                CspFile.EntryCount = CharacterList.Count;
                CspFile.CharacterList = CharacterList;
                CspFile.PageList = PageList;
                CspFile.PositionList = PositionList;
                CspFile.CostumeList = CostumeCspList;
                CspFile.ChaList = ChaList;
                CspFile.AccessoryList = AccessoryList;
                CspFile.NewIdList = NewIdList;
                CspFile.GibberishBytes = GibberishBytes;
                for (int i = 0; i < CspFile.EntryCount; i++) {
                    CharacterMessageIds.Add(CspFile.ChaList[i]);
                }
                if (CspFile.EntryCount != 0) {
                    if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\ui\\max\\select\\WIN64\\"))) {
                        Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\ui\\max\\select\\WIN64\\"));
                    }
                    CspFile.SaveFileAs(SaveDirectory + "\\ui\\max\\select\\WIN64\\characterSelectParam.xfbin");
                }
            }
            Progress("skillCustomizeParam");
            if (skillCustomizeExist) {
                Tool_SkillCustomizeParamEditor skillCustomizeFile = new Tool_SkillCustomizeParamEditor();
                skillCustomizeFile.OpenFile(skillCustomizePath);
                // Keep only this character's entries, across every per-entry field.
                EntryCopier.KeepEntries(skillCustomizeFile, x => !(Main.b_byteArrayToInt(skillCustomizeFile.CharacodeList[x]) != CharacodeID), "EntryCount");
                for (int i = 0; i < skillCustomizeFile.EntryCount; i++) {
                    CharacterMessageIds.Add(skillCustomizeFile.Skill1List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill2List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill3List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill4List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill5List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill6List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.SkillAwaList[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill1_ex_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill2_ex_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill3_ex_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill4_ex_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill5_ex_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill6_ex_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.SkillAwa_ex_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill1_air_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill2_air_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill3_air_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill4_air_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill5_air_List[i]);
                    CharacterMessageIds.Add(skillCustomizeFile.Skill6_air_List[i]);
                }
                if (skillCustomizeFile.EntryCount != 0) {
                    if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64"))) {
                        Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"));
                    }
                    skillCustomizeFile.SaveFileAs(SaveDirectory + "\\spc\\WIN64\\skillCustomizeParam.xfbin");
                }
            }
            Progress("spSkillCustomizeParam");
            if (spskillCustomizeExist) {
                Tool_SpSkillCustomizeParamEditor spSkillCustomizeFile = new Tool_SpSkillCustomizeParamEditor();
                spSkillCustomizeFile.OpenFile(spskillCustomizePath);
                // Keep only this character's entries, across every per-entry field.
                EntryCopier.KeepEntries(spSkillCustomizeFile, x => !(Main.b_byteArrayToInt(spSkillCustomizeFile.CharacodeList[x]) != CharacodeID), "EntryCount");
                for (int i = 0; i < spSkillCustomizeFile.EntryCount; i++) {
                    CharacterMessageIds.Add(spSkillCustomizeFile.spl1_NameList[i]);
                    CharacterMessageIds.Add(spSkillCustomizeFile.spl2_NameList[i]);
                    CharacterMessageIds.Add(spSkillCustomizeFile.spl3_NameList[i]);
                    CharacterMessageIds.Add(spSkillCustomizeFile.spl4_NameList[i]);
                }
                if (spSkillCustomizeFile.EntryCount != 0) {
                    if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64"))) {
                        Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"));
                    }
                    spSkillCustomizeFile.SaveFileAs(SaveDirectory + "\\spc\\WIN64\\spSkillCustomizeParam.xfbin");
                }  
            }
            Progress("spTypeSupportParam");
            if (spTypeSupportParamExist) {
                Tool_SpTypeSupportParamEditor spTypeSupportParamFile = new Tool_SpTypeSupportParamEditor();
                spTypeSupportParamFile.OpenFile(spTypeSupportParamPath);
                // Keep only this character's entries, across every per-entry field.
                EntryCopier.KeepEntries(spTypeSupportParamFile, x => !(spTypeSupportParamFile.Characode_List[x] != CharacodeID), "EntryCount");
                for (int i = 0; i < spTypeSupportParamFile.EntryCount; i++) {
                    CharacterMessageIds.Add(spTypeSupportParamFile.LeftSkillName_List[i]);
                    CharacterMessageIds.Add(spTypeSupportParamFile.RightSkillName_List[i]);
                    CharacterMessageIds.Add(spTypeSupportParamFile.UpSkillName_List[i]);
                    CharacterMessageIds.Add(spTypeSupportParamFile.DownSkillName_List[i]);
                }
                if (spTypeSupportParamFile.EntryCount != 0) {
                    if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64"))) {
                        Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"));
                    }
                    spTypeSupportParamFile.SaveFileAs(SaveDirectory + "\\spc\\WIN64\\spTypeSupportParam.xfbin");
                }
            }
            Progress("cmnparam");
            if (cmnparamExist) {
                Tool_CmnparamEditor cmnparamFile = new Tool_CmnparamEditor();
                cmnparamFile.OpenFile(cmnparamPath);
                // Keep only this character's entries, across every per-entry field.
                EntryCopier.KeepEntries(cmnparamFile, x => !(cmnparamFile.Player_Characode_List[x] != SaveCharacode), "EntryCount_Player", "Player_");
                if (cmnparamFile.EntryCount_Player != 0) {
                    if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\sound\\"))) {
                        Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\sound\\"));
                    }
                    cmnparamFile.SaveFileAs(SaveDirectory + "\\sound\\cmnparam.xfbin");
                }
            }
            Tool_AwakeAuraEditor awakeAuraFile = new Tool_AwakeAuraEditor();
            if (awakeAuraExist)
                awakeAuraFile.OpenFile(awakeAuraPath);
            else
                awakeAuraFile.OpenFile(Main.SystemFilesDir + "\\awakeAura.xfbin");
            for (int x = 0; x < awakeAuraFile.EntryCount; x++) {
                if (SaveCharacode != awakeAuraFile.CharacodeList[x]) {
                    awakeAuraFile.RemoveEntry(x);
                    x--;
                }
            }
            if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"))) {
                Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"));
            }
            awakeAuraFile.SaveFileAs(SaveDirectory + "\\spc\\WIN64\\awakeAura.xfbin");

            Progress("Icons");
            //player_icon
            Tool_PlayerIconEditor iconFile = new Tool_PlayerIconEditor();
            Tool_PlayerSettingParamEditor PspIconFile = new Tool_PlayerSettingParamEditor();
            if (iconExist)
                iconFile.OpenFile(iconPath);
            else
                iconFile.OpenFile(Main.SystemFilesDir + "\\player_icon.xfbin");
            string exportedPspPath = Path.Combine(SaveDirectory, "spc", "WIN64", "playerSettingParam.bin.xfbin");
            if (File.Exists(exportedPspPath))
                PspIconFile.OpenFile(exportedPspPath);
            else
                PspIconFile.OpenFile(Main.SystemFilesDir + "\\playerSettingParam.bin.xfbin");
            List<byte[]> CharacodeList = new List<byte[]>();
            List<byte[]> CostumeList = new List<byte[]>();
            List<string> NameList = new List<string>();
            List<string> ExNinjutsuList = new List<string>();
            List<string> IconList = new List<string>();
            List<string> AwaIconList = new List<string>();
            for (int i = 0; i < PspIconFile.EntryCount; i++) {
                for (int x = 0; x < iconFile.EntryCount; x++) {
                    if (Main.b_byteArrayToInt(PspIconFile.CharacodeList[i]) == CharacodeID && Main.b_byteArrayToInt(iconFile.CharacodeList[x]) == CharacodeID && PspIconFile.OptValueA[i] == Main.b_byteArrayToInt(iconFile.CostumeList[x])) {
                        CharacodeList.Add(iconFile.CharacodeList[x]);
                        CostumeList.Add(iconFile.CostumeList[x]);
                        NameList.Add(iconFile.NameList[x]);
                        ExNinjutsuList.Add(iconFile.ExNinjutsuList[x]);
                        IconList.Add(iconFile.IconList[x]);
                        AwaIconList.Add(iconFile.AwaIconList[x]);
                    }
                }
            }
            iconFile.CharacodeList = CharacodeList;
            iconFile.CostumeList = CostumeList;
            iconFile.NameList = NameList;
            iconFile.ExNinjutsuList = ExNinjutsuList;
            iconFile.IconList = IconList;
            iconFile.AwaIconList = AwaIconList;
            iconFile.EntryCount = CharacodeList.Count;

            if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"))) {
                Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"));
            }
            iconFile.SaveFileAs(SaveDirectory + "\\spc\\WIN64\\player_icon.xfbin");
            List<string> iconPaths = new List<string>();
            List<string> iconNames = new List<string>();
            foreach (FileInfo file in Files) {
                if (file.FullName.Contains("\\ui\\flash\\OTHER\\")) {
                    iconPaths.Add(file.FullName.ToString());
                    iconNames.Add(file.Name.ToString());
                }
            }
            for (int z = 0; z < CharacodeList.Count && includeFiles; z++) {
                for (int h=0; h<iconPaths.Count; h++) {
                    if ((iconNames[h].Contains(NameList[z]) && NameList[z] != "") || (iconNames[h].Contains(ExNinjutsuList[z]) && ExNinjutsuList[z] != "") || (iconNames[h].Contains(IconList[z]) && IconList[z] != "") || (iconNames[h].Contains(AwaIconList[z]) && AwaIconList[z] != "")) {
                        string iconTarget = Path.Combine(SaveDirectory, RelativeTo(Main.datawin32Path, iconPaths[h]));
                        CopyFiles(Path.GetDirectoryName(iconTarget), iconPaths[h], iconTarget);
                    }
                }
            }
            Progress("appearanceAnm");
            //AppearanceANM
            Tool_AppearanceAnmEditor appearanceAnmFile = new Tool_AppearanceAnmEditor();
            if (appearanceAnmExist)
                appearanceAnmFile.OpenFile(appearanceAnmPath);
            else
                appearanceAnmFile.OpenFile(Main.SystemFilesDir + "\\appearanceAnm.xfbin");
            // Keep only this character's entries, across every per-entry field.
            EntryCopier.KeepEntries(appearanceAnmFile, x => !(Main.b_byteArrayToInt(appearanceAnmFile.CharacodeList[x]) != CharacodeID), "EntryCount");
            if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"))) {
                Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"));
            }
            appearanceAnmFile.SaveFileAs(SaveDirectory + "\\spc\\WIN64\\appearanceAnm.xfbin");

          
            Progress("afterAttachObject");
            //AfterAttachObject
            Tool_AfterAttachObjectEditor afterAttachObjectFile = new Tool_AfterAttachObjectEditor();
            if (afterAttachObjectExist)
                afterAttachObjectFile.OpenFile(afterAttachObjectPath);
            else
                afterAttachObjectFile.OpenFile(Main.SystemFilesDir + "\\afterAttachObject.xfbin");
            // Keep only this character's entries, across every per-entry field.
            EntryCopier.KeepEntries(afterAttachObjectFile, x => !(afterAttachObjectFile.characode1List[x] != SaveCharacode), "EntryCount");
            if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"))) {
                Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\spc\\WIN64\\"));
            }
            afterAttachObjectFile.SaveFileAs(SaveDirectory + "\\spc\\WIN64\\afterAttachObject.xfbin");
            Progress("Messages");
            //MessageInfo
            if (IncludeMessages_CB.Checked && CharacterMessageIds.Count > 0 && messageFolderExist.Contains(true)) {
                for (int i = 0; i < CharacterMessageIds.Count; i++) {
                    if (CharacterMessageIds[i] == "") {
                        CharacterMessageIds.RemoveAt(i);
                        i--;
                    }
                }
                Tool_MessageInfoEditor MessageInfoFile = new Tool_MessageInfoEditor();
                MessageInfoFile.OpenFilesStart(Main.messageInfoPath);
                List<List<byte[]>> CRC32CodesList = new List<List<byte[]>>();
                List<List<byte[]>> MainTextsList = new List<List<byte[]>>();
                List<List<byte[]>> ExtraTextsList = new List<List<byte[]>>();
                List<List<int>> ACBFilesList = new List<List<int>>();
                List<List<int>> CueIDsList = new List<List<int>>();
                List<List<int>> VoiceOnlysList = new List<List<int>>();
                // CRC of each wanted ID, worked out once (duplicates dropped, order kept).
                List<uint> wantedCrcs = new List<uint>();
                HashSet<uint> seenCrcs = new HashSet<uint>();
                foreach (string id in CharacterMessageIds) {
                    uint crc = BitConverter.ToUInt32(Main.crc32(id), 0);
                    if (seenCrcs.Add(crc))
                        wantedCrcs.Add(crc);
                }
                for (int l = 0; l < Program.LANG.Length; l++) {
                    KeepAlive();
                    // Index this language once: CRC -> first entry with it.
                    Dictionary<uint, int> firstIndex = new Dictionary<uint, int>();
                    for (int x = 0; x < MessageInfoFile.CRC32CodesList[l].Count; x++) {
                        uint crc = BitConverter.ToUInt32(MessageInfoFile.CRC32CodesList[l][x], 0);
                        if (!firstIndex.ContainsKey(crc))
                            firstIndex[crc] = x;
                    }
                    CRC32CodesList.Add(new List<byte[]>());
                    MainTextsList.Add(new List<byte[]>());
                    ExtraTextsList.Add(new List<byte[]>());
                    ACBFilesList.Add(new List<int>());
                    CueIDsList.Add(new List<int>());
                    VoiceOnlysList.Add(new List<int>());
                    foreach (uint crc in wantedCrcs) {
                        int x;
                        if (!firstIndex.TryGetValue(crc, out x))
                            continue;
                        CRC32CodesList[l].Add(MessageInfoFile.CRC32CodesList[l][x]);
                        MainTextsList[l].Add(MessageInfoFile.MainTextsList[l][x]);
                        ExtraTextsList[l].Add(MessageInfoFile.ExtraTextsList[l][x]);
                        ACBFilesList[l].Add(-1);
                        CueIDsList[l].Add(-1);
                        VoiceOnlysList[l].Add(MessageInfoFile.VoiceOnlysList[l][x]);
                    }
                    MessageInfoFile.EntryCounts[l] = CRC32CodesList[l].Count;
                }
                MessageInfoFile.CRC32CodesList = CRC32CodesList;
                MessageInfoFile.MainTextsList = MainTextsList;
                MessageInfoFile.ExtraTextsList = ExtraTextsList;
                MessageInfoFile.ACBFilesList = ACBFilesList;
                MessageInfoFile.CueIDsList = CueIDsList;
                MessageInfoFile.VoiceOnlysList = VoiceOnlysList;
                bool create = false;
                for (int l = 0; l < Program.LANG.Length; l++) {

                    if (MessageInfoFile.CRC32CodesList[l].Count > 0) {
                        create = true;
                        if (!Directory.Exists(Path.GetDirectoryName(SaveDirectory + "\\message\\WIN64\\" + Program.LANG[l]))) {
                            Directory.CreateDirectory(Path.GetDirectoryName(SaveDirectory + "\\message\\WIN64\\" + Program.LANG[l]));
                        }
                    }
                    
                }
                if (create)
                    MessageInfoFile.SaveFilesAs(SaveDirectory + "\\message");
            }           

            Progress("Other character files");
            //Backup: also copy files named after the characode that prm_load doesn't list
            //(the prm, sounds, effects, icons...), any file type, keeping their folders
            if (includeFiles) {
                foreach (string file in Directory.EnumerateFiles(Main.datawin32Path, "*", SearchOption.AllDirectories)) {
                    string fileName = Path.GetFileName(file);
                    KeepAlive();
                    if (!fileName.Contains(SaveCharacode) || IsBackupFile(fileName))
                        continue;
                    string target = Path.Combine(SaveDirectory, RelativeTo(Main.datawin32Path, file));
                    CopyFiles(Path.GetDirectoryName(target), file, target);
                }
            }

            Progress("ModdingAPI files");
            //moddingAPI files
            if (Directory.Exists(moddingAPIPath)) {
                List<string> partnerSlotParamPaths = new List<string>();
                List<string> specialCondParamPaths = new List<string>();
                List<string> cpkPaths = new List<string>();
                List<string> cpkNames = new List<string>();
                DirectoryInfo moddingAPI_d = new DirectoryInfo(@moddingAPIPath);
                FileInfo[] moddingAPI_Files = moddingAPI_d.GetFiles("*.xfbin", SearchOption.AllDirectories);
                FileInfo[] cpk_Files = moddingAPI_d.GetFiles("*.cpk", SearchOption.AllDirectories);

                foreach (FileInfo file in moddingAPI_Files) {
                    if (file.FullName.Contains("partnerSlotParam.xfbin")) {
                        partnerSlotParamPaths.Add(file.FullName);
                    }
                    else if (file.FullName.Contains("specialCondParam.xfbin")) {
                        specialCondParamPaths.Add(file.FullName);
                    }
                }
                foreach (FileInfo file in cpk_Files) {
                    if (file.FullName.Contains(SaveCharacode)) {
                        cpkPaths.Add(file.FullName);
                        cpkNames.Add(file.Name);
                    } 
                }
                if (specialCondParamPaths.Count > 0) {
                    for (int x = 0; x < specialCondParamPaths.Count; x++) {
                        byte[] FileBytes = File.ReadAllBytes(specialCondParamPaths[x]);
                        int EntryCount = FileBytes.Length / 0x20;

                        for (int z = 0; z< EntryCount; z++) {
                            long _ptr = 0x20 * z;
                            string ConditionName = Main.b_ReadString2(FileBytes, (int)_ptr);
                            int CondCharacodeID = Main.b_ReadIntFromTwoBytes(FileBytes, (int)_ptr + 0x17);
                            if (CondCharacodeID == CharacodeID) {
                                byte[] Section = new byte[0x20];
                                Section = Main.b_ReplaceString(Section, ConditionName, 0);
                                Section = Main.b_ReplaceBytes(Section, BitConverter.GetBytes(CondCharacodeID), 0x17);
                                if (!Directory.Exists(modApiOut)) {
                                    Directory.CreateDirectory(modApiOut);
                                }
                                File.WriteAllBytes(modApiOut + "\\specialCondParam.xfbin", Section);
                                break;
                            }
                        }
                    }
                }
                if (partnerSlotParamPaths.Count > 0) {
                    for (int x = 0; x < partnerSlotParamPaths.Count; x++) {
                        byte[] FileBytes = File.ReadAllBytes(partnerSlotParamPaths[x]);
                        int EntryCount = FileBytes.Length / 0x20;

                        for (int z = 0; z < EntryCount; z++) {
                            long _ptr = 0x20 * z;
                            string ConditionName = Main.b_ReadString2(FileBytes, (int)_ptr);
                            int CondCharacodeID = Main.b_ReadIntFromTwoBytes(FileBytes, (int)_ptr + 0x17);
                            if (CondCharacodeID == CharacodeID) {
                                byte[] Section = new byte[0x20];
                                Section = Main.b_ReplaceString(Section, ConditionName, 0);
                                Section = Main.b_ReplaceBytes(Section, BitConverter.GetBytes(CondCharacodeID), 0x17);
                                if (!Directory.Exists(modApiOut)) {
                                    Directory.CreateDirectory(modApiOut);
                                }
                                File.WriteAllBytes(modApiOut + "\\partnerSlotParam.xfbin", Section);
                                break;
                            }
                        }
                    }
                }
                if (cpkPaths.Count > 0 && includeFiles) {
                    if (!Directory.Exists(modApiOut)) {
                        Directory.CreateDirectory(modApiOut);
                    }
                    for (int c = 0; c<cpkPaths.Count;c++) {
                        CopyFiles(modApiOut, cpkPaths[c], modApiOut +"\\"+cpkNames[c]);

                        if (File.Exists(cpkPaths[c]+".info")) {
                            CopyFiles(modApiOut, cpkPaths[c] + ".info", modApiOut + "\\" + cpkNames[c] + ".info");

                        }
                    }
                }

            }
            File.WriteAllText(Path.Combine(packageDir, "characode.txt"), CharacodeID.ToString());
            if (groupRoot == null)
                File.WriteAllText(Path.Combine(modRoot, "Description.txt"), "");
            File.WriteAllText(Path.Combine(modRoot, "ModdingAPI.txt"), "true");
            File.WriteAllText(Path.Combine(modRoot, "Author.txt"), "Unknown");
            string templateIcon = Path.Combine(Main.SystemFilesDir, "template_icon.png");
            if (File.Exists(templateIcon))
                File.Copy(templateIcon, Path.Combine(modRoot, "Icon.png"), true);

            string reportName = groupRoot == null ? "Packed files.txt" : "Packed files - " + SaveCharacode + ".txt";
            string summary = SaveCharacode + " exported to:\n" + packageDir + "\n\n";
            if (includeFiles) {
                List<string> report = new List<string>();
                if (prmLoadExist) {
                    PrmLoadTokens tokens = GetPrmLoadTokens(SaveCharacode);
                    report.Add("prm_load: " + RelativeTo(Main.datawin32Path, prmLoadPath));
                    report.Add("Characode: " + CharacodeSourceText());
                    report.Add("Placeholders: <code> = " + tokens.Code + ", <codeMotion> = " + tokens.Motion
                        + ", <codeModel> = " + string.Join("/", tokens.Models)
                        + ", <codeAwakeModel> = " + (tokens.AwakeModels.Count > 0 ? string.Join("/", tokens.AwakeModels) : "(no awake costumes)")
                        + ". <codeAwake> tries " + string.Join("/", PrmLoadTokenValues("codeAwake", tokens)) + ".");
                    report.Add("");
                    report.Add("Packed (" + PrmLoadFound.Distinct().Count() + "):");
                    report.AddRange(PrmLoadFound.Distinct().Select(x => "  " + x));
                    report.Add("");
                    report.Add("Listed but not a loose file in the data folder, so not packed (" + PrmLoadMissing.Count + ").");
                    report.Add("These are usually stock files inside the game's CPK archives, which every install already has:");
                    report.AddRange(PrmLoadMissing.Select(x => "  " + x));
                    if (PrmLoadUnresolved.Count > 0) {
                        report.Add("");
                        report.Add("Not packed: these use a placeholder only team or combination files fill (" + PrmLoadUnresolved.Count + "):");
                        report.AddRange(PrmLoadUnresolved.Select(x => "  " + x));
                    }
                    summary += "From prm_load: " + PrmLoadFound.Distinct().Count() + " files packed; " + PrmLoadMissing.Count + " entries aren't loose files (usually stock files in the game's CPKs)"
                        + (PrmLoadUnresolved.Count > 0 ? "; " + PrmLoadUnresolved.Count + " use team-only placeholders" : "") + ".\n";
                } else {
                    report.Add("No spcload\\" + SaveCharacode + "prm_load.bin.xfbin found; files were picked by characode name only.");
                    summary += "No prm_load file found, so files were picked by characode name only.\n";
                }
                File.WriteAllLines(Path.Combine(modRoot, reportName), report);
                summary += CopiedFiles.Count + " character files packed in total (details in \"" + reportName + "\").";
            }
            else
                summary += "Game params only. Character files (models, animations, sounds) were not included.";
            summary += "\n\nTo install it, use Tools > Import character and pick the \"" + SaveCharacode + "\" folder inside it.";
            return summary;
        }

        public HashSet<string> CopiedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public List<string> PrmLoadFound = new List<string>();
        public List<string> PrmLoadMissing = new List<string>();
        public List<string> PrmLoadUnresolved = new List<string>();

        string CharacodeSourceText() {
            string source = string.IsNullOrEmpty(CharacodeSource) ? GameCharacodePath() : CharacodeSource;
            return source.StartsWith(Main.datawin32Path, StringComparison.OrdinalIgnoreCase) ? RelativeTo(Main.datawin32Path, source) : source;
        }

        // Values for the placeholders in prm_load entry names, from the character's duelPlayerParam entry.
        public class PrmLoadTokens {
            public string Code = "";
            public string Motion = "";
            public List<string> Models = new List<string>();
            public List<string> AwakeModels = new List<string>();
        }

        public static PrmLoadTokens GetPrmLoadTokens(string characode) {
            PrmLoadTokens tokens = new PrmLoadTokens { Code = characode, Motion = characode };
            Tool_DuelPlayerParamEditor DppFile = new Tool_DuelPlayerParamEditor();
            DppFile.OpenFile(File.Exists(Main.dppPath) ? Main.dppPath : Main.SystemFilesDir + "\\duelPlayerParam.xfbin");
            var entry = DppFile.Entries.FirstOrDefault(e => e.BinName == characode + "prm_bas")
                ?? DppFile.Entries.FirstOrDefault(e => e.CharacterId == characode);
            if (entry != null) {
                if (!string.IsNullOrWhiteSpace(entry.MotionCode))
                    tokens.Motion = entry.MotionCode;
                tokens.Models = entry.BaseCostumes.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
                tokens.AwakeModels = entry.AwakeCostumes.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            }
            if (tokens.Models.Count == 0)
                tokens.Models.Add(characode);
            return tokens;
        }

        // What a placeholder can stand for; null for ones only team/combination files use
        // (<codeSelectId1>, <outPutCode>, <change>...).
        // The awake ones are named after the awake costume in some characters and after the
        // characode or motion code in others, so every candidate is tried and only files that
        // exist are packed.
        public static List<string> PrmLoadTokenValues(string token, PrmLoadTokens tokens) {
            switch (token) {
                case "code":
                    return new List<string> { tokens.Code };
                case "codeMotion":
                    return new List<string> { tokens.Motion };
                case "codeModel":
                    return tokens.Models;
                case "codeAwakeModel":
                case "codeAwake2Model":
                    return tokens.AwakeModels.Concat(new[] { tokens.Code }).Distinct().ToList();
                case "codeAwake":
                case "codeAwake2":
                    return new[] { tokens.Code, tokens.Motion }.Concat(tokens.AwakeModels).Distinct().ToList();
                default:
                    return null;
            }
        }

        // Every file name a prm_load entry name can stand for. Placeholders that can't be
        // filled are added to unknown.
        public static List<string> ExpandPrmLoadName(string name, PrmLoadTokens tokens, List<string> unknown) {
            List<string> pending = new List<string> { name };
            List<string> done = new List<string>();
            while (pending.Count > 0) {
                string current = pending[0];
                pending.RemoveAt(0);
                System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(current, "<([A-Za-z0-9_]+)>");
                if (!m.Success) {
                    if (!done.Contains(current))
                        done.Add(current);
                    continue;
                }
                List<string> values = PrmLoadTokenValues(m.Groups[1].Value, tokens);
                if (values == null) {
                    if (!unknown.Contains(m.Value))
                        unknown.Add(m.Value);
                    continue;
                }
                foreach (string v in values)
                    pending.Add(current.Replace(m.Value, v));
            }
            return done;
        }

        static bool IsBackupFile(string fileName) {
            string ext = Path.GetExtension(fileName).ToLowerInvariant();
            return ext == ".bak" || ext == ".backup" || ext == ".tmp" || ext == ".orig";
        }

        public void CopyFiles(string targetPath, string originalDataWin32, string newDataWin32) {
            if (originalDataWin32.StartsWith(Main.datawin32Path, StringComparison.OrdinalIgnoreCase) && IsExcludedFile(RelativeTo(Main.datawin32Path, originalDataWin32)))
                return;
            if (File.Exists(originalDataWin32)) {
                if (!Directory.Exists(targetPath)) {
                    Directory.CreateDirectory(targetPath);
                }
                File.Copy(originalDataWin32, newDataWin32, true);
                CopiedFiles.Add(Path.GetFullPath(newDataWin32));
            }
        }

        private void Tool_ExportCharacter_FormClosed(object sender, FormClosedEventArgs e) {
            Main.LoadConfig();
        }

        private void Search_Click(object sender, EventArgs e) {
            for (int i = 0; i<listBox1.Items.Count; i++) {
                if (listBox1.Items[i].ToString().Contains(Search_TB.Text)) {
                    listBox1.SelectedIndex = i;
                    break;
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e) {

        }

        private void missingSoundsToolStripMenuItem_Click(object sender, EventArgs e) {
            MessageBox.Show("For fixing that issue, you need to pack sound files in CPK archive and put that archive in moddingAPI folder of mod before exporting (name of CPK have to contain characode in name, for example: 5nrt_assets.cpk)");
        }

        private void howToExportVIDEOTUTORIALToolStripMenuItem_Click(object sender, EventArgs e) {
            System.Diagnostics.Process.Start("https://www.youtube.com/watch?v=6MV6XkE6WS4");
        }
    }
}
