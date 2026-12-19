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
    public partial class Tool_ImportCharacter : Form {
        public Tool_ImportCharacter() {
            InitializeComponent();
        }
        public List<string> CharacterPathList = new List<string>();
        public List<bool> ReplaceCharacterList = new List<bool>();
        public List<int> PageList = new List<int>();
        public List<int> SlotList = new List<int>();
        public List<bool> EnableButtons = new List<bool>();
        string originalChaPath = Main.SystemFilesDir + "\\characode.bin.xfbin";
        string originalDppPath = Main.SystemFilesDir + "\\duelPlayerParam.xfbin";
        string originalafterAttachObjectPath = Main.SystemFilesDir + "\\afterAttachObject.xfbin";
        string originalappearanceAnmPath = Main.SystemFilesDir + "\\appearanceAnm.xfbin";
        string originalawakeAuraPath = Main.SystemFilesDir + "\\awakeAura.xfbin";
        string originalskillCustomizeParamPath = Main.SystemFilesDir + "\\skillCustomizeParam.xfbin";
        string originalspSkillCustomizeParamPath = Main.SystemFilesDir + "\\spSkillCustomizeParam.xfbin";
        string originalIconPath = Main.SystemFilesDir + "\\player_icon.xfbin";
        string originalCspPath = Main.SystemFilesDir + "\\characterSelectParam.xfbin";
        string originalPspPath = Main.SystemFilesDir + "\\playerSettingParam.bin.xfbin";
        string originalcmnparamPath = Main.SystemFilesDir + "\\cmnparam.xfbin";
        string originaleffectprmPath = Main.SystemFilesDir + "\\effectprm.bin.xfbin";
        string originaldamageeffPath = Main.SystemFilesDir + "\\damageeff.bin.xfbin";
        string originaldamageprmPath = Main.SystemFilesDir + "\\damageprm.bin.xfbin";
        string originalUnlockCharaTotalPath = Main.SystemFilesDir + "\\unlockCharaTotal.bin.xfbin";
        string originalMessagePath = Main.SystemFilesDir + "\\message";
        string originalBtlcmnPath = Main.SystemFilesDir + "\\btlcmn.xfbin";
        string originalseparamPath = Main.SystemFilesDir + "\\separam.xfbin";
        string originalspTypeSupportParamPath = Main.SystemFilesDir + "\\spTypeSupportParam.xfbin";
        public static string datawin32Path = "[null]";
        public static string chaPath = "[null]";
        public static string dppPath = "[null]";
        public static string pspPath = "[null]";
        public static string unlPath = "[null]";
        public static string iconPath = "[null]";
        public static string cspPath = "[null]";
        public static string awakeAuraPath = "[null]";
        public static string ougiFinishPath = "[null]";
        public static string skillCustomizePath = "[null]";
        public static string spSkillCustomizePath = "[null]";
        public static string afterAttachObjectPath = "[null]";
        public static string appearanceAnmPath = "[null]";
        public static string stageInfoPath = "[null]";
        public static string battleParamPath = "[null]";
        public static string episodeParamPath = "[null]";
        public static string episodeMovieParamPath = "[null]";
        public static string messageInfoPath = "[null]";
        public static string cmnparamPath = "[null]";
        public static string effectprmPath = "[null]";
        public static string damageeffPath = "[null]";
        public static string conditionprmPath = "[null]";
        public static string damageprmPath = "[null]";
        public static string spTypeSupportParamPath = "[null]";
        private void importToolStripMenuItem_Click(object sender, EventArgs e) {
            FolderBrowserDialog f = new FolderBrowserDialog();
            f.Description = "Pick an exported character (\"<code> - MOD\"), a grouped package (\"Characters - MOD\") or a folder holding several of them";
            if (f.ShowDialog() != DialogResult.OK)
                return;
            List<string> packages = FindPackageFolders(f.SelectedPath);
            if (packages.Count == 0) {
                MessageBox.Show("No characode.txt found. Pick a folder made by Export character (\"<code>\", \"<code> - MOD\" or \"Characters - MOD\").");
                return;
            }
            List<string> notes = new List<string>();
            int added = 0;
            foreach (string package in packages) {
                if (AddPackage(package, notes))
                    added++;
            }
            if (packages.Count > 1 || notes.Count > 0) {
                string message = packages.Count > 1 ? "Loaded " + added + " of " + packages.Count + " characters." : "";
                if (notes.Count > 0)
                    message += (message.Length > 0 ? "\n\n" : "") + string.Join("\n", notes);
                MessageBox.Show(message, "Import Character");
            }
        }

        // Adds one package folder (the one with characode.txt) to the list.
        bool AddPackage(string selectedPath, List<string> notes) {
            if (Directory.Exists(selectedPath)) {
                DirectoryInfo d = new DirectoryInfo(selectedPath);
                if (listBox1.Items.Contains(d.Name)) {
                    notes.Add(d.Name + ": already in the list, skipped.");
                    return false;
                }
                if (File.Exists(selectedPath + "\\characode.txt")) {
                    listBox1.Items.Add(d.Name);
                    CharacterPathList.Add(selectedPath);
                    Tool_CharacodeEditor CharacodeFile = new Tool_CharacodeEditor();
                    CharacodeFile.OpenFile(GameCharacodePath());
                    bool replace = false;
                    bool EnableButton = true;
                    for (int x = 0; x < CharacodeFile.CharacterCount; x++) {
                        if (CharacodeFile.CharacterList[x] == d.Name) {
                            notes.Add(d.Name + ": already in the game, so importing it will replace that character's data.");
                            replace = true;
                            EnableButton = false;
                        }
                        
                    }
                    if (!replace) {
                        if (!File.Exists(selectedPath + "\\data_win32\\ui\\max\\select\\WIN64\\characterSelectParam.xfbin")) {
                            notes.Add(d.Name + ": new character, but its package has no characterSelectParam, so it won't get a roster slot.");
                            EnableButton = false;
                        }
                    }
                    int NewPage = 0;
                    int NewPos = 0;
                    ReplaceCharacterList.Add(replace);
                    EnableButtons.Add(EnableButton);
                    PageList.Add(NewPage);
                    SlotList.Add(NewPos);
                    return true;
                }
                else {
                    return false;
                }
            }
            return false;
        }

        // The characode file the game uses now: the data folder's copy, else the stock one.
        string GameCharacodePath() {
            string gameCharacode = Path.Combine(Main.datawin32Path, "spc", "characode.bin.xfbin");
            if (File.Exists(gameCharacode))
                return gameCharacode;
            if (File.Exists(Main.chaPath))
                return Main.chaPath;
            return originalChaPath;
        }

        // unlockCharaTotal to add to: the one already in the data folder (including entries
        // this import just added), else the game's, else the stock one.
        string GameUnlockCharaTotalPath() {
            string saved = Path.Combine(Main.datawin32Path, "duel", "WIN64", "unlockCharaTotal.bin.xfbin");
            if (File.Exists(saved))
                return saved;
            if (File.Exists(Main.unlPath))
                return Main.unlPath;
            return originalUnlockCharaTotalPath;
        }

        // Accepts either the package folder itself or the "<code> - MOD" folder around it.
        public static string FindPackageFolder(string path) {
            if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
                return path;
            if (File.Exists(Path.Combine(path, "characode.txt")))
                return path;
            foreach (string sub in Directory.GetDirectories(path)) {
                if (File.Exists(Path.Combine(sub, "characode.txt")))
                    return sub;
            }
            return path;
        }

        // Every package under a picked folder: the folder itself, the packages in a
        // "<code> - MOD" or grouped "Characters - MOD" folder, or those one level further down.
        public static List<string> FindPackageFolders(string path) {
            List<string> found = new List<string>();
            if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
                return found;
            if (File.Exists(Path.Combine(path, "characode.txt"))) {
                found.Add(path);
                return found;
            }
            foreach (string sub in Directory.GetDirectories(path).OrderBy(x => x, StringComparer.OrdinalIgnoreCase)) {
                if (File.Exists(Path.Combine(sub, "characode.txt")))
                    found.Add(sub);
            }
            if (found.Count > 0)
                return found;
            foreach (string sub in Directory.GetDirectories(path).OrderBy(x => x, StringComparer.OrdinalIgnoreCase)) {
                foreach (string sub2 in Directory.GetDirectories(sub).OrderBy(x => x, StringComparer.OrdinalIgnoreCase)) {
                    if (File.Exists(Path.Combine(sub2, "characode.txt")))
                        found.Add(sub2);
                }
            }
            return found;
        }

        // First page/slot that no characterSelectParam entry uses.
        static void FindFreeRosterSlot(Tool_CharacterSelectParamEditor csp, out int page, out int slot) {
            HashSet<string> used = new HashSet<string>();
            for (int k = 0; k < csp.EntryCount; k++)
                used.Add(csp.PageList[k] + ":" + csp.PositionList[k]);
            int maxSlot = csp.PositionList.Count > 0 ? Math.Max(1, csp.PositionList.Max()) : 1;
            int maxPage = csp.PageList.Count > 0 ? csp.PageList.Max() : 0;
            for (page = 1; page <= maxPage + 1; page++) {
                for (slot = 1; slot <= maxSlot; slot++) {
                    if (!used.Contains(page + ":" + slot))
                        return;
                }
            }
            page = maxPage + 1;
            slot = 1;
        }

        static HashSet<string> ListBackupFiles(string root) {
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (Directory.Exists(root)) {
                foreach (string b in Directory.EnumerateFiles(root, "*.backup", SearchOption.AllDirectories))
                    set.Add(b);
            }
            return set;
        }

        private void button3_Click(object sender, EventArgs e) {
            int x = listBox1.SelectedIndex;
            if (x!=-1) {
                CharacterPathList.RemoveAt(x);
                ReplaceCharacterList.RemoveAt(x);
                EnableButtons.RemoveAt(x);
                PageList.RemoveAt(x);
                SlotList.RemoveAt(x);
                listBox1.Items.RemoveAt(x);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) {
            int x = listBox1.SelectedIndex;
            if (x != -1) {
                if (ReplaceCharacterList[x] || !EnableButtons[x]) {
                    numericUpDown1.Enabled = false;
                    numericUpDown2.Enabled = false;
                    button2.Enabled = false;
                }
                else {
                    numericUpDown1.Enabled = true;
                    numericUpDown2.Enabled = true;
                    button2.Enabled = true;
                }
                numericUpDown1.Value = PageList[x];
                numericUpDown2.Value = SlotList[x];
            }
        }

        private void button2_Click(object sender, EventArgs e) {
            int x = listBox1.SelectedIndex;
            if (x != -1) {
                PageList[x] = (int)numericUpDown1.Value;
                SlotList[x] = (int)numericUpDown2.Value;
            }
        }
        public void CopyFiles(string targetPath, string originalDataWin32, string newDataWin32) {
            if (File.Exists(originalDataWin32)) {
                if (!Directory.Exists(targetPath)) {
                    Directory.CreateDirectory(targetPath);
                }
                File.Copy(originalDataWin32, newDataWin32, true);
            }
        }
        private void button1_Click(object sender, EventArgs e) {
            if (CharacterPathList.Count == 0) {
                MessageBox.Show("Load a character first (Load character).");
                return;
            }
            if (!Directory.Exists(Main.datawin32Path)) {
                MessageBox.Show("Set the game data folder first (Options > Set default path).");
                return;
            }
            List<string> results = new List<string>();
            HashSet<string> backupsBefore = ListBackupFiles(Main.datawin32Path);
            Cursor = Cursors.WaitCursor;
            if (CharacterPathList.Count > 0) {
                for (int i = 0; i< CharacterPathList.Count; i++) {
                    try {

                    DirectoryInfo d = new DirectoryInfo(CharacterPathList[i]);
                    string packageData = Path.Combine(CharacterPathList[i], "data_win32");
                    string rosterNote = "";
                    int copiedFiles = 0;

                    FileInfo[] cha_Files = d.GetFiles("*.txt", SearchOption.AllDirectories);
                    FileInfo[] Files = d.GetFiles("*.xfbin", SearchOption.AllDirectories);
                    FileInfo[] cpk_Files = d.GetFiles("*.cpk", SearchOption.AllDirectories);

                    string gameRoot = Directory.GetParent(Main.datawin32Path.TrimEnd('\\')).FullName;
                    string gfx_path = Path.Combine(gameRoot, "data", "ui", "flash", "OTHER");
                    FileInfo[] gfx_Files = Directory.Exists(gfx_path) ? new DirectoryInfo(gfx_path).GetFiles("*.gfx", SearchOption.AllDirectories) : new FileInfo[0];

                    DirectoryInfo d_or = new DirectoryInfo(Main.datawin32Path);
                    List<string> cpk_paths = new List<string>();
                    List<string> cpk_names = new List<string>();
                    string dataWinFolder = d_or.Name + "\\";
                    int dataWinFolderLength = dataWinFolder.Length;
                    bool originalChaExist = false;
                    string originalPathCharacode = "";
                    int CharacodeID = 0;
                    string dppPath = "";
                    string cspPath = "";
                    string pspPath = "";
                    string skillCustomizePath = "";
                    string spskillCustomizePath = "";
                    string awakeAuraPath = "";
                    string iconPath = "";
                    string appearanceAnmPath = "";
                    string afterAttachObjectPath = "";
                    string partnerSlotParamPath = "";
                    string specialCondParamPath = "";
                    string cmnparamPath = "";
                    string damageeffPath = "";
                    string effectprmPath = "";
                    string prmPath = "";
                    string gfx_charselPath = "";
                    string damageprmPath = "";
                    string messagePathList = "";
                    string btlcmnPath = "";
                    string spTypeSupportParamPath = "";
                    bool dppExist = false;
                    bool pspExist = false;
                    bool cspExist = false;
                    bool skillCustomizeExist = false;
                    bool spskillCustomizeExist = false;
                    bool iconExist = false;
                    bool awakeAuraExist = false;
                    bool appearanceAnmExist = false;
                    bool afterAttachObjectExist = false;
                    bool partnerSlotParamExist = false;
                    bool specialCondParamExist = false;
                    bool cmnparamExist = false;
                    bool damageeffExist = false;
                    bool effectprmExist = false;
                    bool prmExist = false;
                    bool gfx_charselExist = false;
                    bool damageprmExist = false;
                    bool btlcmnExist = false;
                    bool spTypeSupportParamExist = false;
                    List<bool> messageExistList = new List<bool>();
                    foreach (FileInfo file in Files) {
                        if (file.FullName.Contains(d.Name +"prm.bin.xfbin")) {
                            prmExist = true;
                            prmPath = file.FullName;
                            break;
                        } else {
                            prmExist = false;
                            prmPath = "";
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
                        if (file.FullName.Contains("spc\\WIN64\\spTypeSupportParam.xfbin")) {
                            spTypeSupportParamExist = true;
                            spTypeSupportParamPath = file.FullName;
                            break;
                        } else {
                            spTypeSupportParamExist = false;
                            spTypeSupportParamPath = "";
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
                        if (file.FullName.Contains("partnerSlotParam.xfbin")) {
                            partnerSlotParamExist = true;
                            partnerSlotParamPath = file.FullName;
                            break;
                        } else {
                            partnerSlotParamExist = false;
                            partnerSlotParamPath = "";
                        }
                    }
                    foreach (FileInfo file in Files) {
                        if (file.FullName.Contains("specialCondParam.xfbin")) {
                            specialCondParamExist = true;
                            specialCondParamPath = file.FullName;
                            break;
                        } else {
                            specialCondParamExist = false;
                            specialCondParamPath = "";
                        }
                    }
                    foreach (FileInfo file in cpk_Files) {
                        if (file.FullName.Contains(d.Name)) {
                            cpk_paths.Add(file.FullName);
                            cpk_names.Add(file.Name);
                            break;
                        }
                    }
                    foreach (FileInfo file in cha_Files) {
                        if (file.FullName.Contains("characode.txt")) {
                            originalChaExist = true;
                            originalPathCharacode = file.FullName;
                            break;
                        } else {
                            originalChaExist = false;
                            originalPathCharacode = "";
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
                        if (file.FullName.Contains("sound\\PC\\btlcmn.xfbin")) {
                            btlcmnExist = true;
                            btlcmnPath = file.FullName;
                            break;
                        } else {
                            btlcmnExist = false;
                            btlcmnPath = "";
                        }
                    }
                    foreach (FileInfo file in gfx_Files) {
                        if (file.FullName.Contains("charsel\\charsel.gfx")) {
                            gfx_charselExist = true;
                            gfx_charselPath = file.FullName;
                            break;
                        } else {
                            gfx_charselExist = false;
                            gfx_charselPath = "";
                        }
                    }
                    for (int l = 0; l<Program.LANG.Length; l++) {
                        messageExistList.Add(false);
                    }
                    for (int l = 0; l < Program.LANG.Length; l++) {
                        foreach (FileInfo file in Files) {
                            if (file.FullName.Contains("message\\WIN64\\" + Program.LANG[l] + "\\messageInfo.bin.xfbin")) {
                                messageExistList[l] = true;
                                messagePathList = file.FullName;
                                break;
                            } else {
                                messageExistList[l] = false;
                            }
                        }
                    }
                    
                    if (originalChaExist) {
                        int OldCharacode = Convert.ToInt32(File.ReadAllText(originalPathCharacode));
                        //characode
                        if (!ReplaceCharacterList[i]) {
                            Tool_CharacodeEditor CharacodeFile = new Tool_CharacodeEditor();
                            if (File.Exists(Main.datawin32Path + "\\spc\\characode.bin.xfbin"))
                                CharacodeFile.OpenFile(Main.datawin32Path + "\\spc\\characode.bin.xfbin");
                            else {
                                CharacodeFile.OpenFile(originalChaPath);
                            }
                            CharacodeFile.AddID(d.Name);
                            if (!Directory.Exists(Main.datawin32Path + "\\spc")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc");
                            }
                            CharacodeFile.SaveFileAs(Main.datawin32Path + "\\spc\\characode.bin.xfbin");
                            for (int z = 0; z < CharacodeFile.CharacterCount; z++) {
                                if (CharacodeFile.CharacterList[z] == d.Name) {
                                    CharacodeID = z + 1;
                                    break;
                                }
                            }
                        }
                        else {
                            CharacodeID = OldCharacode;
                            Tool_CharacodeEditor CurrentCharacode = new Tool_CharacodeEditor();
                            CurrentCharacode.OpenFile(GameCharacodePath());
                            int existingIndex = CurrentCharacode.CharacterList.IndexOf(d.Name);
                            if (existingIndex >= 0)
                                CharacodeID = existingIndex + 1;
                        }
                        string root_path = gameRoot;
                        if (specialCondParamExist) {
                            CopyFiles(root_path + "\\moddingapi\\mods\\" + d.Name, specialCondParamPath, root_path + "\\moddingapi\\mods\\" + d.Name + "\\specialCondParam.xfbin");
                            byte[] specialCondParamFile = File.ReadAllBytes(root_path + "\\moddingapi\\mods\\" + d.Name + "\\specialCondParam.xfbin");
                            specialCondParamFile = Main.b_ReplaceBytes(specialCondParamFile, BitConverter.GetBytes(CharacodeID), 0x17);
                            File.WriteAllBytes(root_path + "\\moddingapi\\mods\\" + d.Name + "\\specialCondParam.xfbin", specialCondParamFile);

                        }
                        if (partnerSlotParamExist) {
                            CopyFiles(root_path + "\\moddingapi\\mods\\" + d.Name, partnerSlotParamPath, root_path + "\\moddingapi\\mods\\" + d.Name + "\\partnerSlotParam.xfbin");
                            byte[] partnerSlotParamFile = File.ReadAllBytes(root_path + "\\moddingapi\\mods\\" + d.Name + "\\partnerSlotParam.xfbin");
                            partnerSlotParamFile = Main.b_ReplaceBytes(partnerSlotParamFile, BitConverter.GetBytes(CharacodeID), 0x17);
                            File.WriteAllBytes(root_path + "\\moddingapi\\mods\\" + d.Name + "\\partnerSlotParam.xfbin", partnerSlotParamFile);
                        }
                        if (cpk_paths.Count > 0) {
                            for (int c = 0; c < cpk_paths.Count; c++) {
                                CopyFiles(root_path + "\\moddingapi\\mods\\" + d.Name, cpk_paths[c], root_path + "\\moddingapi\\mods\\" + d.Name + "\\" + cpk_names[c]);
                                if (File.Exists(cpk_paths[c] + ".info")) {
                                    CopyFiles(root_path + "\\moddingapi\\mods\\" + d.Name, cpk_paths[c] + ".info", root_path + "\\moddingapi\\mods\\" + d.Name + "\\" + cpk_names[c] + ".info");

                                }
                            }
                        }
                        if (specialCondParamExist || partnerSlotParamExist || cpk_paths.Count > 0) {
                            File.WriteAllText(root_path + "\\moddingapi\\mods\\" + d.Name + "\\info.txt", "Exported character " + d.Name + "| |Unknown");
                        }
                        FileInfo[] packageFiles = Directory.Exists(packageData) ? new DirectoryInfo(packageData).GetFiles("*", SearchOption.AllDirectories) : new FileInfo[0];
                        foreach (FileInfo file in packageFiles) {
                            if (!file.Name.Contains("characode") && !file.Name.Contains("cmnparam") && !file.Name.Contains("duelPlayerParam") && !file.Name.Contains("awakeAura") && !file.Name.Contains("appearanceAnm") && !file.Name.Contains("afterAttachObject") && !file.Name.Contains("characterSelectParam") && !file.Name.Contains("playerSettingParam") && !file.Name.Contains("skillCustomizeParam") && !file.Name.Contains("spSkillCustomizeParam") && !file.Name.Contains("player_icon") && !file.Name.Contains("damageeff") && !file.Name.Contains("effectprm") && !file.Name.Contains("conditionprm") && !file.Name.Contains("damageprm") && !file.Name.Contains("unlockCharaTotal") && !file.Name.Contains("messageInfo") && !file.Name.Contains("btlcmn") && !file.Name.Contains("spTypeSupportParam")) {
                                if (!file.Name.EndsWith(".backup", StringComparison.OrdinalIgnoreCase)) {
                                    string target = Path.Combine(Main.datawin32Path, Tool_ExportCharacter.RelativeTo(packageData, file.FullName));
                                    CopyFiles(Path.GetDirectoryName(target), file.FullName, target);
                                    copiedFiles++;
                                }
                            }
                        }
                        if (dppExist) {
                            Tool_DuelPlayerParamEditor DppModFile = new Tool_DuelPlayerParamEditor();
                            Tool_DuelPlayerParamEditor DppOriginalFile = new Tool_DuelPlayerParamEditor();
                            DppModFile.OpenFile(dppPath);
                            if (File.Exists(Main.dppPath))
                                DppOriginalFile.OpenFile(Main.dppPath);
                            else {
                                DppOriginalFile.OpenFile(originalDppPath);
                            }
                            // Saving rebuilds the file from Entries, so work on those.
                            Predicate<Tool_DuelPlayerParamEditor.DuelPlayerParamEntry> isThisCharacter =
                                entry => entry.CharacterId == d.Name || entry.BinName.StartsWith(d.Name + "prm", StringComparison.Ordinal);
                            Tool_DuelPlayerParamEditor.DuelPlayerParamEntry modEntry = DppModFile.Entries.Find(isThisCharacter);
                            if (modEntry == null && DppModFile.Entries.Count == 1)
                                modEntry = DppModFile.Entries[0];
                            if (modEntry != null) {
                                int dppIndex = DppOriginalFile.Entries.FindIndex(isThisCharacter);
                                if (dppIndex >= 0)
                                    DppOriginalFile.Entries[dppIndex] = modEntry.Clone();
                                else
                                    DppOriginalFile.Entries.Add(modEntry.Clone());
                                DppOriginalFile.EntryCount = DppOriginalFile.Entries.Count;
                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc");
                            }
                            DppOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\duelPlayerParam.xfbin");
                        }
                        if (pspExist) {
                            Tool_PlayerSettingParamEditor PspModFile = new Tool_PlayerSettingParamEditor();
                            Tool_PlayerSettingParamEditor PspOriginalFile = new Tool_PlayerSettingParamEditor();
                            PspModFile.OpenFile(pspPath);
                            // Only this character's presets (packages keep the file's "none" placeholder first).
                            EntryCopier.KeepEntries(PspModFile, y => Main.b_byteArrayToInt(PspModFile.CharacodeList[y]) == OldCharacode, "EntryCount");
                            if (File.Exists(Main.pspPath))
                                PspOriginalFile.OpenFile(Main.pspPath);
                            else {
                                PspOriginalFile.OpenFile(originalPspPath);
                            }
                            if (ReplaceCharacterList[i]) {
                                // This character's existing entries, matched to the package's in order.
                                List<int> ownEntries = new List<int>();
                                for (int z = 0; z < PspOriginalFile.EntryCount; z++) {
                                    if (Main.b_byteArrayToInt(PspOriginalFile.CharacodeList[z]) == CharacodeID)
                                        ownEntries.Add(z);
                                }
                                for (int y = 0; y < PspModFile.EntryCount; y++) {
                                    bool found = false;
                                    for (int z = 0; z < PspOriginalFile.EntryCount; z++) {
                                        if (y < ownEntries.Count && z == ownEntries[y]) {
                                            PspOriginalFile.CharacodeList[z] = BitConverter.GetBytes(CharacodeID);
                                            PspOriginalFile.OptValueA[z] = PspModFile.OptValueA[y];
                                            PspOriginalFile.OptValueB[z] = PspModFile.OptValueB[y];
                                            PspOriginalFile.OptValueC[z] = PspModFile.OptValueC[y];
                                            PspOriginalFile.c_cha_a_List[z] = PspModFile.c_cha_a_List[y];
                                            PspOriginalFile.c_cha_b_List[z] = PspModFile.c_cha_b_List[y];
                                            PspOriginalFile.OptValueD[z] = PspModFile.OptValueD[y];
                                            PspOriginalFile.OptValueE[z] = PspModFile.OptValueE[y];
                                            found = true;
                                            break;
                                        }
                                    }
                                    if (!found) {
                                        List<int> PresetID_List = new List<int>();
                                        for (int j = 0; j < PspOriginalFile.EntryCount; j++) {
                                            PresetID_List.Add(Main.b_byteArrayToInt(PspOriginalFile.PresetList[j]));
                                        }
                                        int maxValue = PresetID_List.Max();
                                        int new_presetID = 0;
                                        do {
                                            new_presetID++;
                                        }
                                        while (PresetID_List.Contains(new_presetID));
                                        int old_PresetID = Main.b_byteArrayToInt(PspModFile.PresetList[y]);
                                        PspModFile.PresetList[y] = BitConverter.GetBytes(new_presetID);
                                        for (int h = 0; h < PspModFile.EntryCount; h++) {
                                            if (PspModFile.OptValueE[h] == old_PresetID)
                                                PspModFile.OptValueE[h] = new_presetID;
                                        }
                                        PspOriginalFile.PresetList.Add(PspModFile.PresetList[y]);
                                        PspOriginalFile.CharacodeList.Add(BitConverter.GetBytes(CharacodeID));
                                        PspOriginalFile.OptValueA.Add(PspModFile.OptValueA[y]);
                                        PspOriginalFile.CharacterList.Add(PspModFile.CharacterList[y]);
                                        PspOriginalFile.OptValueB.Add(PspModFile.OptValueB[y]);
                                        PspOriginalFile.OptValueC.Add(PspModFile.OptValueC[y]);
                                        PspOriginalFile.c_cha_a_List.Add(PspModFile.c_cha_a_List[y]);
                                        PspOriginalFile.c_cha_b_List.Add(PspModFile.c_cha_b_List[y]);
                                        PspOriginalFile.OptValueD.Add(PspModFile.OptValueD[y]);
                                        PspOriginalFile.OptValueE.Add(PspModFile.OptValueE[y]);
                                    PspOriginalFile.UnusedValue.Add(y < PspModFile.UnusedValue.Count ? PspModFile.UnusedValue[y] : 0);
                                        PspOriginalFile.EntryCount++;

                                        Tool_UnlockCharaTotalEditor UnlockCharaTotalOriginalFile = new Tool_UnlockCharaTotalEditor();
                                        UnlockCharaTotalOriginalFile.OpenFile(GameUnlockCharaTotalPath());
                                        UnlockCharaTotalOriginalFile.AddImportEntry(new_presetID, 1);
                                        if (!Directory.Exists(Main.datawin32Path + "\\duel\\WIN64")) {
                                            Directory.CreateDirectory(Main.datawin32Path + "\\duel\\WIN64");
                                        }
                                        UnlockCharaTotalOriginalFile.SaveFileAs(Main.datawin32Path + "\\duel\\WIN64\\unlockCharaTotal.bin.xfbin");
                                    }
                                }
                            } else {
                                for (int y = 0; y < PspModFile.EntryCount; y++) {
                                    List<int> PresetID_List = new List<int>();
                                    for (int j = 0; j < PspOriginalFile.EntryCount; j++) {
                                        PresetID_List.Add(Main.b_byteArrayToInt(PspOriginalFile.PresetList[j]));
                                    }
                                    int new_presetID = 0;
                                    do {
                                        new_presetID++;
                                    }
                                    while (PresetID_List.Contains(new_presetID));
                                    int old_PresetID = Main.b_byteArrayToInt(PspModFile.PresetList[y]);
                                    PspModFile.PresetList[y] = BitConverter.GetBytes(new_presetID);
                                    for (int h = 0; h < PspModFile.EntryCount; h++) {
                                        if (PspModFile.OptValueE[h] == old_PresetID)
                                            PspModFile.OptValueE[h] = new_presetID;
                                    }
                                    PspOriginalFile.PresetList.Add(PspModFile.PresetList[y]);
                                    PspOriginalFile.CharacodeList.Add(BitConverter.GetBytes(CharacodeID));
                                    PspOriginalFile.OptValueA.Add(PspModFile.OptValueA[y]);
                                    PspOriginalFile.CharacterList.Add(PspModFile.CharacterList[y]);
                                    PspOriginalFile.OptValueB.Add(PspModFile.OptValueB[y]);
                                    PspOriginalFile.OptValueC.Add(PspModFile.OptValueC[y]);
                                    PspOriginalFile.c_cha_a_List.Add(PspModFile.c_cha_a_List[y]);
                                    PspOriginalFile.c_cha_b_List.Add(PspModFile.c_cha_b_List[y]);
                                    PspOriginalFile.OptValueD.Add(PspModFile.OptValueD[y]);
                                    PspOriginalFile.OptValueE.Add(PspModFile.OptValueE[y]);
                                    PspOriginalFile.UnusedValue.Add(y < PspModFile.UnusedValue.Count ? PspModFile.UnusedValue[y] : 0);
                                    PspOriginalFile.EntryCount++;
                                    Tool_UnlockCharaTotalEditor UnlockCharaTotalOriginalFile = new Tool_UnlockCharaTotalEditor();
                                    UnlockCharaTotalOriginalFile.OpenFile(GameUnlockCharaTotalPath());
                                    UnlockCharaTotalOriginalFile.AddImportEntry(new_presetID, 1);
                                    if (!Directory.Exists(Main.datawin32Path + "\\duel\\WIN64")) {
                                        Directory.CreateDirectory(Main.datawin32Path + "\\duel\\WIN64");
                                    }
                                    UnlockCharaTotalOriginalFile.SaveFileAs(Main.datawin32Path + "\\duel\\WIN64\\unlockCharaTotal.bin.xfbin");
                                }
                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc\\WIN64")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc\\WIN64");
                            }
                            PspOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\WIN64\\playerSettingParam.bin.xfbin");
                        }
                        if (cspExist) {
                            Tool_CharacterSelectParamEditor CspModFile = new Tool_CharacterSelectParamEditor();
                            Tool_CharacterSelectParamEditor CspOriginalFile = new Tool_CharacterSelectParamEditor();
                            CspModFile.OpenFile(cspPath);
                            if (File.Exists(Main.cspPath))
                                CspOriginalFile.OpenFile(Main.cspPath);
                            else {
                                CspOriginalFile.OpenFile(originalCspPath);
                            }
                            if (ReplaceCharacterList[i]) {
                                for (int v = 0; v < CspModFile.EntryCount; v++) {
                                    bool found = false;
                                    for (int c = 0; c < CspOriginalFile.EntryCount; c++) {
                                        if (CspOriginalFile.CharacterList[c] == CspModFile.CharacterList[v]) {
                                            CspOriginalFile.PageList[c] = CspModFile.PageList[v];
                                            CspOriginalFile.PositionList[c] = CspModFile.PositionList[v];
                                            CspOriginalFile.CostumeList[c] = CspModFile.CostumeList[v];
                                            CspOriginalFile.ChaList[c] = CspModFile.ChaList[v];
                                            CspOriginalFile.AccessoryList[c] = CspModFile.AccessoryList[v];
                                            CspOriginalFile.NewIdList[c] = CspModFile.NewIdList[v];
                                            CspOriginalFile.GibberishBytes[c] = CspModFile.GibberishBytes[v];
                                            found = true;
                                        }

                                    }
                                    if (!found) {
                                        CspOriginalFile.CharacterList.Add(CspModFile.CharacterList[v]);
                                        CspOriginalFile.PageList.Add(CspModFile.PageList[v]);
                                        CspOriginalFile.PositionList.Add(CspModFile.PositionList[v]);
                                        CspOriginalFile.CostumeList.Add(CspModFile.CostumeList[v]);
                                        CspOriginalFile.ChaList.Add(CspModFile.ChaList[v]);
                                        CspOriginalFile.AccessoryList.Add(CspModFile.AccessoryList[v]);
                                        CspOriginalFile.NewIdList.Add(CspModFile.NewIdList[v]);
                                        CspOriginalFile.GibberishBytes.Add(CspModFile.GibberishBytes[v]);
                                        CspOriginalFile.EntryCount++;
                                    }
                                }
                            } else {
                                int newPage = PageList[i];
                                int newSlot = SlotList[i];
                                if (newPage <= 0 || newSlot <= 0)
                                    FindFreeRosterSlot(CspOriginalFile, out newPage, out newSlot);
                                rosterNote = ", roster page " + newPage + " slot " + newSlot;
                                for (int v = 0; v < CspModFile.EntryCount; v++) {
                                    CspOriginalFile.CharacterList.Add(CspModFile.CharacterList[v]);
                                    CspOriginalFile.PageList.Add(newPage);
                                    CspOriginalFile.PositionList.Add(newSlot);
                                    CspOriginalFile.CostumeList.Add(CspModFile.CostumeList[v]);
                                    CspOriginalFile.ChaList.Add(CspModFile.ChaList[v]);
                                    CspOriginalFile.AccessoryList.Add(CspModFile.AccessoryList[v]);
                                    CspOriginalFile.NewIdList.Add(CspModFile.NewIdList[v]);
                                    CspOriginalFile.GibberishBytes.Add(CspModFile.GibberishBytes[v]);
                                    CspOriginalFile.EntryCount++;
                                }
                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\ui\\max\\select\\WIN64")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\ui\\max\\select\\WIN64");
                            }
                            CspOriginalFile.SaveFileAs(Main.datawin32Path + "\\ui\\max\\select\\WIN64\\characterSelectParam.xfbin");
                            int maxPage = CspOriginalFile.PageList.Max();
                            if (gfx_charselExist) {
                                byte[] charsel = File.ReadAllBytes(gfx_charselPath);
                                int pos = Main.b_FindBytes(charsel, new byte[16] { 0x02, 0x68, 0xF7, 0x06, 0x5E, 0xF8, 0x06, 0x24, 0x03, 0x68, 0xF8, 0x06, 0x5E, 0xF9, 0x06, 0x24 });
                                // Only patch the page count when the stock code pattern is there.
                                if (pos >= 0 && pos + 0x10 < charsel.Length && charsel[pos + 0x10] != (byte)maxPage) {
                                    charsel[pos + 0x10] = (byte)maxPage;
                                    File.WriteAllBytes(gfx_charselPath, charsel);
                                }
                            }
                        }
                        if (skillCustomizeExist) {
                            Tool_SkillCustomizeParamEditor skillCustomizeModFile = new Tool_SkillCustomizeParamEditor();
                            Tool_SkillCustomizeParamEditor skillCustomizeOriginalFile = new Tool_SkillCustomizeParamEditor();
                            skillCustomizeModFile.OpenFile(skillCustomizePath);
                            if (File.Exists(Main.skillCustomizePath))
                                skillCustomizeOriginalFile.OpenFile(Main.skillCustomizePath);
                            else {
                                skillCustomizeOriginalFile.OpenFile(originalskillCustomizeParamPath);
                            }
                            bool skillEntryExists = skillCustomizeOriginalFile.CharacodeList.Any(c => Main.b_byteArrayToInt(c) == CharacodeID);
                            if (ReplaceCharacterList[i] && skillEntryExists) {
                                for (int c = 0; c < skillCustomizeOriginalFile.EntryCount; c++) {
                                    if (Main.b_byteArrayToInt(skillCustomizeOriginalFile.CharacodeList[c]) == CharacodeID) {
                                        skillCustomizeOriginalFile.Skill1List[c] = skillCustomizeModFile.Skill1List[0];
                                        skillCustomizeOriginalFile.Skill2List[c] = skillCustomizeModFile.Skill2List[0];
                                        skillCustomizeOriginalFile.Skill3List[c] = skillCustomizeModFile.Skill3List[0];
                                        skillCustomizeOriginalFile.Skill4List[c] = skillCustomizeModFile.Skill4List[0];
                                        skillCustomizeOriginalFile.Skill5List[c] = skillCustomizeModFile.Skill5List[0];
                                        skillCustomizeOriginalFile.Skill6List[c] = skillCustomizeModFile.Skill6List[0];
                                        skillCustomizeOriginalFile.SkillAwaList[c] = skillCustomizeModFile.SkillAwaList[0];
                                        skillCustomizeOriginalFile.Skill1_ex_List[c] = skillCustomizeModFile.Skill1_ex_List[0];
                                        skillCustomizeOriginalFile.Skill2_ex_List[c] = skillCustomizeModFile.Skill2_ex_List[0];
                                        skillCustomizeOriginalFile.Skill3_ex_List[c] = skillCustomizeModFile.Skill3_ex_List[0];
                                        skillCustomizeOriginalFile.Skill4_ex_List[c] = skillCustomizeModFile.Skill4_ex_List[0];
                                        skillCustomizeOriginalFile.Skill5_ex_List[c] = skillCustomizeModFile.Skill5_ex_List[0];
                                        skillCustomizeOriginalFile.Skill6_ex_List[c] = skillCustomizeModFile.Skill6_ex_List[0];
                                        skillCustomizeOriginalFile.SkillAwa_ex_List[c] = skillCustomizeModFile.SkillAwa_ex_List[0];
                                        skillCustomizeOriginalFile.Skill1_air_List[c] = skillCustomizeModFile.Skill1_air_List[0];
                                        skillCustomizeOriginalFile.Skill2_air_List[c] = skillCustomizeModFile.Skill2_air_List[0];
                                        skillCustomizeOriginalFile.Skill3_air_List[c] = skillCustomizeModFile.Skill3_air_List[0];
                                        skillCustomizeOriginalFile.Skill4_air_List[c] = skillCustomizeModFile.Skill4_air_List[0];
                                        skillCustomizeOriginalFile.Skill5_air_List[c] = skillCustomizeModFile.Skill5_air_List[0];
                                        skillCustomizeOriginalFile.Skill6_air_List[c] = skillCustomizeModFile.Skill6_air_List[0];
                                        skillCustomizeOriginalFile.SkillAwa_air_List[c] = skillCustomizeModFile.SkillAwa_air_List[0];
                                        skillCustomizeOriginalFile.Skill1_CUC_List[c] = skillCustomizeModFile.Skill1_CUC_List[0];
                                        skillCustomizeOriginalFile.Skill2_CUC_List[c] = skillCustomizeModFile.Skill2_CUC_List[0];
                                        skillCustomizeOriginalFile.Skill3_CUC_List[c] = skillCustomizeModFile.Skill3_CUC_List[0];
                                        skillCustomizeOriginalFile.Skill4_CUC_List[c] = skillCustomizeModFile.Skill4_CUC_List[0];
                                        skillCustomizeOriginalFile.Skill5_CUC_List[c] = skillCustomizeModFile.Skill5_CUC_List[0];
                                        skillCustomizeOriginalFile.Skill6_CUC_List[c] = skillCustomizeModFile.Skill6_CUC_List[0];
                                        skillCustomizeOriginalFile.SkillAwa_CUC_List[c] = skillCustomizeModFile.SkillAwa_CUC_List[0];
                                        skillCustomizeOriginalFile.Skill1_CUCC_List[c] = skillCustomizeModFile.Skill1_CUCC_List[0];
                                        skillCustomizeOriginalFile.Skill2_CUCC_List[c] = skillCustomizeModFile.Skill2_CUCC_List[0];
                                        skillCustomizeOriginalFile.Skill3_CUCC_List[c] = skillCustomizeModFile.Skill3_CUCC_List[0];
                                        skillCustomizeOriginalFile.Skill4_CUCC_List[c] = skillCustomizeModFile.Skill4_CUCC_List[0];
                                        skillCustomizeOriginalFile.Skill5_CUCC_List[c] = skillCustomizeModFile.Skill5_CUCC_List[0];
                                        skillCustomizeOriginalFile.Skill6_CUCC_List[c] = skillCustomizeModFile.Skill6_CUCC_List[0];
                                        skillCustomizeOriginalFile.SkillAwa_CUCC_List[c] = skillCustomizeModFile.SkillAwa_CUCC_List[0];
                                        skillCustomizeOriginalFile.Skill1_Priority_List[c] = skillCustomizeModFile.Skill1_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill2_Priority_List[c] = skillCustomizeModFile.Skill2_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill3_Priority_List[c] = skillCustomizeModFile.Skill3_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill4_Priority_List[c] = skillCustomizeModFile.Skill4_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill5_Priority_List[c] = skillCustomizeModFile.Skill5_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill6_Priority_List[c] = skillCustomizeModFile.Skill6_Priority_List[0];
                                        skillCustomizeOriginalFile.SkillAwa_Priority_List[c] = skillCustomizeModFile.SkillAwa_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill1ex_Priority_List[c] = skillCustomizeModFile.Skill1ex_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill2ex_Priority_List[c] = skillCustomizeModFile.Skill2ex_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill3ex_Priority_List[c] = skillCustomizeModFile.Skill3ex_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill4ex_Priority_List[c] = skillCustomizeModFile.Skill4ex_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill5ex_Priority_List[c] = skillCustomizeModFile.Skill5ex_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill6ex_Priority_List[c] = skillCustomizeModFile.Skill6ex_Priority_List[0];
                                        skillCustomizeOriginalFile.SkillAwaex_Priority_List[c] = skillCustomizeModFile.SkillAwaex_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill1air_Priority_List[c] = skillCustomizeModFile.Skill1air_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill2air_Priority_List[c] = skillCustomizeModFile.Skill2air_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill3air_Priority_List[c] = skillCustomizeModFile.Skill3air_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill4air_Priority_List[c] = skillCustomizeModFile.Skill4air_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill5air_Priority_List[c] = skillCustomizeModFile.Skill5air_Priority_List[0];
                                        skillCustomizeOriginalFile.Skill6air_Priority_List[c] = skillCustomizeModFile.Skill6air_Priority_List[0];
                                        skillCustomizeOriginalFile.SkillAwaair_Priority_List[c] = skillCustomizeModFile.SkillAwaair_Priority_List[0];

                                    }
                                }

                            } else {
                                skillCustomizeOriginalFile.CharacodeList.Add(BitConverter.GetBytes(CharacodeID));
                                skillCustomizeOriginalFile.Skill1List.Add(skillCustomizeModFile.Skill1List[0]);
                                skillCustomizeOriginalFile.Skill2List.Add(skillCustomizeModFile.Skill2List[0]);
                                skillCustomizeOriginalFile.Skill3List.Add(skillCustomizeModFile.Skill3List[0]);
                                skillCustomizeOriginalFile.Skill4List.Add(skillCustomizeModFile.Skill4List[0]);
                                skillCustomizeOriginalFile.Skill5List.Add(skillCustomizeModFile.Skill5List[0]);
                                skillCustomizeOriginalFile.Skill6List.Add(skillCustomizeModFile.Skill6List[0]);
                                skillCustomizeOriginalFile.SkillAwaList.Add(skillCustomizeModFile.SkillAwaList[0]);
                                skillCustomizeOriginalFile.Skill1_ex_List.Add(skillCustomizeModFile.Skill1_ex_List[0]);
                                skillCustomizeOriginalFile.Skill2_ex_List.Add(skillCustomizeModFile.Skill2_ex_List[0]);
                                skillCustomizeOriginalFile.Skill3_ex_List.Add(skillCustomizeModFile.Skill3_ex_List[0]);
                                skillCustomizeOriginalFile.Skill4_ex_List.Add(skillCustomizeModFile.Skill4_ex_List[0]);
                                skillCustomizeOriginalFile.Skill5_ex_List.Add(skillCustomizeModFile.Skill5_ex_List[0]);
                                skillCustomizeOriginalFile.Skill6_ex_List.Add(skillCustomizeModFile.Skill6_ex_List[0]);
                                skillCustomizeOriginalFile.SkillAwa_ex_List.Add(skillCustomizeModFile.SkillAwa_ex_List[0]);
                                skillCustomizeOriginalFile.Skill1_air_List.Add(skillCustomizeModFile.Skill1_air_List[0]);
                                skillCustomizeOriginalFile.Skill2_air_List.Add(skillCustomizeModFile.Skill2_air_List[0]);
                                skillCustomizeOriginalFile.Skill3_air_List.Add(skillCustomizeModFile.Skill3_air_List[0]);
                                skillCustomizeOriginalFile.Skill4_air_List.Add(skillCustomizeModFile.Skill4_air_List[0]);
                                skillCustomizeOriginalFile.Skill5_air_List.Add(skillCustomizeModFile.Skill5_air_List[0]);
                                skillCustomizeOriginalFile.Skill6_air_List.Add(skillCustomizeModFile.Skill6_air_List[0]);
                                skillCustomizeOriginalFile.SkillAwa_air_List.Add(skillCustomizeModFile.SkillAwa_air_List[0]);
                                skillCustomizeOriginalFile.Skill1_CUC_List.Add(skillCustomizeModFile.Skill1_CUC_List[0]);
                                skillCustomizeOriginalFile.Skill2_CUC_List.Add(skillCustomizeModFile.Skill2_CUC_List[0]);
                                skillCustomizeOriginalFile.Skill3_CUC_List.Add(skillCustomizeModFile.Skill3_CUC_List[0]);
                                skillCustomizeOriginalFile.Skill4_CUC_List.Add(skillCustomizeModFile.Skill4_CUC_List[0]);
                                skillCustomizeOriginalFile.Skill5_CUC_List.Add(skillCustomizeModFile.Skill5_CUC_List[0]);
                                skillCustomizeOriginalFile.Skill6_CUC_List.Add(skillCustomizeModFile.Skill6_CUC_List[0]);
                                skillCustomizeOriginalFile.SkillAwa_CUC_List.Add(skillCustomizeModFile.SkillAwa_CUC_List[0]);
                                skillCustomizeOriginalFile.Skill1_CUCC_List.Add(skillCustomizeModFile.Skill1_CUCC_List[0]);
                                skillCustomizeOriginalFile.Skill2_CUCC_List.Add(skillCustomizeModFile.Skill2_CUCC_List[0]);
                                skillCustomizeOriginalFile.Skill3_CUCC_List.Add(skillCustomizeModFile.Skill3_CUCC_List[0]);
                                skillCustomizeOriginalFile.Skill4_CUCC_List.Add(skillCustomizeModFile.Skill4_CUCC_List[0]);
                                skillCustomizeOriginalFile.Skill5_CUCC_List.Add(skillCustomizeModFile.Skill5_CUCC_List[0]);
                                skillCustomizeOriginalFile.Skill6_CUCC_List.Add(skillCustomizeModFile.Skill6_CUCC_List[0]);
                                skillCustomizeOriginalFile.SkillAwa_CUCC_List.Add(skillCustomizeModFile.SkillAwa_CUCC_List[0]);
                                skillCustomizeOriginalFile.Skill1_Priority_List.Add(skillCustomizeModFile.Skill1_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill2_Priority_List.Add(skillCustomizeModFile.Skill2_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill3_Priority_List.Add(skillCustomizeModFile.Skill3_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill4_Priority_List.Add(skillCustomizeModFile.Skill4_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill5_Priority_List.Add(skillCustomizeModFile.Skill5_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill6_Priority_List.Add(skillCustomizeModFile.Skill6_Priority_List[0]);
                                skillCustomizeOriginalFile.SkillAwa_Priority_List.Add(skillCustomizeModFile.SkillAwa_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill1ex_Priority_List.Add(skillCustomizeModFile.Skill1ex_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill2ex_Priority_List.Add(skillCustomizeModFile.Skill2ex_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill3ex_Priority_List.Add(skillCustomizeModFile.Skill3ex_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill4ex_Priority_List.Add(skillCustomizeModFile.Skill4ex_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill5ex_Priority_List.Add(skillCustomizeModFile.Skill5ex_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill6ex_Priority_List.Add(skillCustomizeModFile.Skill6ex_Priority_List[0]);
                                skillCustomizeOriginalFile.SkillAwaex_Priority_List.Add(skillCustomizeModFile.SkillAwaex_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill1air_Priority_List.Add(skillCustomizeModFile.Skill1air_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill2air_Priority_List.Add(skillCustomizeModFile.Skill2air_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill3air_Priority_List.Add(skillCustomizeModFile.Skill3air_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill4air_Priority_List.Add(skillCustomizeModFile.Skill4air_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill5air_Priority_List.Add(skillCustomizeModFile.Skill5air_Priority_List[0]);
                                skillCustomizeOriginalFile.Skill6air_Priority_List.Add(skillCustomizeModFile.Skill6air_Priority_List[0]);
                                skillCustomizeOriginalFile.SkillAwaair_Priority_List.Add(skillCustomizeModFile.SkillAwaair_Priority_List[0]);
                                skillCustomizeOriginalFile.EntryCount++;
                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc\\WIN64")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc\\WIN64");
                            }
                            skillCustomizeOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\WIN64\\skillCustomizeParam.xfbin");
                        }
                        if (spskillCustomizeExist) {
                            Tool_SpSkillCustomizeParamEditor spSkillCustomizeModFile = new Tool_SpSkillCustomizeParamEditor();
                            Tool_SpSkillCustomizeParamEditor spSkillCustomizeOriginalFile = new Tool_SpSkillCustomizeParamEditor();
                            spSkillCustomizeModFile.OpenFile(spskillCustomizePath);
                            if (File.Exists(Main.spSkillCustomizePath))
                                spSkillCustomizeOriginalFile.OpenFile(Main.spSkillCustomizePath);
                            else {
                                spSkillCustomizeOriginalFile.OpenFile(originalspSkillCustomizeParamPath);
                            }
                            bool spSkillEntryExists = spSkillCustomizeOriginalFile.CharacodeList.Any(c => Main.b_byteArrayToInt(c) == CharacodeID);
                            if (ReplaceCharacterList[i] && spSkillEntryExists) {
                                for (int c = 0; c < spSkillCustomizeOriginalFile.EntryCount; c++) {
                                    if (Main.b_byteArrayToInt(spSkillCustomizeOriginalFile.CharacodeList[c]) == CharacodeID) {
                                        spSkillCustomizeOriginalFile.spl1_chUsageCountValueList[c] = spSkillCustomizeModFile.spl1_chUsageCountValueList[0];
                                        spSkillCustomizeOriginalFile.spl2_chUsageCountValueList[c] = spSkillCustomizeModFile.spl2_chUsageCountValueList[0];
                                        spSkillCustomizeOriginalFile.spl3_chUsageCountValueList[c] = spSkillCustomizeModFile.spl3_chUsageCountValueList[0];
                                        spSkillCustomizeOriginalFile.spl4_chUsageCountValueList[c] = spSkillCustomizeModFile.spl4_chUsageCountValueList[0];
                                        spSkillCustomizeOriginalFile.spl1_chUsageCountValueListFloat[c] = spSkillCustomizeModFile.spl1_chUsageCountValueListFloat[0];
                                        spSkillCustomizeOriginalFile.spl2_chUsageCountValueListFloat[c] = spSkillCustomizeModFile.spl2_chUsageCountValueListFloat[0];
                                        spSkillCustomizeOriginalFile.spl3_chUsageCountValueListFloat[c] = spSkillCustomizeModFile.spl3_chUsageCountValueListFloat[0];
                                        spSkillCustomizeOriginalFile.spl4_chUsageCountValueListFloat[c] = spSkillCustomizeModFile.spl4_chUsageCountValueListFloat[0];
                                        spSkillCustomizeOriginalFile.spl1_NameList[c] = spSkillCustomizeModFile.spl1_NameList[0];
                                        spSkillCustomizeOriginalFile.spl2_NameList[c] = spSkillCustomizeModFile.spl2_NameList[0];
                                        spSkillCustomizeOriginalFile.spl3_NameList[c] = spSkillCustomizeModFile.spl3_NameList[0];
                                        spSkillCustomizeOriginalFile.spl4_NameList[c] = spSkillCustomizeModFile.spl4_NameList[0];
                                        spSkillCustomizeOriginalFile.spl1_PriorList[c] = spSkillCustomizeModFile.spl1_PriorList[0];
                                        spSkillCustomizeOriginalFile.spl2_PriorList[c] = spSkillCustomizeModFile.spl2_PriorList[0];
                                        spSkillCustomizeOriginalFile.spl3_PriorList[c] = spSkillCustomizeModFile.spl3_PriorList[0];
                                        spSkillCustomizeOriginalFile.spl4_PriorList[c] = spSkillCustomizeModFile.spl4_PriorList[0];
                                        spSkillCustomizeOriginalFile.UnusedByteList[c] = (byte[])spSkillCustomizeModFile.UnusedByteList[0].Clone();
                                        spSkillCustomizeOriginalFile.DamageMultiplierList[c] = (float[])spSkillCustomizeModFile.DamageMultiplierList[0].Clone();
                                        spSkillCustomizeOriginalFile.TeamUltimateDamageList[c] = spSkillCustomizeModFile.TeamUltimateDamageList[0];
                                        spSkillCustomizeOriginalFile.UnknownFieldsList[c] = (byte[])spSkillCustomizeModFile.UnknownFieldsList[0].Clone();
                                    }
                                }
                            } else {
                                spSkillCustomizeOriginalFile.CharacodeList.Add(BitConverter.GetBytes(CharacodeID));
                                spSkillCustomizeOriginalFile.spl1_chUsageCountValueList.Add(spSkillCustomizeModFile.spl1_chUsageCountValueList[0]);
                                spSkillCustomizeOriginalFile.spl2_chUsageCountValueList.Add(spSkillCustomizeModFile.spl2_chUsageCountValueList[0]);
                                spSkillCustomizeOriginalFile.spl3_chUsageCountValueList.Add(spSkillCustomizeModFile.spl3_chUsageCountValueList[0]);
                                spSkillCustomizeOriginalFile.spl4_chUsageCountValueList.Add(spSkillCustomizeModFile.spl4_chUsageCountValueList[0]);
                                spSkillCustomizeOriginalFile.spl1_chUsageCountValueListFloat.Add(spSkillCustomizeModFile.spl1_chUsageCountValueListFloat[0]);
                                spSkillCustomizeOriginalFile.spl2_chUsageCountValueListFloat.Add(spSkillCustomizeModFile.spl2_chUsageCountValueListFloat[0]);
                                spSkillCustomizeOriginalFile.spl3_chUsageCountValueListFloat.Add(spSkillCustomizeModFile.spl3_chUsageCountValueListFloat[0]);
                                spSkillCustomizeOriginalFile.spl4_chUsageCountValueListFloat.Add(spSkillCustomizeModFile.spl4_chUsageCountValueListFloat[0]);
                                spSkillCustomizeOriginalFile.spl1_PriorList.Add(spSkillCustomizeModFile.spl1_PriorList[0]);
                                spSkillCustomizeOriginalFile.spl2_PriorList.Add(spSkillCustomizeModFile.spl2_PriorList[0]);
                                spSkillCustomizeOriginalFile.spl3_PriorList.Add(spSkillCustomizeModFile.spl3_PriorList[0]);
                                spSkillCustomizeOriginalFile.spl4_PriorList.Add(spSkillCustomizeModFile.spl4_PriorList[0]);
                                spSkillCustomizeOriginalFile.spl1_NameList.Add(spSkillCustomizeModFile.spl1_NameList[0]);
                                spSkillCustomizeOriginalFile.spl2_NameList.Add(spSkillCustomizeModFile.spl2_NameList[0]);
                                spSkillCustomizeOriginalFile.spl3_NameList.Add(spSkillCustomizeModFile.spl3_NameList[0]);
                                spSkillCustomizeOriginalFile.spl4_NameList.Add(spSkillCustomizeModFile.spl4_NameList[0]);
                                spSkillCustomizeOriginalFile.UnusedByteList.Add((byte[])spSkillCustomizeModFile.UnusedByteList[0].Clone());
                                spSkillCustomizeOriginalFile.DamageMultiplierList.Add((float[])spSkillCustomizeModFile.DamageMultiplierList[0].Clone());
                                spSkillCustomizeOriginalFile.TeamUltimateDamageList.Add(spSkillCustomizeModFile.TeamUltimateDamageList[0]);
                                spSkillCustomizeOriginalFile.UnknownFieldsList.Add((byte[])spSkillCustomizeModFile.UnknownFieldsList[0].Clone());
                                spSkillCustomizeOriginalFile.EntryCount++;
                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc\\WIN64")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc\\WIN64");
                            }
                            spSkillCustomizeOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\WIN64\\spSkillCustomizeParam.xfbin");
                        }
                        if (spTypeSupportParamExist) {
                            Tool_SpTypeSupportParamEditor spTypeSupportParamModFile = new Tool_SpTypeSupportParamEditor();
                            Tool_SpTypeSupportParamEditor spTypeSupportParamOriginalFile = new Tool_SpTypeSupportParamEditor();
                            spTypeSupportParamModFile.OpenFile(spTypeSupportParamPath);
                            if (File.Exists(Main.spTypeSupportParamPath))
                                spTypeSupportParamOriginalFile.OpenFile(Main.spTypeSupportParamPath);
                            else {
                                spTypeSupportParamOriginalFile.OpenFile(originalspTypeSupportParamPath);
                            }
                            // Copy the whole entry (every per-entry field the editor has), then set the ID.
                            int spTypeIndex = spTypeSupportParamOriginalFile.Characode_List.IndexOf(CharacodeID);
                            if (spTypeSupportParamModFile.EntryCount > 0) {
                                if (ReplaceCharacterList[i] && spTypeIndex >= 0) {
                                    EntryCopier.CopyEntry(spTypeSupportParamModFile, 0, spTypeSupportParamOriginalFile, spTypeIndex);
                                } else {
                                    spTypeIndex = EntryCopier.CopyEntry(spTypeSupportParamModFile, 0, spTypeSupportParamOriginalFile, -1);
                                }
                                spTypeSupportParamOriginalFile.Characode_List[spTypeIndex] = CharacodeID;
                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc\\WIN64")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc\\WIN64");
                            }
                            spTypeSupportParamOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\WIN64\\spTypeSupportParam.xfbin");
                        }
                        if (awakeAuraExist) {
                            Tool_AwakeAuraEditor awakeAuraModFile = new Tool_AwakeAuraEditor();
                            Tool_AwakeAuraEditor awakeAuraOriginalFile = new Tool_AwakeAuraEditor();
                            awakeAuraModFile.OpenFile(awakeAuraPath);
                            if (File.Exists(Main.awakeAuraPath))
                                awakeAuraOriginalFile.OpenFile(Main.awakeAuraPath);
                            else {
                                awakeAuraOriginalFile.OpenFile(originalawakeAuraPath);
                            }
                            for (int c = 0; c < awakeAuraOriginalFile.EntryCount; c++) {
                                if (awakeAuraOriginalFile.CharacodeList[c] == d.Name) {
                                    awakeAuraOriginalFile.RemoveEntry(c);
                                    c--;
                                }
                            }
                            for (int c = 0; c < awakeAuraModFile.EntryCount; c++) {
                                if (awakeAuraModFile.CharacodeList[c] == d.Name) {
                                    awakeAuraOriginalFile.AddEntryFrom(awakeAuraModFile, c);
                                }

                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc\\WIN64")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc\\WIN64");
                            }
                            awakeAuraOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\WIN64\\awakeAura.xfbin");
                        }
                        if (iconExist) {
                            Tool_PlayerIconEditor IconModFile = new Tool_PlayerIconEditor();
                            Tool_PlayerIconEditor IconOriginalFile = new Tool_PlayerIconEditor();
                            IconModFile.OpenFile(iconPath);
                            if (File.Exists(Main.iconPath))
                                IconOriginalFile.OpenFile(Main.iconPath);
                            else {
                                IconOriginalFile.OpenFile(originalIconPath);
                            }
                            for (int c = 0; c < IconOriginalFile.EntryCount; c++) {
                                if (Main.b_byteArrayToInt(IconOriginalFile.CharacodeList[c]) == CharacodeID) {
                                    IconOriginalFile.CharacodeList.RemoveAt(c);
                                    IconOriginalFile.CostumeList.RemoveAt(c);
                                    IconOriginalFile.IconList.RemoveAt(c);
                                    IconOriginalFile.AwaIconList.RemoveAt(c);
                                    IconOriginalFile.NameList.RemoveAt(c);
                                    IconOriginalFile.ExNinjutsuList.RemoveAt(c);
                                    IconOriginalFile.EntryCount--;
                                    c--;
                                }
                            }
                            for (int c = 0; c < IconModFile.EntryCount; c++) {
                                if (Main.b_byteArrayToInt(IconModFile.CharacodeList[c]) == OldCharacode) {
                                    IconOriginalFile.CharacodeList.Add(BitConverter.GetBytes(CharacodeID));
                                    IconOriginalFile.CostumeList.Add(IconModFile.CostumeList[c]);
                                    IconOriginalFile.IconList.Add(IconModFile.IconList[c]);
                                    IconOriginalFile.AwaIconList.Add(IconModFile.AwaIconList[c]);
                                    IconOriginalFile.NameList.Add(IconModFile.NameList[c]);
                                    IconOriginalFile.ExNinjutsuList.Add(IconModFile.ExNinjutsuList[c]);
                                    IconOriginalFile.EntryCount++;
                                }

                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc\\WIN64")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc\\WIN64");
                            }
                            IconOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\WIN64\\player_icon.xfbin");
                        }
                        if (appearanceAnmExist) {
                            Tool_AppearanceAnmEditor AppearanceModFile = new Tool_AppearanceAnmEditor();
                            Tool_AppearanceAnmEditor AppearanceOriginalFile = new Tool_AppearanceAnmEditor();
                            AppearanceModFile.OpenFile(appearanceAnmPath);
                            if (File.Exists(Main.appearanceAnmPath))
                                AppearanceOriginalFile.OpenFile(Main.appearanceAnmPath);
                            else {
                                AppearanceOriginalFile.OpenFile(originalappearanceAnmPath);
                            }
                            for (int c = 0; c < AppearanceOriginalFile.EntryCount; c++) {
                                if (Main.b_byteArrayToInt(AppearanceOriginalFile.CharacodeList[c]) == CharacodeID) {
                                    AppearanceOriginalFile.CharacodeList.RemoveAt(c);
                                    AppearanceOriginalFile.MeshList.RemoveAt(c);
                                    AppearanceOriginalFile.SlotList.RemoveAt(c);
                                    AppearanceOriginalFile.TypeSectionList.RemoveAt(c);
                                    AppearanceOriginalFile.EnableDisableList.RemoveAt(c);
                                    AppearanceOriginalFile.NormalStateList.RemoveAt(c);
                                    AppearanceOriginalFile.AwakeningStateList.RemoveAt(c);
                                    AppearanceOriginalFile.ReverseSectionList.RemoveAt(c);
                                    AppearanceOriginalFile.EnableDisableCutNCList.RemoveAt(c);
                                    AppearanceOriginalFile.EnableDisableUltList.RemoveAt(c);
                                    AppearanceOriginalFile.EnableDisableWinList.RemoveAt(c);
                                    AppearanceOriginalFile.EnableDisableArmorBreakList.RemoveAt(c);
                                    AppearanceOriginalFile.TimingAwakeList.RemoveAt(c);
                                    AppearanceOriginalFile.TransparenceList.RemoveAt(c);
                                    AppearanceOriginalFile.SpSkillIndexList.RemoveAt(c);
                                    AppearanceOriginalFile.PairSpSkillIndexList.RemoveAt(c);
                                    AppearanceOriginalFile.DisableEyeLightList.RemoveAt(c);
                                    AppearanceOriginalFile.OverrideBoneOpacityList.RemoveAt(c);
                                    AppearanceOriginalFile.BoneOpacityList.RemoveAt(c);
                                    AppearanceOriginalFile.Reserved04List.RemoveAt(c);
                                    AppearanceOriginalFile.EntryCount--;
                                    c--;
                                }
                            }
                            for (int c = 0; c < AppearanceModFile.EntryCount; c++) {
                                if (Main.b_byteArrayToInt(AppearanceModFile.CharacodeList[c]) == OldCharacode) {
                                    AppearanceOriginalFile.CharacodeList.Add(BitConverter.GetBytes(CharacodeID));
                                    AppearanceOriginalFile.MeshList.Add(AppearanceModFile.MeshList[c]);
                                    AppearanceOriginalFile.SlotList.Add(AppearanceModFile.SlotList[c]);
                                    AppearanceOriginalFile.TypeSectionList.Add(AppearanceModFile.TypeSectionList[c]);
                                    AppearanceOriginalFile.EnableDisableList.Add(AppearanceModFile.EnableDisableList[c]);
                                    AppearanceOriginalFile.NormalStateList.Add(AppearanceModFile.NormalStateList[c]);
                                    AppearanceOriginalFile.AwakeningStateList.Add(AppearanceModFile.AwakeningStateList[c]);
                                    AppearanceOriginalFile.ReverseSectionList.Add(AppearanceModFile.ReverseSectionList[c]);
                                    AppearanceOriginalFile.EnableDisableCutNCList.Add(AppearanceModFile.EnableDisableCutNCList[c]);
                                    AppearanceOriginalFile.EnableDisableUltList.Add(AppearanceModFile.EnableDisableUltList[c]);
                                    AppearanceOriginalFile.EnableDisableWinList.Add(AppearanceModFile.EnableDisableWinList[c]);
                                    AppearanceOriginalFile.EnableDisableArmorBreakList.Add(AppearanceModFile.EnableDisableArmorBreakList[c]);
                                    AppearanceOriginalFile.TimingAwakeList.Add(AppearanceModFile.TimingAwakeList[c]);
                                    AppearanceOriginalFile.TransparenceList.Add(AppearanceModFile.TransparenceList[c]);
                                    AppearanceOriginalFile.SpSkillIndexList.Add(AppearanceModFile.SpSkillIndexList[c]);
                                    AppearanceOriginalFile.PairSpSkillIndexList.Add(AppearanceModFile.PairSpSkillIndexList[c]);
                                    AppearanceOriginalFile.DisableEyeLightList.Add(AppearanceModFile.DisableEyeLightList[c]);
                                    AppearanceOriginalFile.OverrideBoneOpacityList.Add(AppearanceModFile.OverrideBoneOpacityList[c]);
                                    AppearanceOriginalFile.BoneOpacityList.Add(AppearanceModFile.BoneOpacityList[c]);
                                    AppearanceOriginalFile.Reserved04List.Add(AppearanceModFile.Reserved04List[c]);
                                    AppearanceOriginalFile.EntryCount++;
                                }

                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc\\WIN64")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc\\WIN64");
                            }
                            AppearanceOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\WIN64\\appearanceAnm.xfbin");
                        }
                        if (afterAttachObjectExist) {
                            Tool_AfterAttachObjectEditor afterAttachObjectModFile = new Tool_AfterAttachObjectEditor();
                            Tool_AfterAttachObjectEditor afterAttachObjectOriginalFile = new Tool_AfterAttachObjectEditor();
                            afterAttachObjectModFile.OpenFile(afterAttachObjectPath);
                            if (File.Exists(Main.afterAttachObjectPath))
                                afterAttachObjectOriginalFile.OpenFile(Main.afterAttachObjectPath);
                            else {
                                afterAttachObjectOriginalFile.OpenFile(originalafterAttachObjectPath);
                            }
                            for (int c = 0; c < afterAttachObjectOriginalFile.EntryCount; c++) {
                                if (afterAttachObjectOriginalFile.characode1List[c] == d.Name) {
                                    afterAttachObjectOriginalFile.characode1List.RemoveAt(c);
                                    afterAttachObjectOriginalFile.characode2List.RemoveAt(c);
                                    afterAttachObjectOriginalFile.pathList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.meshList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.bone1List.RemoveAt(c);
                                    afterAttachObjectOriginalFile.bone2List.RemoveAt(c);
                                    afterAttachObjectOriginalFile.value1List.RemoveAt(c);
                                    afterAttachObjectOriginalFile.value2List.RemoveAt(c);
                                    afterAttachObjectOriginalFile.value3List.RemoveAt(c);
                                    afterAttachObjectOriginalFile.materialOverrideList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.recordBytesList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.XPosList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.YPosList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.ZPosList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.XRotList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.YRotList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.ZRotList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.XScaleList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.YScaleList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.ZScaleList.RemoveAt(c);
                                    afterAttachObjectOriginalFile.EntryCount--;
                                    c--;
                                }
                            }
                            for (int c = 0; c < afterAttachObjectModFile.EntryCount; c++) {
                                if (afterAttachObjectModFile.characode1List[c] == d.Name) {
                                    afterAttachObjectOriginalFile.characode1List.Add(afterAttachObjectModFile.characode1List[c]);
                                    afterAttachObjectOriginalFile.characode2List.Add(afterAttachObjectModFile.characode2List[c]);
                                    afterAttachObjectOriginalFile.pathList.Add(afterAttachObjectModFile.pathList[c]);
                                    afterAttachObjectOriginalFile.meshList.Add(afterAttachObjectModFile.meshList[c]);
                                    afterAttachObjectOriginalFile.bone1List.Add(afterAttachObjectModFile.bone1List[c]);
                                    afterAttachObjectOriginalFile.bone2List.Add(afterAttachObjectModFile.bone2List[c]);
                                    afterAttachObjectOriginalFile.value1List.Add(afterAttachObjectModFile.value1List[c]);
                                    afterAttachObjectOriginalFile.value2List.Add(afterAttachObjectModFile.value2List[c]);
                                    afterAttachObjectOriginalFile.value3List.Add(afterAttachObjectModFile.value3List[c]);
                                    afterAttachObjectOriginalFile.materialOverrideList.Add(afterAttachObjectModFile.materialOverrideList[c]);
                                    afterAttachObjectOriginalFile.recordBytesList.Add((byte[])afterAttachObjectModFile.recordBytesList[c].Clone());
                                    afterAttachObjectOriginalFile.XPosList.Add(afterAttachObjectModFile.XPosList[c]);
                                    afterAttachObjectOriginalFile.YPosList.Add(afterAttachObjectModFile.YPosList[c]);
                                    afterAttachObjectOriginalFile.ZPosList.Add(afterAttachObjectModFile.ZPosList[c]);
                                    afterAttachObjectOriginalFile.XRotList.Add(afterAttachObjectModFile.XRotList[c]);
                                    afterAttachObjectOriginalFile.YRotList.Add(afterAttachObjectModFile.YRotList[c]);
                                    afterAttachObjectOriginalFile.ZRotList.Add(afterAttachObjectModFile.ZRotList[c]);
                                    afterAttachObjectOriginalFile.XScaleList.Add(afterAttachObjectModFile.XScaleList[c]);
                                    afterAttachObjectOriginalFile.YScaleList.Add(afterAttachObjectModFile.YScaleList[c]);
                                    afterAttachObjectOriginalFile.ZScaleList.Add(afterAttachObjectModFile.ZScaleList[c]);
                                    afterAttachObjectOriginalFile.EntryCount++;
                                }

                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc\\WIN64")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc\\WIN64");
                            }
                            afterAttachObjectOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\WIN64\\afterAttachObject.xfbin");
                        }
                        if (cmnparamExist) {
                            Tool_CmnparamEditor cmnparamModFile = new Tool_CmnparamEditor();
                            Tool_CmnparamEditor cmnparamOriginalFile = new Tool_CmnparamEditor();
                            cmnparamModFile.OpenFile(cmnparamPath);
                            if (File.Exists(Main.cmnparamPath))
                                cmnparamOriginalFile.OpenFile(Main.cmnparamPath);
                            else {
                                cmnparamOriginalFile.OpenFile(originalcmnparamPath);
                            }
                            if (cmnparamModFile.EntryCount_Player > 0) {
                                int cmnIndex = cmnparamOriginalFile.Player_Characode_List.IndexOf(d.Name);
                                EntryCopier.CopyEntry(cmnparamModFile, 0, cmnparamOriginalFile, cmnIndex, "EntryCount_Player", "Player_");
                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\sound")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\sound");
                            }
                            cmnparamOriginalFile.SaveFileAs(Main.datawin32Path + "\\sound\\cmnparam.xfbin");
                        }                             
                        if (prmExist && damageeffExist) {
                            Tool_DamageeffEditor damageeffOriginalFile = new Tool_DamageeffEditor();
                            Tool_DamageeffEditor damageeffModFile = new Tool_DamageeffEditor();
                            damageeffModFile.OpenFile(damageeffPath);
                            if (File.Exists(Main.damageeffPath))
                                damageeffOriginalFile.OpenFile(Main.damageeffPath);
                            else {
                                damageeffOriginalFile.OpenFile(originaldamageeffPath);
                            }
                            List<int> OldEffectIds = new List<int>();
                            List<int> NewEffectIds = new List<int>();

                            if (effectprmExist) {
                                Tool_EffectprmEditor effectprmOriginalFile = new Tool_EffectprmEditor();
                                Tool_EffectprmEditor effectprmModFile = new Tool_EffectprmEditor();
                                effectprmModFile.OpenFile(effectprmPath);
                                if (File.Exists(Main.effectprmPath))
                                    effectprmOriginalFile.OpenFile(Main.effectprmPath);
                                else {
                                    effectprmOriginalFile.OpenFile(originaleffectprmPath);
                                }

                                for (int j = 0; j < effectprmModFile.EntryCount; j++) {
                                    OldEffectIds.Add(effectprmModFile.EffectPrmID_List[j]);
                                    NewEffectIds.Add(effectprmOriginalFile.EffectPrmID_List.Max() + 1);
                                    effectprmModFile.EffectPrmID_List[j] = effectprmOriginalFile.EffectPrmID_List.Max() + 1;
                                    //NewEffectIds.Add(effectprmOriginalFile.EffectPrmID_List.Max() + 1 + j);
                                    //effectprmModFile.EffectPrmID_List[j] = effectprmOriginalFile.EffectPrmID_List.Max() + 1 + j;
                                    effectprmOriginalFile.EffectPrmID_List.Add(effectprmModFile.EffectPrmID_List[j]);
                                    effectprmOriginalFile.EffectPrmPath_List.Add(effectprmModFile.EffectPrmPath_List[j]);
                                    effectprmOriginalFile.EffectPrmAnm_List.Add(effectprmModFile.EffectPrmAnm_List[j]);
                                    effectprmOriginalFile.EffectPrmType_List.Add(effectprmModFile.EffectPrmType_List[j]);
                                    effectprmOriginalFile.EntryCount++;
                                }
                                if (!Directory.Exists(Main.datawin32Path + "\\spc")) {
                                    Directory.CreateDirectory(Main.datawin32Path + "\\spc");
                                }
                                effectprmOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\effectprm.bin.xfbin");
                            }

                            List<int> OldHitIds = new List<int>();
                            List<int> NewHitIds = new List<int>();
                            for (int c = 0; c < damageeffModFile.EntryCount; c++) {
                                for (int f = 0; f < OldEffectIds.Count; f++) {
                                    if (damageeffModFile.EffectPrmId_List[c] == OldEffectIds[f])
                                        damageeffModFile.EffectPrmId_List[c] = NewEffectIds[f];
                                }


                            }
                            // Assign every new hit ID first, so an Extra Hit ID can be remapped
                            // even when it points at a mod entry that comes later in the file.
                            int nextHitId = damageeffOriginalFile.HitId_List.Count > 0 ? damageeffOriginalFile.HitId_List.Max() + 1 : 0;
                            for (int c = 0; c < damageeffModFile.EntryCount; c++) {
                                OldHitIds.Add(damageeffModFile.HitId_List[c]);
                                NewHitIds.Add(nextHitId++);
                            }
                            for (int c = 0; c < damageeffModFile.EntryCount; c++) {
                                damageeffOriginalFile.HitId_List.Add(NewHitIds[c]);
                                // An Extra Hit ID that names one of the mod's own hits follows that hit to its new ID;
                                // any other value (stock hit IDs, 0) is kept. Either way exactly one value is added,
                                // so the parallel lists stay aligned.
                                int extraHitId = damageeffModFile.ExtraHitId_List[c];
                                int remapIndex = OldHitIds.IndexOf(extraHitId);
                                if (remapIndex >= 0) {
                                    extraHitId = NewHitIds[remapIndex];
                                    damageeffModFile.ExtraHitId_List[c] = extraHitId;
                                }
                                damageeffOriginalFile.ExtraHitId_List.Add(extraHitId);
                                damageeffOriginalFile.ExtraSoundId_List.Add(damageeffModFile.ExtraSoundId_List[c]);
                                damageeffOriginalFile.EffectPrmId_List.Add(damageeffModFile.EffectPrmId_List[c]);
                                damageeffOriginalFile.SoundId_List.Add(damageeffModFile.SoundId_List[c]);
                                damageeffOriginalFile.Unknown1_List.Add(damageeffModFile.Unknown1_List[c]);
                                damageeffOriginalFile.Unknown2_List.Add(damageeffModFile.Unknown2_List[c]);
                                damageeffOriginalFile.ExtraEffectPrmId_List.Add(damageeffModFile.ExtraEffectPrmId_List[c]);
                                damageeffOriginalFile.ExtraSoundTableId_List.Add(damageeffModFile.ExtraSoundTableId_List[c]);
                                damageeffOriginalFile.EntryCount++;
                            }

                            Tool_MovesetCoder PrmFile = new Tool_MovesetCoder();
                            PrmFile.OpenFile(prmPath);
                            for (int k1 = 0; k1 < PrmFile.movementList.Count; k1++) {
                                for (int k2 = 0; k2 < PrmFile.movementList[k1].Count; k2++) {
                                    for (int k3 = 0; k3 < PrmFile.movementList[k1][k2].Count; k3++) {
                                        if (PrmFile.movementList[k1][k2][k3].Length > 0x40) {
                                            int selectedhit = Main.b_ReadIntFromTwoBytes(PrmFile.movementList[k1][k2][k3], 0x82);
                                            for (int g = 0; g < OldHitIds.Count; g++) {
                                                if (OldHitIds[g] == selectedhit) {
                                                    PrmFile.movementList[k1][k2][k3][0x82] = BitConverter.GetBytes(NewHitIds[g])[0];
                                                    PrmFile.movementList[k1][k2][k3][0x83] = BitConverter.GetBytes(NewHitIds[g])[1];
                                                }

                                            }

                                        }
                                    }
                                }
                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc");
                            }
                            damageeffOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\damageeff.bin.xfbin");
                            string prmTarget = Path.Combine(Main.datawin32Path, Tool_ExportCharacter.RelativeTo(packageData, prmPath));
                            Directory.CreateDirectory(Path.GetDirectoryName(prmTarget));
                            PrmFile.SaveFileAs(prmTarget);
                        }
                        if (damageprmExist) {
                            Tool_DamageprmEditor damageprmModFile = new Tool_DamageprmEditor();
                            Tool_DamageprmEditor damageprmOriginalFile = new Tool_DamageprmEditor();
                            damageprmModFile.OpenFile(damageprmPath);
                            if (File.Exists(Main.damageprmPath))
                                damageprmOriginalFile.OpenFile(Main.damageprmPath);
                            else {
                                damageprmOriginalFile.OpenFile(originaldamageprmPath);
                            }
                            // Sections that share a name (exported with "duplicate sections") are matched
                            // in order: the n-th one in the package replaces the n-th one in the game's file.
                            Dictionary<string, int> seenNames = new Dictionary<string, int>();
                            for (int c = 0; c<damageprmModFile.EntryCount; c++) {
                                string name = damageprmModFile.DamagePrm_NameID_List[c];
                                int occurrence;
                                seenNames.TryGetValue(name, out occurrence);
                                seenNames[name] = occurrence + 1;
                                int target = -1;
                                for (int k = 0, n = 0; k < damageprmOriginalFile.DamagePrm_NameID_List.Count; k++) {
                                    if (damageprmOriginalFile.DamagePrm_NameID_List[k] == name && n++ == occurrence) {
                                        target = k;
                                        break;
                                    }
                                }
                                if (target == -1) {
                                    damageprmOriginalFile.DamagePrm_NameID_List.Add(damageprmModFile.DamagePrm_NameID_List[c]);
                                    damageprmOriginalFile.DamagePrm_Values_List.Add(damageprmModFile.DamagePrm_Values_List[c]);
                                    damageprmOriginalFile.EntryCount++;
                                }
                                else {
                                    if (BitConverter.ToString(damageprmOriginalFile.DamagePrm_Values_List[target]) != BitConverter.ToString(damageprmModFile.DamagePrm_Values_List[c])) {
                                        damageprmOriginalFile.DamagePrm_Values_List[target] = damageprmModFile.DamagePrm_Values_List[c];
                                    }
                                }
                            }
                            if (!Directory.Exists(Main.datawin32Path + "\\spc")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\spc");
                            }
                            damageprmOriginalFile.SaveFileAs(Main.datawin32Path + "\\spc\\damageprm.bin.xfbin");
                        }
                        if (messageExistList.Contains(true)) {
                            Tool_MessageInfoEditor MessageModFile = new Tool_MessageInfoEditor();
                            Tool_MessageInfoEditor MessageOriginalFile = new Tool_MessageInfoEditor();
                            MessageModFile.OpenFilesStart(messagePathList.Remove(messagePathList.IndexOf("\\WIN64"), messagePathList.Length - messagePathList.IndexOf("\\WIN64")));
                            if (File.Exists(Main.messageInfoPath))
                                MessageOriginalFile.OpenFilesStart(Main.messageInfoPath);
                            else {
                                MessageOriginalFile.OpenFilesStart(originalMessagePath);
                            }
                            for (int l =0; l<Program.LANG.Length;l++) {
                                for (int c=0; c<MessageModFile.CRC32CodesList[l].Count; c++) {
                                    MessageOriginalFile.CRC32CodesList[l].Add(MessageModFile.CRC32CodesList[l][c]);
                                    MessageOriginalFile.MainTextsList[l].Add(MessageModFile.MainTextsList[l][c]);
                                    MessageOriginalFile.ExtraTextsList[l].Add(MessageModFile.ExtraTextsList[l][c]);
                                    MessageOriginalFile.ACBFilesList[l].Add(MessageModFile.ACBFilesList[l][c]);
                                    MessageOriginalFile.CueIDsList[l].Add(MessageModFile.CueIDsList[l][c]);
                                    MessageOriginalFile.VoiceOnlysList[l].Add(MessageModFile.VoiceOnlysList[l][c]);
                                    MessageOriginalFile.EntryCounts[l]++;
                                }
                                // Text copy settings are keyed by message ID, so they carry over as they are.
                                foreach (var source in MessageModFile.TextSourcesList[l])
                                    MessageOriginalFile.TextSourcesList[l][source.Key] = source.Value;
                                if (!Directory.Exists(Main.datawin32Path + "\\message\\WIN64\\"+Program.LANG[l])) {
                                    Directory.CreateDirectory(Main.datawin32Path + "\\message\\WIN64\\" + Program.LANG[l]);
                                }
                            }
                            MessageOriginalFile.SaveFilesAs(Main.datawin32Path + "\\message");
                        }
                        if (btlcmnExist) {
                            Misc.Tool_nus3bankEditor_v2 BtlcmnModFile = new Misc.Tool_nus3bankEditor_v2();
                            Misc.Tool_nus3bankEditor_v2 BtlcmnOriginalFile = new Misc.Tool_nus3bankEditor_v2();
                            BtlcmnModFile.OpenFile(btlcmnPath);
                            if (File.Exists(Main.datawin32Path + "\\sound\\PC\\btlcmn.xfbin"))
                                BtlcmnOriginalFile.OpenFile(Main.datawin32Path + "\\sound\\PC\\btlcmn.xfbin");
                            else {
                                BtlcmnOriginalFile.OpenFile(originalBtlcmnPath);
                            }
                            for (int z = 0; z< BtlcmnModFile.TONE_SoundName_List.Count; z++) {
                                if (!BtlcmnOriginalFile.TONE_SoundName_List.Contains(BtlcmnModFile.TONE_SoundName_List[z])) {
                                    BtlcmnOriginalFile.TONE_SectionType_List.Add(BtlcmnModFile.TONE_SectionType_List[z]);
                                    BtlcmnOriginalFile.TONE_SectionTypeValues_List.Add(BtlcmnModFile.TONE_SectionTypeValues_List[z]);
                                    BtlcmnOriginalFile.TONE_SoundName_List.Add(BtlcmnModFile.TONE_SoundName_List[z]);
                                    BtlcmnOriginalFile.TONE_SoundPos_List.Add(BtlcmnModFile.TONE_SoundPos_List[z]);
                                    BtlcmnOriginalFile.TONE_SoundSize_List.Add(BtlcmnModFile.TONE_SoundSize_List[z]);
                                    BtlcmnOriginalFile.TONE_MainVolume_List.Add(BtlcmnModFile.TONE_MainVolume_List[z]);
                                    BtlcmnOriginalFile.TONE_SoundSettings_List.Add(BtlcmnModFile.TONE_SoundSettings_List[z]);
                                    BtlcmnOriginalFile.TONE_SoundData_List.Add(BtlcmnModFile.TONE_SoundData_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerType_List.Add(BtlcmnModFile.TONE_RandomizerType_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerLength_List.Add(BtlcmnModFile.TONE_RandomizerLength_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerUnk1_List.Add(BtlcmnModFile.TONE_RandomizerUnk1_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerSectionCount_List.Add(BtlcmnModFile.TONE_RandomizerSectionCount_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerOneSection_ID_List.Add(BtlcmnModFile.TONE_RandomizerOneSection_ID_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerOneSection_unk_List.Add(BtlcmnModFile.TONE_RandomizerOneSection_unk_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerOneSection_PlayChance_List.Add(BtlcmnModFile.TONE_RandomizerOneSection_PlayChance_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerOneSection_SoundID_List.Add(BtlcmnModFile.TONE_RandomizerOneSection_SoundID_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerUnk2_List.Add(BtlcmnModFile.TONE_RandomizerUnk2_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerUnk3_List.Add(BtlcmnModFile.TONE_RandomizerUnk3_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerUnk4_List.Add(BtlcmnModFile.TONE_RandomizerUnk4_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerUnk5_List.Add(BtlcmnModFile.TONE_RandomizerUnk5_List[z]);
                                    BtlcmnOriginalFile.TONE_RandomizerUnk6_List.Add(BtlcmnModFile.TONE_RandomizerUnk6_List[z]);
                                    BtlcmnOriginalFile.TONE_OverlaySound_List.Add(BtlcmnModFile.TONE_OverlaySound_List[z]);

                                }
                            }
                            
                            if (!Directory.Exists(Main.datawin32Path + "\\sound\\PC\\")) {
                                Directory.CreateDirectory(Main.datawin32Path + "\\sound\\PC\\");
                            }
                            BtlcmnOriginalFile.SaveFileAs(Main.datawin32Path + "\\sound\\PC\\btlcmn.xfbin");
                            byte[] separamBytes = File.ReadAllBytes(originalseparamPath);
                            byte[] fileStart = new byte[0];
                            fileStart = Main.b_AddBytes(fileStart, separamBytes, 0, 0, 0xE2A);
                            fileStart = Main.b_AddBytes(fileStart,BitConverter.GetBytes((BtlcmnOriginalFile.TONE_SoundName_List.Count*0x20+6)),1);
                            fileStart = Main.b_AddBytes(fileStart, new byte[8] { 0x00, 0x00, 0x00, 0x01, 0x00, 0x79, 0x00, 0x00 });
                            fileStart = Main.b_AddBytes(fileStart, BitConverter.GetBytes((BtlcmnOriginalFile.TONE_SoundName_List.Count * 0x20 + 2)),1);
                            fileStart = Main.b_AddBytes(fileStart, BitConverter.GetBytes(BtlcmnOriginalFile.TONE_SoundName_List.Count),0,0,2);
                            for (int z = 0; z< BtlcmnOriginalFile.TONE_SoundName_List.Count; z++) {
                                byte[] section = new byte[0x20];
                                string name = BtlcmnOriginalFile.TONE_SoundName_List[z];
                                if (name.Length > 31)
                                    name = name.Substring(0, 31);
                                section = Main.b_ReplaceBytes(section, Encoding.ASCII.GetBytes(name), 0);
                                fileStart = Main.b_AddBytes(fileStart, section);
                            }
                            fileStart = Main.b_AddBytes(fileStart, separamBytes, 0, 0x815C, 0x815C+0x5DB2);
                            File.WriteAllBytes(Main.datawin32Path + "\\sound\\separam.xfbin", fileStart);
                        }
                        results.Add(d.Name + ": imported as " + (ReplaceCharacterList[i] ? "a replacement" : "new characode " + CharacodeID) + rosterNote + ", " + copiedFiles + " files copied");

                    } else {
                        results.Add(d.Name + ": no characode.txt, skipped");
                    }
                    } catch (Exception ex) {
                        results.Add(Path.GetFileName(CharacterPathList[i]) + ": failed - " + ex.Message);
                    }
                }
            }
            // Saving creates .backup copies; remove only the ones this import made.
            foreach (string backup in ListBackupFiles(Main.datawin32Path)) {
                if (!backupsBefore.Contains(backup)) {
                    try { File.Delete(backup); } catch { }
                }
            }
            Cursor = Cursors.Default;
            MessageBox.Show("Finished importing.\n\n" + string.Join("\n", results), "Import Character");
        }

        private void Tool_ImportCharacter_FormClosed(object sender, FormClosedEventArgs e) {
            Main.LoadConfig();
        }

        private void Tool_ImportCharacter_Load(object sender, EventArgs e) {

        }

        private void modCrashingInGameToolStripMenuItem_Click(object sender, EventArgs e) {
            MessageBox.Show("Make sure you installed ModdingAPI. Without that, characters w/o replace will not work");
        }

        private void howToImportVIDEOTUTORIALToolStripMenuItem_Click(object sender, EventArgs e) {
            System.Diagnostics.Process.Start("https://www.youtube.com/watch?v=SePl4PCTLbs");
        }
    }
}
