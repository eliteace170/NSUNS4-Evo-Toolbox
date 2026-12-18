using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using NSUNS4_Character_Manager;

namespace NSUNS4_Character_Manager.Tools
{
    public partial class Tool_MovesetCoder : Form
    {
        public Tool_MovesetCoder()
        {
            InitializeComponent();

            // FUNCT
            for(int x = 0; x < Program.ME_LIST.Length; x++) t_function.Items.Add(x.ToString("X2") + " = " + Program.ME_LIST[x]);

            // COND
            for(int x = 0; x < Program.COND.Length; x++) t_condition.Items.Add(Program.COND[x]);

            // LINK_COND
            for (int x = 0; x < Program.LINK_COND.Length; x++) t_linkCondition.Items.Add(Program.LINK_COND[x]);

            // DMG COND
            for (int x = 0; x < Program.DMGCOND.Length; x++) t_dmgcond.Items.Add(Program.DMGCOND[x]);
            for (int x = Program.DMGCOND.Length; x < 256; x++) t_dmgcond.Items.Add("Other value (" + x + ")");

            // HIT EFF
            for (int x = 0; x < Program.HITEFF.Length; x++) t_hiteffect.Items.Add(Program.HITEFF[x]);
            for (int x = Program.HITEFF.Length; x < 256; x++) t_hiteffect.Items.Add("0x" + t_hiteffect.Items.Count.ToString("X2").PadLeft(2, '0') + " = ???");
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fileOpen) CloseFile(true);
            else CloseFile();

            OpenFile();
        }
        public int index1;
        public int index2;
        public int index3;
        bool fileOpen = false;
        public string filePath = "";
        byte[] fileBytes;
        //Effect Entry
        bool effectSecFound = false;
        int effectSecLength = 0;
        int effectSecCount = 0;
        List<string> effectSecName = new List<string>();
        List<string> effectSecSkillName = new List<string>();
        List<string> effectSecSkillEntry = new List<string>();
        List<int> effectSecSkillValue = new List<int>();
        List<byte> EffectSection = new List<byte>();
        List<int> effectVisibleIndices = new List<int>();
        public string[] sectionnames;
        //Collision Entry
        public bool collisionChanged = false;
        public int collisionSecLength = 0;
        public int collisionSecCount = 0;
        public List<int> collisionSecTypeValue = new List<int>();
        public List<int> collisionSecStateValue = new List<int>();
        public List<int> collisionSecEnablerBoneValue = new List<int>();
        public List<long> collisionSecRadiusValue = new List<long>();
        public List<long> collisionSecYPosValue = new List<long>();
        public List<long> collisionSecZPosValue = new List<long>();
        public List<string> collisionSecBoneName = new List<string>();
        // PRM ETC Entry
        public bool prmEtcChanged = false;
        public int prmEtcSecLength = 0;
        public int prmEtcSecCount = 0;
        public List<int> prmEtcCancelFrameValues = new List<int>();
        public List<int> prmEtcAirLengthValues = new List<int>();
        public List<int> prmEtcCircularAccelerationStartFrameValues = new List<int>();
        public List<int> prmEtcCircularAccelerationEndFrameValues = new List<int>();
        public List<float> prmEtcCircularAccelerationSpeedValues = new List<float>();
        public List<float> prmEtcCircularAccelerationSpeedDropoffValues = new List<float>();
        public List<float> prmEtcCircularAccelerationSpeedMaxValues = new List<float>();
        public List<int> prmEtcForwardAccelerationStartFrameValues = new List<int>();
        public List<int> prmEtcForwardAccelerationEndFrameValues = new List<int>();
        public List<float> prmEtcForwardAccelerationSpeedValues = new List<float>();
        public List<int> prmEtcPaddingValues = new List<int>();

        private void ClearPrmEtcValues()
        {
            prmEtcCancelFrameValues.Clear();
            prmEtcAirLengthValues.Clear();
            prmEtcCircularAccelerationStartFrameValues.Clear();
            prmEtcCircularAccelerationEndFrameValues.Clear();
            prmEtcCircularAccelerationSpeedValues.Clear();
            prmEtcCircularAccelerationSpeedDropoffValues.Clear();
            prmEtcCircularAccelerationSpeedMaxValues.Clear();
            prmEtcForwardAccelerationStartFrameValues.Clear();
            prmEtcForwardAccelerationEndFrameValues.Clear();
            prmEtcForwardAccelerationSpeedValues.Clear();
            prmEtcPaddingValues.Clear();
        }

        List<byte[]> verSection = new List<byte[]>();
        // True for ver sections in an older header layout the Storm 4 loader can't read; they are saved back unchanged.
        private readonly List<bool> verOldLayout = new List<bool>();
        private byte[] loadedEffectBuild;
        private byte[] loadedCollisionBuild;

        // Motion events whose entry carries a 0x60-byte damage block (ccPlayerMotionParam::SetupEvent).
        private static readonly HashSet<int> DamageBlockFunctions = new HashSet<int>
        {
            94,  // ME_BUNSHIN_ATKHIT_ON
            138, // ME_DAMAGE_SET_DIRECT
            139, // ME_DAMAGE_SET_DIRECT_BOTH
            193, 195, 198, 200, 202, // ME_CAPCEL_ATKHIT1-5_ON
            209, 211, 213, 215, 217  // ME_ATKHIT_ON, ME_ATKHIT2-5_ON
        };

        private const int PlAnmHeaderSize = 0xD4;
        private const int MotionEntrySize = 0x40;
        private const int DamageEntrySize = 0xA0;

        private static bool HasDamageBlock(int function, string damageName)
        {
            if (damageName == null) damageName = "";
            if (function == 131)
                return damageName.StartsWith("SPSKILL_END", StringComparison.Ordinal);
            if (function >= 160 && function <= 166)
                return damageName.StartsWith("SKL_ATK", StringComparison.Ordinal);
            return DamageBlockFunctions.Contains(function);
        }

        private static string ReadFixedString(byte[] data, int offset, int length)
        {
            if (data == null || offset < 0 || offset >= data.Length) return "";
            int end = offset;
            int max = Math.Min(data.Length, offset + length);
            while (end < max && data[end] != 0) end++;
            return Encoding.ASCII.GetString(data, offset, end - offset);
        }

        private static void WriteFixedString(byte[] data, int offset, int length, string value)
        {
            Array.Clear(data, offset, length);
            byte[] text = Encoding.ASCII.GetBytes(value ?? "");
            Array.Copy(text, 0, data, offset, Math.Min(text.Length, length - 1));
        }

        private static short ReadShort(byte[] data, int offset)
        {
            return BitConverter.ToInt16(data, offset);
        }

        private static void WriteShort(byte[] data, int offset, int value)
        {
            byte[] b = BitConverter.GetBytes((short)value);
            data[offset] = b[0];
            data[offset + 1] = b[1];
        }

        // Writes a box's value, but keeps the stored value if the box still shows what was loaded
        // (so values outside the box's range, or with more decimals than it shows, survive a save).
        private static void WriteShortBox(byte[] data, int offset, NumericUpDown box, bool unsigned = false)
        {
            decimal stored = unsigned ? (decimal)BitConverter.ToUInt16(data, offset) : ReadShort(data, offset);
            if (box.Value != Clamp(box, stored))
                WriteShort(data, offset, (int)box.Value);
        }

        private static void WriteFloatBox(byte[] data, int offset, NumericUpDown box)
        {
            decimal stored = SafeDecimal(BitConverter.ToSingle(data, offset));
            if (box.Value != Clamp(box, stored))
                Array.Copy(BitConverter.GetBytes((float)box.Value), 0, data, offset, 4);
        }

