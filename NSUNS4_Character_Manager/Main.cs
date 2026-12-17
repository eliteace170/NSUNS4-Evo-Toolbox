using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using NSUNS4_Character_Manager.Tools;
using System.Globalization;
using System.Text;

namespace NSUNS4_Character_Manager
{
    public class Main : Form
    {
        private IContainer components = null;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem optionsToolStripMenuItem;
        private ToolStripMenuItem setDefaultPathsToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private Button button8;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem addCostumeToolStripMenuItem;
        private ToolStripMenuItem addNewCharacterToolStripMenuItem;
        PrivateFontCollection pfc = new PrivateFontCollection();
        public static string ConfigPath = AppDomain.CurrentDomain.BaseDirectory + "\\config.txt";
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
        public static string unlockEvoItemParamPath = "[null]";
        public static string itemInfoPath = "[null]";
        public static string finalSpSkillCutInPath = "[null]";
        public static string costumeBreakParamPath = "[null]";
        public static string commandListParamPath = "[null]";
        public static string cpuParamPath = "[null]";
        public static string evoCustomParamPath = "[null]";
        public static string privateCameraPath = "[null]";
        public static string pairSpSkillCombinationParamPath = "[null]";
        public static string ccAdjustParamPath = "[null]";
        public static string costumeBreakColorParamPath = "[null]";
        public static string meDecalParamPath = "[null]";
        public static string hugeAwakeComboCameraParamPath = "[null]";
        public static string supportActionParamPath = "[null]";
        public static string situationVoicePath = "[null]";
        public static string selectStagePath = "[null]";
        public static string survivalParamPath = "[null]";
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button15;
        private Button button16;
        private Button button18;
        private Button button20;
        private Button button21;
        private Button button19;
        private Button button14;
        private Button button17;
        private Button button22;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabControl tabControl2;
        private TabPage tabPage3;
        private TabPage evoSpecificParamsTabPage;
        private TabPage tabPage4;
        private TabPage tabPage8;
        private TabPage tabPage9;
        private TabPage tabPage6;
        private Button button24;
        private Button button23;
        private LinkLabel linkLabel1;
        private LinkLabel linkLabel2;
        private ToolStripMenuItem infoToolStripMenuItem;
        private ToolStripMenuItem addingCharacterWoReplacingToolStripMenuItem;
        private Button button25;
        private Button button26;
        private Button button28;
        private Button button27;
        private Button button29;
        private Label label1;
        private LinkLabel linkLabel3;
        private LinkLabel linkLabel4;
        private Label label2;
        private LinkLabel linkLabel5;
        private LinkLabel linkLabel6;
        private LinkLabel linkLabel7;
        private LinkLabel linkLabel8;
        private LinkLabel linkLabel9;
        private LinkLabel linkLabel10;
        private LinkLabel linkLabel12;
        private Button button30;
        private Button button31;
        private Button evoCustomParamButton;
        private Button privateCameraButton;
        private Button playerDoubleEffectButton;
        private Button playerDecalSettingsButton;
        private Button damagePrmButton;
        private Button pairSpSkillCombinationButton;
        private Button ccAdjustParamButton;
        private Button costumeBreakColorButton;
        private Button meDecalParamButton;
        private Button hugeAwakeCameraButton;
        private Button supportActionButton;
        private Button situationVoiceButton;
        private Button anmOffsetButton;
        private Button selectStageButton;
        private Button survivalParamButton;
        private Button button32;
        private Button button33;
        private Button button34;
        private Button button35;
        private Button button36;
        private Button button37;
        private Button button38;
        private Button button39;
        private Button button40;
        private Button button41;
        public byte[] PRMEditorCopiedSection;
        public byte[] TheValue
        {
            get { return PRMEditorCopiedSection; }
            set { }
        }

        public Main()
        {
            InitializeComponent();

            if (File.Exists(ConfigPath) == false)
            {
                CreateConfig();
            }
            else
            {
                LoadConfig();
            }
        }

        void CreateConfig()
        {
            List<string> cfg = new List<string>();
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]");
            cfg.Add("[null]"); // EvoCustomParam (index 30).
            cfg.Add("[null]"); // privateCamera (index 31).
            File.WriteAllLines(ConfigPath, cfg.ToArray());
            MessageBox.Show("Config file created.");
        }

        void SaveConfig()
        {
            List<string> cfg = new List<string>();
            cfg.Add(datawin32Path);
            cfg.Add(chaPath);
            cfg.Add(dppPath);
            cfg.Add(pspPath);
            cfg.Add(unlPath);
            cfg.Add(cspPath);
            cfg.Add(iconPath);
            cfg.Add(awakeAuraPath);
            cfg.Add(ougiFinishPath);
            cfg.Add(skillCustomizePath);
            cfg.Add(spSkillCustomizePath);
            cfg.Add(afterAttachObjectPath);
            cfg.Add(appearanceAnmPath);
            cfg.Add(stageInfoPath);
            cfg.Add(battleParamPath);
            cfg.Add(episodeParamPath);
            cfg.Add(episodeMovieParamPath);
            cfg.Add(messageInfoPath);
            cfg.Add(cmnparamPath);
            cfg.Add(effectprmPath);
            cfg.Add(damageeffPath);
            cfg.Add(conditionprmPath);
            cfg.Add(damageprmPath);
            cfg.Add(spTypeSupportParamPath);
            cfg.Add(unlockEvoItemParamPath);
            cfg.Add(itemInfoPath);
            cfg.Add(finalSpSkillCutInPath);
            cfg.Add(costumeBreakParamPath);
            cfg.Add(commandListParamPath);
            cfg.Add(cpuParamPath);
            cfg.Add(evoCustomParamPath);
            cfg.Add(privateCameraPath);
            cfg.Add(pairSpSkillCombinationParamPath);
            cfg.Add(ccAdjustParamPath);
            cfg.Add(costumeBreakColorParamPath);
            cfg.Add(meDecalParamPath);
            cfg.Add(hugeAwakeComboCameraParamPath);
            cfg.Add(supportActionParamPath);
            cfg.Add(situationVoicePath);
            cfg.Add(selectStagePath);
            cfg.Add(survivalParamPath);
            File.WriteAllLines(ConfigPath, cfg.ToArray());
            MessageBox.Show("Config file saved.");
        }

        public static void LoadConfig()
        {
            string[] cfg = File.ReadAllLines(ConfigPath);
            if (cfg.Length > 0) datawin32Path = cfg[0];
            if (cfg.Length > 1) chaPath = cfg[1];
            if (cfg.Length > 2) dppPath = cfg[2];
            if (cfg.Length > 3) pspPath = cfg[3];
            if (cfg.Length > 4) unlPath = cfg[4];
            if (cfg.Length > 5) cspPath = cfg[5];
            if (cfg.Length > 6) iconPath = cfg[6];
            if (cfg.Length > 7) awakeAuraPath = cfg[7];
            if (cfg.Length > 8) ougiFinishPath = cfg[8];
            if (cfg.Length > 9) skillCustomizePath = cfg[9];
            if (cfg.Length > 10) spSkillCustomizePath = cfg[10];
            if (cfg.Length > 11) afterAttachObjectPath = cfg[11];
            if (cfg.Length > 12) appearanceAnmPath = cfg[12];
            if (cfg.Length > 13) stageInfoPath = cfg[13];
            if (cfg.Length > 14) battleParamPath = cfg[14];
            if (cfg.Length > 15) episodeParamPath = cfg[15];
            if (cfg.Length > 16) episodeMovieParamPath = cfg[16];
            if (cfg.Length > 17) messageInfoPath = cfg[17];
            if (cfg.Length > 18) cmnparamPath = cfg[18];
            if (cfg.Length > 19) effectprmPath = cfg[19];
            if (cfg.Length > 20) damageeffPath = cfg[20];
            if (cfg.Length > 21) conditionprmPath = cfg[21];
            if (cfg.Length > 22) damageprmPath = cfg[22];
            if (cfg.Length > 23) spTypeSupportParamPath = cfg[23];
            if (cfg.Length > 24) unlockEvoItemParamPath = cfg[24];
            if (cfg.Length > 25) itemInfoPath = cfg[25];
            if (cfg.Length > 26) finalSpSkillCutInPath = cfg[26];
            if (cfg.Length > 27) costumeBreakParamPath = cfg[27];
            if (cfg.Length > 28) commandListParamPath = cfg[28];
            if (cfg.Length > 29) cpuParamPath = cfg[29];
            evoCustomParamPath = cfg.Length > 30 ? cfg[30] : "[null]";
            privateCameraPath = cfg.Length > 31 ? cfg[31] : "[null]";
            pairSpSkillCombinationParamPath = cfg.Length > 32 ? cfg[32] : "[null]";
            ccAdjustParamPath = cfg.Length > 33 ? cfg[33] : "[null]";
            costumeBreakColorParamPath = cfg.Length > 34 ? cfg[34] : "[null]";
            meDecalParamPath = cfg.Length > 35 ? cfg[35] : "[null]";
            hugeAwakeComboCameraParamPath = cfg.Length > 36 ? cfg[36] : "[null]";
            supportActionParamPath = cfg.Length > 37 ? cfg[37] : "[null]";
            situationVoicePath = cfg.Length > 38 ? cfg[38] : "[null]";
            selectStagePath = cfg.Length > 39 ? cfg[39] : "[null]";
            survivalParamPath = cfg.Length > 40 ? cfg[40] : "[null]";
            BackfillDefaultPaths();
            //MessageBox.Show("Loaded paths.");
        }

