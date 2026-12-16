using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Tools
{
    public partial class Tool_PlayerDecalSettingEditor : Form
    {
        private XfbinParserBackend backend;
        private string filePath;
        private readonly List<XfbinBinaryChunkItem> removedChunks = new List<XfbinBinaryChunkItem>();
        private PlayerDecalSettingTable activeTable;
        private int selectedEntry = -1;
        private bool loadingUi;
        private bool entryDirty;
        private bool nameDirty;
        private bool documentDirty;

        public Tool_PlayerDecalSettingEditor()
        {
            InitializeComponent();
            fieldsGroupBox.Hide();
            Disposed += (sender, args) => backend?.Dispose();
        }

        private void Editor_Load(object sender, EventArgs e)
        {
            if (backend != null || string.IsNullOrWhiteSpace(Main.datawin32Path)) return;

            string defaultPath = Path.Combine(Main.datawin32Path, "spc", "WIN64", "playerDecalSetting.xfbin");
            if (File.Exists(defaultPath)) OpenFile(defaultPath);
        }

        private void OpenMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) == DialogResult.OK && ConfirmDiscard())
                OpenFile(openFileDialog.FileName);
        }

        private void OpenFile(string path)
        {
            XfbinParserBackend opened = null;
            try
            {
                opened = new XfbinParserBackend(path, true);
                var tables = opened.GetBinaryChunks()
                    .Where(PlayerDecalSettingTable.IsDecalChunk)
                    .Select(PlayerDecalSettingTable.ParseChunk)
                    .ToArray();
                if (tables.Length == 0)
                    throw new InvalidDataException("No player decal setting chunks were found.");

                backend?.Dispose();
                backend = opened;
                opened = null;
                filePath = path;
                documentDirty = entryDirty = nameDirty = false;
                activeTable = null;
                removedChunks.Clear();
                addTableButton.Enabled = true;
                loadingUi = true;
                tablesListBox.Items.Clear();
                tablesListBox.Items.AddRange(tables);
                loadingUi = false;
                int editableIndex = Array.FindIndex(tables, table => table.ReadOnlyReason == null);
                tablesListBox.SelectedIndex = Math.Max(0, editableIndex);
                saveMenuItem.Enabled = saveAsMenuItem.Enabled = closeFileMenuItem.Enabled = true;
                tablesListBox.Enabled = true;
                Text = "Player Decal Settings Editor - " + Path.GetFileName(filePath);
            }
            catch (Exception ex)
            {
                ShowError("Could not open XFBIN", ex);
            }
            finally
            {
                opened?.Dispose();
            }
        }

        private void CloseFileMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscard()) return;

            backend?.Dispose();
            backend = null;
            activeTable = null;
            filePath = null;
            removedChunks.Clear();
            documentDirty = entryDirty = nameDirty = false;
            loadingUi = true;
            tablesListBox.Items.Clear();
            loadingUi = false;
            tablesListBox.Enabled = false;
            addTableButton.Enabled = duplicateTableButton.Enabled = deleteTableButton.Enabled = false;
            saveMenuItem.Enabled = saveAsMenuItem.Enabled = closeFileMenuItem.Enabled = false;
            LoadTableName();
            RefreshEntryList(0);
            Text = "Player Decal Settings Editor";
            statusLabel.Text = "Open a playerDecalSetting XFBIN.";
        }

        private void SaveMenuItem_Click(object sender, EventArgs e)
        {
            if (CanSaveFile()) SaveFile(filePath);
        }

        private void SaveAsMenuItem_Click(object sender, EventArgs e)
        {
            if (!CanSaveFile()) return;
            saveFileDialog.FileName = Path.GetFileName(filePath);
            saveFileDialog.InitialDirectory = Path.GetDirectoryName(filePath);
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
                SaveFile(saveFileDialog.FileName);
        }

        private bool CanSaveFile()
        {
            if (backend == null) return false;
            if (!entryDirty && !nameDirty) return true;
            statusLabel.Text = "Save or discard the pending edits in the details pane first.";
            return false;
        }

        private void SaveFile(string outputPath)
        {
            try
            {
                SaveThroughBackend(outputPath);
                filePath = outputPath;
                documentDirty = false;
                Text = "Player Decal Settings Editor - " + Path.GetFileName(filePath);
                statusLabel.Text = "Saved " + Path.GetFileName(filePath);
            }
            catch (Exception ex)
            {
                ShowError("Could not save XFBIN", ex);
            }
        }

        private void SaveThroughBackend(string outputPath)
        {
            var tables = tablesListBox.Items.Cast<PlayerDecalSettingTable>().ToArray();
            var edits = new Dictionary<XfbinBinaryChunkItem, byte[]>();
            foreach (var table in tables.Where(table => !table.IsNew && table.ReadOnlyReason == null))
            {
                byte[] data = table.GetChunkData();
                if (!data.SequenceEqual(table.Chunk.BinaryData))
                    edits.Add(table.Chunk, data);
            }

            var originalTables = backend.GetBinaryChunks().Where(PlayerDecalSettingTable.IsDecalChunk).ToArray();
            bool orderChanged = tables.Length != originalTables.Length
                || !tables.Where(table => !table.IsNew).Select(table => table.Chunk).SequenceEqual(originalTables);

            if (removedChunks.Count == 0 && !orderChanged
                && !tables.Any(table => table.IsNew || table.ChunkName != table.Chunk.ChunkName))
            {
                backend.SaveBinaryChunkEditsTo(outputPath, edits);
                return;
            }

            using (var repack = backend.ForkOriginal())
            {
                var original = repack.GetBinaryChunks().ToDictionary(chunk => (chunk.PageIndex, chunk.ChunkIndex));
                foreach (var edit in edits)
                    repack.ReplaceChunkData(original[(edit.Key.PageIndex, edit.Key.ChunkIndex)], edit.Value);
                foreach (var chunk in removedChunks)
                    repack.RemoveBinaryChunk(original[(chunk.PageIndex, chunk.ChunkIndex)]);
                foreach (var table in tables.Where(table => !table.IsNew && table.ChunkName != table.Chunk.ChunkName))
                    repack.RenameBinaryChunk(original[(table.Chunk.PageIndex, table.Chunk.ChunkIndex)],
                        table.ChunkName, table.ChunkPath);

                var orderedChunks = new List<XfbinBinaryChunkItem>();
                foreach (var table in tables)
                {
                    if (table.IsNew)
                    {
                        var chunk = table.Chunk;
                        orderedChunks.Add(repack.AddBinaryChunkPage(table.ChunkName, table.ChunkPath,
                            table.GetChunkData(), chunk.Version, chunk.VersionAttribute));
                    }
                    else
                    {
                        orderedChunks.Add(original[(table.Chunk.PageIndex, table.Chunk.ChunkIndex)]);
                    }
                }
                repack.ReorderBinaryChunkPages(orderedChunks);

                repack.RepackTo(outputPath);
            }
        }

        private void AddTableButton_Click(object sender, EventArgs e) { InsertTable(null); }
        private void DuplicateTableButton_Click(object sender, EventArgs e) { InsertTable(activeTable); }

        private void InsertTable(PlayerDecalSettingTable source)
        {
            if (!ConfirmDiscardPending()) return;
            LoadTableName();
            LoadSelectedEntryIntoUi();
            string baseName = source == null ? "new" : source.DisplayName + "_copy";
            string name = baseName;
            for (int number = 2; IsNameInUse(name, null); number++)
                name = baseName + "_" + number;

            var metadata = activeTable ?? (PlayerDecalSettingTable)tablesListBox.Items[0];
            var tableAdded = PlayerDecalSettingTable.Create(name + PlayerDecalSettingTable.NameSuffix, metadata.Chunk, source);
            documentDirty = true;
            tablesListBox.SelectedIndex = tablesListBox.Items.Add(tableAdded);
            decalNameInput.Focus();
            decalNameInput.SelectAll();
        }

        private bool IsNameInUse(string name, PlayerDecalSettingTable except)
        {
            return tablesListBox.Items.Cast<PlayerDecalSettingTable>().Any(table => table != except
                    && string.Equals(table.DisplayName, name, StringComparison.OrdinalIgnoreCase))
                || backend.GetBinaryChunks().Any(chunk => !PlayerDecalSettingTable.IsDecalChunk(chunk)
                    && string.Equals(chunk.ChunkName, name + PlayerDecalSettingTable.NameSuffix, StringComparison.OrdinalIgnoreCase));
        }

        private void SortTablesButton_Click(object sender, EventArgs e)
        {
            var current = tablesListBox.Items.Cast<PlayerDecalSettingTable>().ToArray();
            if (current.Length < 2) return;
            // Stable sort preserves the relative order of tables with matching names.
            var sorted = current.OrderBy(table => table.DisplayName, StringComparer.OrdinalIgnoreCase).ToArray();
            if (current.SequenceEqual(sorted)) return;

            loadingUi = true;
            tablesListBox.BeginUpdate();
            try
            {
                tablesListBox.Items.Clear();
                tablesListBox.Items.AddRange(sorted);
                if (activeTable != null) tablesListBox.SelectedItem = activeTable;
            }
            finally
            {
                tablesListBox.EndUpdate();
                loadingUi = false;
            }

            documentDirty = true;
            statusLabel.Text = "Sorted decal tables A-Z. Use File → Save to write the new order.";
        }

        private void LoadTableName()
        {
            loadingUi = true;
            fieldsGroupBox.Visible = activeTable != null;
            fieldsGroupBox.Enabled = activeTable != null;
            decalNameInput.Text = activeTable?.DisplayName ?? string.Empty;
            nameDirty = false;
            loadingUi = false;
        }

        private void DecalNameInput_TextChanged(object sender, EventArgs e)
        {
            if (loadingUi) return;
            nameDirty = true;
            UpdatePendingButtons();
        }

        private void SaveEntryButton_Click(object sender, EventArgs e)
        {
            string name = PlayerDecalSettingTable.WithoutSuffix(decalNameInput.Text.Trim());
            bool renamed = nameDirty && name != activeTable.DisplayName;
            if (renamed && (name.Length == 0 || name.Any(c => !(c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z'
                || c >= '0' && c <= '9' || c == '_' || c == '-')) || IsNameInUse(name, activeTable)))
            {
                MessageBox.Show(this, "Enter a unique name using letters, digits, underscores, or hyphens.",
                    "Decal table name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                decalNameInput.Focus();
                return;
            }

            if (!CommitSelectedEntry()) return;
            if (renamed)
            {
                activeTable.DisplayName = name;
                documentDirty = true;
                loadingUi = true;
                int index = tablesListBox.SelectedIndex;
                tablesListBox.Items[index] = activeTable;
                tablesListBox.SelectedIndex = index;
                loadingUi = false;
            }

            LoadTableName();
            UpdatePendingButtons();
            statusLabel.Text = "Edits applied. Use File → Save to write the XFBIN.";
        }

        private bool ConfirmDiscardPending()
        {
            return (!entryDirty && !nameDirty) || MessageBox.Show(this, "Discard unapplied edits in the details pane?",
                "Player Decal Settings Editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private void UpdatePendingButtons()
        {
            saveEntryButton.Enabled = revertButton.Enabled = activeTable != null && (entryDirty || nameDirty);
        }

        private void DeleteTableButton_Click(object sender, EventArgs e)
        {
            if (tablesListBox.Items.Count <= 1 || activeTable == null) return;
            if (MessageBox.Show(this, $"Delete {activeTable.DisplayName} and all of its entries?",
                "Delete decal table", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            DeleteSelectedTable();
        }

        private void DeleteSelectedTable()
        {
            if (!activeTable.IsNew) removedChunks.Add(activeTable.Chunk);
            int index = tablesListBox.SelectedIndex;
            loadingUi = true;
            tablesListBox.Items.RemoveAt(index);
            tablesListBox.SelectedIndex = Math.Min(index, tablesListBox.Items.Count - 1);
            entryDirty = nameDirty = false;
            loadingUi = false;
            documentDirty = true;
            TablesListBox_SelectedIndexChanged(tablesListBox, EventArgs.Empty);
        }

        private void TablesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loadingUi) return;
            if (!ConfirmDiscardPending())
            {
                loadingUi = true;
                tablesListBox.SelectedItem = activeTable;
                loadingUi = false;
                return;
            }

            activeTable = (PlayerDecalSettingTable)tablesListBox.SelectedItem;
            LoadTableName();
            duplicateTableButton.Enabled = activeTable != null;
            deleteTableButton.Enabled = activeTable != null && tablesListBox.Items.Count > 1;
            RefreshEntryList(0);
        }

        private void RefreshEntryList(int index)
        {
            loadingUi = true;
            entriesListBox.BeginUpdate();
            try
            {
                entriesListBox.Items.Clear();
                if (activeTable != null)
                    foreach (var entry in activeTable.Entries)
                        entriesListBox.Items.Add(entry);
                selectedEntry = Math.Min(index, entriesListBox.Items.Count - 1);
                entriesListBox.SelectedIndex = selectedEntry;
            }
            finally
            {
                entriesListBox.EndUpdate();
                loadingUi = false;
            }

            LoadSelectedEntryIntoUi();
            addButton.Enabled = activeTable != null && activeTable.ReadOnlyReason == null;
            statusLabel.Text = activeTable?.ReadOnlyReason ?? $"{entriesListBox.Items.Count} entries";
        }

        private void EntriesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loadingUi) return;
            int requested = entriesListBox.SelectedIndex;
            if (!ConfirmDiscardPending())
            {
                loadingUi = true;
                entriesListBox.SelectedIndex = selectedEntry;
                loadingUi = false;
                return;
            }

            selectedEntry = requested;
            LoadTableName();
            LoadSelectedEntryIntoUi();
        }

        private void LoadSelectedEntryIntoUi()
        {
            loadingUi = true;
            try
            {
                bool hasEntry = selectedEntry >= 0;
                entryFieldsPanel.Visible = hasEntry;
                deleteButton.Enabled = duplicateButton.Enabled = hasEntry;
                if (hasEntry)
                {
                    var entry = activeTable.Entries[selectedEntry];
                    entryIdInput.Text = entry.EntryId.ToString(CultureInfo.CurrentCulture);
                    LoadEnum(boneInput, entry.Bone);
                    LoadEnum(textureInput, entry.Texture);
                    LoadEnum(directionInput, entry.Direction);
                    positionXInput.Text = FormatFloat(entry.PositionX);
                    positionYInput.Text = FormatFloat(entry.PositionY);
                    positionZInput.Text = FormatFloat(entry.PositionZ);
                    unknown1CInput.Text = FormatFloat(entry.Unknown1C);
                    unknown20Input.Text = FormatFloat(entry.Unknown20);
                    textureScaleInput.Text = FormatFloat(entry.TextureScale);
                    unknown28Input.Text = FormatFloat(entry.Unknown28);
                    rotationXDegreesInput.Text = FormatFloat(entry.RotationXDegrees);
                    rotationYDegreesInput.Text = FormatFloat(entry.RotationYDegrees);
                    rotationZDegreesInput.Text = FormatFloat(entry.RotationZDegrees);
                    projectionDepthStartInput.Text = FormatFloat(entry.ProjectionDepthStart);
                    projectionDepthEndInput.Text = FormatFloat(entry.ProjectionDepthEnd);
                    unknown40Input.Text = FormatFloat(entry.Unknown40);
                }

                entryDirty = false;
                UpdatePendingButtons();
            }
            finally
            {
                loadingUi = false;
            }
        }

        private static void LoadEnum<T>(ComboBox input, T value) where T : Enum
        {
            input.Items.Clear();
            foreach (T option in Enum.GetValues(typeof(T))) input.Items.Add(option);
            if (!input.Items.Contains(value)) input.Items.Add(value);
            input.SelectedItem = value;
        }

        private void Field_Changed(object sender, EventArgs e)
        {
            if (loadingUi || selectedEntry < 0) return;
            entryDirty = true;
            UpdatePendingButtons();
        }

        private void RevertButton_Click(object sender, EventArgs e)
        {
            LoadTableName();
            LoadSelectedEntryIntoUi();
        }

        private bool CommitSelectedEntry()
        {
            if (!entryDirty || selectedEntry < 0) return true;

            try
            {
                var entry = BuildEntryFromUi(activeTable.Entries[selectedEntry]);
                activeTable.Entries[selectedEntry] = entry;
                loadingUi = true;
                try
                {
                    int requested = entriesListBox.SelectedIndex;
                    entriesListBox.Items[selectedEntry] = entry;
                    entriesListBox.SelectedIndex = requested;
                }
                finally
                {
                    loadingUi = false;
                }

                documentDirty = true;
                entryDirty = false;
                UpdatePendingButtons();
                return true;
            }
            catch (FormatException ex)
            {
                ShowError("Check the selected entry", ex);
                return false;
            }
        }

        private PlayerDecalSettingEntry BuildEntryFromUi(PlayerDecalSettingEntry entry)
        {
            if (!int.TryParse(entryIdInput.Text, out int id))
                throw new FormatException("Entry ID requires a signed 32-bit integer.");
            if (id != entry.EntryId && activeTable.Entries.Any(other => other.EntryId == id))
                throw new FormatException("Entry ID is already in use in this table.");

            entry.EntryId = id;
            entry.Bone = (DecalBone)boneInput.SelectedItem;
            entry.Texture = (DecalTexture)textureInput.SelectedItem;
            entry.Direction = (DecalDirection)directionInput.SelectedItem;
            entry.PositionX = ReadFloat(positionXInput, entry.PositionX, "Position offset X");
            entry.PositionY = ReadFloat(positionYInput, entry.PositionY, "Position offset Y");
            entry.PositionZ = ReadFloat(positionZInput, entry.PositionZ, "Position offset Z");
            entry.Unknown1C = ReadFloat(unknown1CInput, entry.Unknown1C, "Unused 1");
            entry.Unknown20 = ReadFloat(unknown20Input, entry.Unknown20, "Unused 2");
            entry.TextureScale = ReadFloat(textureScaleInput, entry.TextureScale, "Texture scale");
            entry.Unknown28 = ReadFloat(unknown28Input, entry.Unknown28, "Unused 3");
            entry.RotationXDegrees = ReadFloat(rotationXDegreesInput, entry.RotationXDegrees, "Rotation X (degrees)");
            entry.RotationYDegrees = ReadFloat(rotationYDegreesInput, entry.RotationYDegrees, "Rotation Y (degrees)");
            entry.RotationZDegrees = ReadFloat(rotationZDegreesInput, entry.RotationZDegrees, "Rotation Z (degrees)");
            entry.ProjectionDepthStart = ReadFloat(projectionDepthStartInput, entry.ProjectionDepthStart, "Projection depth start");
            entry.ProjectionDepthEnd = ReadFloat(projectionDepthEndInput, entry.ProjectionDepthEnd, "Projection depth end");
            entry.Unknown40 = ReadFloat(unknown40Input, entry.Unknown40, "Unused 4");
            return entry;
        }

        private static string FormatFloat(float value) { return value.ToString("G9", CultureInfo.CurrentCulture); }

        private static float ReadFloat(TextBox input, float original, string label)
        {
            // Retain the original bits for untouched values, including signed zero and NaN payloads.
            if (input.Text == FormatFloat(original)) return original;
            if (float.TryParse(input.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out float value))
                return value;
            throw new FormatException(label + " requires a valid 32-bit floating-point value.");
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardPending()) return;
            LoadTableName();
            InsertEntry(new PlayerDecalSettingEntry
            {
                Bone = DecalBone.Invalid,
                Texture = DecalTexture.Invalid,
                Direction = DecalDirection.Invalid,
                Unknown20 = 0.01f,
                TextureScale = 0.05f,
                ProjectionDepthEnd = 1f,
                Unknown40 = 1f
            }, activeTable.Entries.Count);
        }

        private void DuplicateButton_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardPending()) return;
            LoadTableName();
            InsertEntry(activeTable.Entries[selectedEntry], selectedEntry + 1);
        }

        private void InsertEntry(PlayerDecalSettingEntry entry, int index)
        {
            var ids = new HashSet<int>(activeTable.Entries.Select(existing => existing.EntryId));
            int id = 0;
            while (ids.Contains(id)) id++;
            entry.EntryId = id;
            activeTable.Entries.Insert(index, entry);
            documentDirty = true;
            RefreshEntryList(index);
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardPending()) return;
            LoadTableName();
            activeTable.Entries.RemoveAt(selectedEntry);
            documentDirty = true;
            RefreshEntryList(selectedEntry);
        }

        private bool ConfirmDiscard()
        {
            return (!entryDirty && !nameDirty && !documentDirty) || MessageBox.Show(this, "Discard unsaved changes?",
                "Player Decal Settings Editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private void Editor_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = !ConfirmDiscard();
        }

        private void ShowError(string title, Exception error)
        {
            MessageBox.Show(this, error.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
