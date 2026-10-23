using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Tools
{
    public partial class Tool_PlayerDoubleEffectParamEditor : Form
    {
        private PlayerDoubleEffectParamFile document;
        private PlayerDoubleEffectChunk activeChunk;
        private int selectedEntry = -1;
        private bool loadingUi;
        private bool entryDirty;
        private bool documentDirty;
        private const string EntryClipboardPrefix = "NSUNS4.PlayerDoubleEffectEntry.v1:";

        public Tool_PlayerDoubleEffectParamEditor()
        {
            InitializeComponent();
            RefreshEntryList(-1);
        }

        private void Tool_PlayerDoubleEffectParamEditor_Load(object sender, EventArgs e)
        {
            if (document != null || string.IsNullOrWhiteSpace(Main.datawin32Path)) return;
            string path = Path.Combine(Main.datawin32Path, "spc", "WIN64", "playerDoubleEffectParam.xfbin");
            if (File.Exists(path)) OpenFile(path);
        }

        public void OpenFile(string path)
        {
            try
            {
                var opened = new PlayerDoubleEffectParamFile(path);
                if (opened.Chunks.Count != 1)
                {
                    opened.Dispose();
                    throw new InvalidDataException("This editor expects exactly one playerDoubleEffectParam data chunk.");
                }
                if (document != null) document.Dispose();
                document = opened;
                activeChunk = document.Chunks[0];
                selectedEntry = -1;
                documentDirty = entryDirty = false;
                RefreshEntryList(0);
            }
            catch (Exception ex) { ShowError("Could not open XFBIN", ex); }
        }

        private void OpenMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) == DialogResult.OK) OpenFile(openFileDialog.FileName);
        }

        private void SaveMenuItem_Click(object sender, EventArgs e) { SaveFile(false); }
        private void SaveAsMenuItem_Click(object sender, EventArgs e) { SaveFile(true); }

        private bool SaveFile(bool saveAs)
        {
            if (document == null || !CommitSelectedEntry()) return false;
            string path = document.FilePath;
            if (saveAs)
            {
                saveFileDialog.FileName = Path.GetFileName(path);
                saveFileDialog.InitialDirectory = Path.GetDirectoryName(path);
                if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return false;
                path = saveFileDialog.FileName;
            }
            try
            {
                document.Save(path);
                documentDirty = entryDirty = false;
                UpdateState();
                statusLabel.Text = "Saved " + path;
                return true;
            }
            catch (Exception ex) { ShowError("Could not save XFBIN", ex); return false; }
        }

        private void DisposeDocument()
        {
            if (document != null) { document.Dispose(); document = null; }
        }

        private void RefreshEntryList(int index)
        {
            loadingUi = true;
            entriesListBox.BeginUpdate();
            try
            {
                entriesListBox.Items.Clear();
                if (activeChunk != null)
                    foreach (var entry in activeChunk.Table.Entries) entriesListBox.Items.Add(entry);
                selectedEntry = entriesListBox.Items.Count == 0 ? -1 : Math.Max(0, Math.Min(index, entriesListBox.Items.Count - 1));
                entriesListBox.SelectedIndex = selectedEntry;
            }
            finally { entriesListBox.EndUpdate(); loadingUi = false; }
            LoadSelectedEntryIntoUi();
            UpdateState();
        }

        private void EntriesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loadingUi) return;
            int requested = entriesListBox.SelectedIndex;
            if (!CommitSelectedEntry())
            {
                loadingUi = true; entriesListBox.SelectedIndex = selectedEntry; loadingUi = false;
                return;
            }
            selectedEntry = requested;
            LoadSelectedEntryIntoUi();
            UpdateState();
        }

        private void LoadSelectedEntryIntoUi()
        {
            entryDirty = false;
            validationErrors.Clear();
            if (activeChunk == null || selectedEntry < 0) return;
            var e = activeChunk.Table.Entries[selectedEntry];
            loadingUi = true;
            try
            {
                characterIdNumeric.Value = e.CharacterId;
                boneNameTextBox.Text = e.BoneName;
                skillSlotTextBox.Text = e.SkillSlotName;
                effectOnAppearCheckBox.Checked = e.EffectOnAppear != 0;
                effectOnDisappearCheckBox.Checked = e.EffectOnDisappear != 0;
                movePlayerCheckBox.Checked = e.MovePlayerToVisibleDouble != 0;
                SelectEnum(effectSourceComboBox, (int)e.EffectSource);
                SelectEnum(orientationComboBox, (int)e.SkillOrientation);
                SelectEnum(positionSourceComboBox, (int)e.PositionSource);
                SetAnimation(animation1CheckBox, animation1TextBox, e.AnimationName1);
                SetAnimation(animation2CheckBox, animation2TextBox, e.AnimationName2);
                SetAnimation(animation3CheckBox, animation3TextBox, e.AnimationName3);
                SetAnimation(animation4CheckBox, animation4TextBox, e.AnimationName4);
                SetAnimation(animation5CheckBox, animation5TextBox, e.AnimationName5);
                unknown50TextBox.Text = FloatText(e.Unknown50);
                heightOffsetTextBox.Text = FloatText(e.EffectHeightOffset);
                collisionRadiusTextBox.Text = FloatText(e.CollisionRadius);
                soundEnabledCheckBox.Checked = e.SoundId >= 0;
                SelectEnum(soundBankComboBox, e.SoundId >= 0 ? e.SoundId >> 12 : 0);
                soundCueNumeric.Value = e.SoundId >= 0 ? e.SoundId & 0xFFF : 0;
                unknown64Numeric.Value = e.Unknown64;
                unknown68Numeric.Value = e.Unknown68;
                unknown6CNumeric.Value = e.Unknown6C;
                reserved04Numeric.Value = e.Reserved04;
                reserved74Numeric.Value = e.Reserved74;
                UpdateSoundLabel();
            }
            finally { loadingUi = false; }
        }

        private static void SetAnimation(CheckBox enabled, TextBox text, string value)
        {
            enabled.Checked = value != null;
            text.Text = value ?? string.Empty;
            text.Enabled = enabled.Checked;
        }

        private bool TryBuildEntryFromUi(out PlayerDoubleEffectEntry result)
        {
            result = activeChunk.Table.Entries[selectedEntry].Clone();
            validationErrors.Clear();
            float unknown, height, radius;
            if (!TryFloat(unknown50TextBox, result.Unknown50, out unknown) ||
                !TryFloat(heightOffsetTextBox, result.EffectHeightOffset, out height) ||
                !TryFloat(collisionRadiusTextBox, result.CollisionRadius, out radius)) return false;
            result.CharacterId = (int)characterIdNumeric.Value;
            result.BoneName = boneNameTextBox.Text;
            result.SkillSlotName = skillSlotTextBox.Text;
            result.EffectOnAppear = ReadSwitch(effectOnAppearCheckBox, result.EffectOnAppear);
            result.EffectOnDisappear = ReadSwitch(effectOnDisappearCheckBox, result.EffectOnDisappear);
            result.MovePlayerToVisibleDouble = ReadSwitch(movePlayerCheckBox, result.MovePlayerToVisibleDouble);
            result.EffectSource = (DoubleEffectSource)ReadEnum(effectSourceComboBox);
            result.SkillOrientation = (DoubleSkillOrientation)ReadEnum(orientationComboBox);
            result.PositionSource = (DoublePositionSource)ReadEnum(positionSourceComboBox);
            result.AnimationName1 = animation1CheckBox.Checked ? animation1TextBox.Text : null;
            result.AnimationName2 = animation2CheckBox.Checked ? animation2TextBox.Text : null;
            result.AnimationName3 = animation3CheckBox.Checked ? animation3TextBox.Text : null;
            result.AnimationName4 = animation4CheckBox.Checked ? animation4TextBox.Text : null;
            result.AnimationName5 = animation5CheckBox.Checked ? animation5TextBox.Text : null;
            result.Unknown50 = unknown; result.EffectHeightOffset = height; result.CollisionRadius = radius;
            result.SoundId = soundEnabledCheckBox.Checked
                ? (ReadEnum(soundBankComboBox) << 12) | (int)soundCueNumeric.Value
                : (result.SoundId < 0 ? result.SoundId : -1);
            result.Unknown64 = (int)unknown64Numeric.Value;
            result.Unknown68 = (int)unknown68Numeric.Value;
            result.Unknown6C = (int)unknown6CNumeric.Value;
            result.Reserved04 = (uint)reserved04Numeric.Value;
            result.Reserved74 = (uint)reserved74Numeric.Value;
            return true;
        }

        private bool CommitSelectedEntry()
        {
            if (!entryDirty || activeChunk == null || selectedEntry < 0) return true;
            PlayerDoubleEffectEntry entry;
            if (!TryBuildEntryFromUi(out entry)) return false;
            activeChunk.Table.Entries[selectedEntry] = entry;
            loadingUi = true;
            try { entriesListBox.Items[selectedEntry] = entry; }
            finally { loadingUi = false; }
            entryDirty = false;
            documentDirty = true;
            UpdateState();
            return true;
        }

        private void ApplyButton_Click(object sender, EventArgs e) { CommitSelectedEntry(); }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (activeChunk == null || !CommitSelectedEntry()) return;
            int index = selectedEntry < 0 ? 0 : selectedEntry + 1;
            activeChunk.Table.Entries.Insert(index, new PlayerDoubleEffectEntry());
            documentDirty = true;
            RefreshEntryList(index);
        }

        private void DuplicateButton_Click(object sender, EventArgs e)
        {
            if (activeChunk == null || selectedEntry < 0 || !CommitSelectedEntry()) return;
            int index = selectedEntry + 1;
            activeChunk.Table.Entries.Insert(index, activeChunk.Table.Entries[selectedEntry].Clone());
            documentDirty = true;
            RefreshEntryList(index);
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (activeChunk == null || selectedEntry < 0) return;
            activeChunk.Table.Entries.RemoveAt(selectedEntry);
            documentDirty = true;
            RefreshEntryList(selectedEntry);
        }

        private void EntryControl_Changed(object sender, EventArgs e)
        {
            if (loadingUi || selectedEntry < 0) return;
            animation1TextBox.Enabled = animation1CheckBox.Checked;
            animation2TextBox.Enabled = animation2CheckBox.Checked;
            animation3TextBox.Enabled = animation3CheckBox.Checked;
            animation4TextBox.Enabled = animation4CheckBox.Checked;
            animation5TextBox.Enabled = animation5CheckBox.Checked;
            UpdateSoundLabel();
            entryDirty = true;
            UpdateState();
        }

        private void UpdateSoundLabel()
        {
            bool enabled = soundEnabledCheckBox.Checked;
            soundBankComboBox.Enabled = soundCueNumeric.Enabled = enabled;
            if (!enabled) { soundDetailsLabel.Text = "Sound disabled"; return; }
            if (soundBankComboBox.SelectedIndex < 0) return;
            int bank = ReadEnum(soundBankComboBox);
            bool knownBank = bank == 0 || bank == 1 || bank == 2 || bank == 6 || bank == 7;
            int source = effectSourceComboBox.SelectedIndex < 0 ? -1 : ReadEnum(effectSourceComboBox);
            soundDetailsLabel.Text = !knownBank ? "Unrecognized bank selector (preserved). The game may ignore this sound."
                : source < 0 || source > 2 ? "Select an effect type above to allow sound playback."
                : "The cue identifies a sound within the selected bank.";
        }

        private void EntriesListBox_Format(object sender, ListControlConvertEventArgs e)
        {
            var entry = e.ListItem as PlayerDoubleEffectEntry;
            if (entry == null) return;
            string id = idFormatButton.Checked ? entry.CharacterId.ToString("X4")
                : entry.CharacterId.ToString(CultureInfo.InvariantCulture);
            e.Value = id + ": " + (string.IsNullOrEmpty(entry.BoneName) ? "<empty bone>" : entry.BoneName) + " | " + entry.SkillSlotName;
        }

        private void SortEntriesButton_Click(object sender, EventArgs e)
        {
            if (activeChunk == null || !CommitSelectedEntry()) return;
            var entries = activeChunk.Table.Entries;
            var selected = selectedEntry >= 0 ? entries[selectedEntry] : null;
            // OrderBy is stable: the game can depend on row order within the same character.
            var sorted = entries.OrderBy(entry => entry.CharacterId).ToList();
            if (entries.SequenceEqual(sorted)) return;
            entries.Clear();
            entries.AddRange(sorted);
            documentDirty = true;
            RefreshEntryList(selected == null ? -1 : entries.IndexOf(selected));
            statusLabel.Text = "Sorted by character ID. Entries with the same ID kept their order.";
        }

        private void IdFormatButton_Click(object sender, EventArgs e)
        {
            var fields = new[] { characterIdNumeric, soundCueNumeric, unknown64Numeric,
                unknown68Numeric, unknown6CNumeric, reserved04Numeric, reserved74Numeric };
            // Parse pending numeric text in the old base before changing its display.
            var values = fields.Select(field => field.Value).ToArray();
            idFormatButton.Checked = !idFormatButton.Checked;
            idFormatButton.Text = idFormatButton.Checked ? "IDs: Hex" : "IDs: Decimal";
            // Changing the display must not apply or discard pending edits.
            loadingUi = true;
            try
            {
                entriesListBox.BeginUpdate();
                for (int i = 0; i < fields.Length; i++)
                {
                    fields[i].Hexadecimal = idFormatButton.Checked;
                    fields[i].Value = values[i];
                }
                for (int i = 0; i < entriesListBox.Items.Count; i++)
                    entriesListBox.Items[i] = entriesListBox.Items[i];
                entriesListBox.SelectedIndex = selectedEntry;
            }
            finally { entriesListBox.EndUpdate(); loadingUi = false; }
        }

        private string CopySelectedEntryText()
        {
            if (activeChunk == null || selectedEntry < 0 || !CommitSelectedEntry()) return null;
            var table = new PlayerDoubleEffectTable();
            table.Entries.Add(activeChunk.Table.Entries[selectedEntry].Clone());
            // Portable, versioned text containing one binary record; no JSON or object deserialization.
            return EntryClipboardPrefix + Convert.ToBase64String(PlayerDoubleEffectParamCodec.Build(table));
        }

        private void CopyEntryButton_Click(object sender, EventArgs e)
        {
            try
            {
                string text = CopySelectedEntryText();
                if (text == null) return;
                Clipboard.SetText(text, TextDataFormat.UnicodeText);
                statusLabel.Text = "Entry copied. Paste it into any open Player Double Effect Editor.";
            }
            catch (Exception ex) { ShowError("Could not copy entry", ex); }
        }

        private void PasteEntryText(string text)
        {
            if (activeChunk == null) return;
            if (text == null || !text.StartsWith(EntryClipboardPrefix, StringComparison.Ordinal) || text.Length > 4 * 1024 * 1024)
                throw new InvalidDataException("Copy an entry from a Player Double Effect Editor first.");
            byte[] bytes;
            try { bytes = Convert.FromBase64String(text.Substring(EntryClipboardPrefix.Length)); }
            catch (FormatException) { throw new InvalidDataException("The copied entry is damaged. Copy it again."); }
            if (bytes.Length < 20 || BitConverter.ToUInt32(bytes, 4) != 1001 || BitConverter.ToUInt32(bytes, 8) != 1)
                throw new InvalidDataException("The clipboard must contain one supported player double effect entry.");
            var table = PlayerDoubleEffectParamCodec.Parse(bytes);
            if (!CommitSelectedEntry()) return;
            int index = selectedEntry < 0 ? 0 : selectedEntry + 1;
            activeChunk.Table.Entries.Insert(index, table.Entries[0].Clone());
            documentDirty = true;
            RefreshEntryList(index);
            statusLabel.Text = "Pasted entry. Save the file to keep it.";
        }

        private void PasteEntryButton_Click(object sender, EventArgs e)
        {
            try { PasteEntryText(Clipboard.GetText(TextDataFormat.UnicodeText)); }
            catch (Exception ex) { ShowError("Could not paste entry", ex); }
        }

        private void UpdateState()
        {
            bool open = document != null;
            bool selected = open && selectedEntry >= 0;
            saveMenuItem.Enabled = saveAsMenuItem.Enabled = pasteEntryButton.Enabled = open;
            addButton.Enabled = open;
            sortEntriesButton.Enabled = open && activeChunk.Table.Entries.Count > 1;
            duplicateButton.Enabled = deleteButton.Enabled = editorTabs.Enabled = applyButton.Enabled = copyEntryButton.Enabled = selected;
            entryCountLabel.Text = activeChunk == null ? "No entries loaded" : activeChunk.Table.Entries.Count + " entries";
            Text = "Player Double Effect Editor" + (open ? " - " + Path.GetFileName(document.FilePath) : string.Empty) +
                (documentDirty || entryDirty ? " *" : string.Empty);
            statusLabel.Text = open ? document.FilePath : "Open playerDoubleEffectParam.xfbin to begin.";
        }

        private static string FloatText(float value) { return value.ToString("R", CultureInfo.InvariantCulture); }

        private bool TryFloat(TextBox control, float original, out float value)
        {
            // Unedited NaN payloads and negative zero retain their exact original bits.
            if (control.Text == FloatText(original)) { value = original; return true; }
            if (float.TryParse(control.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) &&
                !float.IsInfinity(value) && !float.IsNaN(value)) return true;
            validationErrors.SetError(control, "Enter a finite 32-bit number using a decimal point or scientific notation.");
            editorTabs.SelectedTab = control.Parent as TabPage;
            control.Focus();
            return false;
        }

        private static int ReadSwitch(CheckBox control, int original)
        {
            return control.Checked == (original != 0) ? original : (control.Checked ? 1 : 0);
        }

        private static void SelectEnum(ComboBox control, int value)
        {
            string prefix = value.ToString(CultureInfo.InvariantCulture) + " - ";
            for (int i = 0; i < control.Items.Count; i++)
                if (control.Items[i].ToString().StartsWith(prefix, StringComparison.Ordinal)) { control.SelectedIndex = i; return; }
            control.SelectedIndex = control.Items.Add(prefix + "Unrecognized (preserved)");
        }

        private static int ReadEnum(ComboBox control)
        {
            string item = (string)control.SelectedItem;
            return int.Parse(item.Substring(0, item.IndexOf(" - ", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
        }

        private void ShowError(string title, Exception error)
        {
            MessageBox.Show(this, error.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    #region Document loading and saving
    internal sealed class PlayerDoubleEffectChunk
    {
        public XfbinBinaryChunkItem ContainerItem;
        public PlayerDoubleEffectTable Table;

    }

    internal sealed class PlayerDoubleEffectParamFile : IDisposable
    {
        private readonly XfbinParserBackend backend;
        public string FilePath { get; private set; }
        public readonly List<PlayerDoubleEffectChunk> Chunks = new List<PlayerDoubleEffectChunk>();

        public PlayerDoubleEffectParamFile(string path)
        {
            FilePath = Path.GetFullPath(path);
            backend = new XfbinParserBackend(FilePath, preserveContainerBytes: true);
            try
            {
                foreach (var item in backend.GetBinaryChunks().Where(PlayerDoubleEffectParamCodec.IsTargetChunk))
                    Chunks.Add(new PlayerDoubleEffectChunk { ContainerItem = item, Table = PlayerDoubleEffectParamCodec.Parse(item.BinaryData) });
                if (Chunks.Count == 0)
                    throw new InvalidDataException("No playerDoubleEffectParam binary chunk was found in this XFBIN.");
            }
            catch { backend.Dispose(); throw; }
        }

        public void Save(string path)
        {
            var edits = Chunks.ToDictionary(chunk => chunk.ContainerItem,
                chunk => PlayerDoubleEffectParamCodec.Build(chunk.Table));
            string destination = Path.GetFullPath(path);
            backend.SaveBinaryChunkEditsTo(destination, edits);
            FilePath = destination;
        }

        public void Dispose() { backend.Dispose(); }
    }
    #endregion

    #region Typed entries and binary parsing / writing
    internal enum DoubleEffectSource { Disabled = -1, PlayerEffect = 0, CommonSkill = 1, CharacterSkill = 2 }
    internal enum DoubleSkillOrientation { PlacementDefault = -1, AimAtPlayerSpine = 0, PlacementMatrix = 1 }
    internal enum DoublePositionSource { NamedBone = 0, ParentBone = 1 }

    internal sealed class PlayerDoubleEffectEntry
    {
        public int CharacterId;
        public uint Reserved04;
        public string BoneName = string.Empty;
        // Keep the original integer switches: the game tests zero/nonzero, not just 0/1.
        public int EffectOnAppear;
        public int EffectOnDisappear;
        public DoubleEffectSource EffectSource = DoubleEffectSource.Disabled;
        public DoubleSkillOrientation SkillOrientation = DoubleSkillOrientation.PlacementDefault;
        public string SkillSlotName = "DEFAULT_DOUBLE_EFFECT";
        public string AnimationName1;
        public string AnimationName2;
        public string AnimationName3;
        public string AnimationName4;
        public string AnimationName5;
        public float Unknown50 = 1f;
        public float EffectHeightOffset;
        public int SoundId = -1;
        public float CollisionRadius;
        public int MovePlayerToVisibleDouble;
        public int Unknown64;
        public int Unknown68 = 1;
        public int Unknown6C = 1;
        public DoublePositionSource PositionSource;
        public uint Reserved74;

        public PlayerDoubleEffectEntry Clone() { return (PlayerDoubleEffectEntry)MemberwiseClone(); }

        public override string ToString()
        {
            return CharacterId.ToString(CultureInfo.InvariantCulture) + ": " +
                (string.IsNullOrEmpty(BoneName) ? "<empty bone>" : BoneName) + " | " + SkillSlotName;
        }
    }

    internal sealed class PlayerDoubleEffectTable
    {
        public uint Version = 1001;
        public readonly List<PlayerDoubleEffectEntry> Entries = new List<PlayerDoubleEffectEntry>();
        internal bool EmptyTableWasNull;
        internal byte[] HeaderGap = new byte[0];
        internal byte[] PayloadTail = new byte[0];
        internal byte[] WrapperTail = new byte[0];
        internal byte[] OriginalBytes;
        internal byte[] OriginalCanonicalBytes;
    }

    /// <summary>
    /// nuccChunkBinary BODY codec. Format reference: 01 editor templates/playerDoubleEffectParam.bt.
    /// The first word is BE; the 16-byte payload header and 0x78-byte records are LE.
    /// Every pointer is a signed Int64 relative to its own field, including the table pointer.
    /// Container parsing and saving belong to XfbinParserBackend.
    /// </summary>
    internal static class PlayerDoubleEffectParamCodec
    {
        public const int RecordSize = 0x78;
        private const int HeaderSize = 20; // 4-byte wrapper + 16-byte payload header
        private static readonly Encoding TextEncoding = new UTF8Encoding(false, true);

        public static bool IsTargetChunk(XfbinBinaryChunkItem item)
        {
            if (item.ChunkType != "nuccChunkBinary") return false;
            string name = item.ChunkName ?? string.Empty;
            string path = (item.ChunkPath ?? string.Empty).Replace('\\', '/');
            string leaf = path.Substring(path.LastIndexOf('/') + 1);
            return string.Equals(name, "playerDoubleEffectParam", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "playerDoubleEffectParam.bin", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(leaf, "playerDoubleEffectParam.bin", StringComparison.OrdinalIgnoreCase);
        }

        public static PlayerDoubleEffectTable Parse(byte[] bytes)
        {
            if (bytes == null || bytes.Length < HeaderSize) throw Invalid("truncated header");
            uint size = ReadUInt32BE(bytes, 0);
            if (size < 16 || size > bytes.Length - 4) throw Invalid("invalid big-endian payload size");
            int end = checked(4 + (int)size);
            uint count = BitConverter.ToUInt32(bytes, 8);
            long displacement = BitConverter.ToInt64(bytes, 12);
            var table = new PlayerDoubleEffectTable
            {
                Version = BitConverter.ToUInt32(bytes, 4),
                EmptyTableWasNull = displacement == 0,
                WrapperTail = Slice(bytes, end, bytes.Length - end),
                OriginalBytes = (byte[])bytes.Clone()
            };
            if (displacement == 0 && count != 0)
                throw Invalid("nonzero entry count with a null table pointer; the game skips this table");
            int start = displacement == 0 ? HeaderSize : ResolvePointer(12, displacement, HeaderSize, end, true);
            if (count > (end - start) / RecordSize) throw Invalid("entry count exceeds the payload");
            table.HeaderGap = Slice(bytes, HeaderSize, start - HeaderSize);
            int recordsEnd = checked(start + (int)count * RecordSize);
            int usedEnd = recordsEnd;
            for (int i = 0; i < count; i++)
                table.Entries.Add(ParseEntry(bytes, start + i * RecordSize, end, ref usedEnd));
            // Skip only zero alignment after strings. A nonzero byte is opaque data,
            // even when it appears where padding would normally be expected.
            int tailStart = usedEnd;
            int alignmentEnd = usedEnd == recordsEnd ? usedEnd : (int)Math.Min(end, (((long)usedEnd - 4 + 7) & ~7L) + 4);
            while (tailStart < alignmentEnd && bytes[tailStart] == 0) tailStart++;
            table.PayloadTail = Slice(bytes, tailStart, end - tailStart);
            table.OriginalCanonicalBytes = BuildCore(table);
            return table;
        }

        private static PlayerDoubleEffectEntry ParseEntry(byte[] b, int p, int end, ref int usedEnd)
        {
            return new PlayerDoubleEffectEntry
            {
                CharacterId = BitConverter.ToInt32(b, p),
                Reserved04 = BitConverter.ToUInt32(b, p + 0x04),
                BoneName = ReadString(b, p + 0x08, end, false, ref usedEnd),
                EffectOnAppear = BitConverter.ToInt32(b, p + 0x10),
                EffectOnDisappear = BitConverter.ToInt32(b, p + 0x14),
                EffectSource = (DoubleEffectSource)BitConverter.ToInt32(b, p + 0x18),
                SkillOrientation = (DoubleSkillOrientation)BitConverter.ToInt32(b, p + 0x1C),
                SkillSlotName = ReadString(b, p + 0x20, end, false, ref usedEnd),
                AnimationName1 = ReadString(b, p + 0x28, end, true, ref usedEnd),
                AnimationName2 = ReadString(b, p + 0x30, end, true, ref usedEnd),
                AnimationName3 = ReadString(b, p + 0x38, end, true, ref usedEnd),
                AnimationName4 = ReadString(b, p + 0x40, end, true, ref usedEnd),
                AnimationName5 = ReadString(b, p + 0x48, end, true, ref usedEnd),
                Unknown50 = BitConverter.ToSingle(b, p + 0x50),
                EffectHeightOffset = BitConverter.ToSingle(b, p + 0x54),
                SoundId = BitConverter.ToInt32(b, p + 0x58),
                CollisionRadius = BitConverter.ToSingle(b, p + 0x5C),
                MovePlayerToVisibleDouble = BitConverter.ToInt32(b, p + 0x60),
                Unknown64 = BitConverter.ToInt32(b, p + 0x64),
                Unknown68 = BitConverter.ToInt32(b, p + 0x68),
                Unknown6C = BitConverter.ToInt32(b, p + 0x6C),
                PositionSource = (DoublePositionSource)BitConverter.ToInt32(b, p + 0x70),
                Reserved74 = BitConverter.ToUInt32(b, p + 0x74)
            };
        }

        public static byte[] Build(PlayerDoubleEffectTable table)
        {
            byte[] rebuilt = BuildCore(table);
            // Preserve string sharing, zero-offset required strings, gaps, and padding exactly on a no-op.
            return table.OriginalCanonicalBytes != null && rebuilt.SequenceEqual(table.OriginalCanonicalBytes)
                ? (byte[])table.OriginalBytes.Clone() : rebuilt;
        }

        private static byte[] BuildCore(PlayerDoubleEffectTable table)
        {
            int start = checked(HeaderSize + table.HeaderGap.Length);
            int stringsStart = checked(start + table.Entries.Count * RecordSize);
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream, TextEncoding, true))
            {
                stream.SetLength(stringsStart);
                writer.Write(0u); // patched BE after writing the payload
                writer.Write(table.Version);
                writer.Write(checked((uint)table.Entries.Count));
                writer.Write(table.Entries.Count == 0 && table.EmptyTableWasNull ? 0L : start - 12L);
                writer.Write(table.HeaderGap);
                long stringCursor = stringsStart;
                for (int i = 0; i < table.Entries.Count; i++)
                    WriteEntry(writer, table.Entries[i], start + i * RecordSize, ref stringCursor);
                stream.Position = stringCursor;
                writer.Write(table.PayloadTail);
                uint payloadSize = checked((uint)stream.Length - 4);
                writer.Write(table.WrapperTail);
                stream.Position = 0;
                writer.Write(new[] { (byte)(payloadSize >> 24), (byte)(payloadSize >> 16), (byte)(payloadSize >> 8), (byte)payloadSize });
                return stream.ToArray();
            }
        }

        private static void WriteEntry(BinaryWriter w, PlayerDoubleEffectEntry e, int p, ref long stringCursor)
        {
            w.BaseStream.Position = p;
            w.Write(e.CharacterId); w.Write(e.Reserved04);
            WriteString(w, e.BoneName, false, ref stringCursor);
            w.Write(e.EffectOnAppear); w.Write(e.EffectOnDisappear);
            w.Write((int)e.EffectSource); w.Write((int)e.SkillOrientation);
            WriteString(w, e.SkillSlotName, false, ref stringCursor);
            WriteString(w, e.AnimationName1, true, ref stringCursor);
            WriteString(w, e.AnimationName2, true, ref stringCursor);
            WriteString(w, e.AnimationName3, true, ref stringCursor);
            WriteString(w, e.AnimationName4, true, ref stringCursor);
            WriteString(w, e.AnimationName5, true, ref stringCursor);
            w.Write(e.Unknown50); w.Write(e.EffectHeightOffset); w.Write(e.SoundId); w.Write(e.CollisionRadius);
            w.Write(e.MovePlayerToVisibleDouble); w.Write(e.Unknown64); w.Write(e.Unknown68); w.Write(e.Unknown6C);
            w.Write((int)e.PositionSource); w.Write(e.Reserved74);
        }

        private static void WriteString(BinaryWriter w, string text, bool optional, ref long cursor)
        {
            long field = w.BaseStream.Position;
            if (optional && text == null) { w.Write(0L); return; }
            if (text == null) throw Invalid("required strings cannot be null");
            if (text.IndexOf('\0') >= 0) throw Invalid("strings cannot contain a NUL character");
            // A required empty string may safely point at its own zero word.
            if (!optional && text.Length == 0) { w.Write(0L); return; }
            w.Write(cursor - field);
            w.BaseStream.Position = cursor;
            w.Write(TextEncoding.GetBytes(text));
            w.Write((byte)0);
            while ((w.BaseStream.Position - 4) % 8 != 0) w.Write((byte)0);
            cursor = w.BaseStream.Position;
            w.BaseStream.Position = field + 8;
        }

        private static string ReadString(byte[] b, int field, int end, bool optional, ref int usedEnd)
        {
            long displacement = BitConverter.ToInt64(b, field);
            if (optional && displacement == 0) return null;
            int target = ResolvePointer(field, displacement, 4, end, false);
            int stop = target;
            while (stop < end && b[stop] != 0) stop++;
            if (stop == end) throw Invalid("unterminated string at 0x" + field.ToString("X"));
            usedEnd = Math.Max(usedEnd, stop + 1);
            try { return TextEncoding.GetString(b, target, stop - target); }
            catch (DecoderFallbackException) { throw Invalid("invalid UTF-8 string at 0x" + field.ToString("X")); }
        }

        private static int ResolvePointer(int field, long displacement, int minimum, int end, bool allowEnd)
        {
            // Compare the displacement before adding it, avoiding signed overflow.
            long maximum = (long)end - field - (allowEnd ? 0 : 1);
            if (displacement < (long)minimum - field || displacement > maximum)
                throw Invalid("pointer outside payload at 0x" + field.ToString("X"));
            return (int)(field + displacement);
        }

        private static uint ReadUInt32BE(byte[] b, int p)
        {
            return (uint)b[p] << 24 | (uint)b[p + 1] << 16 | (uint)b[p + 2] << 8 | b[p + 3];
        }

        private static byte[] Slice(byte[] b, int start, int length)
        {
            byte[] result = new byte[length];
            Buffer.BlockCopy(b, start, result, 0, length);
            return result;
        }

        private static InvalidDataException Invalid(string message)
        {
            return new InvalidDataException("playerDoubleEffectParam: " + message + ".");
        }
    }
    #endregion
}