        private static decimal SafeDecimal(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) return 0;
            if (value > 7.9e27f) return decimal.MaxValue;
            if (value < -7.9e27f) return decimal.MinValue;
            return (decimal)value;
        }

        private static decimal Clamp(NumericUpDown box, decimal value)
        {
            return Math.Max(box.Minimum, Math.Min(box.Maximum, value));
        }

        // Reads one PL_ANM header and its motion entries the way the game does. Returns false if they don't fit.
        private static bool TryReadAnmBlock(byte[] data, int start, out byte[] header, out List<byte[]> entries, out int end)
        {
            header = null;
            entries = new List<byte[]>();
            end = start;
            if (start < 0 || start + PlAnmHeaderSize > data.Length) return false;

            int count = BitConverter.ToInt32(data, start + 0x50);
            if (count < 0 || count > (data.Length - start - PlAnmHeaderSize) / MotionEntrySize) return false;

            header = new byte[PlAnmHeaderSize];
            Array.Copy(data, start, header, 0, PlAnmHeaderSize);
            int index = start + PlAnmHeaderSize;
            for (int i = 0; i < count; i++)
            {
                if (index + MotionEntrySize > data.Length) return false;
                int function = BitConverter.ToUInt16(data, index + 0x22);
                string damageName = ReadFixedString(data, index + 0x40, 0x20);
                int length = HasDamageBlock(function, damageName) ? DamageEntrySize : MotionEntrySize;
                if (index + length > data.Length) return false;
                byte[] entry = new byte[length];
                Array.Copy(data, index, entry, 0, length);
                entries.Add(entry);
                index += length;
            }
            end = index;
            return true;
        }

        private static bool TryReadVerSection(byte[] section, out List<byte[]> headers, out List<List<byte[]>> entries)
        {
            headers = new List<byte[]>();
            entries = new List<List<byte[]>>();
            if (section == null || section.Length < 0x44) return false;

            int anmCount = BitConverter.ToInt32(section, 0x34);
            if (anmCount < 0) return false;
            int index = 0x44;
            for (int x = 0; x < anmCount; x++)
            {
                byte[] header;
                List<byte[]> moves;
                if (!TryReadAnmBlock(section, index, out header, out moves, out index)) return false;
                headers.Add(header);
                entries.Add(moves);
            }
            return index == section.Length;
        }

        private bool IsOldLayoutSection(int ver)
        {
            if (ver >= 0 && ver < verOldLayout.Count && verOldLayout[ver])
            {
                MessageBox.Show("This section uses an older layout that Storm 4 can't read, so it can't be edited. It is saved back unchanged.");
                return true;
            }
            return false;
        }
        List<int> anmCount = new List<int>();
        List<List<byte[]>> anmSection = new List<List<byte[]>>();

        public List<int> verList = new List<int>();
        List<int> verLength = new List<int>();
        public List<List<byte[]>> plAnmList = new List<List<byte[]>>();
        public List<List<List<byte[]>>> movementList = new List<List<List<byte[]>>>();
        private readonly List<string> verChunkNames = new List<string>();
        private readonly List<string> verChunkPaths = new List<string>();
        private readonly List<string> removedVerChunkNames = new List<string>();
        private string effectChunkName = "";
        private string effectChunkPath = "";
        private string collisionChunkName = "";
        private string collisionChunkPath = "";
        private string prmEtcChunkName = "";
        private string prmEtcChunkPath = "";

        private static bool ChunkNameContains(XfbinBinaryChunkItem chunk, string value)
        {
            return chunk != null && !string.IsNullOrWhiteSpace(chunk.ChunkName) &&
                   chunk.ChunkName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool BufferContainsAscii(byte[] bytes, string value)
        {
            if (bytes == null || bytes.Length == 0 || string.IsNullOrEmpty(value))
                return false;
            byte[] pattern = Encoding.ASCII.GetBytes(value);
            if (pattern.Length == 0 || bytes.Length < pattern.Length)
                return false;

            for (int i = 0; i <= bytes.Length - pattern.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < pattern.Length; j++)
                {
                    if (bytes[i + j] != pattern[j])
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                    return true;
            }

            return false;
        }

        private static List<XfbinBinaryChunkItem> GetMovesetBinaryChunks(string xfbinPath)
        {
            using (XfbinParserBackend backend = new XfbinParserBackend(xfbinPath))
            {
                return backend.GetBinaryChunks();
            }
        }

        private static int GetPrmVerChunkRank(string chunkName)
        {
            string name = (chunkName ?? string.Empty).ToLowerInvariant();
            if (name.EndsWith("prm_awa2")) return 0;
            if (name.EndsWith("prm_awa")) return 1;
            if (name.EndsWith("prm_mot")) return 2;
            if (name.EndsWith("prm_motcmn")) return 3;
            if (name.EndsWith("prm_skl")) return 4;
            if (name.EndsWith("prm_spl")) return 5;
            if (name.EndsWith("prm_upgrade01")) return 6;
            if (name.EndsWith("prm_upgrade02")) return 7;
            if (name.EndsWith("prm_upgrade03")) return 8;
            if (name.EndsWith("prm_boss")) return 9;
            if (name.EndsWith("prm_boss01")) return 10;
            if (name.EndsWith("prm_boss02")) return 11;
            if (name.EndsWith("prm_boss03")) return 12;
            if (name.EndsWith("prm_boss04")) return 13;
            if (name.EndsWith("prm_bts")) return 14;
            // Any other named chunk holding moveset data is still edited and saved by name.
            return string.IsNullOrWhiteSpace(name) ? int.MaxValue : 100;
        }

        private static string GetPrmSectionLabel(string chunkName)
        {
            string name = (chunkName ?? string.Empty).ToLowerInvariant();
            if (name.EndsWith("prm_awa2")) return "Awakening 2";
            if (name.EndsWith("prm_awa")) return "Awakening";
            if (name.EndsWith("prm_mot")) return "Base";
            if (name.EndsWith("prm_motcmn")) return "Damage animations";
            if (name.EndsWith("prm_skl")) return "Jutsu";
            if (name.EndsWith("prm_spl")) return "Ultimate Jutsu";
            if (name.EndsWith("prm_upgrade01")) return "Expansion A";
            if (name.EndsWith("prm_upgrade02")) return "Expansion B";
            if (name.EndsWith("prm_upgrade03")) return "Expansion C";
            if (name.EndsWith("prm_boss")) return "Boss";
            if (name.EndsWith("prm_boss01")) return "Boss 1";
            if (name.EndsWith("prm_boss02")) return "Boss 2";
            if (name.EndsWith("prm_boss03")) return "Boss 3";
            if (name.EndsWith("prm_boss04")) return "Boss 4";
            if (name.EndsWith("prm_bts")) return "Battle story";
            return string.IsNullOrWhiteSpace(chunkName) ? "Section" : chunkName;
        }

        private string FormatMovementListItem(byte[] section)
        {
            if (section == null || section.Length < 0x24)
                return "Frame: 0 Motion: 0";

            int frame = Main.b_ReadIntFromTwoBytes(section, 0x20);
            int function = Main.b_ReadIntFromTwoBytes(section, 0x22);
            string functionText = function >= 0 && function < t_function.Items.Count
                ? t_function.Items[function].ToString()
                : function.ToString();

            return "Frame: " + frame.ToString() + " Motion: " + functionText;
        }

        private static readonly string[] AllowedPrmSectionSuffixes =
        {
            "prm_awa2",
            "prm_awa",
            "prm_mot",
            "prm_motcmn",
            "prm_skl",
            "prm_spl",
            "prm_upgrade01",
            "prm_upgrade02",
            "prm_upgrade03",
            "prm_boss",
            "prm_boss01",
            "prm_boss02",
            "prm_boss03",
            "prm_boss04"
        };

        private static string GetPrmSectionSuffixFromLabel(string label)
        {
            switch (label)
            {
                case "Awakening 2": return "prm_awa2";
                case "Awakening": return "prm_awa";
                case "Base": return "prm_mot";
                case "Damage animations": return "prm_motcmn";
                case "Jutsu": return "prm_skl";
                case "Ultimate Jutsu": return "prm_spl";
                case "Expansion A": return "prm_upgrade01";
                case "Expansion B": return "prm_upgrade02";
                case "Expansion C": return "prm_upgrade03";
                case "Boss": return "prm_boss";
                case "Boss 1": return "prm_boss01";
                case "Boss 2": return "prm_boss02";
                case "Boss 3": return "prm_boss03";
                case "Boss 4": return "prm_boss04";
                default: return string.Empty;
            }
        }

        private string GetPrmSectionNamePrefix()
        {
            string firstChunkName = verChunkNames.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
            if (string.IsNullOrWhiteSpace(firstChunkName))
                return string.Empty;

            foreach (string suffix in AllowedPrmSectionSuffixes)
            {
                if (firstChunkName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                    return firstChunkName.Substring(0, firstChunkName.Length - suffix.Length);
            }

            return string.Empty;
        }

        private string BuildPrmChunkPath(string chunkName)
        {
            string existingPath = verChunkPaths.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
            if (string.IsNullOrWhiteSpace(existingPath))
                return chunkName + ".bin";

            string normalized = existingPath.Replace('\\', '/');
            int slashIndex = normalized.LastIndexOf('/');
            string directory = slashIndex >= 0 ? normalized.Substring(0, slashIndex + 1) : string.Empty;
            string extension = Path.GetExtension(normalized);
            if (string.IsNullOrWhiteSpace(extension))
                extension = ".bin";

            return directory + chunkName + extension;
        }

        private void RefreshPrmSectionAddOptions()
        {
            if (prmSectionAddComboBox == null)
                return;

            string selected = prmSectionAddComboBox.SelectedItem as string;
            prmSectionAddComboBox.Items.Clear();

            foreach (string suffix in AllowedPrmSectionSuffixes)
            {
                string label = GetPrmSectionLabel(suffix);
                if (!sectionnames.Contains(label))
                    prmSectionAddComboBox.Items.Add(label);
            }

            if (!string.IsNullOrWhiteSpace(selected) && prmSectionAddComboBox.Items.Contains(selected))
                prmSectionAddComboBox.SelectedItem = selected;
            else if (prmSectionAddComboBox.Items.Count > 0)
                prmSectionAddComboBox.SelectedIndex = 0;
        }

        private void AddPrmSection()
        {
            if (!fileOpen)
            {
                MessageBox.Show("Open prm file");
                return;
            }

            string missingLabel = prmSectionAddComboBox.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(missingLabel))
            {
                MessageBox.Show("No additional PRM sections are available to add.");
                return;
            }

            string suffix = GetPrmSectionSuffixFromLabel(missingLabel);
            string prefix = GetPrmSectionNamePrefix();
            if (string.IsNullOrWhiteSpace(suffix) || string.IsNullOrWhiteSpace(prefix))
            {
                MessageBox.Show("Could not determine the new section name from the current file.");
                return;
            }

            string newChunkName = prefix + suffix;
            string newChunkPath = BuildPrmChunkPath(newChunkName);
            int insertIndex = Array.IndexOf(AllowedPrmSectionSuffixes, suffix);
            if (insertIndex < 0 || insertIndex > plAnmList.Count)
                insertIndex = plAnmList.Count;

            List<string> labels = sectionnames.ToList();
            labels.Insert(insertIndex, missingLabel);
            sectionnames = labels.ToArray();
            verChunkNames.Insert(insertIndex, newChunkName);
            verChunkPaths.Insert(insertIndex, newChunkPath);
            verSection.Insert(insertIndex, new byte[0x44]);
            verOldLayout.Insert(insertIndex, false);
            plAnmList.Insert(insertIndex, new List<byte[]>());
            movementList.Insert(insertIndex, new List<List<byte[]>>());
            listBox1.Items.Insert(insertIndex, missingLabel);
            listBox1.SelectedIndex = insertIndex;
            RefreshPrmSectionAddOptions();

            if (autosave.Checked)
                AutoSave();
        }

        private void DeletePrmSection()
        {
            if (!fileOpen)
            {
                MessageBox.Show("Open prm file");
                return;
            }

            int sectionIndex = listBox1.SelectedIndex;
            if (sectionIndex < 0 || sectionIndex >= sectionnames.Length)
                return;

            string label = sectionnames[sectionIndex];
            if (string.IsNullOrWhiteSpace(GetPrmSectionSuffixFromLabel(label)))
                return;

            if (sectionIndex < verChunkNames.Count && !string.IsNullOrWhiteSpace(verChunkNames[sectionIndex]))
                removedVerChunkNames.Add(verChunkNames[sectionIndex]);

            listBox1.Items.RemoveAt(sectionIndex);
            sectionnames = sectionnames.Where((x, i) => i != sectionIndex).ToArray();
            if (sectionIndex < verChunkNames.Count) verChunkNames.RemoveAt(sectionIndex);
            if (sectionIndex < verChunkPaths.Count) verChunkPaths.RemoveAt(sectionIndex);
            if (sectionIndex < verSection.Count) verSection.RemoveAt(sectionIndex);
            if (sectionIndex < verOldLayout.Count) verOldLayout.RemoveAt(sectionIndex);
            if (sectionIndex < plAnmList.Count) plAnmList.RemoveAt(sectionIndex);
            if (sectionIndex < movementList.Count) movementList.RemoveAt(sectionIndex);
            RefreshPrmSectionAddOptions();

            anm_list.Items.Clear();
            mov_list.Items.Clear();
            if (listBox1.Items.Count > 0)
                listBox1.SelectedIndex = Math.Max(0, sectionIndex - 1);

            if (autosave.Checked)
                AutoSave();
        }

        private void LoadEffectAndCollisionChunks(List<XfbinBinaryChunkItem> binaryChunks)
        {
            effectSecFound = false;
            effectSecLength = 0;
            effectSecCount = 0;
            effectSecName.Clear();
            effectSecSkillName.Clear();
            effectSecSkillEntry.Clear();
            effectSecSkillValue.Clear();
            EffectSection.Clear();
            effectVisibleIndices.Clear();
            collisionSecLength = 0;
            collisionSecCount = 0;
            collisionSecTypeValue.Clear();
            collisionSecStateValue.Clear();
            collisionSecEnablerBoneValue.Clear();
            collisionSecRadiusValue.Clear();
            collisionSecYPosValue.Clear();
            collisionSecZPosValue.Clear();
            collisionSecBoneName.Clear();
            prmEtcSecLength = 0;
            prmEtcSecCount = 0;
            ClearPrmEtcValues();
            effectChunkName = "";
            effectChunkPath = "";
            collisionChunkName = "";
            collisionChunkPath = "";
            prmEtcChunkName = "";
            prmEtcChunkPath = "";
            listBox2.Items.Clear();

            XfbinBinaryChunkItem effectChunk = binaryChunks.FirstOrDefault(x => ChunkNameContains(x, "prm_sklslot"));
            if (effectChunk != null)
            {
                effectChunkName = effectChunk.ChunkName ?? "";
                effectChunkPath = effectChunk.ChunkPath ?? "";
                byte[] effectBytes = effectChunk.BinaryData ?? new byte[0];
                effectSecFound = true;
                if (effectBytes.Length >= 4)
                {
                    effectSecLength = Main.b_ReadIntRev(effectBytes, 0);
                    effectSecCount = effectSecLength / 0x81;
                }
                else
                {
                    effectSecLength = 0;
                    effectSecCount = 0;
                }
                for (int z = 0; z < effectSecCount; z++)
                {
                    int skillIndex = 4 + (z * 0x81);
                    int skillNameIndex = skillIndex + 0x40;
                    int skillEntryIndex = skillIndex + 0x60;
                    int skillValueIndex = skillIndex + 0x80;
                    if (skillValueIndex >= effectBytes.Length)
                        break;

                    string skill = Main.b_ReadString2(effectBytes, skillIndex, 0x20);
                    string skillName = Main.b_ReadString2(effectBytes, skillNameIndex, 0x20);
                    string skillEntry = Main.b_ReadString2(effectBytes, skillEntryIndex, 0x20);
                    int skillValue = effectBytes[skillValueIndex];
                    effectSecName.Add(skill);
                    effectSecSkillName.Add(skillName);
                    effectSecSkillEntry.Add(skillEntry);
                    effectSecSkillValue.Add(skillValue);
                    if (IsEffectTerminator(effectSecName.Count - 1))
                        break;

                    effectVisibleIndices.Add(effectSecName.Count - 1);
                    listBox2.Items.Add(skill);
                }
                button1.Enabled = true;
                button2.Enabled = true;
                button3.Enabled = true;
            }
            else
            {
                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;
                MessageBox.Show("Effect section couldn't be found. If you used character prm, send this file in modding group and make sure it's original file from game.\nEffects will not be affected!");
            }

            editCollisionOfPlayerToolStripMenuItem.Enabled = false;
            XfbinBinaryChunkItem collisionChunk = binaryChunks.FirstOrDefault(x => ChunkNameContains(x, "prm_hit"));
            if (collisionChunk != null)
            {
                collisionChunkName = collisionChunk.ChunkName ?? "";
                collisionChunkPath = collisionChunk.ChunkPath ?? "";
                byte[] collisionBytes = collisionChunk.BinaryData ?? new byte[0];
                if (collisionBytes.Length >= 8)
                {
                    collisionSecLength = Main.b_ReadIntRev(collisionBytes, 0);
                    collisionSecCount = Main.b_ReadInt(collisionBytes, 4);
                }
                else
                {
                    collisionSecLength = 0;
                    collisionSecCount = 0;
                }
                for (int z = 0; z < collisionSecCount; z++)
                {
                    int collisionTypeIndex = 8 + (z * 0x5C);
                    int collisionStateIndex = collisionTypeIndex + 0x4;
                    int collisionLoadBoneIndex = collisionTypeIndex + 0x8;
                    int collisionHitboxIndex = collisionTypeIndex + 0x10;
                    int collisionRadiusValueIndex = collisionTypeIndex + 0x50;
                    int collisionYPosValueIndex = collisionTypeIndex + 0x54;
                    int collisionZPosValueIndex = collisionTypeIndex + 0x58;
                    if (collisionZPosValueIndex + 3 >= collisionBytes.Length)
                        break;

                    int collisionType = collisionBytes[collisionTypeIndex];
                    int collisionState = collisionBytes[collisionStateIndex];
                    int collisionLoadBone = collisionBytes[collisionLoadBoneIndex];
                    long collisionRadiusValue = collisionBytes[collisionRadiusValueIndex] + collisionBytes[collisionRadiusValueIndex + 1] * 0x100 + collisionBytes[collisionRadiusValueIndex + 2] * 0x10000 + collisionBytes[collisionRadiusValueIndex + 3] * 0x1000000;
                    long collisionYPosValue = collisionBytes[collisionYPosValueIndex] + collisionBytes[collisionYPosValueIndex + 1] * 0x100 + collisionBytes[collisionYPosValueIndex + 2] * 0x10000 + collisionBytes[collisionYPosValueIndex + 3] * 0x1000000;
                    long collisionZPosValue = collisionBytes[collisionZPosValueIndex] + collisionBytes[collisionZPosValueIndex + 1] * 0x100 + collisionBytes[collisionZPosValueIndex + 2] * 0x10000 + collisionBytes[collisionZPosValueIndex + 3] * 0x1000000;
                    string collisionHitbox = Main.b_ReadString2(collisionBytes, collisionHitboxIndex, 0x20);

                    collisionSecTypeValue.Add(collisionType);
                    collisionSecStateValue.Add(collisionState);
                    collisionSecEnablerBoneValue.Add(collisionLoadBone);
                    collisionSecRadiusValue.Add(collisionRadiusValue);
                    collisionSecYPosValue.Add(collisionYPosValue);
                    collisionSecZPosValue.Add(collisionZPosValue);
                    collisionSecBoneName.Add(collisionHitbox);
                }
                editCollisionOfPlayerToolStripMenuItem.Enabled = true;
            }

            editPrmEtcToolStripMenuItem.Enabled = false;
            XfbinBinaryChunkItem prmEtcChunk = binaryChunks.FirstOrDefault(x => ChunkNameContains(x, "prm_etc"));
            if (prmEtcChunk != null)
            {
                prmEtcChunkName = prmEtcChunk.ChunkName ?? "";
                prmEtcChunkPath = prmEtcChunk.ChunkPath ?? "";
                byte[] prmEtcBytes = prmEtcChunk.BinaryData ?? new byte[0];
                if (prmEtcBytes.Length >= 4)
                {
                    prmEtcSecLength = Main.b_ReadIntRev(prmEtcBytes, 0);
                    prmEtcSecCount = prmEtcSecLength / 0x20;
                }
                else
                {
                    prmEtcSecLength = 0;
                    prmEtcSecCount = 0;
                }

                for (int z = 0; z < prmEtcSecCount; z++)
                {
                    int prmEtcIndex = 4 + (z * 0x20);
                    if (prmEtcIndex + 0x1F >= prmEtcBytes.Length)
                        break;

                    prmEtcCancelFrameValues.Add(BitConverter.ToInt16(prmEtcBytes, prmEtcIndex + 0x00));
                    prmEtcAirLengthValues.Add(BitConverter.ToInt16(prmEtcBytes, prmEtcIndex + 0x02));
                    prmEtcCircularAccelerationStartFrameValues.Add(BitConverter.ToInt16(prmEtcBytes, prmEtcIndex + 0x04));
                    prmEtcCircularAccelerationEndFrameValues.Add(BitConverter.ToInt16(prmEtcBytes, prmEtcIndex + 0x06));
                    prmEtcCircularAccelerationSpeedValues.Add(BitConverter.ToSingle(prmEtcBytes, prmEtcIndex + 0x08));
                    prmEtcCircularAccelerationSpeedDropoffValues.Add(BitConverter.ToSingle(prmEtcBytes, prmEtcIndex + 0x0C));
                    prmEtcCircularAccelerationSpeedMaxValues.Add(BitConverter.ToSingle(prmEtcBytes, prmEtcIndex + 0x10));
                    prmEtcForwardAccelerationStartFrameValues.Add(BitConverter.ToInt16(prmEtcBytes, prmEtcIndex + 0x14));
                    prmEtcForwardAccelerationEndFrameValues.Add(BitConverter.ToInt16(prmEtcBytes, prmEtcIndex + 0x16));
                    prmEtcForwardAccelerationSpeedValues.Add(BitConverter.ToSingle(prmEtcBytes, prmEtcIndex + 0x18));
                    prmEtcPaddingValues.Add(BitConverter.ToInt32(prmEtcBytes, prmEtcIndex + 0x1C));
                }

                prmEtcSecCount = prmEtcCancelFrameValues.Count;
                editPrmEtcToolStripMenuItem.Enabled = true;
            }
        }

        private int GetEffectActualIndexFromVisibleIndex(int visibleIndex)
        {
            if (visibleIndex < 0 || visibleIndex >= effectVisibleIndices.Count)
                return -1;
            return effectVisibleIndices[visibleIndex];
        }

        private bool IsEffectTerminator(int index)
        {
            if (index < 0 || index >= effectSecName.Count)
                return false;

            return IsEndMarker(effectSecName[index]) ||
                   (index < effectSecSkillName.Count && IsEndMarker(effectSecSkillName[index])) ||
                   (index < effectSecSkillEntry.Count && IsEndMarker(effectSecSkillEntry[index]));
        }

        private static bool IsEndMarker(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string normalized = value.Replace("\0", string.Empty).Trim();
            return normalized.Equals("END", StringComparison.OrdinalIgnoreCase) ||
                   normalized.StartsWith("END", StringComparison.OrdinalIgnoreCase);
        }

        public void OpenFile(string loadPath = "")
        {
            editCollisionOfPlayerToolStripMenuItem.Enabled = false;
            editPrmEtcToolStripMenuItem.Enabled = false;
            if (loadPath == "")
            {
                OpenFileDialog o = new OpenFileDialog();
                o.ShowDialog();
                if (o.FileName == "" || File.Exists(o.FileName) == false) return;

                filePath = o.FileName;
            }
            else
                filePath = loadPath;

            listBox1.Items.Clear();
            anm_list.Items.Clear();
            mov_list.Items.Clear();
            verSection.Clear();
            verOldLayout.Clear();
            anmCount.Clear();
            anmSection.Clear();
            verList.Clear();
            verLength.Clear();
            plAnmList.Clear();
            movementList.Clear();

            fileBytes = File.ReadAllBytes(filePath);
            List<XfbinBinaryChunkItem> binaryChunks = GetMovesetBinaryChunks(filePath);
            verChunkNames.Clear();
            verChunkPaths.Clear();
            removedVerChunkNames.Clear();

            // Find all ver sections
            int actualver = 0;
            while(actualver != -1)
            {
                actualver = XfbinParser.FindString(fileBytes, "ver0.000", actualver + 1);
                //MessageBox.Show(actualver.ToString("X2"));
                if (actualver != -1)
                {
                    verList.Add(actualver);
                    verLength.Add(Main.b_ReadIntRev(fileBytes, actualver - 4));
                }
            }

            List<XfbinBinaryChunkItem> verChunks = binaryChunks
                .Where(x => BufferContainsAscii(x.BinaryData, "ver0.000"))
                .Where(x => GetPrmVerChunkRank(x.ChunkName) != int.MaxValue)
                .OrderBy(x => GetPrmVerChunkRank(x.ChunkName))
                .ThenBy(x => x.ChunkName ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .ToList();

            verSection.Clear();
            verOldLayout.Clear();
            List<string> detectedSectionLabels = new List<string>();
            foreach (XfbinBinaryChunkItem chunk in verChunks)
            {
                verSection.Add(chunk.BinaryData);
                verChunkNames.Add(chunk.ChunkName ?? "");
                verChunkPaths.Add(chunk.ChunkPath ?? "");
                detectedSectionLabels.Add(GetPrmSectionLabel(chunk.ChunkName));
            }

            if (verSection.Count == 0)
            {
                for (int i = 0; i < verList.Count; i++)
                {
                    if (verList[i] < 0 || verLength[i] <= 0 || verList[i] + verLength[i] > fileBytes.Length)
                        continue;

                    byte[] section = new byte[verLength[i]];
                    Array.Copy(fileBytes, verList[i], section, 0, verLength[i]);
                    verSection.Add(section);
                    verChunkNames.Add(string.Empty);
                    verChunkPaths.Add(string.Empty);
                    detectedSectionLabels.Add("Section " + i.ToString());
                }
            }

            LoadEffectAndCollisionChunks(binaryChunks);
            // Snapshots of the side chunks as loaded; they are only rewritten on save if something changed.
            loadedEffectBuild = effectSecFound ? BuildEffectChunkData() : null;
            loadedCollisionBuild = collisionSecCount > 0 ? BuildCollisionChunkData() : null;
            sectionnames = detectedSectionLabels.ToArray();
            RefreshPrmSectionAddOptions();
            for (int a = 0; a < verSection.Count; a++)
            {
                string sectionLabel = a < sectionnames.Length ? sectionnames[a] : ("Section " + a.ToString());
                listBox1.Items.Add(sectionLabel);

                byte[] actualSection = verSection[a];
                List<byte[]> headers;
                List<List<byte[]>> entries;
                bool readable = TryReadVerSection(actualSection, out headers, out entries);
                if (!readable)
                {
                    headers = new List<byte[]>();
                    entries = new List<List<byte[]>>();
                    listBox1.Items[listBox1.Items.Count - 1] = sectionLabel + " (old layout, not editable)";
                }
                verOldLayout.Add(!readable);
                plAnmList.Add(headers);
                movementList.Add(entries);
            }

            fileOpen = true;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int actualIndex = listBox1.SelectedIndex;

            if (fileOpen == false || actualIndex == -1) return;

            ReadAnmList(actualIndex);
        }

        public void ReadAnmList(int sectionindex)
        {
            anm_list.Items.Clear();
            int anmSectionCount = plAnmList[sectionindex].Count;

            for (int x = 0; x < anmSectionCount; x++)
            {
                int index = 0x00;

                string m_planm = Main.b_ReadString(plAnmList[sectionindex][x], index);
                if (m_planm == "") m_planm = "[EMPTY]";

                anm_list.Items.Add(m_planm);
            }
        }

        private void anm_list_SelectedIndexChanged(object sender, EventArgs e)
        {
            int actualIndex = anm_list.SelectedIndex;
            int currentVer = listBox1.SelectedIndex;

            if (fileOpen == false || actualIndex == -1) return;

            t_planm.Text = "";
            t_anm.Text = "";
            t_loadsection.Value = 0;
            t_1cmn.Checked = false;
            t_flag1.Checked = false;
            t_flag2.Checked = false;
            t_flag3.Checked = false;
            t_flag4.Checked = false;
            t_prevanm1.Text = "";
            t_prevanm2.Text = "";
            t_prevanm3.Text = "";
            t_direction.SelectedIndex = 0;
            t_condition.SelectedIndex = -1;
            t_linkCondition.SelectedIndex = -1;
            t_length.Value = 0;
            t_btnpress.Value = 0;
            numericUpDown1.Value = 0;
            comboBoxCondition2.SelectedIndex = -1;
            t_hitboxid.Text = "";
            t_dmgid.Text = "";
            t_hiteffect.SelectedIndex = -1;
            t_dmgcond.SelectedIndex = -1;
            t_function.SelectedIndex = -1;
            t_timing1.Value = 0;
            t_param1_1.Value = 0;
            t_param2_1.Value = 0;
            t_param3_1.Value = 0;
            t_dmgamount.Value = 0;
            t_dmgguardamount.Value = 0;
            t_pushamount.Value = 0;
            t_vertpushamount.Value = 0;
            t_hits.Value = 0;
            t_freeze.Value = 0;
            t_unknown.Value = 0;

            ReadPlAnm(currentVer, actualIndex);
        }

        List<byte> attackData = new List<byte>();
        List<byte[]> movSection = new List<byte[]>();
        public void ReadPlAnm(int sectionindex, int planm)
        {
            byte[] actualSection = plAnmList[sectionindex][planm];

            // Clear old animations
            attackData.Clear();
            mov_list.Items.Clear();

            string m_planm = ReadFixedString(actualSection, 0x00, 0x20);
            if (m_planm == "") m_planm = "[EMPTY]";
            t_planm.Text = m_planm;
            t_anm.Text = ReadFixedString(actualSection, 0x20, 0x20);

            numericUpDown1.Value = Clamp(numericUpDown1, ReadShort(actualSection, 0x54));
            t_loadsection.Value = Clamp(t_loadsection, ReadShort(actualSection, 0x56));
            t_1cmn.Checked = ReadShort(actualSection, 0x58) != 0;
            t_flag1.Checked = ReadShort(actualSection, 0x5A) > 0;
            t_flag2.Checked = ReadShort(actualSection, 0x5C) != 0;
            t_flag3.Checked = ReadShort(actualSection, 0x5E) != 0;
            t_flag4.Checked = ReadShort(actualSection, 0x60) != 0;
            t_cpuReach.Value = Clamp(t_cpuReach, ReadShort(actualSection, 0x62));
            t_cpuMin.Value = Clamp(t_cpuMin, ReadShort(actualSection, 0x64));
            t_cpuMax.Value = Clamp(t_cpuMax, ReadShort(actualSection, 0x66));

            int direction = ReadShort(actualSection, 0x68);
            t_direction.SelectedIndex = direction >= 0 && direction < t_direction.Items.Count ? direction : -1;

            int linkCondition = ReadShort(actualSection, 0x6A);
            if (linkCondition == -1)
                t_linkCondition.SelectedIndex = 0;
            else
                t_linkCondition.SelectedIndex = linkCondition >= 0 && linkCondition + 1 < t_linkCondition.Items.Count ? linkCondition + 1 : -1;

            int condition = ReadShort(actualSection, 0x6C);
            t_condition.SelectedIndex = condition >= 0 && condition < t_condition.Items.Count ? condition : -1;

            t_length.Value = Clamp(t_length, ReadShort(actualSection, 0x6E));
            t_btnpress.Value = Clamp(t_btnpress, ReadShort(actualSection, 0x70));

            int cond2 = ReadShort(actualSection, 0x72);
            comboBoxCondition2.SelectedIndex = cond2 >= 0 && cond2 < comboBoxCondition2.Items.Count ? cond2 : -1;

            t_prevanm1.Text = ReadFixedString(actualSection, 0x74, 0x20);
            t_prevanm2.Text = ReadFixedString(actualSection, 0x94, 0x20);
            t_prevanm3.Text = ReadFixedString(actualSection, 0xB4, 0x20);

            ReloadMovementList(sectionindex, planm);
        }

        private void ReloadMovementList(int sectionindex, int planm)
        {
            mov_list.BeginUpdate();
            try
            {
                mov_list.Items.Clear();
                if (sectionindex < 0 || planm < 0)
                    return;
                if (sectionindex >= movementList.Count || planm >= movementList[sectionindex].Count)
                    return;

                for (int x = 0; x < movementList[sectionindex][planm].Count; x++)
                    mov_list.Items.Add(FormatMovementListItem(movementList[sectionindex][planm][x]));
            }
            finally
            {
                mov_list.EndUpdate();
            }
        }

        private void mov_list_SelectedIndexChanged(object sender, EventArgs e)
        {
            int actualindex = mov_list.SelectedIndex;
            int actualver = listBox1.SelectedIndex;
            int actualanm = anm_list.SelectedIndex;

            if (fileOpen == false || actualindex == -1) return;

            t_hitboxid.Text = "";
            t_dmgid.Text = "";
            t_hiteffect.SelectedIndex = -1;
            t_dmgcond.SelectedIndex = -1;
            t_function.SelectedIndex = -1;
            t_timing1.Value = 0;
            t_param1_1.Value = 0;
            t_param2_1.Value = 0;
            t_param3_1.Value = 0;
            t_param3.Value = 0;
            t_dmgamount.Value = 0;
            t_dmgguardamount.Value = 0;
            t_pushamount.Value = 0;
            t_vertpushamount.Value = 0;
            t_hits.Value = 0;
            t_freeze.Value = 0;
            t_unknown.Value = 0;

            ReadMovementSection(movementList[actualver][actualanm][actualindex]);
        }
        
        public void ReadMovementSection(byte[] section)
        {
            t_hitboxid.Text = ReadFixedString(section, 0x00, 0x20);
            t_timing1.Value = Clamp(t_timing1, BitConverter.ToUInt16(section, 0x20));

            int function = BitConverter.ToUInt16(section, 0x22);
            t_function.SelectedIndex = function < t_function.Items.Count ? function : -1;

            t_param1_1.Value = Clamp(t_param1_1, ReadShort(section, 0x24));
            t_param2_1.Value = Clamp(t_param2_1, ReadShort(section, 0x26));
            t_param3_1.Value = Clamp(t_param3_1, ReadShort(section, 0x28));
            t_param5.Value = Clamp(t_param5, ReadShort(section, 0x2A));
            t_param3.Value = Clamp(t_param3, SafeDecimal(BitConverter.ToSingle(section, 0x2C)));

            if (section.Length >= DamageEntrySize)
            {
                t_dmgid.Text = ReadFixedString(section, 0x40, 0x40);

                int hitEffect = BitConverter.ToUInt16(section, 0x82);
                t_hiteffect.SelectedIndex = hitEffect < t_hiteffect.Items.Count ? hitEffect : -1;
                t_hitSound.Value = Clamp(t_hitSound, ReadShort(section, 0x84));
                int damageCondition = BitConverter.ToUInt16(section, 0x86);
                t_dmgcond.SelectedIndex = damageCondition < t_dmgcond.Items.Count ? damageCondition : -1;

                t_dmgamount.Value = Clamp(t_dmgamount, SafeDecimal(BitConverter.ToSingle(section, 0x88)));
                t_dmgguardamount.Value = Clamp(t_dmgguardamount, SafeDecimal(BitConverter.ToSingle(section, 0x8C)));
                t_pushamount.Value = Clamp(t_pushamount, SafeDecimal(BitConverter.ToSingle(section, 0x90)));
                t_vertpushamount.Value = Clamp(t_vertpushamount, SafeDecimal(BitConverter.ToSingle(section, 0x94)));
                t_hits.Value = Clamp(t_hits, ReadShort(section, 0x98));
                t_unknown.Value = Clamp(t_unknown, ReadShort(section, 0x9A));
                t_freeze.Value = Clamp(t_freeze, ReadShort(section, 0x9C));
            }
            else
            {
                // No damage block: show the game's defaults for a new one.
                t_dmgid.Text = "";
                t_hiteffect.SelectedIndex = 0;
                t_hitSound.Value = -1;
                t_dmgcond.SelectedIndex = 0;
                t_dmgamount.Value = 1;
                t_dmgguardamount.Value = 0;
                t_pushamount.Value = 1;
                t_vertpushamount.Value = 1;
                t_hits.Value = 1;
                t_unknown.Value = 0;
                t_freeze.Value = 0;
            }
            DamageFunctionEnabler();
        }

        private void t_secadd_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int actualver = listBox1.SelectedIndex;
                int actualanm = anm_list.SelectedIndex;

                if (fileOpen == false || actualver == -1 || actualanm == -1) return;

                byte[] newsec = new byte[0x40];
                movementList[actualver][actualanm].Add(newsec);


                mov_list.Items.Add(FormatMovementListItem(newsec));
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        private void t_secdup_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int actualver = listBox1.SelectedIndex;
                int actualanm = anm_list.SelectedIndex;
                int actualsec = mov_list.SelectedIndex;

                if (fileOpen == false || actualver == -1 || actualanm == -1 || actualsec == -1) return;

                byte[] newsec = movementList[actualver][actualanm][actualsec];
                movementList[actualver][actualanm].Add(newsec.ToList().ToArray());


                mov_list.Items.Add(FormatMovementListItem(newsec));
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        private void t_secdel_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int actualver = listBox1.SelectedIndex;
                int actualanm = anm_list.SelectedIndex;
                int actualsec = mov_list.SelectedIndex;

                if (fileOpen == false || actualver == -1 || actualanm == -1 || actualsec == -1) return;

                if (actualsec == mov_list.Items.Count - 1) mov_list.SelectedIndex--;
                int newselection = mov_list.SelectedIndex;

                movementList[actualver][actualanm].RemoveAt(actualsec);
                mov_list.Items.RemoveAt(actualsec);
                mov_list.SelectedIndex = newselection;

                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        private void t_saveanm_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int ver = listBox1.SelectedIndex;
                int anm = anm_list.SelectedIndex;
                if (fileOpen == false || ver == -1 || anm == -1) return;

                byte[] h = plAnmList[ver][anm];
                // "[EMPTY]" is only how the list shows an unnamed slot.
                WriteFixedString(h, 0x00, 0x20, t_planm.Text == "[EMPTY]" ? "" : t_planm.Text);
                WriteFixedString(h, 0x20, 0x20, t_anm.Text);
                WriteShortBox(h, 0x54, numericUpDown1);
                WriteShortBox(h, 0x56, t_loadsection);
                WriteShort(h, 0x58, t_1cmn.Checked ? 1 : 0);

                // Keep a stored nonzero flag value when the box stays checked.
                int oldFace = ReadShort(h, 0x5A);
                WriteShort(h, 0x5A, t_flag1.Checked ? (oldFace > 0 ? oldFace : 2) : 0);
                int[] flagOffsets = { 0x5C, 0x5E, 0x60 };
                CheckBox[] flagBoxes = { t_flag2, t_flag3, t_flag4 };
                for (int i = 0; i < flagOffsets.Length; i++)
                {
                    int old = ReadShort(h, flagOffsets[i]);
                    WriteShort(h, flagOffsets[i], flagBoxes[i].Checked ? (old != 0 ? old : 1) : 0);
                }

                WriteShortBox(h, 0x62, t_cpuReach);
                WriteShortBox(h, 0x64, t_cpuMin);
                WriteShortBox(h, 0x66, t_cpuMax);

                // Dropdowns left on an unlisted value keep the stored value.
                if (t_direction.SelectedIndex >= 0) WriteShort(h, 0x68, t_direction.SelectedIndex);
                if (t_linkCondition.SelectedIndex >= 0) WriteShort(h, 0x6A, t_linkCondition.SelectedIndex - 1);
                if (t_condition.SelectedIndex >= 0) WriteShort(h, 0x6C, t_condition.SelectedIndex);
                WriteShortBox(h, 0x6E, t_length);
                WriteShortBox(h, 0x70, t_btnpress);
                if (comboBoxCondition2.SelectedIndex >= 0) WriteShort(h, 0x72, comboBoxCondition2.SelectedIndex);

                WriteFixedString(h, 0x74, 0x20, t_prevanm1.Text);
                WriteFixedString(h, 0x94, 0x20, t_prevanm2.Text);
                WriteFixedString(h, 0xB4, 0x20, t_prevanm3.Text);

                anm_list.Items[anm] = t_planm.Text;
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        private void t_savesec_Click(object sender, EventArgs e)
        {
            if(fileOpen)
            {
                int ind = mov_list.SelectedIndex;
                int ver = listBox1.SelectedIndex;
                int anm = anm_list.SelectedIndex;
                if (fileOpen == false || ind == -1 || ver == -1 || anm == -1) return;

                byte[] old = movementList[ver][anm][ind];
                int function = t_function.SelectedIndex >= 0 ? t_function.SelectedIndex : BitConverter.ToUInt16(old, 0x22);
                bool damage = HasDamageBlock(function, t_dmgid.Text);
                byte[] m = new byte[damage ? DamageEntrySize : MotionEntrySize];
                Array.Copy(old, m, Math.Min(old.Length, m.Length));

                WriteFixedString(m, 0x00, 0x20, t_hitboxid.Text);
                WriteShortBox(m, 0x20, t_timing1, true);
                WriteShort(m, 0x22, function);
                WriteShortBox(m, 0x24, t_param1_1);
                WriteShortBox(m, 0x26, t_param2_1);
                WriteShortBox(m, 0x28, t_param3_1);
                WriteShortBox(m, 0x2A, t_param5);
                WriteFloatBox(m, 0x2C, t_param3);

                if (damage)
                {
                    WriteFixedString(m, 0x40, 0x40, t_dmgid.Text);
                    if (t_hiteffect.SelectedIndex >= 0) WriteShort(m, 0x82, t_hiteffect.SelectedIndex);
                    WriteShortBox(m, 0x84, t_hitSound);
                    if (t_dmgcond.SelectedIndex >= 0) WriteShort(m, 0x86, t_dmgcond.SelectedIndex);
                    WriteFloatBox(m, 0x88, t_dmgamount);
                    WriteFloatBox(m, 0x8C, t_dmgguardamount);
                    WriteFloatBox(m, 0x90, t_pushamount);
                    WriteFloatBox(m, 0x94, t_vertpushamount);
                    WriteShortBox(m, 0x98, t_hits);
                    WriteShortBox(m, 0x9A, t_unknown);
                    WriteShortBox(m, 0x9C, t_freeze);
                }
                movementList[ver][anm][ind] = m;
                ReloadMovementList(ver, anm);
                if (ind >= 0 && ind < mov_list.Items.Count)
                    mov_list.SelectedIndex = ind;
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        private byte[] BuildVerChunkData(int index)
        {
            byte[] output = new byte[0];
            byte[] header = new byte[0x44];
            header[0x04] = 0x76;
            header[0x05] = 0x65;
            header[0x06] = 0x72;
            header[0x07] = 0x30;
            header[0x08] = 0x2E;
            header[0x09] = 0x30;
            header[0x0A] = 0x30;
            header[0x0B] = 0x30;
            header = Main.b_ReplaceBytes(header, BitConverter.GetBytes(plAnmList[index].Count), 0x34);
            output = Main.b_AddBytes(output, header);

            if (index < verOldLayout.Count && verOldLayout[index])
                return (byte[])verSection[index].Clone();

            for (int y = 0; y < plAnmList[index].Count; y++)
            {
                byte[] anmHeader = (byte[])plAnmList[index][y].Clone();
                Array.Copy(BitConverter.GetBytes(movementList[index][y].Count), 0, anmHeader, 0x50, 4);
                output = Main.b_AddBytes(output, anmHeader);
                for (int z = 0; z < movementList[index][y].Count; z++)
                    output = Main.b_AddBytes(output, movementList[index][y][z]);
            }

            int dataSize = output.Length - 4;
            byte[] sizeBytes = BitConverter.GetBytes(dataSize);
            output[0] = sizeBytes[3];
            output[1] = sizeBytes[2];
            output[2] = sizeBytes[1];
            output[3] = sizeBytes[0];

            return output;
        }

        private byte[] BuildEffectChunkData()
        {
            byte[] effectSections = new byte[4];
            for (int z = 0; z < effectSecCount; z++)
            {
                byte[] newEffectSection = new byte[0x81];
                byte[] effectSectionName = new byte[0];
                effectSectionName = Main.b_AddBytes(effectSectionName, Encoding.ASCII.GetBytes(effectSecName[z]));
                newEffectSection = Main.b_ReplaceBytes(newEffectSection, effectSectionName, 0);

                byte[] effectSectionSkillName = new byte[0];
                effectSectionSkillName = Main.b_AddBytes(effectSectionSkillName, Encoding.ASCII.GetBytes(effectSecSkillName[z]));
                newEffectSection = Main.b_ReplaceBytes(newEffectSection, effectSectionSkillName, 0x40);

                byte[] effectSectionSkillEntry = new byte[0];
                effectSectionSkillEntry = Main.b_AddBytes(effectSectionSkillEntry, Encoding.ASCII.GetBytes(effectSecSkillEntry[z]));
                newEffectSection = Main.b_ReplaceBytes(newEffectSection, effectSectionSkillEntry, 0x60);

                byte[] effectSectionSkillValue = new byte[1] { (byte)effectSecSkillValue[z] };
                newEffectSection = Main.b_ReplaceBytes(newEffectSection, effectSectionSkillValue, 0x80);
                effectSections = Main.b_AddBytes(effectSections, newEffectSection);
            }

            int dataSize = effectSections.Length - 4;
            byte[] sizeBytes = BitConverter.GetBytes(dataSize);
            effectSections[0] = sizeBytes[3];
            effectSections[1] = sizeBytes[2];
            effectSections[2] = sizeBytes[1];
            effectSections[3] = sizeBytes[0];

            return effectSections;
        }

        private byte[] BuildCollisionChunkData()
        {
            byte[] collisionSections = new byte[8];
            collisionSections = Main.b_ReplaceBytes(collisionSections, BitConverter.GetBytes(collisionSecCount), 4);
            for (int z = 0; z < collisionSecCount; z++)
            {
                byte[] newCollisionSection = new byte[0x5C];

                newCollisionSection = Main.b_ReplaceBytes(newCollisionSection, BitConverter.GetBytes(collisionSecTypeValue[z]), 0x00);
                newCollisionSection = Main.b_ReplaceBytes(newCollisionSection, BitConverter.GetBytes(collisionSecStateValue[z]), 0x04);
                newCollisionSection = Main.b_ReplaceBytes(newCollisionSection, BitConverter.GetBytes(collisionSecEnablerBoneValue[z]), 0x08);
                newCollisionSection = Main.b_ReplaceBytes(newCollisionSection, BitConverter.GetBytes(z + 1), 0x0C);

                if (collisionSecEnablerBoneValue[z] == 0)
                {
                    byte[] collisionSectionHitbox = new byte[0];
                    collisionSectionHitbox = Main.b_AddBytes(collisionSectionHitbox, Encoding.ASCII.GetBytes(collisionSecBoneName[z]));
                    newCollisionSection = Main.b_ReplaceBytes(newCollisionSection, collisionSectionHitbox, 0x10);
                }

                byte[] collisionRadius = BitConverter.GetBytes(collisionSecRadiusValue[z]);
                byte[] collisionYPos = BitConverter.GetBytes(collisionSecYPosValue[z]);
                byte[] collisionZPos = BitConverter.GetBytes(collisionSecZPosValue[z]);
                for (int k = 0; k < 4; k++)
                {
                    newCollisionSection = Main.b_ReplaceBytes(newCollisionSection, new byte[1] { collisionRadius[k] }, 0x50 + k);
                    newCollisionSection = Main.b_ReplaceBytes(newCollisionSection, new byte[1] { collisionYPos[k] }, 0x54 + k);
                    newCollisionSection = Main.b_ReplaceBytes(newCollisionSection, new byte[1] { collisionZPos[k] }, 0x58 + k);
                }

                collisionSections = Main.b_AddBytes(collisionSections, newCollisionSection);
            }

            int dataSize = collisionSections.Length - 4;
            byte[] sizeBytes = BitConverter.GetBytes(dataSize);
            collisionSections[0] = sizeBytes[3];
            collisionSections[1] = sizeBytes[2];
            collisionSections[2] = sizeBytes[1];
            collisionSections[3] = sizeBytes[0];

            return collisionSections;
        }

        private byte[] BuildPrmEtcChunkData()
        {
            byte[] prmEtcSections = new byte[4];
            for (int z = 0; z < prmEtcSecCount; z++)
            {
                byte[] newPrmEtcSection = new byte[0x20];
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes((short)prmEtcCancelFrameValues[z]), 0x00);
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes((short)prmEtcAirLengthValues[z]), 0x02);
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes((short)prmEtcCircularAccelerationStartFrameValues[z]), 0x04);
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes((short)prmEtcCircularAccelerationEndFrameValues[z]), 0x06);
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes(prmEtcCircularAccelerationSpeedValues[z]), 0x08);
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes(prmEtcCircularAccelerationSpeedDropoffValues[z]), 0x0C);
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes(prmEtcCircularAccelerationSpeedMaxValues[z]), 0x10);
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes((short)prmEtcForwardAccelerationStartFrameValues[z]), 0x14);
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes((short)prmEtcForwardAccelerationEndFrameValues[z]), 0x16);
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes(prmEtcForwardAccelerationSpeedValues[z]), 0x18);
                newPrmEtcSection = Main.b_ReplaceBytes(newPrmEtcSection, BitConverter.GetBytes(prmEtcPaddingValues[z]), 0x1C);
                prmEtcSections = Main.b_AddBytes(prmEtcSections, newPrmEtcSection);
            }

            int dataSize = prmEtcSections.Length - 4;
            byte[] sizeBytes = BitConverter.GetBytes(dataSize);
            prmEtcSections[0] = sizeBytes[3];
            prmEtcSections[1] = sizeBytes[2];
            prmEtcSections[2] = sizeBytes[1];
            prmEtcSections[3] = sizeBytes[0];
            return prmEtcSections;
        }

        private void SaveWithBackend(string outputPath)
        {
            string sourcePath = filePath;
            using (XfbinParserBackend backend = new XfbinParserBackend(sourcePath))
            {
                for (int i = 0; i < verChunkNames.Count && i < plAnmList.Count && i < verChunkPaths.Count; i++)
                {
                    backend.UpsertBinaryChunk(verChunkNames[i], verChunkNames[i], verChunkPaths[i], BuildVerChunkData(i));
                }

                foreach (string removedChunkName in removedVerChunkNames.Distinct(StringComparer.OrdinalIgnoreCase).ToList())
                    backend.DeleteBinaryChunk(removedChunkName);

                if (!string.IsNullOrWhiteSpace(effectChunkName) && !string.IsNullOrWhiteSpace(effectChunkPath) && effectSecFound)
                {
                    byte[] effectData = BuildEffectChunkData();
                    if (loadedEffectBuild == null || !effectData.SequenceEqual(loadedEffectBuild))
                        backend.UpsertBinaryChunk(effectChunkName, effectChunkName, effectChunkPath, effectData);
                }

                if (!string.IsNullOrWhiteSpace(collisionChunkName) && !string.IsNullOrWhiteSpace(collisionChunkPath) && collisionSecCount > 0)
                {
                    byte[] collisionData = BuildCollisionChunkData();
                    if (loadedCollisionBuild == null || !collisionData.SequenceEqual(loadedCollisionBuild))
                        backend.UpsertBinaryChunk(collisionChunkName, collisionChunkName, collisionChunkPath, collisionData);
                }

                if (!string.IsNullOrWhiteSpace(prmEtcChunkName) && !string.IsNullOrWhiteSpace(prmEtcChunkPath) && (prmEtcSecCount > 0 || prmEtcChanged))
                    backend.UpsertBinaryChunk(prmEtcChunkName, prmEtcChunkName, prmEtcChunkPath, BuildPrmEtcChunkData());

                backend.RepackTo(outputPath);
            }

            filePath = outputPath;
            fileBytes = File.ReadAllBytes(outputPath);
            removedVerChunkNames.Clear();
            loadedEffectBuild = effectSecFound ? BuildEffectChunkData() : null;
            loadedCollisionBuild = collisionSecCount > 0 ? BuildCollisionChunkData() : null;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                if (File.Exists(filePath + ".backup")) File.Delete(filePath + ".backup");
                File.Copy(filePath, filePath + ".backup");
                SaveWithBackend(filePath);
                MessageBox.Show("File saved to " + filePath);
            }
            else
            {
                MessageBox.Show("You need to open file first!");
            }
        }

        private void AutoSave()
        {
            if (File.Exists(filePath + ".backup")) File.Delete(filePath + ".backup");
            File.Copy(filePath, filePath + ".backup");
            SaveWithBackend(filePath);
        }
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileAs();
        }

        public void SaveFileAs(string basepath = "") {
            if (fileOpen) {
                SaveFileDialog s = new SaveFileDialog();
                {
                    s.DefaultExt = ".xfbin";
                    s.Filter = "*.xfbin|*.xfbin";
                }
                if (basepath != "")
                    s.FileName = basepath;
                else
                    s.ShowDialog();

                if (s.FileName != "") {
                    SaveWithBackend(s.FileName);
                    if (basepath == "")
                        MessageBox.Show("File saved to " + filePath);
                }
            } else {
                MessageBox.Show("You need to open file first!");
            }
        }

        private void t_add_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int actualver = listBox1.SelectedIndex;

                if (fileOpen == false || actualver == -1) return;
                if (IsOldLayoutSection(actualver)) return;

                byte[] newsec = new byte[0xD4];
                // CPU distances: -1 uses the game's defaults.
                WriteShort(newsec, 0x62, -1);
                WriteShort(newsec, 0x64, -1);
                WriteShort(newsec, 0x66, -1);
                WriteShort(newsec, 0x6A, -1);
                WriteShort(newsec, 0x6E, -1);
                WriteShort(newsec, 0x70, -1);
                plAnmList[actualver].Add(newsec);
                movementList[actualver].Add(new List<byte[]>());
                anm_list.Items.Add("[EMPTY]");
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        private void t_dup_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int actualver = listBox1.SelectedIndex;
                int actualanm = anm_list.SelectedIndex;

                if (fileOpen == false || actualver == -1 || actualanm == -1) return;

                //byte[] newsec = plAnmList[actualver][actualanm];
                //List<byte[]> newsec_2 = movementList[actualver][actualanm];

                //plAnmList[actualver].Add(newsec);
                //movementList[actualver].Add(movementList[actualver][actualanm].ToList());


                int length = plAnmList[actualver][actualanm].Length;
                byte[] newsec = new byte[length];
                plAnmList[actualver][actualanm].CopyTo(newsec, 0);
                List<byte[]> newsec_3 = new List<byte[]>();
                int count = movementList[actualver][actualanm].Count;
                for (int i = 0; i < count; i++)
                {
                    length = movementList[actualver][actualanm][i].Length;
                    byte[] newsec_2 = new byte[length];
                    movementList[actualver][actualanm][i].CopyTo(newsec_2, 0);
                    newsec_3.Add(newsec_2);
                }
                plAnmList[actualver].Insert(actualanm, newsec);
                movementList[actualver].Insert(actualanm, newsec_3);
                //movementList[actualver].Insert(actualanm, movementList[actualver][actualanm]);


                anm_list.Items.Insert(actualanm, Main.b_ReadString(newsec, 0));
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        private void t_del_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int actualver = listBox1.SelectedIndex;
                int actualanm = anm_list.SelectedIndex;

                if (fileOpen != true || listBox1.SelectedIndex != -1 || anm_list.SelectedIndex != -1)
                {
                    anm_list.SelectedIndex--;
                    anm_list.Items.RemoveAt(actualanm);
                    plAnmList[actualver].RemoveAt(actualanm);
                    movementList[actualver].RemoveAt(actualanm);
                }
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        void CloseFile(bool message = false, bool closePath = true)
        {
            if(message)
            {
                DialogResult r = MessageBox.Show("Are you sure you want to close this file?", "", MessageBoxButtons.YesNo);

                if (r == DialogResult.No) return;
            }
            editCollisionOfPlayerToolStripMenuItem.Enabled = false;
            if (closePath)
                filePath = "";
            fileOpen = false;
            effectSecFound = false;
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            anm_list.Items.Clear();
            mov_list.Items.Clear();

            fileBytes = new byte[0];

            verSection.Clear();
            verOldLayout.Clear();
            anmCount.Clear();
            anmSection.Clear();
            verList.Clear();
            verLength.Clear();
            verChunkNames.Clear();
            verChunkPaths.Clear();
            removedVerChunkNames.Clear();
            plAnmList.Clear();
            movementList.Clear();
            if (prmSectionAddComboBox != null)
                prmSectionAddComboBox.Items.Clear();
            effectSecName.Clear();
            effectSecSkillName.Clear();
            effectSecSkillEntry.Clear();
            effectSecSkillValue.Clear();
            effectChunkName = "";
            effectChunkPath = "";
            collisionChunkName = "";
            collisionChunkPath = "";
            collisionChanged = false;
            collisionSecTypeValue.Clear();
            collisionSecStateValue.Clear();
            collisionSecEnablerBoneValue.Clear();
            collisionSecRadiusValue.Clear();
            collisionSecYPosValue.Clear();
            collisionSecZPosValue.Clear();
            collisionSecBoneName.Clear();
            prmEtcChunkName = "";
            prmEtcChunkPath = "";
            prmEtcChanged = false;
            prmEtcSecLength = 0;
            prmEtcSecCount = 0;
            ClearPrmEtcValues();
            editPrmEtcToolStripMenuItem.Enabled = false;

            t_planm.Text = "";
            t_anm.Text = "";
            t_loadsection.Value = 0;
            t_1cmn.Checked = false;
            t_flag1.Checked = false;
            t_flag2.Checked = false;
            t_flag3.Checked = false;
            t_flag4.Checked = false;
            t_prevanm1.Text = "";
            t_prevanm2.Text = "";
            t_prevanm3.Text = "";
            t_direction.SelectedIndex = 0;
            t_condition.SelectedIndex = -1;
            t_linkCondition.SelectedIndex = -1;
            t_length.Value = 0;
            t_btnpress.Value = 0;
            numericUpDown1.Value = 0;
            comboBoxCondition2.SelectedIndex = -1;
            t_hitboxid.Text = "";
            t_dmgid.Text = "";
            t_hiteffect.SelectedIndex = -1;
            t_dmgcond.SelectedIndex = -1;
            t_function.SelectedIndex = -1;
            t_timing1.Value = 0;
            t_param1_1.Value = 0;
            t_param2_1.Value = 0;
            t_param3_1.Value = 0;
            t_dmgamount.Value = 0;
            t_dmgguardamount.Value = 0;
            t_pushamount.Value = 0;
            t_vertpushamount.Value = 0;
            t_hits.Value = 0;
            t_freeze.Value = 0;
            t_unknown.Value = 0;
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(fileOpen) CloseFile(true);
        }

        void SwitchPlAnmAndMove(int actualver, int actualanm, int switchnum)
        {
            // Switch pl anm
            byte[] thisplanm = plAnmList[actualver][actualanm];
            plAnmList[actualver][actualanm] = plAnmList[actualver][switchnum];
            plAnmList[actualver][switchnum] = thisplanm;

            string planmname = anm_list.Items[actualanm].ToString();
            anm_list.Items[actualanm] = anm_list.Items[switchnum].ToString();
            anm_list.Items[switchnum] = planmname;

            // Switch movementList
            List<byte[]> anmmov = movementList[actualver][actualanm];
            movementList[actualver][actualanm] = movementList[actualver][switchnum];
            movementList[actualver][switchnum] = anmmov;

            anm_list.SelectedIndex = switchnum;
        }

        private void b_moveuppl_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int actualver = listBox1.SelectedIndex;
                int actualanm = anm_list.SelectedIndex;

                if (fileOpen == false || actualver == -1 || actualanm == -1) return;

                if (actualanm != 0)
                {
                    int switchnum = actualanm - 1;

                    SwitchPlAnmAndMove(actualver, actualanm, switchnum);
                }
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }    
            else
            {
                MessageBox.Show("Open prm file");
            }    
        }

        private void b_movedownpl_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int actualver = listBox1.SelectedIndex;
                int actualanm = anm_list.SelectedIndex;

                if (fileOpen == false || actualver == -1 || actualanm == -1) return;

                if (actualanm != anm_list.Items.Count - 1)
                {
                    int switchnum = actualanm + 1;

                    SwitchPlAnmAndMove(actualver, actualanm, switchnum);
                }
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        void SwitchMove(int actualver, int actualanm, int actualmov, int switchmov)
        {
            // Switch movementList
            byte[] mov = movementList[actualver][actualanm][actualmov];
            movementList[actualver][actualanm][actualmov] = movementList[actualver][actualanm][switchmov];
            movementList[actualver][actualanm][switchmov] = mov;

            ReloadMovementList(actualver, actualanm);
            mov_list.SelectedIndex = switchmov;
        }

        private void b_moveupmov_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int actualver = listBox1.SelectedIndex;
                int actualanm = anm_list.SelectedIndex;
                int actualmov = mov_list.SelectedIndex;

                if (fileOpen == false || actualver == -1 || actualanm == -1 || actualmov == -1) return;

                if (actualmov != 0)
                {
                    int switchnum = actualmov - 1;

                    SwitchMove(actualver, actualanm, actualmov, switchnum);
                }
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        private void b_movedownmov_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                int actualver = listBox1.SelectedIndex;
                int actualanm = anm_list.SelectedIndex;
                int actualmov = mov_list.SelectedIndex;

                if (fileOpen == false || actualver == -1 || actualanm == -1 || actualmov == -1) return;

                if (actualmov < mov_list.Items.Count - 1)
                {
                    int switchnum = actualmov + 1;

                    SwitchMove(actualver, actualanm, actualmov, switchnum);
                }
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
            else
            {
                MessageBox.Show("Open prm file");
            }
        }

        private void movSortButton_Click(object sender, EventArgs e)
        {
            if (!fileOpen)
            {
                MessageBox.Show("Open prm file");
                return;
            }

            int actualver = listBox1.SelectedIndex;
            int actualanm = anm_list.SelectedIndex;
            if (actualver == -1 || actualanm == -1)
                return;

            DialogResult result = MessageBox.Show(
                "When sorting frame timings it can lead to unintended issues. Are you sure?",
                "Sort movement entries",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            List<byte[]> sorted = movementList[actualver][actualanm]
                .OrderBy(x => Main.b_ReadIntFromTwoBytes(x, 0x20))
                .ToList();

            movementList[actualver][actualanm] = sorted;
            ReloadMovementList(actualver, actualanm);
            if (mov_list.Items.Count > 0)
                mov_list.SelectedIndex = 0;

            if (autosave.Checked)
                AutoSave();
        }

        private void setCubemanToEveryANMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ver = listBox1.SelectedIndex;
            if (ver == -1) return;

            for(int x = 0; x < plAnmList[ver].Count; x++)
            {
                plAnmList[ver][x][0x58] = 1;
            }

            if (plAnmList[ver].Count > 0) t_1cmn.Checked = true;
        }

        private void setCubemanOffInAllPlanmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ver = listBox1.SelectedIndex;
            if (ver == -1) return;

            for (int x = 0; x < plAnmList[ver].Count; x++)
            {
                plAnmList[ver][x][0x58] = 0;
            }

            if(plAnmList[ver].Count > 0) t_1cmn.Checked = false;
        }

        private void t_hiteffect_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void prmSectionAddButton_Click(object sender, EventArgs e)
        {
            AddPrmSection();
        }

        private void prmSectionDeleteButton_Click(object sender, EventArgs e)
        {
            DeletePrmSection();
        }

        private void t_function_SelectedIndexChanged(object sender, EventArgs e)
        {
            DamageFunctionEnabler();
        }
        public void DamageFunctionEnabler()
        {
            bool enabled = HasDamageBlock(t_function.SelectedIndex, t_dmgid.Text);
            Control[] damageControls = { t_dmgamount, t_pushamount, t_vertpushamount, t_hits, t_dmgguardamount, t_freeze, t_unknown, t_dmgcond, t_hiteffect, t_hitSound };
            foreach (Control c in damageControls)
                c.Enabled = enabled;
            ApplyFunctionParams();
        }

        private struct ParamSlot
        {
            public Label Label;
            public Control Box;
            public string DefaultLabel;
            public string DefaultTip;
        }

        private ParamSlot[] paramSlots;
        private string functionDefaultTip;

        // Drops a trailing "(...)" hint when the name is wider than its label; the tooltip keeps the full name.
        private static string FitLabel(Label label, string text)
        {
            int cut = text.LastIndexOf(" (");
            if (cut > 0 && TextRenderer.MeasureText(text, label.Font).Width > label.Width)
                return text.Substring(0, cut) + ":";
            return text;
        }

        // Renames the event's fields for the selected function and turns off the ones
        // the game never reads for it. Values in turned-off fields are still saved unchanged.
        private void ApplyFunctionParams()
        {
            if (paramSlots == null)
            {
                Label[] labels = { label4, label12, label13, label29, label25, label_param5 };
                Control[] boxes = { t_hitboxid, t_param1_1, t_param2_1, t_param3_1, t_param3, t_param5 };
                paramSlots = new ParamSlot[labels.Length];
                for (int i = 0; i < labels.Length; i++)
                    paramSlots[i] = new ParamSlot { Label = labels[i], Box = boxes[i], DefaultLabel = labels[i].Text, DefaultTip = toolTip1.GetToolTip(boxes[i]) };
                functionDefaultTip = toolTip1.GetToolTip(t_function);
            }

            MotionEventInfo info = t_function.SelectedIndex >= 0 ? MotionEventParams.Get(t_function.SelectedIndex) : null;
            string[] names = info == null ? null : new[] { info.Text, info.P1, info.P2, info.P3, info.P4, null };
            toolTip1.SetToolTip(t_function, info == null ? functionDefaultTip : info.Description);

            for (int i = 0; i < paramSlots.Length; i++)
            {
                ParamSlot slot = paramSlots[i];
                bool isParam5 = i == paramSlots.Length - 1;
                if (names == null)
                {
                    slot.Label.Text = slot.DefaultLabel;
                    slot.Box.Enabled = !isParam5;
                    toolTip1.SetToolTip(slot.Label, null);
                    toolTip1.SetToolTip(slot.Box, slot.DefaultTip);
                    continue;
                }
                string name = names[i];
                slot.Label.Text = FitLabel(slot.Label, (name ?? "Unused") + ":");
                slot.Box.Enabled = name != null;
                string tip = name == null
                    ? "Not used by this function. The stored value is kept when saving."
                    : name + Environment.NewLine + info.Description;
                toolTip1.SetToolTip(slot.Label, tip);
                toolTip1.SetToolTip(slot.Box, tip);
            }
        }
        private void t_dmgid_TextChanged(object sender, EventArgs e)
        {
            DamageFunctionEnabler();
        }

        private void Tool_MovesetCoder_Load(object sender, EventArgs e)
        {
            DamageFunctionEnabler();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void t_param1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //if (fileOpen)
            //{
                
            //    //int actualver = listBox1.SelectedIndex;
            //    //int actualanm = anm_list.SelectedIndex;

            //    //if (fileOpen == false || actualver == -1 || actualanm == -1) return;

            //    //int length = plAnmList[actualver][actualanm].Length;

            //    //plAnmList[actualver][actualanm].CopyTo(newsec, 0);
            //    //List<byte[]> newsec_3 = new List<byte[]>();
            //    //int count = movementList[actualver][actualanm].Count;
            //    //for (int i = 0; i < count; i++)
            //    //{
            //    //    length = movementList[actualver][actualanm][i].Length;
            //    //    byte[] newsec_2 = new byte[length];
            //    //    movementList[actualver][actualanm][i].CopyTo(newsec_2, 0);
            //    //    newsec_3.Add(newsec_2);
            //    //}
            //    //plAnmList[actualver].Insert(actualanm, newsec);
            //    //movementList[actualver].Insert(actualanm, newsec_3);
            //    ////movementList[actualver].Insert(actualanm, movementList[actualver][actualanm]);


            //    //anm_list.Items.Insert(actualanm, Main.b_ReadString(newsec, 0));
            //}
            //else
            //{
            //    MessageBox.Show("Open prm file");
            //}
        }

        private void t_dmgamount_ValueChanged(object sender, EventArgs e)
        {

        }

        private void t_pushamount_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            if (effectSecFound)
            {
                int insertIndex = effectSecName.Count;
                if (effectSecName.Count > 0 && IsEffectTerminator(effectSecName.Count - 1))
                    insertIndex = effectSecName.Count - 1;

                effectSecName.Insert(insertIndex, t_skillSectionName.Text);
                effectSecSkillName.Insert(insertIndex, t_skillFileName.Text);
                effectSecSkillEntry.Insert(insertIndex, t_skillEntry.Text);
                effectSecSkillValue.Insert(insertIndex, (int)t_skillValue.Value);
                for (int i = 0; i < effectVisibleIndices.Count; i++)
                {
                    if (effectVisibleIndices[i] >= insertIndex)
                        effectVisibleIndices[i]++;
                }
                int visibleInsertIndex = effectVisibleIndices.Count;
                if (insertIndex < effectSecName.Count - 1 && effectSecName.Count > 0 && IsEffectTerminator(effectSecName.Count - 1))
                    visibleInsertIndex = effectVisibleIndices.Count;
                else
                    visibleInsertIndex = effectVisibleIndices.Count;
                effectVisibleIndices.Add(insertIndex);
                listBox2.Items.Insert(listBox2.Items.Count, t_skillSectionName.Text);
                listBox2.SelectedIndex = listBox2.Items.Count - 1;
                effectSecCount++;
                if (autosave.Checked == true)
                {
                    AutoSave();
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (effectSecFound)
            {
                if (listBox2.SelectedIndex != -1)
                {
                    int actualIndex = GetEffectActualIndexFromVisibleIndex(listBox2.SelectedIndex);
                    if (actualIndex == -1)
                        return;

                    effectSecName[actualIndex] = t_skillSectionName.Text;
                    effectSecSkillName[actualIndex] = t_skillFileName.Text;
                    effectSecSkillEntry[actualIndex] = t_skillEntry.Text;
                    effectSecSkillValue[actualIndex] = (int)t_skillValue.Value;
                    listBox2.Items[listBox2.SelectedIndex] = t_skillSectionName.Text;
                    if (autosave.Checked == true)
                    {
                        AutoSave();
                    }
                }
                else
                {
                    MessageBox.Show("Select effect entry");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (effectSecFound)
            {
                if (listBox2.SelectedIndex != -1)
                {
                    int visibleIndex = listBox2.SelectedIndex;
                    int actualIndex = GetEffectActualIndexFromVisibleIndex(visibleIndex);
                    if (actualIndex == -1)
                        return;

                    effectSecName.RemoveAt(actualIndex);
                    effectSecSkillName.RemoveAt(actualIndex);
                    effectSecSkillEntry.RemoveAt(actualIndex);
                    effectSecSkillValue.RemoveAt(actualIndex);
                    effectVisibleIndices.RemoveAt(visibleIndex);
                    for (int i = 0; i < effectVisibleIndices.Count; i++)
                    {
                        if (effectVisibleIndices[i] > actualIndex)
                            effectVisibleIndices[i]--;
                    }
                    listBox2.Items.RemoveAt(visibleIndex);
                    listBox2.SelectedIndex = visibleIndex - 1;
                    effectSecCount--;
                    if (autosave.Checked == true)
                    {
                        AutoSave();
                    }
                }
                else
                {
                    MessageBox.Show("Select effect entry");
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox2.SelectedIndex != -1)
            {
                int actualIndex = GetEffectActualIndexFromVisibleIndex(listBox2.SelectedIndex);
                if (actualIndex == -1)
                    return;

                t_skillSectionName.Text = effectSecName[actualIndex];
                t_skillFileName.Text = effectSecSkillName[actualIndex];
                t_skillEntry.Text = effectSecSkillEntry[actualIndex];
                t_skillValue.Value = effectSecSkillValue[actualIndex];
            }
        }

        private void autosave_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cb_hexValue_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_hexValue.Checked == true)
            {
                t_timing1.Hexadecimal = true;
                t_param1_1.Hexadecimal = true;
                t_param2_1.Hexadecimal = true;
                t_param3_1.Hexadecimal = true;
                t_param5.Hexadecimal = true;
                t_freeze.Hexadecimal = true;
                t_unknown.Hexadecimal = true;
                t_hits.Hexadecimal = true;
                t_loadsection.Hexadecimal = true;
                t_length.Hexadecimal = true;
                t_btnpress.Hexadecimal = true;
                numericUpDown1.Hexadecimal = true;
            }
            else
            {
                t_timing1.Hexadecimal = false;
                t_param1_1.Hexadecimal = false;
                t_param2_1.Hexadecimal = false;
                t_param3_1.Hexadecimal = false;
                t_param5.Hexadecimal = false;
                t_freeze.Hexadecimal = false;
                t_unknown.Hexadecimal = false;
                t_hits.Hexadecimal = false;
                t_loadsection.Hexadecimal = false;
                t_length.Hexadecimal = false;
                t_btnpress.Hexadecimal = false;
                numericUpDown1.Hexadecimal = false;
            }
        }

        private void editCollisionOfPlayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                OpenPositionEditor();
            }
            else
            {
                MessageBox.Show("No file loaded...");
            }
        }
        public void OpenPositionEditor()
        {

            Tool_playerCollisionEditor t = new Tool_playerCollisionEditor(this, collisionSecTypeValue, collisionSecStateValue, collisionSecEnablerBoneValue, collisionSecRadiusValue, collisionSecYPosValue, collisionSecZPosValue, collisionSecBoneName, collisionSecCount);
            t.ShowDialog();
        }

        private void editPrmEtcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fileOpen)
            {
                OpenPrmEtcEditor();
            }
            else
            {
                MessageBox.Show("No file loaded...");
            }
        }

        public void OpenPrmEtcEditor()
        {
            Tool_PRMEtcEditor t = new Tool_PRMEtcEditor(
                this,
                prmEtcCancelFrameValues,
                prmEtcAirLengthValues,
                prmEtcCircularAccelerationStartFrameValues,
                prmEtcCircularAccelerationEndFrameValues,
                prmEtcCircularAccelerationSpeedValues,
                prmEtcCircularAccelerationSpeedDropoffValues,
                prmEtcCircularAccelerationSpeedMaxValues,
                prmEtcForwardAccelerationStartFrameValues,
                prmEtcForwardAccelerationEndFrameValues,
                prmEtcForwardAccelerationSpeedValues,
                prmEtcPaddingValues,
                prmEtcSecCount);
            t.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            index1 = listBox1.SelectedIndex;
            index2 = anm_list.SelectedIndex;
            index3 = mov_list.SelectedIndex;
            if (fileOpen) CloseFile(false,false);
            else CloseFile();

            OpenFile(filePath);
            listBox1.SelectedIndex = index1;
            anm_list.SelectedIndex = index2;
            mov_list.SelectedIndex = index3;
        }

        private void pRMPortToolToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Tool_PortPRM t = new Tool_PortPRM(this, fileOpen, sectionnames);
            t.Show();
        }

        private void listOfAllSectionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PRMEditorInfo t = new PRMEditorInfo();
            t.Show();
        }

        private void infoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This tool will help you to edit moveset of any character. Find prm file of your character in data/spc folder so you can start edit it.");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                if (anm_list.SelectedIndex != -1)
                {
                    byte[] CopiedCode = plAnmList[listBox1.SelectedIndex][anm_list.SelectedIndex];
                    for (int i=0; i<movementList[listBox1.SelectedIndex][anm_list.SelectedIndex].Count; i++)
                    {
                        CopiedCode = Main.b_AddBytes(CopiedCode, movementList[listBox1.SelectedIndex][anm_list.SelectedIndex][i]);
                    }
                    string convertedCode = "";
                    for (int i=0; i<CopiedCode.Length; i++)
                    {
                        convertedCode = convertedCode + CopiedCode[i].ToString("X2");
                    }
                    Clipboard.SetText(convertedCode);
                }
                else
                {
                    MessageBox.Show("Select PL_ANM section which you want to copy to buffer.");
                }
            }
            else
            {
                MessageBox.Show("Select Ver section");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int a = listBox1.SelectedIndex;
            if (a == -1)
            {
                MessageBox.Show("Select Ver section before pasting code!");
                return;
            }
            if (IsOldLayoutSection(a)) return;
            if (Clipboard.GetText() == "")
            {
                MessageBox.Show("Buffer is empty");
                return;
            }

            byte[] data = Main.b_StringToBytes(Clipboard.GetText());
            byte[] header;
            List<byte[]> entries;
            int end;
            if (!TryReadAnmBlock(data, 0, out header, out entries, out end) || end != data.Length)
            {
                MessageBox.Show("Wrong format of PL_ANM section");
                return;
            }

            string name = ReadFixedString(header, 0, 0x20);
            anm_list.Items.Add(name == "" ? "[EMPTY]" : name);
            plAnmList[a].Add(header);
            movementList[a].Add(entries);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                if (anm_list.SelectedIndex != -1)
                {
                    if (mov_list.SelectedIndex != -1)
                    {
                        byte[] CopiedCode = movementList[listBox1.SelectedIndex][anm_list.SelectedIndex][mov_list.SelectedIndex];
                        string convertedCode = "";
                        for (int i = 0; i < CopiedCode.Length; i++)
                        {
                            convertedCode = convertedCode + CopiedCode[i].ToString("X2");
                        }
                        Clipboard.SetText(convertedCode);
                    }
                    else
                    {
                        MessageBox.Show("Select movement section which you want to copy to buffer.");
                    }
                }
                else
                {
                    MessageBox.Show("Select PL_ANM section which you want to copy to buffer.");
                }
            }
            else
            {
                MessageBox.Show("Select Ver section");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                if (anm_list.SelectedIndex != -1)
                {
                    if (mov_list.SelectedIndex != -1)
                    {
                        if (Clipboard.GetText() != "")
                        {
                            byte[] newsec = Main.b_StringToBytes(Clipboard.GetText());
                            if (newsec.Length >= 0x40 && newsec.Length <= 0xA0)
                            {
                                movementList[listBox1.SelectedIndex][anm_list.SelectedIndex][mov_list.SelectedIndex] = newsec;
                                int index = mov_list.SelectedIndex;
                                mov_list.SelectedIndex = -1;
                                mov_list.SelectedIndex = index;


                            }
                            else
                            {
                                MessageBox.Show("Wrong format of section");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Buffer is empty");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Select movement section");
                    }
                }
                else
                {
                    MessageBox.Show("Select PL_ANM section.");
                }
            }
            else
            {
                MessageBox.Show("Select VER section.");
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                if (anm_list.SelectedIndex != -1)
                {
                    if (Clipboard.GetText() != "")
                    {
                        byte[] newsec = Main.b_StringToBytes(Clipboard.GetText());
                        if (newsec.Length >= 0x40 && newsec.Length <= 0xA0)
                        {
                            movementList[listBox1.SelectedIndex][anm_list.SelectedIndex].Add(newsec);


                            mov_list.Items.Add(FormatMovementListItem(newsec));
                            mov_list.SelectedIndex = -1;
                            mov_list.SelectedIndex = mov_list.Items.Count-1;
                        }
                        else
                        {
                            MessageBox.Show("Wrong format of section");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Buffer is empty");
                    }
                }
                else
                {
                    MessageBox.Show("Select PL_ANM section.");
                }
            }
            else
            {
                MessageBox.Show("Select VER section.");
            }
        }

        private void label21_Click(object sender, EventArgs e)
        {

        }
    }
}