        private static void BackfillDefaultPaths()
        {
            if (string.IsNullOrWhiteSpace(datawin32Path) || datawin32Path == "[null]" || !Directory.Exists(datawin32Path))
                return;

            if (!File.Exists(itemInfoPath))
                itemInfoPath = ResolveDataWin32File("ItemInfo.bin.xfbin",
                    "duel\\WIN64\\ItemInfo.bin.xfbin",
                    "spc\\WIN64\\ItemInfo.bin.xfbin");

            if (!File.Exists(finalSpSkillCutInPath))
                finalSpSkillCutInPath = ResolveDataWin32File("finalSpSkillCutIn.bin.xfbin",
                    "spc\\WIN64\\finalSpSkillCutIn.bin.xfbin",
                    "spc\\WIN64\\x64\\finalSpSkillCutIn.bin.xfbin");

            if (!File.Exists(costumeBreakParamPath))
                costumeBreakParamPath = ResolveDataWin32File("costumeBreakParam.xfbin",
                    "spc\\WIN64\\costumeBreakParam.xfbin",
                    "spc\\WIN64\\x64\\costumeBreakParam.xfbin");

            if (!File.Exists(commandListParamPath))
                commandListParamPath = ResolveDataWin32File("commandListParam.bin.xfbin",
                    "duel\\WIN64\\commandListParam.bin.xfbin");

            if (!File.Exists(cpuParamPath))
                cpuParamPath = ResolveDataWin32File("cpuparam.xfbin",
                    "duel\\WIN64\\cpuparam.xfbin");
            if (!File.Exists(evoCustomParamPath))
                evoCustomParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "EvoCustomParam.xfbin");
            if (!File.Exists(privateCameraPath))
                privateCameraPath = Path.Combine(datawin32Path, "spc", "privateCamera.bin.xfbin");
            if (!File.Exists(pairSpSkillCombinationParamPath))
                pairSpSkillCombinationParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "pairSpSkillCombinationParam.xfbin");
            if (!File.Exists(ccAdjustParamPath))
                ccAdjustParamPath = Path.Combine(datawin32Path, "system", "WIN64", "ccAdjustParamAT_Data.xfbin");
            if (!File.Exists(costumeBreakColorParamPath))
                costumeBreakColorParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "costumeBreakColorParam.xfbin");
            if (!File.Exists(meDecalParamPath))
                meDecalParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "meDecalParam.bin.xfbin");
            if (!File.Exists(hugeAwakeComboCameraParamPath))
                hugeAwakeComboCameraParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "hugeAwakeComboCameraParam.xfbin");
            if (!File.Exists(supportActionParamPath))
                supportActionParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "supportActionParam.xfbin");
            if (!File.Exists(situationVoicePath))
                situationVoicePath = Path.Combine(datawin32Path, "spc", "WIN64", "situationVoice.bin.xfbin");
            if (!File.Exists(selectStagePath))
                selectStagePath = Path.Combine(datawin32Path, "ui", "max", "select", "select_stage.xfbin");
            if (!File.Exists(survivalParamPath))
                survivalParamPath = Path.Combine(datawin32Path, "duel", "WIN64", "survivalParam.xfbin");
        }

        private static string ResolveDataWin32File(string fileName, params string[] relativeCandidates)
        {
            foreach (string relativeCandidate in relativeCandidates)
            {
                string candidate = Path.Combine(datawin32Path, relativeCandidate);
                if (File.Exists(candidate))
                    return candidate;
            }

            try
            {
                foreach (string foundFile in Directory.GetFiles(datawin32Path, fileName, SearchOption.AllDirectories))
                    return foundFile;
            }
            catch
            {
            }

            return Path.Combine(datawin32Path, relativeCandidates[0]);
        }

        // Add costume
        private void addCostumeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dppPath == "[null]" || pspPath == "[null]" || cspPath == "[null]" || iconPath == "[null]" || chaPath == "[null]" || unlockEvoItemParamPath == "[null]")
            {
                MessageBox.Show("Please select your default path to data_win32 to use this function.");
                return;
            }

            Tool_AddCostume add = new Tool_AddCostume(this);
            add.ShowDialog();
        }

        private void addNewCharacterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dppPath == "[null]" || pspPath == "[null]" || cspPath == "[null]" || chaPath == "[null]")
            {
                MessageBox.Show("Please select your default path to data_win32 to use this function.");
                return;
            }

            Tool_AddCharacter add = new Tool_AddCharacter(this);
            add.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Tool_CharacodeEditor characodeeditor = new Tool_CharacodeEditor();
            characodeeditor.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Tool_UnlockCharaTotalEditor unlockCharaTotalEditor = new Tool_UnlockCharaTotalEditor();
            unlockCharaTotalEditor.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Tool_PlayerSettingParamEditor playerSettingParamEditor = new Tool_PlayerSettingParamEditor();
            playerSettingParamEditor.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Tool_CharacterSelectParamEditor tool_RosterEditor = new Tool_CharacterSelectParamEditor();
            tool_RosterEditor.Show();
        }

        public static byte[] b_ReadByteArray(byte[] actual, int index, int count)
        {
            List<byte> a = new List<byte>();
            for (int x = 0; x < count; x++)
            {
                a.Add(actual[index + x]);
            }
            return a.ToArray();
        }
        public static byte[] b_ReadByteArrayOfString(byte[] actual, int index)
        {
            List<byte> a = new List<byte>();
            int count = 65535;
            for (int x = 0; x < count; x++)
            {
                if (actual[index + x] != 0)
                    a.Add(actual[index + x]);
                else
                    x = count;
            }
            return a.ToArray();
        }
        public static int b_byteArrayToInt(byte[] actual)
        {

            return actual[0] + actual[1] * 256 + actual[2] * 65536 + actual[3] * 16777216;
        }
        public static int b_byteArrayToIntTwoBytes(byte[] actual)
        {
            return actual[0] + actual[1] * 256;
        }
        public static int b_byteArrayToIntRevTwoBytes(byte[] actual)
        {
            return actual[3] + actual[2] * 256;
        }
        public static int b_byteArrayToIntRev(byte[] actual)
        {
            return actual[3] + actual[2] * 256 + actual[1] * 65536 + actual[0] * 16777216;
        }

        public static int b_ReadInt(byte[] fileBytes, int index)
        {
            return Main.b_byteArrayToInt(Main.b_ReadByteArray(fileBytes, index, 4));
        }
        public static int b_ReadIntFromTwoBytes(byte[] fileBytes, int index)
        {
            return Main.b_byteArrayToIntTwoBytes(Main.b_ReadByteArray(fileBytes, index, 2));
        }
        public static int b_ReadIntRevFromTwoBytes(byte[] fileBytes, int index)
        {
            return Main.b_byteArrayToIntRevTwoBytes(Main.b_ReadByteArray(fileBytes, index, 2));
        }
        public static int b_ReadIntRev(byte[] fileBytes, int index)
        {
            return Main.b_byteArrayToIntRev(Main.b_ReadByteArray(fileBytes, index, 4));
        }

        public static float b_ReadFloat(byte[] actual, int index)
        {

            return BitConverter.ToSingle(actual, index);
        }

        public static string b_ReadString(byte[] actual, int index, int count = -1)
        {
            string a = "";
            if (count == -1)
            {
                for (int x2 = index; x2 < actual.Length; x2++)
                {
                    if (actual[x2] != 0)
                    {
                        string str = a;
                        char c = (char)actual[x2];
                        a = str + c;
                    }
                    else
                    {
                        x2 = actual.Length;
                    }
                }
            }
            else
            {
                for (int x = index; x < count; x++)
                {
                    string str2 = a;
                    char c = (char)actual[x];
                    a = str2 + c;
                }
            }
            return a;
        }
        public static string b_ReadString2(byte[] actual, int index, int count = -1)
        {
            string a = "";
            if (count == -1)
            {
                for (int x2 = index; x2 < actual.Length; x2++)
                {
                    if (actual[x2] != 0)
                    {
                        string str = a;
                        char c = (char)actual[x2];
                        a = str + c;
                    }
                    else
                    {
                        x2 = actual.Length;
                    }
                }
            }
            else
            {
                for (int x = index; x < index + count; x++)
                {
                    string str2 = a;
                    char c = (char)actual[x];
                    a = str2 + c;
                }
            }
            return a;
        }
        public static byte[] b_ReplaceBytes(byte[] actual, byte[] bytesToReplace, int Index, int Invert = 0)
        {
            if (Invert == 0)
            {
                for (int x2 = 0; x2 < bytesToReplace.Length; x2++)
                {
                    actual[Index + x2] = bytesToReplace[x2];
                }
            }
            else
            {
                for (int x = 0; x < bytesToReplace.Length; x++)
                {
                    actual[Index + x] = bytesToReplace[bytesToReplace.Length - 1 - x];
                }
            }
            return actual;
        }

        public static byte[] b_ReplaceString(byte[] actual, string str, int Index, int Count = -1)
        {
            if (Count == -1)
            {
                for (int x2 = 0; x2 < str.Length; x2++)
                {
                    actual[Index + x2] = (byte)str[x2];
                }
            }
            else
            {
                for (int x = 0; x < Count; x++)
                {
                    if (str.Length > x)
                    {
                        actual[Index + x] = (byte)str[x];
                    }
                    else
                    {
                        actual[Index + x] = 0;
                    }
                }
            }
            return actual;
        }
        public static string b_ReplaceRealString(string actual, string str, int Index, int Count = -1)
        {
            char[] test = actual.ToCharArray();
            string output = "";
            if (Count == -1)
            {
                for (int x2 = 0; x2 < str.Length; x2++)
                {

                    test[Index + x2] = str[x2];
                }
            }
            else
            {
                for (int x = 0; x < Count; x++)
                {
                    if (str.Length > x)
                    {
                        test[Index + x] = str[x];
                    }
                    else
                    {
                        test[Index + x] = '\0';
                    }
                }
            }
            for (int i = 0; i < test.Length; i++)
            {
                output = output + test[i];
            }
            return output;
        }

        public static byte[] b_AddBytes(byte[] actual, byte[] bytesToAdd, int Reverse = 0, int index = 0, int count = -1)
        {
            List<byte> a = actual.ToList();
            if (Reverse == 0)
            {
                if (count == -1) count = bytesToAdd.Length;
                //            for (int x = index; x < index + count; x++)
                //{
                //	a.Add(bytesToAdd[x]);
                //}
                for (int x = index; x < count; x++)
                {
                    a.Add(bytesToAdd[x]);
                }
            }
            else
            {
                if (count == -1) count = bytesToAdd.Length;
                //            for (int x = index; x < index + count; x++)
                //{
                //	a.Add(bytesToAdd[bytesToAdd.Length - 1 - x]);
                //}
                for (int x = index; x < count; x++)
                {
                    a.Add(bytesToAdd[bytesToAdd.Length - 1 - x]);
                }
            }
            return a.ToArray();
        }

        public static byte[] b_AddInt(byte[] actual, int _num)
        {
            List<byte> a = actual.ToList();
            byte[] b = BitConverter.GetBytes(_num);
            for (int x = 0; x < 4; x++)
            {
                a.Add(b[x]);
            }
            return a.ToArray();
        }

        public static byte[] b_StringToBytes(string hexstr)
        {
            int length = hexstr.Length;
            string NewCode = "";
            for (int i = 0; i < length; i++)
            {
                if (hexstr[i] != (char)32)
                {
                    NewCode = NewCode + hexstr[i];
                }
            }
            if (string.IsNullOrWhiteSpace(NewCode))
                throw new ArgumentNullException("Wrong Format");

            if ((NewCode.Length % 2) != 0)
                throw new ArgumentException("Wrong Format");

            var arr = new byte[NewCode.Length / 2];

            for (int i = 0, j = 0; j < NewCode.Length; i++, j += 2)
            {
                var bstr = NewCode.Substring(j, 2);
                arr[i] = byte.Parse(bstr, NumberStyles.AllowHexSpecifier);
            }

            return arr;
        }

        public static byte[] b_AddString(byte[] actual, string _str, int count = -1)
        {
            List<byte> a = actual.ToList();
            for (int x2 = 0; x2 < _str.Length; x2++)
            {
                a.Add((byte)_str[x2]);
            }
            for (int x = _str.Length; x < count; x++)
            {
                a.Add(0);
            }
            return a.ToArray();
        }

        public static byte[] b_AddFloat(byte[] actual, float f)
        {
            List<byte> a = actual.ToList();
            byte[] floatBytes = BitConverter.GetBytes(f);
            for (int x = 0; x < 4; x++)
            {
                a.Add(floatBytes[x]);
            }
            return a.ToArray();
        }

        public static int b_FindBytes(byte[] actual, byte[] bytes, int index = 0)
        {
            int actualIndex = index;
            byte[] actualBytes = new byte[bytes.Length];
            bool f = false;

            int foundIndex = -1;

            for (int a = actualIndex; a < (actual.Length - bytes.Length); a++)
            {
                f = true;

                for (int x = 0; x < bytes.Length; x++)
                {
                    actualBytes[x] = actual[a + x];

                    if (actualBytes[x] != bytes[x])
                    {
                        x = bytes.Length;
                        f = false;
                    }
                }

                if (f)
                {
                    foundIndex = a;
                    a = actual.Length;
                }
            }

            return foundIndex;
        }
        public static bool b_FindBytesBool(byte[] actual, byte[] bytes, int index = 0)
        {
            int actualIndex = index;
            byte[] actualBytes = new byte[bytes.Length];
            bool found = false;
            bool f = false;

            int foundIndex = -1;

            for (int a = actualIndex; a < (actual.Length - bytes.Length); a++)
            {
                f = true;

                for (int x = 0; x < bytes.Length; x++)
                {
                    actualBytes[x] = actual[a + x];

                    if (actualBytes[x] != bytes[x])
                    {
                        x = bytes.Length;
                        f = false;
                    }
                }

                if (f)
                {
                    found = true;
                    foundIndex = a;
                    a = actual.Length;
                }
            }

            return found;
        }
        public static int b_FindString(string actual, string str, int index = 0)
        {
            int actualIndex = index;
            char[] actualString = new char[str.Length];
            bool f = false;

            int foundIndex = -1;

            for (int a = actualIndex; a < (actual.Length - str.Length); a++)
            {
                f = true;

                for (int x = 0; x < str.Length; x++)
                {
                    actualString[x] = actual[a + x];

                    if (actualString[x] != str[x])
                    {
                        x = str.Length;
                        f = false;
                    }
                }

                if (f)
                {
                    foundIndex = a;
                    a = actual.Length;
                }
            }

            return foundIndex;
        }
        public static List<int> b_FindBytesList(byte[] actual, byte[] bytes, int index = 0)
        {
            int actualIndex = index;
            List<int> indexes = new List<int>();

            int lastFound = 0;
            while (lastFound != -1)
            {
                lastFound = b_FindBytes(actual, bytes, actualIndex);
                if (lastFound != -1)
                {
                    actualIndex = lastFound + 1;
                    indexes.Add(lastFound);
                }
            }

            return indexes;
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Naruto: Storm 4 Character Manager made by Zealot Tormunds and TheLeonX and now adjusted by Ace for Evolution Specific Params");
        }

        public void SetPath(string f)
        {
            OpenFileDialog o = new OpenFileDialog();
            o.ShowDialog();

            switch (f)
            {
                case "characode":
                    chaPath = o.FileName;
                    break;
                case "dpp":
                    dppPath = o.FileName;
                    break;
                case "psp":
                    pspPath = o.FileName;
                    break;
                case "unlock":
                    unlPath = o.FileName;
                    break;
                case "unlockEvo":
                    unlockEvoItemParamPath = o.FileName;
                    break;
                case "csp":
                    cspPath = o.FileName;
                    break;
                case "icon":
                    iconPath = o.FileName;
                    break;
            }

            SaveConfig();
        }


        private void pathToDatawin32ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void setCharacodebinxfbinDefaultPathToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetPath("characode");
        }

        private void setDuelPlayerParamDefaultPathToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetPath("dpp");
        }

        private void setPlayerSettingParamDefaultPathToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetPath("psp");
        }

        private void pathToUnlockCharaTotalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetPath("unlock");
        }

        private void pathToCharacterSelectParamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetPath("csp");
        }

        //public static CRC32(string str)
        //{

        //}

        public static int SearchStringIndex(List<string> FunctionList, string member_name, int Count, int Selected)
        {
            for (int x = 0; x < Count; x++)
            {
                /*if (FunctionList[x] == member_name + "*" + add)
                {
                    return x;
                }*/
                string mainString = FunctionList[x];
                string subString = member_name;
                int index = mainString.ToLower().IndexOf(subString.ToLower());
                if (index!=-1 && Selected <x)
                {
                    return x;
                }

            }
            return -1;
        }
        public static int SearchByteIndex(List<byte[]> FunctionList, int member_index, int Count, int Selected)
        {
            for (int x = 0; x < Count; x++)
            {
                if (Main.b_byteArrayToInt(FunctionList[x]) == member_index)
                {
                    return x;
                }

            }
            return -1;
        }
        private void button4_Click(object sender, EventArgs e)
		{
			Tool_DuelPlayerParamEditor t = new Tool_DuelPlayerParamEditor();
			t.Show();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setDefaultPathsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addCostumeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewCharacterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.infoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addingCharacterWoReplacingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.button18 = new System.Windows.Forms.Button();
            this.button20 = new System.Windows.Forms.Button();
            this.button21 = new System.Windows.Forms.Button();
            this.button19 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.button22 = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.button26 = new System.Windows.Forms.Button();
            this.button27 = new System.Windows.Forms.Button();
            this.button28 = new System.Windows.Forms.Button();
            this.button29 = new System.Windows.Forms.Button();
            this.damagePrmButton = new System.Windows.Forms.Button();
            this.button30 = new System.Windows.Forms.Button();
            this.button38 = new System.Windows.Forms.Button();
            this.button34 = new System.Windows.Forms.Button();
            this.button39 = new System.Windows.Forms.Button();
            this.button40 = new System.Windows.Forms.Button();
            this.privateCameraButton = new System.Windows.Forms.Button();
            this.playerDoubleEffectButton = new System.Windows.Forms.Button();
            this.playerDecalSettingsButton = new System.Windows.Forms.Button();
            this.pairSpSkillCombinationButton = new System.Windows.Forms.Button();
            this.costumeBreakColorButton = new System.Windows.Forms.Button();
            this.hugeAwakeCameraButton = new System.Windows.Forms.Button();
            this.supportActionButton = new System.Windows.Forms.Button();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.button32 = new System.Windows.Forms.Button();
            this.button37 = new System.Windows.Forms.Button();
            this.anmOffsetButton = new System.Windows.Forms.Button();
            this.evoSpecificParamsTabPage = new System.Windows.Forms.TabPage();
            this.button31 = new System.Windows.Forms.Button();
            this.evoCustomParamButton = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.selectStageButton = new System.Windows.Forms.Button();
            this.meDecalParamButton = new System.Windows.Forms.Button();
            this.tabPage9 = new System.Windows.Forms.TabPage();
            this.button23 = new System.Windows.Forms.Button();
            this.button24 = new System.Windows.Forms.Button();
            this.situationVoiceButton = new System.Windows.Forms.Button();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.button33 = new System.Windows.Forms.Button();
            this.button35 = new System.Windows.Forms.Button();
            this.button36 = new System.Windows.Forms.Button();
            this.ccAdjustParamButton = new System.Windows.Forms.Button();
            this.button41 = new System.Windows.Forms.Button();
            this.survivalParamButton = new System.Windows.Forms.Button();
            this.linkLabel12 = new System.Windows.Forms.LinkLabel();
            this.linkLabel10 = new System.Windows.Forms.LinkLabel();
            this.linkLabel8 = new System.Windows.Forms.LinkLabel();
            this.linkLabel7 = new System.Windows.Forms.LinkLabel();
            this.linkLabel6 = new System.Windows.Forms.LinkLabel();
            this.linkLabel5 = new System.Windows.Forms.LinkLabel();
            this.linkLabel4 = new System.Windows.Forms.LinkLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.linkLabel3 = new System.Windows.Forms.LinkLabel();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.button25 = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.linkLabel9 = new System.Windows.Forms.LinkLabel();
            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage8.SuspendLayout();
            this.evoSpecificParamsTabPage.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage9.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button1.Location = new System.Drawing.Point(3, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(299, 38);
            this.button1.TabIndex = 0;
            this.button1.Text = "Character ID Manager\r\n(Characode.bin.xfbin)";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button2.Location = new System.Drawing.Point(3, 77);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(299, 38);
            this.button2.TabIndex = 4;
            this.button2.Text = "Costume Editor\r\n(PlayerSettingParam.xfbin)\r\n";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button3.Location = new System.Drawing.Point(3, 114);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(299, 38);
            this.button3.TabIndex = 6;
            this.button3.Text = "Character Roster Manager\r\n(CharacterSelectParam.xfbin)";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button4.Location = new System.Drawing.Point(3, 40);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(299, 38);
            this.button4.TabIndex = 2;
            this.button4.Text = "Character Setting Editor\r\n(DuelPlayerParam.xfbin)\r\n";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button5.Location = new System.Drawing.Point(301, 114);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(299, 38);
            this.button5.TabIndex = 7;
            this.button5.Text = "Character Unlocks Editor\r\n(UnlockCharaTotal.xfbin)";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(0, 3);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(225, 36);
            this.button6.TabIndex = 6;
            this.button6.Text = "Import (.ns4) costume";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(0, 36);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(225, 36);
            this.button7.TabIndex = 7;
            this.button7.Text = "Export (.ns4) costume";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.optionsToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.infoToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(624, 24);
            this.menuStrip1.TabIndex = 8;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setDefaultPathsToolStripMenuItem});
            this.optionsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.optionsToolStripMenuItem.Text = "Options";
            this.optionsToolStripMenuItem.Click += new System.EventHandler(this.optionsToolStripMenuItem_Click);
            // 
            // setDefaultPathsToolStripMenuItem
            // 
            this.setDefaultPathsToolStripMenuItem.Name = "setDefaultPathsToolStripMenuItem";
            this.setDefaultPathsToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.setDefaultPathsToolStripMenuItem.Text = "Set default path to data_win32";
            this.setDefaultPathsToolStripMenuItem.Click += new System.EventHandler(this.setDefaultPathsToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addCostumeToolStripMenuItem,
            this.addNewCharacterToolStripMenuItem});
            this.toolsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.toolsToolStripMenuItem.Text = "Tools";
            // 
            // addCostumeToolStripMenuItem
            // 
            this.addCostumeToolStripMenuItem.Name = "addCostumeToolStripMenuItem";
            this.addCostumeToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
            this.addCostumeToolStripMenuItem.Text = "Add new costume (Experimental)";
            this.addCostumeToolStripMenuItem.Click += new System.EventHandler(this.addCostumeToolStripMenuItem_Click);
            // 
            // addNewCharacterToolStripMenuItem
            // 
            this.addNewCharacterToolStripMenuItem.Name = "addNewCharacterToolStripMenuItem";
            this.addNewCharacterToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
            this.addNewCharacterToolStripMenuItem.Text = "Add new character (Experimental)";
            this.addNewCharacterToolStripMenuItem.Click += new System.EventHandler(this.addNewCharacterToolStripMenuItem_Click);
            // 
            // infoToolStripMenuItem
            // 
            this.infoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addingCharacterWoReplacingToolStripMenuItem});
            this.infoToolStripMenuItem.Name = "infoToolStripMenuItem";
            this.infoToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
            this.infoToolStripMenuItem.Text = "Info";
            this.infoToolStripMenuItem.Click += new System.EventHandler(this.infoToolStripMenuItem_Click);
            // 
            // addingCharacterWoReplacingToolStripMenuItem
            // 
            this.addingCharacterWoReplacingToolStripMenuItem.Name = "addingCharacterWoReplacingToolStripMenuItem";
            this.addingCharacterWoReplacingToolStripMenuItem.Size = new System.Drawing.Size(243, 22);
            this.addingCharacterWoReplacingToolStripMenuItem.Text = "Adding Character w/o replacing";
            this.addingCharacterWoReplacingToolStripMenuItem.Click += new System.EventHandler(this.addingCharacterWoReplacingToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.aboutToolStripMenuItem.Text = "About...";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // button8
            // 
            this.button8.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button8.Location = new System.Drawing.Point(301, 3);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(299, 38);
            this.button8.TabIndex = 1;
            this.button8.Text = "Spcload Editor";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // button9
            // 
            this.button9.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button9.Location = new System.Drawing.Point(3, 151);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(299, 38);
            this.button9.TabIndex = 8;
            this.button9.Text = "Ninjutsu editor\r\n(SkillCustomizeParam.xfbin)";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // button10
            // 
            this.button10.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button10.Location = new System.Drawing.Point(301, 151);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(299, 38);
            this.button10.TabIndex = 9;
            this.button10.Text = "Ultimate Jutsu Editor\r\n(SpSkillCustomizeParam.xfbin)\r\n";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button11
            // 
            this.button11.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button11.Location = new System.Drawing.Point(3, 3);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(299, 38);
            this.button11.TabIndex = 0;
            this.button11.Text = "Prm Moveset Editor";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(0, 101);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(225, 36);
            this.button12.TabIndex = 16;
            this.button12.Text = "Export character";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // button15
            // 
            this.button15.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button15.Location = new System.Drawing.Point(301, 3);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(299, 38);
            this.button15.TabIndex = 1;
            this.button15.Text = "Player Icon Editor\r\n(player_icon.xfbin)\r\n";
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // button16
            // 
            this.button16.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button16.Location = new System.Drawing.Point(301, 40);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(299, 38);
            this.button16.TabIndex = 3;
            this.button16.Text = "Aura Editor\r\n(awakeAura.xfbin)\r\n";
            this.button16.UseVisualStyleBackColor = true;
            this.button16.Click += new System.EventHandler(this.button16_Click);
            // 
            // button18
            // 
            this.button18.Location = new System.Drawing.Point(301, 40);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(299, 38);
            this.button18.TabIndex = 3;
            this.button18.Text = "Sound editor [NUS3BANK]";
            this.button18.UseVisualStyleBackColor = true;
            this.button18.Click += new System.EventHandler(this.button18_Click);
            // 
            // button20
            // 
            this.button20.Location = new System.Drawing.Point(3, 3);
            this.button20.Name = "button20";
            this.button20.Size = new System.Drawing.Size(598, 38);
            this.button20.TabIndex = 0;
            this.button20.Text = "StageInfo/AdvStageInfo editor";
            this.button20.UseVisualStyleBackColor = true;
            this.button20.Click += new System.EventHandler(this.button20_Click);
            // 
            // button21
            // 
            this.button21.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button21.Location = new System.Drawing.Point(3, 188);
            this.button21.Name = "button21";
            this.button21.Size = new System.Drawing.Size(299, 38);
            this.button21.TabIndex = 10;
            this.button21.Text = "Attach Object Editor\r\n(afterAttachObject.xfbin)";
            this.button21.UseVisualStyleBackColor = true;
            this.button21.Click += new System.EventHandler(this.button21_Click);
            // 
            // button19
            // 
            this.button19.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button19.Location = new System.Drawing.Point(301, 77);
            this.button19.Name = "button19";
            this.button19.Size = new System.Drawing.Size(299, 38);
            this.button19.TabIndex = 5;
            this.button19.Text = "Finish Scene Editor\r\n(OugiFinishParam.xfbin)";
            this.button19.UseVisualStyleBackColor = true;
            this.button19.Click += new System.EventHandler(this.button19_Click);
            // 
            // button14
            // 
            this.button14.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button14.Location = new System.Drawing.Point(301, 188);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(299, 38);
            this.button14.TabIndex = 11;
            this.button14.Text = "Appearance Animation Editor\r\n(appearanceAnm.xfbin)";
            this.button14.UseVisualStyleBackColor = true;
            this.button14.Click += new System.EventHandler(this.button14_Click_1);
            // 
            // button17
            // 
            this.button17.Location = new System.Drawing.Point(3, 3);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(299, 38);
            this.button17.TabIndex = 0;
            this.button17.Text = "Message Info Editor\r\n(messageInfo.bin.xfbin)";
            this.button17.UseVisualStyleBackColor = true;
            this.button17.Click += new System.EventHandler(this.button17_Click_2);
            // 
            // button22
            // 
            this.button22.Location = new System.Drawing.Point(3, 3);
            this.button22.Name = "button22";
            this.button22.Size = new System.Drawing.Size(598, 38);
            this.button22.TabIndex = 0;
            this.button22.Text = "StoryMode Editor\r\n(battleParam.xfbin)";
            this.button22.UseVisualStyleBackColor = true;
            this.button22.Click += new System.EventHandler(this.button22_Click_3);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.tabControl1.Location = new System.Drawing.Point(0, 24);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(624, 620);
            this.tabControl1.TabIndex = 31;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.SystemColors.Control;
            this.tabPage1.Controls.Add(this.tabControl2);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(616, 594);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "For modders";
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage3);
            this.tabControl2.Controls.Add(this.tabPage8);
            this.tabControl2.Controls.Add(this.evoSpecificParamsTabPage);
            this.tabControl2.Controls.Add(this.tabPage4);
            this.tabControl2.Controls.Add(this.tabPage9);
            this.tabControl2.Controls.Add(this.tabPage6);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.tabControl2.Location = new System.Drawing.Point(3, 3);
            this.tabControl2.Multiline = true;
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(610, 588);
            this.tabControl2.TabIndex = 31;
            // 
            // tabPage3
            // 
            this.tabPage3.AutoScroll = true;
            this.tabPage3.Controls.Add(this.button1);
            this.tabPage3.Controls.Add(this.button15);
            this.tabPage3.Controls.Add(this.button4);
            this.tabPage3.Controls.Add(this.button16);
            this.tabPage3.Controls.Add(this.button2);
            this.tabPage3.Controls.Add(this.button19);
            this.tabPage3.Controls.Add(this.button3);
            this.tabPage3.Controls.Add(this.button5);
            this.tabPage3.Controls.Add(this.button9);
            this.tabPage3.Controls.Add(this.button10);
            this.tabPage3.Controls.Add(this.button21);
            this.tabPage3.Controls.Add(this.button14);
            this.tabPage3.Controls.Add(this.button26);
            this.tabPage3.Controls.Add(this.button27);
            this.tabPage3.Controls.Add(this.button28);
            this.tabPage3.Controls.Add(this.button29);
            this.tabPage3.Controls.Add(this.damagePrmButton);
            this.tabPage3.Controls.Add(this.button30);
            this.tabPage3.Controls.Add(this.button38);
            this.tabPage3.Controls.Add(this.button34);
            this.tabPage3.Controls.Add(this.button39);
            this.tabPage3.Controls.Add(this.button40);
            this.tabPage3.Controls.Add(this.privateCameraButton);
            this.tabPage3.Controls.Add(this.playerDoubleEffectButton);
            this.tabPage3.Controls.Add(this.playerDecalSettingsButton);
            this.tabPage3.Controls.Add(this.pairSpSkillCombinationButton);
            this.tabPage3.Controls.Add(this.costumeBreakColorButton);
            this.tabPage3.Controls.Add(this.hugeAwakeCameraButton);
            this.tabPage3.Controls.Add(this.supportActionButton);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(602, 562);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Text = "Global Settings";
            this.tabPage3.UseVisualStyleBackColor = true;
            this.tabPage3.Click += new System.EventHandler(this.tabPage3_Click);
            // 
            // button26
            // 
            this.button26.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button26.Location = new System.Drawing.Point(3, 225);
            this.button26.Name = "button26";
            this.button26.Size = new System.Drawing.Size(299, 38);
            this.button26.TabIndex = 12;
            this.button26.Text = "Player Sound Settings\r\n(cmnparam.xfbin editor)";
            this.button26.UseVisualStyleBackColor = true;
            this.button26.Click += new System.EventHandler(this.button26_Click);
            // 
            // button27
            // 
            this.button27.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button27.Location = new System.Drawing.Point(301, 225);
            this.button27.Name = "button27";
            this.button27.Size = new System.Drawing.Size(299, 38);
            this.button27.TabIndex = 13;
            this.button27.Text = "Hit Effect Editor\r\n(damageeff.bin.xfbin)";
            this.button27.UseVisualStyleBackColor = true;
            this.button27.Click += new System.EventHandler(this.button27_Click);
            // 
            // button28
            // 
            this.button28.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button28.Location = new System.Drawing.Point(3, 262);
            this.button28.Name = "button28";
            this.button28.Size = new System.Drawing.Size(299, 38);
            this.button28.TabIndex = 14;
            this.button28.Text = "Hit Effect List Editor\r\n(effectprm.bin.xfbin)";
            this.button28.UseVisualStyleBackColor = true;
            this.button28.Click += new System.EventHandler(this.button28_Click);
            // 
            // button29
            // 
            this.button29.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button29.Location = new System.Drawing.Point(301, 262);
            this.button29.Name = "button29";
            this.button29.Size = new System.Drawing.Size(299, 38);
            this.button29.TabIndex = 15;
            this.button29.Text = "Character Condition Editor\r\n(conditionprm.bin.xfbin)";
            this.button29.UseVisualStyleBackColor = true;
            this.button29.Click += new System.EventHandler(this.button29_Click);
            // 
            // damagePrmButton
            // 
            this.damagePrmButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.damagePrmButton.Location = new System.Drawing.Point(3, 299);
            this.damagePrmButton.Name = "damagePrmButton";
            this.damagePrmButton.Size = new System.Drawing.Size(299, 38);
            this.damagePrmButton.TabIndex = 16;
            this.damagePrmButton.Text = "Damage Param Editor\r\n(damageprm.bin.xfbin)";
            this.damagePrmButton.UseVisualStyleBackColor = true;
            this.damagePrmButton.Click += new System.EventHandler(this.button13_Click_1);
            // 
            // button30
            // 
            this.button30.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button30.Location = new System.Drawing.Point(301, 299);
            this.button30.Name = "button30";
            this.button30.Size = new System.Drawing.Size(299, 38);
            this.button30.TabIndex = 17;
            this.button30.Text = "Support Type Editor\r\n(spTypeSupportParam.xfbin)";
            this.button30.UseVisualStyleBackColor = true;
            this.button30.Click += new System.EventHandler(this.button30_Click);
            // 
            // button38
            // 
            this.button38.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button38.Location = new System.Drawing.Point(3, 336);
            this.button38.Name = "button38";
            this.button38.Size = new System.Drawing.Size(299, 38);
            this.button38.TabIndex = 18;
            this.button38.Text = "ItemInfo Editor\r\n(itemInfo.bin.xfbin)";
            this.button38.UseVisualStyleBackColor = true;
            this.button38.Click += new System.EventHandler(this.button38_Click);
            // 
            // button34
            // 
            this.button34.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button34.Location = new System.Drawing.Point(301, 336);
            this.button34.Name = "button34";
            this.button34.Size = new System.Drawing.Size(299, 38);
            this.button34.TabIndex = 19;
            this.button34.Text = "Costume Break Param Editor\r\n(costumeBreakParam.xfbin)";
            this.button34.UseVisualStyleBackColor = true;
            this.button34.Click += new System.EventHandler(this.button34_Click);
            // 
            // button39
            // 
            this.button39.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button39.Location = new System.Drawing.Point(3, 373);
            this.button39.Name = "button39";
            this.button39.Size = new System.Drawing.Size(299, 38);
            this.button39.TabIndex = 20;
            this.button39.Text = "FinalSpSkillCutIn Editor\r\n(finalSpSkillCutIn.bin.xfbin)";
            this.button39.UseVisualStyleBackColor = true;
            this.button39.Click += new System.EventHandler(this.button39_Click);
            // 
            // button40
            // 
            this.button40.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button40.Location = new System.Drawing.Point(301, 373);
            this.button40.Name = "button40";
            this.button40.Size = new System.Drawing.Size(299, 38);
            this.button40.TabIndex = 21;
            this.button40.Text = "Command List Param Editor\r\n(commandListParam.bin.xfbin)";
            this.button40.UseVisualStyleBackColor = true;
            this.button40.Click += new System.EventHandler(this.button40_Click);
            // 
            // privateCameraButton
            // 
            this.privateCameraButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.privateCameraButton.Location = new System.Drawing.Point(3, 410);
            this.privateCameraButton.Name = "privateCameraButton";
            this.privateCameraButton.Size = new System.Drawing.Size(299, 38);
            this.privateCameraButton.TabIndex = 22;
            this.privateCameraButton.Text = "Character Camera Position \r\n(privateCamera.bin.xfbin)";
            this.privateCameraButton.UseVisualStyleBackColor = true;
            this.privateCameraButton.Click += new System.EventHandler(this.privateCameraButton_Click);
            // 
            // playerDoubleEffectButton
            // 
            this.playerDoubleEffectButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.playerDoubleEffectButton.Location = new System.Drawing.Point(301, 410);
            this.playerDoubleEffectButton.Name = "playerDoubleEffectButton";
            this.playerDoubleEffectButton.Size = new System.Drawing.Size(299, 38);
            this.playerDoubleEffectButton.TabIndex = 23;
            this.playerDoubleEffectButton.Text = "Player Double Effect Editor\r\n(playerDoubleEffectParam.xfbin)";
            this.playerDoubleEffectButton.UseVisualStyleBackColor = true;
            this.playerDoubleEffectButton.Click += new System.EventHandler(this.playerDoubleEffectButton_Click);
            // 
            // playerDecalSettingsButton
            // 
            this.playerDecalSettingsButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.playerDecalSettingsButton.Location = new System.Drawing.Point(3, 447);
            this.playerDecalSettingsButton.Name = "playerDecalSettingsButton";
            this.playerDecalSettingsButton.Size = new System.Drawing.Size(299, 38);
            this.playerDecalSettingsButton.TabIndex = 24;
            this.playerDecalSettingsButton.Text = "Player Decal Settings Editor\r\n(playerDecalSetting.xfbin)";
            this.playerDecalSettingsButton.UseVisualStyleBackColor = true;
            this.playerDecalSettingsButton.Click += new System.EventHandler(this.playerDecalSettingsButton_Click);
            // 
            // pairSpSkillCombinationButton
            // 
            this.pairSpSkillCombinationButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.pairSpSkillCombinationButton.Location = new System.Drawing.Point(301, 447);
            this.pairSpSkillCombinationButton.Name = "pairSpSkillCombinationButton";
            this.pairSpSkillCombinationButton.Size = new System.Drawing.Size(299, 38);
            this.pairSpSkillCombinationButton.TabIndex = 25;
            this.pairSpSkillCombinationButton.Text = "Pair Ultimate Combination Editor\r\n(pairSpSkillCombinationParam.xfbin)";
            this.pairSpSkillCombinationButton.UseVisualStyleBackColor = true;
            this.pairSpSkillCombinationButton.Click += new System.EventHandler(this.pairSpSkillCombinationButton_Click);
            // 
            // costumeBreakColorButton
            // 
            this.costumeBreakColorButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.costumeBreakColorButton.Location = new System.Drawing.Point(3, 484);
            this.costumeBreakColorButton.Name = "costumeBreakColorButton";
            this.costumeBreakColorButton.Size = new System.Drawing.Size(299, 38);
            this.costumeBreakColorButton.TabIndex = 26;
            this.costumeBreakColorButton.Text = "Costume Break Color Editor\r\n(costumeBreakColorParam.xfbin)";
            this.costumeBreakColorButton.UseVisualStyleBackColor = true;
            this.costumeBreakColorButton.Click += new System.EventHandler(this.costumeBreakColorButton_Click);
            // 
            // hugeAwakeCameraButton
            // 
            this.hugeAwakeCameraButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.hugeAwakeCameraButton.Location = new System.Drawing.Point(301, 484);
            this.hugeAwakeCameraButton.Name = "hugeAwakeCameraButton";
            this.hugeAwakeCameraButton.Size = new System.Drawing.Size(299, 38);
            this.hugeAwakeCameraButton.TabIndex = 27;
            this.hugeAwakeCameraButton.Text = "Huge Awakening Combo Camera Editor\r\n(hugeAwakeComboCameraParam.xfbin)";
            this.hugeAwakeCameraButton.UseVisualStyleBackColor = true;
            this.hugeAwakeCameraButton.Click += new System.EventHandler(this.hugeAwakeCameraButton_Click);
            // 
            // supportActionButton
            // 
            this.supportActionButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.supportActionButton.Location = new System.Drawing.Point(3, 521);
            this.supportActionButton.Name = "supportActionButton";
            this.supportActionButton.Size = new System.Drawing.Size(299, 38);
            this.supportActionButton.TabIndex = 28;
            this.supportActionButton.Text = "Support Action Editor\r\n(supportActionParam.xfbin)";
            this.supportActionButton.UseVisualStyleBackColor = true;
            this.supportActionButton.Click += new System.EventHandler(this.supportActionButton_Click);
            // 
            // tabPage8
            // 
            this.tabPage8.Controls.Add(this.button11);
            this.tabPage8.Controls.Add(this.button8);
            this.tabPage8.Controls.Add(this.button32);
                        this.tabPage8.Controls.Add(this.button18);
            this.tabPage8.Controls.Add(this.anmOffsetButton);
            this.tabPage8.Location = new System.Drawing.Point(4, 22);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage8.Size = new System.Drawing.Size(602, 562);
            this.tabPage8.TabIndex = 1;
            this.tabPage8.Text = "Character Management";
            this.tabPage8.UseVisualStyleBackColor = true;
            // 
            // button32
            // 
            this.button32.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button32.Location = new System.Drawing.Point(3, 40);
            this.button32.Name = "button32";
            this.button32.Size = new System.Drawing.Size(299, 38);
            this.button32.TabIndex = 2;
            this.button32.Text = "Event Sound Editor\r\n(*_ev.xfbin)";
            this.button32.UseVisualStyleBackColor = true;
            this.button32.Click += new System.EventHandler(this.button32_Click);
            // 
            // button37
            // 
            this.button37.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button37.Location = new System.Drawing.Point(301, 114);
            this.button37.Name = "button37";
            this.button37.Size = new System.Drawing.Size(299, 38);
            this.button37.TabIndex = 7;
            this.button37.Text = "XML Skill Editor";
            this.button37.UseVisualStyleBackColor = true;
            this.button37.Click += new System.EventHandler(this.button37_Click);
            // 
            // anmOffsetButton
            // 
            this.anmOffsetButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.anmOffsetButton.Location = new System.Drawing.Point(3, 77);
            this.anmOffsetButton.Name = "anmOffsetButton";
            this.anmOffsetButton.Size = new System.Drawing.Size(299, 38);
            this.anmOffsetButton.TabIndex = 4;
            this.anmOffsetButton.Text = "Animation Offset Editor\r\n(<character>_anmofs.xfbin)";
            this.anmOffsetButton.UseVisualStyleBackColor = true;
            this.anmOffsetButton.Click += new System.EventHandler(this.anmOffsetButton_Click);
            // 
            // evoSpecificParamsTabPage
            // 
            this.evoSpecificParamsTabPage.Controls.Add(this.button31);
            this.evoSpecificParamsTabPage.Controls.Add(this.evoCustomParamButton);
            this.evoSpecificParamsTabPage.Location = new System.Drawing.Point(4, 22);
            this.evoSpecificParamsTabPage.Name = "evoSpecificParamsTabPage";
            this.evoSpecificParamsTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.evoSpecificParamsTabPage.Size = new System.Drawing.Size(602, 562);
            this.evoSpecificParamsTabPage.TabIndex = 2;
            this.evoSpecificParamsTabPage.Text = "Evo Specific Params";
            this.evoSpecificParamsTabPage.UseVisualStyleBackColor = true;
            // 
            // button31
            // 
            this.button31.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button31.Location = new System.Drawing.Point(3, 3);
            this.button31.Name = "button31";
            this.button31.Size = new System.Drawing.Size(299, 38);
            this.button31.TabIndex = 0;
            this.button31.Text = "Evo Unlock Item Editor\r\n(EvoUnlockItemParam.xfbin)";
            this.button31.UseVisualStyleBackColor = true;
            this.button31.Click += new System.EventHandler(this.button31_Click);
            // 
            // evoCustomParamButton
            // 
            this.evoCustomParamButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.evoCustomParamButton.Location = new System.Drawing.Point(301, 3);
            this.evoCustomParamButton.Name = "evoCustomParamButton";
            this.evoCustomParamButton.Size = new System.Drawing.Size(299, 38);
            this.evoCustomParamButton.TabIndex = 1;
            this.evoCustomParamButton.Text = "Evo Custom Param Editor\r\n(EvoCustomParam.xfbin)";
            this.evoCustomParamButton.UseVisualStyleBackColor = true;
            this.evoCustomParamButton.Click += new System.EventHandler(this.evoCustomParamButton_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.button20);
            this.tabPage4.Controls.Add(this.selectStageButton);
            this.tabPage4.Controls.Add(this.meDecalParamButton);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(602, 562);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Stage";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // selectStageButton
            // 
            this.selectStageButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.selectStageButton.Location = new System.Drawing.Point(3, 40);
            this.selectStageButton.Name = "selectStageButton";
            this.selectStageButton.Size = new System.Drawing.Size(598, 38);
            this.selectStageButton.TabIndex = 1;
            this.selectStageButton.Text = "Stage Select Editor\r\n(select_stage.xfbin)";
            this.selectStageButton.UseVisualStyleBackColor = true;
            this.selectStageButton.Click += new System.EventHandler(this.selectStageButton_Click);
            // 
            // meDecalParamButton
            // 
            this.meDecalParamButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.meDecalParamButton.Location = new System.Drawing.Point(3, 77);
            this.meDecalParamButton.Name = "meDecalParamButton";
            this.meDecalParamButton.Size = new System.Drawing.Size(598, 38);
            this.meDecalParamButton.TabIndex = 2;
            this.meDecalParamButton.Text = "Decal Param Editor\r\n(meDecalParam.bin.xfbin)";
            this.meDecalParamButton.UseVisualStyleBackColor = true;
            this.meDecalParamButton.Click += new System.EventHandler(this.meDecalParamButton_Click);
            // 
            // tabPage9
            // 
            this.tabPage9.Controls.Add(this.button22);
            this.tabPage9.Controls.Add(this.button23);
            this.tabPage9.Controls.Add(this.button24);
            this.tabPage9.Controls.Add(this.situationVoiceButton);
            this.tabPage9.Location = new System.Drawing.Point(4, 22);
            this.tabPage9.Name = "tabPage9";
            this.tabPage9.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage9.Size = new System.Drawing.Size(602, 562);
            this.tabPage9.TabIndex = 4;
            this.tabPage9.Text = "Story Mode";
            this.tabPage9.UseVisualStyleBackColor = true;
            // 
            // button23
            // 
            this.button23.Location = new System.Drawing.Point(3, 40);
            this.button23.Name = "button23";
            this.button23.Size = new System.Drawing.Size(598, 38);
            this.button23.TabIndex = 1;
            this.button23.Text = "Episode Editor\r\n(episodeParam.bin.xfbin)";
            this.button23.UseVisualStyleBackColor = true;
            // 
            // button24
            // 
            this.button24.Location = new System.Drawing.Point(3, 77);
            this.button24.Name = "button24";
            this.button24.Size = new System.Drawing.Size(598, 38);
            this.button24.TabIndex = 2;
            this.button24.Text = "Episode Movie Editor\r\n(episodeMovieParam.bin.xfbin)";
            this.button24.UseVisualStyleBackColor = true;
            // 
            // situationVoiceButton
            // 
            this.situationVoiceButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.situationVoiceButton.Location = new System.Drawing.Point(3, 114);
            this.situationVoiceButton.Name = "situationVoiceButton";
            this.situationVoiceButton.Size = new System.Drawing.Size(598, 38);
            this.situationVoiceButton.TabIndex = 3;
            this.situationVoiceButton.Text = "Situation Voice Editor\r\n(situationVoice.bin.xfbin)";
            this.situationVoiceButton.UseVisualStyleBackColor = true;
            this.situationVoiceButton.Click += new System.EventHandler(this.situationVoiceButton_Click);
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.button17);
            this.tabPage6.Controls.Add(this.button37);
            this.tabPage6.Controls.Add(this.button33);
            this.tabPage6.Controls.Add(this.button35);
            this.tabPage6.Controls.Add(this.button36);
            this.tabPage6.Controls.Add(this.ccAdjustParamButton);
            this.tabPage6.Controls.Add(this.button41);
            this.tabPage6.Controls.Add(this.survivalParamButton);
            this.tabPage6.Controls.Add(this.linkLabel12);
            this.tabPage6.Controls.Add(this.linkLabel10);
            this.tabPage6.Controls.Add(this.linkLabel8);
            this.tabPage6.Controls.Add(this.linkLabel7);
            this.tabPage6.Controls.Add(this.linkLabel6);
            this.tabPage6.Controls.Add(this.linkLabel5);
            this.tabPage6.Controls.Add(this.linkLabel4);
            this.tabPage6.Controls.Add(this.label2);
            this.tabPage6.Controls.Add(this.linkLabel3);
            this.tabPage6.Location = new System.Drawing.Point(4, 22);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(602, 562);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "Other tools";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // button33
            // 
            this.button33.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button33.Location = new System.Drawing.Point(301, 3);
            this.button33.Name = "button33";
            this.button33.Size = new System.Drawing.Size(299, 38);
            this.button33.TabIndex = 1;
            this.button33.Text = "Music Param Editor\r\n(musicParam.bin.xfbin)";
            this.button33.UseVisualStyleBackColor = true;
            this.button33.Click += new System.EventHandler(this.button33_Click);
            // 
            // button35
            // 
            this.button35.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button35.Location = new System.Drawing.Point(3, 40);
            this.button35.Name = "button35";
            this.button35.Size = new System.Drawing.Size(299, 38);
            this.button35.TabIndex = 2;
            this.button35.Text = "Particle Chunk Editor";
            this.button35.UseVisualStyleBackColor = true;
            this.button35.Click += new System.EventHandler(this.button35_Click);
            // 
            // button36
            // 
            this.button36.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button36.Location = new System.Drawing.Point(301, 40);
            this.button36.Name = "button36";
            this.button36.Size = new System.Drawing.Size(299, 38);
            this.button36.TabIndex = 3;
            this.button36.Text = "Trail Chunk Editor";
            this.button36.UseVisualStyleBackColor = true;
            this.button36.Click += new System.EventHandler(this.button36_Click);
            // 
            // ccAdjustParamButton
            // 
            this.ccAdjustParamButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.ccAdjustParamButton.Location = new System.Drawing.Point(3, 77);
            this.ccAdjustParamButton.Name = "ccAdjustParamButton";
            this.ccAdjustParamButton.Size = new System.Drawing.Size(299, 38);
            this.ccAdjustParamButton.TabIndex = 4;
            this.ccAdjustParamButton.Text = "Adjust Param Editor\r\n(ccAdjustParamAT_Data / PG_Data)";
            this.ccAdjustParamButton.UseVisualStyleBackColor = true;
            this.ccAdjustParamButton.Click += new System.EventHandler(this.ccAdjustParamButton_Click);
            // 
            // button41
            // 
            this.button41.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button41.Location = new System.Drawing.Point(301, 77);
            this.button41.Name = "button41";
            this.button41.Size = new System.Drawing.Size(299, 38);
            this.button41.TabIndex = 5;
            this.button41.Text = "CPU Param Editor \r\n(cpuparam.xfbin)";
            this.button41.UseVisualStyleBackColor = true;
            this.button41.Click += new System.EventHandler(this.button41_Click);
            // 
            // survivalParamButton
            // 
            this.survivalParamButton.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.survivalParamButton.Location = new System.Drawing.Point(3, 114);
            this.survivalParamButton.Name = "survivalParamButton";
            this.survivalParamButton.Size = new System.Drawing.Size(299, 38);
            this.survivalParamButton.TabIndex = 6;
            this.survivalParamButton.Text = "Survival Course Editor\r\n(survivalParam.xfbin)";
            this.survivalParamButton.UseVisualStyleBackColor = true;
            this.survivalParamButton.Click += new System.EventHandler(this.survivalParamButton_Click);
            // 
            // linkLabel12
            // 
            this.linkLabel12.AutoSize = true;
            this.linkLabel12.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel12.LinkColor = System.Drawing.Color.Black;
            this.linkLabel12.Location = new System.Drawing.Point(4, 235);
            this.linkLabel12.Name = "linkLabel12";
            this.linkLabel12.Size = new System.Drawing.Size(231, 15);
            this.linkLabel12.TabIndex = 43;
            this.linkLabel12.TabStop = true;
            this.linkLabel12.Text = "YACpkTool (extracting and repacking CPK)";
            this.linkLabel12.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel12_LinkClicked);
            // 
            // linkLabel10
            // 
            this.linkLabel10.AutoSize = true;
            this.linkLabel10.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel10.LinkColor = System.Drawing.Color.Black;
            this.linkLabel10.Location = new System.Drawing.Point(3, 250);
            this.linkLabel10.Name = "linkLabel10";
            this.linkLabel10.Size = new System.Drawing.Size(80, 15);
            this.linkLabel10.TabIndex = 41;
            this.linkLabel10.TabStop = true;
            this.linkLabel10.Text = "CPK Repacker";
            this.linkLabel10.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel10_LinkClicked);
            // 
            // linkLabel8
            // 
            this.linkLabel8.AutoSize = true;
            this.linkLabel8.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel8.LinkColor = System.Drawing.Color.Black;
            this.linkLabel8.Location = new System.Drawing.Point(3, 295);
            this.linkLabel8.Name = "linkLabel8";
            this.linkLabel8.Size = new System.Drawing.Size(70, 15);
            this.linkLabel8.TabIndex = 40;
            this.linkLabel8.TabStop = true;
            this.linkLabel8.Text = "Xfbin Parser";
            this.linkLabel8.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel8_LinkClicked);
            // 
            // linkLabel7
            // 
            this.linkLabel7.AutoSize = true;
            this.linkLabel7.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel7.LinkColor = System.Drawing.Color.Black;
            this.linkLabel7.Location = new System.Drawing.Point(4, 280);
            this.linkLabel7.Name = "linkLabel7";
            this.linkLabel7.Size = new System.Drawing.Size(82, 15);
            this.linkLabel7.TabIndex = 39;
            this.linkLabel7.TabStop = true;
            this.linkLabel7.Text = "NUT Tools GUI";
            this.linkLabel7.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel7_LinkClicked);
            // 
            // linkLabel6
            // 
            this.linkLabel6.AutoSize = true;
            this.linkLabel6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel6.LinkColor = System.Drawing.Color.Black;
            this.linkLabel6.Location = new System.Drawing.Point(4, 265);
            this.linkLabel6.Name = "linkLabel6";
            this.linkLabel6.Size = new System.Drawing.Size(60, 15);
            this.linkLabel6.TabIndex = 38;
            this.linkLabel6.TabStop = true;
            this.linkLabel6.Text = "NUT Tools";
            this.linkLabel6.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel6_LinkClicked);
            // 
            // linkLabel5
            // 
            this.linkLabel5.AutoSize = true;
            this.linkLabel5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel5.LinkColor = System.Drawing.Color.Black;
            this.linkLabel5.Location = new System.Drawing.Point(4, 204);
            this.linkLabel5.Name = "linkLabel5";
            this.linkLabel5.Size = new System.Drawing.Size(141, 15);
            this.linkLabel5.TabIndex = 37;
            this.linkLabel5.TabStop = true;
            this.linkLabel5.Text = "010 Editor Xfbin Template";
            this.linkLabel5.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel5_LinkClicked);
            // 
            // linkLabel4
            // 
            this.linkLabel4.AutoSize = true;
            this.linkLabel4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel4.LinkColor = System.Drawing.Color.Black;
            this.linkLabel4.Location = new System.Drawing.Point(4, 189);
            this.linkLabel4.Name = "linkLabel4";
            this.linkLabel4.Size = new System.Drawing.Size(59, 15);
            this.linkLabel4.TabIndex = 36;
            this.linkLabel4.TabStop = true;
            this.linkLabel4.Text = "010 Editor";
            this.linkLabel4.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel4_LinkClicked);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.label2.Location = new System.Drawing.Point(3, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 19);
            this.label2.TabIndex = 35;
            this.label2.Text = "List of external tools:";
            // 
            // linkLabel3
            // 
            this.linkLabel3.AutoSize = true;
            this.linkLabel3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel3.LinkColor = System.Drawing.Color.Black;
            this.linkLabel3.Location = new System.Drawing.Point(4, 219);
            this.linkLabel3.Name = "linkLabel3";
            this.linkLabel3.Size = new System.Drawing.Size(120, 15);
            this.linkLabel3.TabIndex = 34;
            this.linkLabel3.TabStop = true;
            this.linkLabel3.Text = "ACE Editor (acb/awb)";
            this.linkLabel3.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel3_LinkClicked);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.button25);
            this.tabPage2.Controls.Add(this.button6);
            this.tabPage2.Controls.Add(this.button12);
            this.tabPage2.Controls.Add(this.button7);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(616, 594);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "For players";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 15);
            this.label1.TabIndex = 18;
            this.label1.Text = "Experimental:";
            // 
            // button25
            // 
            this.button25.Location = new System.Drawing.Point(0, 136);
            this.button25.Name = "button25";
            this.button25.Size = new System.Drawing.Size(225, 36);
            this.button25.TabIndex = 17;
            this.button25.Text = "Import character";
            this.button25.UseVisualStyleBackColor = true;
            this.button25.Visible = false;
            this.button25.Click += new System.EventHandler(this.button25_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel1.LinkColor = System.Drawing.Color.Black;
            this.linkLabel1.Location = new System.Drawing.Point(461, 6);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(158, 15);
            this.linkLabel1.TabIndex = 32;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Join Discord modding group";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel2.LinkColor = System.Drawing.Color.Black;
            this.linkLabel2.Location = new System.Drawing.Point(381, 6);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(74, 15);
            this.linkLabel2.TabIndex = 33;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "ModdingAPI";
            this.linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // linkLabel9
            // 
            this.linkLabel9.AutoSize = true;
            this.linkLabel9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.linkLabel9.LinkColor = System.Drawing.Color.Black;
            this.linkLabel9.Location = new System.Drawing.Point(279, 6);
            this.linkLabel9.Name = "linkLabel9";
            this.linkLabel9.Size = new System.Drawing.Size(96, 15);
            this.linkLabel9.TabIndex = 34;
            this.linkLabel9.TabStop = true;
            this.linkLabel9.Text = "CC2\'s game Files";
            this.linkLabel9.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel9_LinkClicked);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 644);
            this.Controls.Add(this.linkLabel9);
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Naruto: Storm 4 Evo Toolbox v9.0 (Ace\'s build)";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Main_FormClosed);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage8.ResumeLayout(false);
            this.evoSpecificParamsTabPage.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage9.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.tabPage6.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

        private void button8_Click(object sender, EventArgs e)
        {
            Tool_SpcloadEditor s = new Tool_SpcloadEditor();
            s.Show();
        }

        // Export .ns4 character
        private void button7_Click(object sender, EventArgs e)
        {
            Functions.Tool_ExportCostume ec = new Functions.Tool_ExportCostume();
            ec.ShowDialog();
        }

        // Import .ns4
        private void button6_Click(object sender, EventArgs e)
        {
            OpenFileDialog o = new OpenFileDialog();
            o.Multiselect = true;
            o.ShowDialog();

            int errors = 0;
            int total = o.FileNames.Length;

            for(int a = 0; a < o.FileNames.Length; a++)
            {
                byte[] fileBytes = File.ReadAllBytes(o.FileNames[a]);
                string filetype = Main.b_ReadString(fileBytes, 0);
                
                switch(filetype)
                {
                    default:
                        MessageBox.Show("Error importing " + o.FileNames[a] + ": not a valid .ns4 file.");
                        break;
                    case "NS4CS":
                        ImportCostume(fileBytes, o.FileNames[a]);
                        break;
                }
            }

            MessageBox.Show("Finished importing files (" + (total - errors).ToString() + " without errors out of " + total.ToString() + ")");
        }

        void ImportCostume(byte[] fileBytes, string filepath)
        {
            int actualindex = 6;
            string basechar = "";
            string costname = "";
            byte[] costfile = new byte[0];

            basechar = Main.b_ReadString(fileBytes, actualindex);
            actualindex = actualindex + basechar.Length + 1;

            costname = Main.b_ReadString(fileBytes, actualindex);
            actualindex = actualindex + costname.Length + 1;

            int fileLen = Main.b_ReadInt(fileBytes, actualindex);
            actualindex = actualindex + 4;

            costfile = Main.b_ReadByteArray(fileBytes, actualindex, fileLen);
            File.WriteAllBytes(datawin32Path + "/spc/" + costname + "bod1.xfbin", costfile);

            Tool_AddCostume t = new Tool_AddCostume(this);
            t.w_base.Text = basechar;
            t.w_model.Text = costname;
            int ret = t.AddCostume();

            switch(ret)
            {
                case 1:
                    MessageBox.Show("Error importing " + filepath + ": base character " + basechar + " not found in duelPlayerParam.");
                    break;
                case 2:
                    MessageBox.Show("Error importing " + filepath + ": base character " + basechar + " has its costume list full.");
                    break;
                case 3:
                    MessageBox.Show("Error importing " + filepath + ": base character " + basechar + " not found in playerSettingParam.");
                    break;
                case 4:
                    MessageBox.Show("Error importing " + filepath + ": base character " + basechar + " not found in characterSelectParam.");
                    break;
                case 5:
                    MessageBox.Show("Error importing " + filepath + ": base character " + basechar + " not found in characode.");
                    break;
                case 6:
                    MessageBox.Show("Error importing " + filepath + ": EvoUnlockItemParam file was not found.");
                    break;
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Misc.Tool_TextureReplacer t = new Misc.Tool_TextureReplacer();
            t.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Misc.Tool_PathList t = new Misc.Tool_PathList();
            t.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Tools.Tool_MovesetCoder t = new Tools.Tool_MovesetCoder();
            t.Show();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Tool_PlayerIconEditor s = new Tool_PlayerIconEditor();
            s.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Tool_SkillCustomizeParamEditor s = new Tool_SkillCustomizeParamEditor();
            s.Show();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Tool_AwakeAuraEditor s = new Tool_AwakeAuraEditor();
            s.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Tool_SpSkillCustomizeParamEditor s = new Tool_SpSkillCustomizeParamEditor();
            s.Show();
        }

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void button18_Click(object sender, EventArgs e)
        {
            MessageBox.Show("If you want to convert .WAV file to .BNSF,\nmake sure your .WAV file has 16bit setting or sound will not work");
            Misc.Tool_nus3bankEditor_v2 s = new Misc.Tool_nus3bankEditor_v2();
            s.Show();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            Misc.Tool_StageInfoEditor s = new Misc.Tool_StageInfoEditor();
            s.Show();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            Tool_AfterAttachObjectEditor s = new Tool_AfterAttachObjectEditor();
            s.Show();
        }

        private void button22_Click(object sender, EventArgs e)
        {

        }

        private void button19_Click(object sender, EventArgs e)
        {
            Tool_OugiFinishParamEditor s = new Tool_OugiFinishParamEditor();
            s.Show();
        }

        private void button22_Click_1(object sender, EventArgs e)
        {
            Tool_AppearanceAnmEditor s = new Tool_AppearanceAnmEditor();
            s.Show();
        }

        private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pathToPlaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetPath("icon");
        }

        private void button14_Click_1(object sender, EventArgs e)
        {
            Tool_AppearanceAnmEditor s = new Tool_AppearanceAnmEditor();
            s.Show();
        }

        public static List<long> crc32_table()
        {
            var a = new List<long>();
            foreach (var i in Enumerable.Range(0, 256))
            {
                var k = i << 24;
                foreach (var _ in Enumerable.Range(0, 8))
                {
                    if (Convert.ToBoolean(k & 0x80000000))
                        k = k << 1 ^ 0x4c11db7;
                    else
                        k = k << 1;
                }
                a.Add(k & 0xffffffff);
            }
            return a;
        }

        public static byte[] crc32(string str)
        {
            byte[] bytestream = Encoding.ASCII.GetBytes(str);
            var crc_table = crc32_table();
            var crc = 0xffffffff;
            foreach (var bytes in bytestream) {
                var lookup_index = (crc >> 24 ^ bytes) & 0xff;
                crc = (uint)((crc & 0xffffff) << 8 ^ crc_table[(int)lookup_index]);
            }
            crc = ~crc & 0xffffffff;
            return BitConverter.GetBytes(crc);
        }

        private void button17_Click_1(object sender, EventArgs e)
        {
            //string str = textBox1.Text;
            //MessageBox.Show(BitConverter.ToString(crc32(str)));
        }

        private void button17_Click_2(object sender, EventArgs e)
        {
            Tool_MessageInfoEditor s = new Tool_MessageInfoEditor();
            s.Show();
        }

        private void button22_Click_2(object sender, EventArgs e)
        {
        }

        private void button22_Click_3(object sender, EventArgs e) {
            Tool_BattleParamEditor s = new Tool_BattleParamEditor();
            s.Show();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://discord.gg/brN9cZxAqm");
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://github.com/zealottormunds/ns4moddingapi/releases");
        }

        private void addingCharacterWoReplacingToolStripMenuItem_Click(object sender, EventArgs e) {
            MessageBox.Show("For adding character w/o replacing existing character, you need to add entries in Characode, playerSettingParam, duelPlayerParam, skillCustomizeParam, spSkillCustomizeParam and characterSelectParam, but you also need to install ModdingAPI for it!");
        }

        private void setDefaultPathsToolStripMenuItem_Click(object sender, EventArgs e) {
            Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog c = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog();
            c.IsFolderPicker = true;

            if (c.ShowDialog() == Microsoft.WindowsAPICodePack.Dialogs.CommonFileDialogResult.Ok) {
                datawin32Path = c.FileName;
            }
            chaPath = datawin32Path + "\\spc\\characode.bin.xfbin";
            dppPath = datawin32Path + "\\spc\\duelPlayerParam.xfbin";
            pspPath = datawin32Path + "\\spc\\WIN64\\playerSettingParam.bin.xfbin";
            unlPath = datawin32Path + "\\duel\\WIN64\\unlockCharaTotal.bin.xfbin";
            cspPath = datawin32Path + "\\ui\\max\\select\\WIN64\\characterSelectParam.xfbin";
            iconPath = datawin32Path + "\\spc\\WIN64\\player_icon.xfbin";
            awakeAuraPath = datawin32Path + "\\spc\\WIN64\\awakeAura.xfbin";
            ougiFinishPath = datawin32Path + "\\rpg\\param\\WIN64\\OugiFinishParam.bin.xfbin";
            skillCustomizePath = datawin32Path + "\\spc\\WIN64\\skillCustomizeParam.xfbin";
            spSkillCustomizePath = datawin32Path + "\\spc\\WIN64\\spSkillCustomizeParam.xfbin";
            afterAttachObjectPath = datawin32Path + "\\spc\\WIN64\\afterAttachObject.xfbin";
            appearanceAnmPath = datawin32Path + "\\spc\\WIN64\\appearanceAnm.xfbin";
            stageInfoPath = datawin32Path + "\\stage\\WIN64\\StageInfo.bin.xfbin";
            battleParamPath = datawin32Path + "\\rpg\\WIN64\\battleParam.xfbin";
            episodeParamPath = datawin32Path + "\\rpg\\param\\WIN64\\episodeParam.bin.xfbin";
            episodeMovieParamPath = datawin32Path + "\\rpg\\param\\WIN64\\episodeMovieParam.bin.xfbin";
            messageInfoPath = datawin32Path + "\\message";
            cmnparamPath = datawin32Path + "\\sound\\cmnparam.xfbin";
            effectprmPath = datawin32Path + "\\spc\\effectprm.bin.xfbin";
            damageeffPath = datawin32Path + "\\spc\\damageeff.bin.xfbin";
            conditionprmPath = datawin32Path + "\\spc\\conditionprm.bin.xfbin";
            damageprmPath = datawin32Path + "\\spc\\damageprm.bin.xfbin";
            spTypeSupportParamPath = datawin32Path + "\\spc\\WIN64\\spTypeSupportParam.xfbin";
            unlockEvoItemParamPath = datawin32Path + "\\spc\\WIN64\\EvoUnlockItemParam.xfbin";
            evoCustomParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "EvoCustomParam.xfbin");
            privateCameraPath = Path.Combine(datawin32Path, "spc", "privateCamera.bin.xfbin");
            pairSpSkillCombinationParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "pairSpSkillCombinationParam.xfbin");
            ccAdjustParamPath = Path.Combine(datawin32Path, "system", "WIN64", "ccAdjustParamAT_Data.xfbin");
            costumeBreakColorParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "costumeBreakColorParam.xfbin");
            meDecalParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "meDecalParam.bin.xfbin");
            hugeAwakeComboCameraParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "hugeAwakeComboCameraParam.xfbin");
            supportActionParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "supportActionParam.xfbin");
            situationVoicePath = Path.Combine(datawin32Path, "spc", "WIN64", "situationVoice.bin.xfbin");
            selectStagePath = Path.Combine(datawin32Path, "ui", "max", "select", "select_stage.xfbin");
            survivalParamPath = Path.Combine(datawin32Path, "duel", "WIN64", "survivalParam.xfbin");
            itemInfoPath = ResolveDataWin32File("ItemInfo.bin.xfbin",
                "duel\\WIN64\\ItemInfo.bin.xfbin",
                "spc\\WIN64\\ItemInfo.bin.xfbin");
            finalSpSkillCutInPath = ResolveDataWin32File("finalSpSkillCutIn.bin.xfbin",
                "spc\\WIN64\\finalSpSkillCutIn.bin.xfbin",
                "spc\\WIN64\\x64\\finalSpSkillCutIn.bin.xfbin");
            costumeBreakParamPath = ResolveDataWin32File("costumeBreakParam.xfbin",
                "spc\\WIN64\\costumeBreakParam.xfbin",
                "spc\\WIN64\\x64\\costumeBreakParam.xfbin");
            commandListParamPath = ResolveDataWin32File("commandListParam.bin.xfbin",
                "duel\\WIN64\\commandListParam.bin.xfbin");
            cpuParamPath = ResolveDataWin32File("cpuparam.xfbin",
                "duel\\WIN64\\cpuparam.xfbin");

            SaveConfig();
        }

        private void button12_Click(object sender, EventArgs e) {
            FolderBrowserDialog f = new FolderBrowserDialog();
            f.ShowDialog();
            if (f.SelectedPath != "") {
                datawin32Path = f.SelectedPath;
                chaPath = datawin32Path + "\\spc\\characode.bin.xfbin";
                dppPath = datawin32Path + "\\spc\\duelPlayerParam.xfbin";
                pspPath = datawin32Path + "\\spc\\WIN64\\playerSettingParam.bin.xfbin";
                cspPath = datawin32Path + "\\ui\\max\\select\\WIN64\\characterSelectParam.xfbin";
                iconPath = datawin32Path + "\\spc\\WIN64\\player_icon.xfbin";
                awakeAuraPath = datawin32Path + "\\spc\\WIN64\\awakeAura.xfbin";
                skillCustomizePath = datawin32Path + "\\spc\\WIN64\\skillCustomizeParam.xfbin";
                spSkillCustomizePath = datawin32Path + "\\spc\\WIN64\\spSkillCustomizeParam.xfbin";
                afterAttachObjectPath = datawin32Path + "\\spc\\WIN64\\afterAttachObject.xfbin";
                appearanceAnmPath = datawin32Path + "\\spc\\WIN64\\appearanceAnm.xfbin";
                cmnparamPath = datawin32Path + "\\sound\\cmnparam.xfbin";
                effectprmPath = datawin32Path + "\\spc\\effectprm.bin.xfbin";
                damageeffPath = datawin32Path + "\\spc\\damageeff.bin.xfbin";
                conditionprmPath = datawin32Path + "\\spc\\conditionprm.bin.xfbin";
                damageprmPath = datawin32Path + "\\spc\\damageprm.bin.xfbin";
                messageInfoPath = datawin32Path + "\\message";
                spTypeSupportParamPath = datawin32Path + "\\spc\\WIN64\\spTypeSupportParam.xfbin";
                unlockEvoItemParamPath = datawin32Path + "\\spc\\WIN64\\EvoUnlockItemParam.xfbin";
                evoCustomParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "EvoCustomParam.xfbin");
                privateCameraPath = Path.Combine(datawin32Path, "spc", "privateCamera.bin.xfbin");
                pairSpSkillCombinationParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "pairSpSkillCombinationParam.xfbin");
                ccAdjustParamPath = Path.Combine(datawin32Path, "system", "WIN64", "ccAdjustParamAT_Data.xfbin");
                costumeBreakColorParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "costumeBreakColorParam.xfbin");
                meDecalParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "meDecalParam.bin.xfbin");
                hugeAwakeComboCameraParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "hugeAwakeComboCameraParam.xfbin");
                supportActionParamPath = Path.Combine(datawin32Path, "spc", "WIN64", "supportActionParam.xfbin");
                situationVoicePath = Path.Combine(datawin32Path, "spc", "WIN64", "situationVoice.bin.xfbin");
                selectStagePath = Path.Combine(datawin32Path, "ui", "max", "select", "select_stage.xfbin");
                survivalParamPath = Path.Combine(datawin32Path, "duel", "WIN64", "survivalParam.xfbin");
                itemInfoPath = ResolveDataWin32File("ItemInfo.bin.xfbin",
                    "duel\\WIN64\\ItemInfo.bin.xfbin",
                    "spc\\WIN64\\ItemInfo.bin.xfbin");
                finalSpSkillCutInPath = ResolveDataWin32File("finalSpSkillCutIn.bin.xfbin",
                    "spc\\WIN64\\finalSpSkillCutIn.bin.xfbin",
                    "spc\\WIN64\\x64\\finalSpSkillCutIn.bin.xfbin");
                costumeBreakParamPath = ResolveDataWin32File("costumeBreakParam.xfbin",
                    "spc\\WIN64\\costumeBreakParam.xfbin",
                    "spc\\WIN64\\x64\\costumeBreakParam.xfbin");
                commandListParamPath = ResolveDataWin32File("commandListParam.bin.xfbin",
                    "duel\\WIN64\\commandListParam.bin.xfbin");
                cpuParamPath = ResolveDataWin32File("cpuparam.xfbin",
                    "duel\\WIN64\\cpuparam.xfbin");
            }
                
            else {
                MessageBox.Show("For using that function, you need to select your data_win32 directory with mod");
                return;
            }
            Functions.Tool_ExportCharacter s = new Functions.Tool_ExportCharacter();
            s.ShowDialog();
        }

        private void button25_Click(object sender, EventArgs e) {
            if (Directory.Exists(datawin32Path) || (datawin32Path != "[null]" && datawin32Path !="")) {
                Functions.Tool_ImportCharacter s = new Functions.Tool_ImportCharacter();
                s.ShowDialog();
            }
            else {
                MessageBox.Show("For using that function, you need to select your data_win32 directory with mod");
                return;
            }
            
        }

        private void button26_Click(object sender, EventArgs e) {
            Tool_CmnparamEditor t = new Tool_CmnparamEditor();
            t.Show();
        }

        private void button27_Click(object sender, EventArgs e) {
            Tool_DamageeffEditor t = new Tool_DamageeffEditor();
            t.Show();
        }

        private void button28_Click(object sender, EventArgs e) {
            Tool_EffectprmEditor t = new Tool_EffectprmEditor();
            t.Show();
        }

        private void button29_Click(object sender, EventArgs e) {
            Tool_ConditionprmEditor t = new Tool_ConditionprmEditor();
            t.Show();
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://github.com/LazyBone152/ACE");
        }

        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://www.sweetscape.com/010editor/");
        }

        private void linkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://github.com/SutandoTsukai181/010-Editor-Binary-Templates");
        }

        private void linkLabel6_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://github.com/maxcabd/NUT-Tools");
        }

        private void linkLabel7_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://github.com/superuser590/NUT-Tools-GUI/releases");
        }

        private void linkLabel8_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://github.com/SutandoTsukai181/xfbin_lib/releases/latest");
        }

        private void linkLabel9_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://drive.google.com/drive/folders/1pMJ2xjHA1_PTnbKoDuJC0snDusjiUL_u?usp=sharing");
        }

        private void linkLabel10_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://drive.google.com/open?id=1LuWQlqgo4KIT_HdhGQu6-Jcjj-jvICTf");
        }

        private void survivalParamButton_Click(object sender, EventArgs e) {
            new Tool_SurvivalParamEditor().Show();
        }

        private void selectStageButton_Click(object sender, EventArgs e) {
            new Tool_SelectStageEditor().Show();
        }

        private void anmOffsetButton_Click(object sender, EventArgs e) {
            new Tool_AnmOffsetEditor().Show();
        }

        private void situationVoiceButton_Click(object sender, EventArgs e) {
            new Tool_SituationVoiceEditor().Show();
        }

        private void supportActionButton_Click(object sender, EventArgs e) {
            new Tool_SupportActionParamEditor().Show();
        }

        private void hugeAwakeCameraButton_Click(object sender, EventArgs e) {
            new Tool_HugeAwakeComboCameraParamEditor().Show();
        }

        private void meDecalParamButton_Click(object sender, EventArgs e) {
            new Tool_MeDecalParamEditor().Show();
        }

        private void costumeBreakColorButton_Click(object sender, EventArgs e) {
            new Tool_CostumeBreakColorParamEditor().Show();
        }

        private void ccAdjustParamButton_Click(object sender, EventArgs e) {
            new Tool_CcAdjustParamEditor().Show();
        }

        private void pairSpSkillCombinationButton_Click(object sender, EventArgs e) {
            new Tool_PairSpSkillCombinationParamEditor().Show();
        }

        private void button13_Click_1(object sender, EventArgs e) {
            Tool_DamageprmEditor t = new Tool_DamageprmEditor();
            t.Show();
        }

        private void linkLabel12_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start("https://github.com/Brolijah/YACpkTool/releases/tag/v1.1b");
        }

        private void linkLabel11_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e) {

        }

        private void Main_FormClosed(object sender, FormClosedEventArgs e) {

        }

        private void tabPage3_Click(object sender, EventArgs e) {

        }

        private void button30_Click(object sender, EventArgs e) {
            Tool_SpTypeSupportParamEditor t = new Tool_SpTypeSupportParamEditor();
            t.Show();
        }

        private void button31_Click(object sender, EventArgs e)
        {
            Tool_EvoUnlockItemParamEditor t = new Tool_EvoUnlockItemParamEditor();
            t.Show();
        }

        private void button32_Click(object sender, EventArgs e)
        {
            Tool_EvEditor t = new Tool_EvEditor();
            t.Show();
        }

        private void button33_Click(object sender, EventArgs e)
        {
            Tool_MusicParamEditor t = new Tool_MusicParamEditor();
            t.Show();
        }

        private void button34_Click(object sender, EventArgs e)
        {
            Tool_CostumeBreakParamEditor t = new Tool_CostumeBreakParamEditor();
            t.Show();
        }

        private void button35_Click(object sender, EventArgs e)
        {
            Tool_ParticleEditor t = new Tool_ParticleEditor();
            t.Show();
        }

        private void button36_Click(object sender, EventArgs e)
        {
            Tool_TrailEditor t = new Tool_TrailEditor();
            t.Show();
        }

        private void button37_Click(object sender, EventArgs e)
        {
            Tool_XmlBinaryEditor t = new Tool_XmlBinaryEditor();
            t.Show();
        }

        private void evoCustomParamButton_Click(object sender, EventArgs e)
        {
            new Tool_EvoCustomParamEditor().Show();
        }

        private void privateCameraButton_Click(object sender, EventArgs e)
        {
            new Tool_PrivateCameraEditor().Show();
        }

        private void button38_Click(object sender, EventArgs e)
        {
            Tool_ItemInfoEditor t = new Tool_ItemInfoEditor();
            t.Show();
        }

        private void button39_Click(object sender, EventArgs e)
        {
            Tool_FinalSpSkillCutInEditor t = new Tool_FinalSpSkillCutInEditor();
            t.Show();
        }

        private void button40_Click(object sender, EventArgs e)
        {
            Tool_CommandListParamEditor t = new Tool_CommandListParamEditor();
            t.Show();
        }

        private void button41_Click(object sender, EventArgs e)
        {
            Tool_CpuparamEditor t = new Tool_CpuparamEditor();
            t.Show();
        }

        private void playerDecalSettingsButton_Click(object sender, EventArgs e)
        {
            new Tool_PlayerDecalSettingEditor().Show();
        }

        private void playerDoubleEffectButton_Click(object sender, EventArgs e)
        {
            new Tool_PlayerDoubleEffectParamEditor().Show();
        }

        private void infoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
