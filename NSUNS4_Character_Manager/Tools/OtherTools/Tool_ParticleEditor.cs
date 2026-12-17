using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
    public partial class Tool_ParticleEditor : Form
    {
        private const string ChunkType = "nuccChunkParticle";
        private const string FileExtension = ".particle";
        private const int SectionCount = 5;
        private const int HeaderTableSize = 0x28;
        private const int ParticleManagerSize = 0xD0;
        private const int ParticleResourceSize = 0x20;
        private const int ParticlePositionLegacySize = 0x30;
        private const int ParticlePositionSize = 0x38;
        private const int ParticleForceFieldLegacySize = 0x60;
        private const int ParticleForceFieldSize = 0x70;
        private static readonly uint[] DefaultHeaderValues = { 0x28u, 0x0D28u, 0x1768u, 0x21F8u, 0x21F8u };


        private static object WrapProperties(object entry, ParticleChunkState chunk)
        {
            return entry == null ? null : new ParticlePropertyView(entry, chunk);
        }

        private sealed class ParticlePropertyView : CustomTypeDescriptor
        {
            private readonly object entry;
            private readonly ParticleChunkState chunk;
            public ParticlePropertyView(object entry, ParticleChunkState chunk)
                : base(TypeDescriptor.GetProvider(entry).GetTypeDescriptor(entry))
            {
                this.entry = entry;
                this.chunk = chunk;
            }
            public override object GetPropertyOwner(PropertyDescriptor pd) { return entry; }
            public override PropertyDescriptorCollection GetProperties() { return GetProperties(null); }
            public override PropertyDescriptorCollection GetProperties(Attribute[] attributes)
            {
                return new PropertyDescriptorCollection(TypeDescriptor.GetProperties(entry, attributes).Cast<PropertyDescriptor>()
                    .Select(property => property.Name.EndsWith("ChunkIndex", StringComparison.Ordinal)
                        ? new ChunkReferenceProperty(property, chunk, entry) : property).ToArray());
            }
        }

        private sealed class ChunkReferenceProperty : PropertyDescriptor
        {
            private readonly PropertyDescriptor property;
            private readonly object entry;
            private readonly TypeConverter converter;
            public ChunkReferenceProperty(PropertyDescriptor property, ParticleChunkState chunk, object entry) : base(property)
            {
                this.property = property;
                this.entry = entry;
                converter = new ParticleChunkReferenceConverter(chunk, property.PropertyType, () => property.GetValue(entry));
            }
            public override TypeConverter Converter { get { return converter; } }
            public override Type ComponentType { get { return property.ComponentType; } }
            public override Type PropertyType { get { return property.PropertyType; } }
            public override bool IsReadOnly { get { return property.IsReadOnly; } }
            public override object GetValue(object component) { return property.GetValue(entry); }
            public override void SetValue(object component, object value) { property.SetValue(entry, value); OnValueChanged(component, EventArgs.Empty); }
            public override bool CanResetValue(object component) { return property.CanResetValue(entry); }
            public override void ResetValue(object component) { property.ResetValue(entry); }
            public override bool ShouldSerializeValue(object component) { return property.ShouldSerializeValue(entry); }
        }

        private sealed class ParticleChunkReferenceConverter : TypeConverter
        {
            private readonly ParticleChunkState chunk;
            private readonly Type valueType;
            private readonly Func<object> currentValue;
            public ParticleChunkReferenceConverter(ParticleChunkState chunk, Type valueType, Func<object> currentValue)
            {
                this.chunk = chunk;
                this.valueType = valueType;
                this.currentValue = currentValue;
            }
            public override bool GetStandardValuesSupported(ITypeDescriptorContext context) { return true; }
            public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) { return true; }
            public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
            {
                var values = new List<object>();
                if (valueType == typeof(int)) values.Add(-1);
                for (int i = 0; i < chunk.References.Count; i++) values.Add(Convert.ChangeType(i, valueType));
                object current = currentValue();
                if (!values.Contains(current)) values.Add(current);
                return new StandardValuesCollection(values);
            }
            public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType); }
            public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
            {
                if (destinationType == typeof(string))
                {
                    long index = Convert.ToInt64(value);
                    return (index < 0 ? "None" : ResolveReferenceLabel(chunk, (uint)index)) + " (" + index + ")";
                }
                return base.ConvertTo(context, culture, value, destinationType);
            }
            public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
            {
                if (value is string)
                    foreach (object option in GetStandardValues(context))
                        if (string.Equals((string)ConvertTo(context, culture, option, typeof(string)), (string)value, StringComparison.Ordinal)) return option;
                return base.ConvertFrom(context, culture, value);
            }
        }

        private sealed class ParticleNodeClipboardEntry
        {
            public ParticleManagerEntry Manager;
            public ParticleNodeEntry Node;
        }

        // Copied entry, shared by every Particle Editor window in this toolbox session.
        private static string copiedEntryType = "";
        private static object copiedEntry;

        private readonly List<ParticleChunkState> chunks = new List<ParticleChunkState>();
        private readonly Dictionary<Tool_ParticleChunkReferenceEditor, ParticleChunkState> openReferenceEditors = new Dictionary<Tool_ParticleChunkReferenceEditor, ParticleChunkState>();
        private string filePath = "";
        private bool suppressChunkSelection;
        private bool suppressSectionSelection;
        private int lastNodeIndex = -1;
        public Tool_ParticleEditor()
        {
            InitializeComponent();
            ResetUi();
        }

        private ParticleChunkState SelectedChunk
        {
            get
            {
                int visibleIndex = chunkComboBox.SelectedIndex;
                if (visibleIndex < 0)
                    return null;

                int current = 0;
                foreach (ParticleChunkState chunk in chunks.Where(x => !x.DeletePending))
                {
                    if (current == visibleIndex)
                        return chunk;
                    current++;
                }

                return null;
            }
        }

        private int SelectedManagerIndex { get { return managerListBox.SelectedIndex; } }
        private int SelectedResourceIndex { get { return resourceListBox.SelectedIndex; } }
        private int SelectedPositionIndex { get { return positionListBox.SelectedIndex; } }
        private int SelectedForceFieldIndex { get { return forceFieldListBox.SelectedIndex; } }
        private int SelectedNodeRowIndex { get { return nodeListBox.SelectedIndex; } }

        private ParticleManagerEntry SelectedManagerEntry { get { return GetSelectedItem(SelectedChunk != null ? SelectedChunk.Managers : null, managerListBox); } }
        private ParticleResourceEntry SelectedResourceEntry { get { return GetSelectedItem(SelectedChunk != null ? SelectedChunk.Resources : null, resourceListBox); } }
        private ParticlePositionEntry SelectedPositionEntry { get { return GetSelectedItem(SelectedChunk != null ? SelectedChunk.Positions : null, positionListBox); } }
        private ParticleForceFieldEntry SelectedForceFieldEntry { get { return GetSelectedItem(SelectedChunk != null ? SelectedChunk.ForceFields : null, forceFieldListBox); } }

        private void entryPropertyGrid_PropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
        {
            // Picking a texture or model also sets the matching resource type.
            ParticleChunkState chunk = SelectedChunk;
            ParticleResourceEntry resource = SelectedResourceEntry;
            if (sender == resourcePropertyGrid && resource != null && chunk != null && e.ChangedItem != null && e.ChangedItem.PropertyDescriptor != null &&
                e.ChangedItem.PropertyDescriptor.Name == "EffectChunkIndex" && resource.EffectChunkIndex < chunk.References.Count)
            {
                switch (chunk.References[(int)resource.EffectChunkIndex].Type)
                {
                    case "nuccChunkClump": resource.ResourceType = ParticleResourceType.Clump; break;
                    case "nuccChunkAnm": resource.ResourceType = ParticleResourceType.Animation; break;
                    case "nuccChunkSprite": resource.ResourceType = ParticleResourceType.Sprite3D; break;
                    case "nuccChunkSprite2": resource.ResourceType = ParticleResourceType.Sprite2D; break;
                    case "nuccChunkBillboard": resource.ResourceType = ParticleResourceType.Billboard; break;
                }
                resourcePropertyGrid.Refresh();
            }

            RefreshSectionLists();
            SetStatus("Changed " + (e.ChangedItem != null ? e.ChangedItem.Label : "a value") + ". Save the file to keep it.");
        }

        private void cutoutPropertyGrid_PropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
        {
            if (SelectedChunk != null)
                SelectedChunk.CutoutData = cutoutPropertyGrid.SelectedObject as ParticleCutoutData;
        }

        private void ResetUi()
        {
            Text = "Particle Editor";
            SetStatus("Open an effect file (File > Open) to edit its particles.");
            suppressChunkSelection = true;
            chunkComboBox.Items.Clear();
            chunkComboBox.SelectedIndex = -1;
            suppressChunkSelection = false;

            chunkNameTextBox.Text = "";
            chunkPathTextBox.Text = "";
            managerListBox.Items.Clear();
            resourceListBox.Items.Clear();
            positionListBox.Items.Clear();
            forceFieldListBox.Items.Clear();
            nodeListBox.Items.Clear();
            managerPropertyGrid.SelectedObject = null;
            resourcePropertyGrid.SelectedObject = null;
            positionPropertyGrid.SelectedObject = null;
            forceFieldPropertyGrid.SelectedObject = null;
            cutoutPropertyGrid.SelectedObject = null;
            nodeEventsGrid.Rows.Clear();
            chunkEditorPanel.Enabled = false;
            particleTabControl.Enabled = false;
            lastNodeIndex = -1;
            UpdateEditorContext();
        }

        private void LoadFile(string path)
        {
            List<ParticleChunkState> parsedChunks = new List<ParticleChunkState>();
            using (XfbinParserBackend backend = new XfbinParserBackend(path))
            {
                foreach (XfbinBinaryChunkPage page in backend.GetChunkPages(ChunkType).OrderBy(x => x.Index))
                {
                    ParticleChunkState chunk;
                    XfbinBinaryChunkItem item = new XfbinBinaryChunkItem
                    {
                        BinaryData = page.BinaryData,
                        ChunkName = page.ChunkName,
                        ChunkPath = page.ChunkPath,
                        ChunkType = page.ChunkType,
                        Version = page.Version,
                        VersionAttribute = page.VersionAttribute
                    };

                    if (!TryParseChunk(item, out chunk))
                        continue;

                    chunk.References.AddRange(ExtractReferenceEntries(page.Definition, page.ChunkName, page.ChunkType));
                    parsedChunks.Add(chunk);
                }
            }

            if (parsedChunks.Count == 0)
            {
                MessageBox.Show("No nuccChunkParticle chunk was found in this XFBIN.");
                return;
            }

            filePath = path;
            Text = "Particle Editor - " + Path.GetFileName(path);
            chunks.Clear();
            chunks.AddRange(parsedChunks);
            RefreshChunkList(0);
            SetStatus("Opened " + Path.GetFileName(path) + ": " + parsedChunks.Count + (parsedChunks.Count == 1 ? " particle chunk." : " particle chunks."));
        }

        private void RefreshChunkList(int selectedIndex)
        {
            suppressChunkSelection = true;
            chunkComboBox.Items.Clear();
            foreach (ParticleChunkState chunk in chunks.Where(x => !x.DeletePending))
                chunkComboBox.Items.Add(chunk.ChunkName);
            chunkComboBox.SelectedIndex = chunkComboBox.Items.Count == 0 ? -1 : Math.Max(0, Math.Min(selectedIndex, chunkComboBox.Items.Count - 1));
            suppressChunkSelection = false;

            if (chunkComboBox.SelectedIndex >= 0)
                LoadSelectedChunk();
            else
                ResetUi();
        }

        private void LoadSelectedChunk()
        {
            ParticleChunkState chunk = SelectedChunk;
            if (chunk == null)
            {
                ResetUi();
                return;
            }

            chunkEditorPanel.Enabled = true;
            particleTabControl.Enabled = true;
            chunkNameTextBox.Text = chunk.ChunkName;
            chunkPathTextBox.Text = chunk.ChunkPath;
            cutoutPropertyGrid.Enabled = chunk.Version >= 0x7B;
            cutoutPropertyGrid.SelectedObject = chunk.Version >= 0x7B ? chunk.CutoutData ?? new ParticleCutoutData() : null;
            EnsureNodeLinks(chunk);
            RefreshSectionLists();
            LoadSelectedObjects();
        }

        private void RefreshSectionLists()
        {
            ParticleChunkState chunk = SelectedChunk;
            if (chunk == null)
                return;

            suppressSectionSelection = true;
            try
            {
                RefreshSectionList(managerListBox, chunk.Managers, x => BuildManagerLabel(chunk, x));
                RefreshSectionList(resourceListBox, chunk.Resources, x => BuildParticleLinkLabel(chunk, x.ParticleEntryIndex) + " | " + ResolveReferenceLabel(chunk, x.EffectChunkIndex));
                RefreshSectionList(positionListBox, chunk.Positions, x => BuildParticleLinkLabel(chunk, x.ParticleEntryIndex) + " | " + ResolveReferenceLabel(chunk, x.CoordChunkIndex));
                RefreshSectionList(forceFieldListBox, chunk.ForceFields, x => BuildParticleLinkLabel(chunk, x.ParticleEntryIndex) + " | " + ResolveReferenceLabel(chunk, x.CoordChunkIndex));
                RefreshSectionList(nodeListBox, chunk.Nodes.Select((node, index) => new { node, index }).ToList(), x => BuildNodeLabel(chunk, x.index, x.node));
            }
            finally
            {
                suppressSectionSelection = false;
            }
            UpdateEditorContext();
        }

        private static string BuildManagerLabel(ParticleChunkState chunk, ParticleManagerEntry entry)
        {
            int slot = GetManagerSlotByEntryIndex(chunk, entry.EntryIndex);
            string slotLabel = slot >= 0 ? "Emitter " + (slot + 1) : "Emitter ?";
            return slotLabel + " | " + ResolveReferenceLabel(chunk, entry.AnimationChunkIndex);
        }

        private static string BuildParticleLinkLabel(ParticleChunkState chunk, uint entryIndex)
        {
            int slot = GetManagerSlotByEntryIndex(chunk, entryIndex);
            return slot >= 0 ? "Emitter " + (slot + 1) : "No emitter (ID " + entryIndex + ")";
        }

        private static int GetManagerSlotByEntryIndex(ParticleChunkState chunk, uint entryIndex)
        {
            if (chunk == null)
                return -1;

            for (int i = 0; i < chunk.Managers.Count; i++)
            {
                if (chunk.Managers[i].EntryIndex == entryIndex)
                    return i;
            }

            return -1;
        }

        private static string BuildNodeLabel(ParticleChunkState chunk, int nodeIndex, ParticleNodeEntry node)
        {
            List<ParticleNodeEvent> events = DecodeNodeEvents(node);
            string linkLabel = nodeIndex >= 0 && nodeIndex < chunk.Managers.Count
                ? "Emitter " + (nodeIndex + 1)
                : "No emitter";
            if (events.Count == 0)
                return linkLabel + " | no events";

            return linkLabel + " | " + string.Join(", ", events.Select(x =>
                string.Format(CultureInfo.InvariantCulture, "{0} @ {1:0.###}", GetNodeActionLabel(x.Action), x.Frame)).ToArray());
        }

        private static void EnsureNodeLinks(ParticleChunkState chunk)
        {
            if (chunk == null)
                return;

            while (chunk.Nodes.Count < chunk.Managers.Count)
                chunk.Nodes.Add(new ParticleNodeEntry());
        }

        private static void RefreshSectionList<T>(ListBox listBox, List<T> items, Func<T, string> labelBuilder)
        {
            int selectedIndex = listBox.SelectedIndex;
            listBox.Items.Clear();
            if (items.Count == 0)
            {
                listBox.Items.Add("(none)");
                listBox.SelectedIndex = -1;
                return;
            }

            foreach (T item in items)
                listBox.Items.Add(labelBuilder(item));
            listBox.SelectedIndex = Math.Max(0, Math.Min(selectedIndex, items.Count - 1));
        }

        private void LoadSelectedObjects()
        {
            ParticleChunkState chunk = SelectedChunk;
            if (chunk == null)
                return;

            managerPropertyGrid.SelectedObject = WrapProperties(SelectedManagerEntry, chunk);
            resourcePropertyGrid.SelectedObject = WrapProperties(SelectedResourceEntry, chunk);
            positionPropertyGrid.SelectedObject = WrapProperties(SelectedPositionEntry, chunk);
            forceFieldPropertyGrid.SelectedObject = WrapProperties(SelectedForceFieldEntry, chunk);
            LoadSelectedNode();
            UpdateEditorContext();
        }

        private static T GetSelectedItem<T>(List<T> list, ListBox listBox) where T : class
        {
            if (list == null)
                return null;
            int index = listBox.SelectedIndex;
            return index >= 0 && index < list.Count ? list[index] : null;
        }

        private void LoadSelectedNode()
        {
            ParticleChunkState chunk = SelectedChunk;
            nodeEventsGrid.Rows.Clear();
            if (chunk != null && nodeListBox.SelectedIndex >= 0 && nodeListBox.SelectedIndex < chunk.Nodes.Count)
            {
                foreach (ParticleNodeEvent particleEvent in DecodeNodeEvents(chunk.Nodes[nodeListBox.SelectedIndex]))
                {
                    int rowIndex = nodeEventsGrid.Rows.Add(GetNodeActionLabel(particleEvent.Action), particleEvent.TimeMilliseconds, particleEvent.Frame);
                    nodeEventsGrid.Rows[rowIndex].Tag = particleEvent.PreservedFlags;
                }
            }
            lastNodeIndex = nodeListBox.SelectedIndex;
            UpdateEditorContext();
        }

        private void UpdateEditorContext()
        {
            ParticleChunkState chunk = SelectedChunk;
            int managerCount = chunk != null ? chunk.Managers.Count : 0;
            int resourceCount = chunk != null ? chunk.Resources.Count : 0;
            int positionCount = chunk != null ? chunk.Positions.Count : 0;
            int forceFieldCount = chunk != null ? chunk.ForceFields.Count : 0;
            int timelineCount = chunk != null ? chunk.Nodes.Count : 0;

            managerHintLabel.Text = BuildEditorHeading("Emitter", managerCount, managerListBox.SelectedIndex);
            resourceHintLabel.Text = BuildEditorHeading("Texture or model", resourceCount, resourceListBox.SelectedIndex);
            positionHintLabel.Text = BuildEditorHeading("Spawn point", positionCount, positionListBox.SelectedIndex);
            forceFieldHintLabel.Text = BuildEditorHeading("Force", forceFieldCount, forceFieldListBox.SelectedIndex);
            nodeHintLabel.Text = BuildEditorHeading("Timeline", timelineCount, nodeListBox.SelectedIndex);

            bool hasChunk = chunk != null;
            bool hasManager = hasChunk && managerListBox.SelectedIndex >= 0 && managerListBox.SelectedIndex < managerCount;
            bool hasResource = hasChunk && resourceListBox.SelectedIndex >= 0 && resourceListBox.SelectedIndex < resourceCount;
            bool hasPosition = hasChunk && positionListBox.SelectedIndex >= 0 && positionListBox.SelectedIndex < positionCount;
            bool hasForceField = hasChunk && forceFieldListBox.SelectedIndex >= 0 && forceFieldListBox.SelectedIndex < forceFieldCount;
            bool hasTimeline = hasChunk && nodeListBox.SelectedIndex >= 0 && nodeListBox.SelectedIndex < timelineCount;

            SetControlsEnabled(hasManager, managerPropertyGrid, managerCopyButton, managerDuplicateButton, managerDeleteButton);
            SetControlsEnabled(hasResource, resourcePropertyGrid, resourceCopyButton, resourceDuplicateButton, resourceDeleteButton);
            SetControlsEnabled(hasPosition, positionPropertyGrid, positionCopyButton, positionDuplicateButton, positionDeleteButton);
            SetControlsEnabled(hasForceField, forceFieldPropertyGrid, forceFieldCopyButton, forceFieldDuplicateButton, forceFieldDeleteButton);
            SetControlsEnabled(hasTimeline, nodeEventsGrid, nodeCopyButton, nodeDuplicateButton, nodeDeleteButton, nodeSaveButton, nodeAddEventButton);

            managerAddButton.Enabled = hasChunk;
            resourceAddButton.Enabled = hasChunk;
            positionAddButton.Enabled = hasChunk;
            forceFieldAddButton.Enabled = hasChunk;
            nodeAddButton.Enabled = hasChunk;
            managerPasteButton.Enabled = hasChunk;
            resourcePasteButton.Enabled = hasChunk;
            positionPasteButton.Enabled = hasChunk;
            forceFieldPasteButton.Enabled = hasChunk;
            nodePasteButton.Enabled = hasChunk;
            nodeDeleteEventButton.Enabled = hasTimeline && nodeEventsGrid.SelectedRows.Count > 0;
        }

        private void SetStatus(string text)
        {
            statusLabel.Text = text;
        }

        private static string BuildEditorHeading(string title, int count, int selectedIndex)
        {
            if (count == 0)
                return title + "s: none yet. Use Add to create one.";
            if (selectedIndex < 0 || selectedIndex >= count)
                return string.Format(CultureInfo.InvariantCulture, "{0}s: {1}", title, count);
            return string.Format(CultureInfo.InvariantCulture, "{0} {1} of {2}", title, selectedIndex + 1, count);
        }

        private static void SetControlsEnabled(bool enabled, params Control[] controls)
        {
            foreach (Control control in controls)
                control.Enabled = enabled;
        }

        private void ApplyNodeGrid()
        {
            ParticleChunkState chunk = SelectedChunk;
            if (chunk == null)
                return;

            int targetIndex = nodeListBox.SelectedIndex >= 0 ? nodeListBox.SelectedIndex : lastNodeIndex;
            ApplyNodeGrid(targetIndex);
        }

        private void ApplyNodeGrid(int targetIndex)
        {
            ParticleChunkState chunk = SelectedChunk;
            if (chunk == null)
                return;
            if (targetIndex < 0 || targetIndex >= chunk.Nodes.Count)
                return;

            if (nodeEventsGrid.IsCurrentCellInEditMode)
                nodeEventsGrid.EndEdit();
            nodeEventsGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);

            List<ParticleNodeEvent> events = new List<ParticleNodeEvent>();
            foreach (DataGridViewRow row in nodeEventsGrid.Rows)
            {
                if (row.IsNewRow)
                    continue;
                object actionValue = row.Cells[0].Value;
                object timeValue = row.Cells[1].Value;
                if (actionValue == null || timeValue == null)
                    continue;

                uint timeMilliseconds;
                if (!uint.TryParse(timeValue.ToString(), NumberStyles.Integer, CultureInfo.CurrentCulture, out timeMilliseconds) &&
                    !uint.TryParse(timeValue.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out timeMilliseconds))
                    throw new InvalidOperationException("Timeline time values must be whole milliseconds.");
                if (timeMilliseconds > 0x0FFFFFFFu)
                    throw new InvalidOperationException("Timeline time values must be between 0 and 268435455 milliseconds.");

                ParticleNodeAction action;
                if (actionValue is ParticleNodeAction)
                    action = (ParticleNodeAction)actionValue;
                else
                    action = ParseNodeActionLabel(actionValue.ToString());

                events.Add(new ParticleNodeEvent { Action = action, TimeMilliseconds = timeMilliseconds, PreservedFlags = row.Tag is uint ? (uint)row.Tag : 0u });
            }

            ParticleNodeEntry updatedTimeline = EncodeNodeEvents(events);
            byte[] existingPadding = chunk.Nodes[targetIndex].Padding;
            updatedTimeline.Padding = existingPadding != null ? (byte[])existingPadding.Clone() : new byte[0];
            chunk.Nodes[targetIndex] = updatedTimeline;
        }

        private void ApplyChunkMetadata()
        {
            ParticleChunkState chunk = SelectedChunk;
            if (chunk == null)
                return;
            if (string.IsNullOrWhiteSpace(chunkNameTextBox.Text) || string.IsNullOrWhiteSpace(chunkPathTextBox.Text))
                throw new InvalidOperationException("Chunk name and chunk path are required.");
            chunk.ChunkName = chunkNameTextBox.Text.Trim();
            chunk.ChunkPath = chunkPathTextBox.Text.Trim();
        }

        private void SaveFile(bool saveAs)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                MessageBox.Show("No file loaded...");
                return;
            }

            ApplyChunkMetadata();
            EnsureNodeLinks(SelectedChunk);
            ApplyNodeGrid();

            string outputPath = filePath;
            if (saveAs)
            {
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.DefaultExt = ".xfbin";
                    dialog.Filter = "XFBIN Files (*.xfbin)|*.xfbin";
                    dialog.FileName = Path.GetFileName(filePath);
                    if (dialog.ShowDialog() != DialogResult.OK)
                        return;
                    outputPath = dialog.FileName;
                }
            }

            using (XfbinParserBackend backend = new XfbinParserBackend(filePath))
            {
                foreach (ParticleChunkState chunk in chunks.Where(x => x.DeletePending && !string.IsNullOrWhiteSpace(x.OriginalChunkName)))
                    backend.DeleteChunk(chunk.OriginalChunkName, ChunkType);

                foreach (ParticleChunkState chunk in chunks.Where(x => !x.DeletePending))
                {
                    backend.UpsertChunk(chunk.OriginalChunkName, chunk.ChunkName, ChunkType, chunk.ChunkPath, FileExtension, BuildChunkData(chunk), chunk.Version, chunk.VersionAttribute);
                    backend.SetChunkPageChunkMaps(chunk.ChunkName, ChunkType, BuildReferenceChunkMaps(chunk.References));
                }

                backend.RepackTo(outputPath);
            }

            filePath = outputPath;
            Text = "Particle Editor - " + Path.GetFileName(outputPath);
            SetStatus("Saved " + outputPath);
            foreach (ParticleChunkState chunk in chunks.Where(x => !x.DeletePending))
                chunk.OriginalChunkName = chunk.ChunkName;
            chunks.RemoveAll(x => x.DeletePending);
            RefreshChunkList(chunkComboBox.SelectedIndex);
        }

        private void AddChunk()
        {
            ParticleChunkState source = SelectedChunk;
            ParticleChunkState chunk = source != null ? CloneChunk(source) : CreateDefaultChunk();
            chunk.OriginalChunkName = "";
            chunk.DeletePending = false;
            chunk.ChunkName = BuildUniqueChunkName(chunk.ChunkName + "_copy");
            chunks.Add(chunk);
            RefreshChunkList(chunks.Count - 1);
        }

        private string BuildUniqueChunkName(string baseName)
        {
            string name = baseName;
            int suffix = 1;
            while (chunks.Any(x => !x.DeletePending && string.Equals(x.ChunkName, name, StringComparison.OrdinalIgnoreCase)))
            {
                name = baseName + "_" + suffix;
                suffix++;
            }

            return name;
        }

        private void DeleteChunk()
        {
            ParticleChunkState chunk = SelectedChunk;
            if (chunk == null)
                return;
            chunk.DeletePending = true;
            RefreshChunkList(Math.Max(0, chunkComboBox.SelectedIndex - 1));
        }

        private void EditReferences()
        {
            ParticleChunkState chunk = SelectedChunk;
            if (chunk == null)
                return;

            Tool_ParticleChunkReferenceEditor editor = new Tool_ParticleChunkReferenceEditor(chunk.References);
            openReferenceEditors.Add(editor, chunk);
            editor.FormClosed += referenceEditor_FormClosed;
            editor.Show(this);
            editor.Activate();
        }

        private void referenceEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            Tool_ParticleChunkReferenceEditor editor = sender as Tool_ParticleChunkReferenceEditor;
            ParticleChunkState chunk;
            if (editor == null || !openReferenceEditors.TryGetValue(editor, out chunk))
                return;

            openReferenceEditors.Remove(editor);
            editor.FormClosed -= referenceEditor_FormClosed;
            if (editor.DialogResult == DialogResult.OK && !chunk.DeletePending)
            {
                RemapReferenceIndexes(chunk, editor);
                chunk.References.Clear();
                chunk.References.AddRange(editor.BuildResult());
            }

            if (ReferenceEquals(SelectedChunk, chunk))
            {
                RefreshSectionLists();
                LoadSelectedObjects();
            }
            editor.Dispose();
        }

        private static void RemapReferenceIndexes(ParticleChunkState chunk, Tool_ParticleChunkReferenceEditor editor)
        {
            Dictionary<int, int> map = editor.BuildIndexMap();
            Func<uint, uint> remap = oldIndex =>
            {
                int newIndex;
                return map.TryGetValue((int)oldIndex, out newIndex) ? (uint)newIndex : 0u;
            };
            Func<int, int> remapSigned = oldIndex =>
            {
                if (oldIndex < 0)
                    return oldIndex;
                int newIndex;
                return map.TryGetValue(oldIndex, out newIndex) ? newIndex : 0;
            };

            foreach (ParticleManagerEntry entry in chunk.Managers)
                entry.AnimationChunkIndex = remap(entry.AnimationChunkIndex);
            foreach (ParticleResourceEntry entry in chunk.Resources)
                entry.EffectChunkIndex = remap(entry.EffectChunkIndex);
            foreach (ParticlePositionEntry entry in chunk.Positions)
            {
                entry.CoordChunkIndex = remapSigned(entry.CoordChunkIndex);
                entry.ClumpChunkIndex = remapSigned(entry.ClumpChunkIndex);
            }
            foreach (ParticleForceFieldEntry entry in chunk.ForceFields)
            {
                entry.CoordChunkIndex = remapSigned(entry.CoordChunkIndex);
                entry.ClumpChunkIndex = remapSigned(entry.ClumpChunkIndex);
            }
        }

        private void RefreshSelectedSection(bool reloadObjects)
        {
            RefreshSectionLists();
            if (reloadObjects)
                LoadSelectedObjects();
        }

        private void AddManagerEntry(ParticleManagerEntry template)
        {
            if (SelectedChunk == null)
                return;

            ParticleManagerEntry newEntry = template != null ? CloneManager(template) : new ParticleManagerEntry();
            newEntry.EntryIndex = GetNextParticleEntryIndex();
            SelectedChunk.Managers.Add(newEntry);
            EnsureNodeLinks(SelectedChunk);
            RefreshSelectedSection(false);
        }

        private void DeleteManagerEntry()
        {
            if (SelectedChunk == null || SelectedManagerIndex < 0 || SelectedManagerIndex >= SelectedChunk.Managers.Count)
                return;

            int removedIndex = SelectedManagerIndex;
            uint removedEntryIndex = SelectedChunk.Managers[removedIndex].EntryIndex;
            SelectedChunk.Managers.RemoveAt(removedIndex);
            if (removedIndex >= 0 && removedIndex < SelectedChunk.Nodes.Count)
                SelectedChunk.Nodes.RemoveAt(removedIndex);

            foreach (ParticleResourceEntry entry in SelectedChunk.Resources.Where(x => x.ParticleEntryIndex == removedEntryIndex))
                entry.ParticleEntryIndex = 0;
            foreach (ParticlePositionEntry entry in SelectedChunk.Positions.Where(x => x.ParticleEntryIndex == removedEntryIndex))
                entry.ParticleEntryIndex = 0;
            foreach (ParticleForceFieldEntry entry in SelectedChunk.ForceFields.Where(x => x.ParticleEntryIndex == removedEntryIndex))
                entry.ParticleEntryIndex = 0;

            RefreshSelectedSection(true);
        }

        private void AddNodeEntry(bool duplicateCurrent)
        {
            if (SelectedChunk == null)
                return;

            ParticleManagerEntry manager = duplicateCurrent && SelectedNodeRowIndex >= 0 && SelectedNodeRowIndex < SelectedChunk.Managers.Count
                ? CloneManager(SelectedChunk.Managers[SelectedNodeRowIndex])
                : new ParticleManagerEntry();
            manager.EntryIndex = GetNextParticleEntryIndex();
            SelectedChunk.Managers.Add(manager);

            ParticleNodeEntry node = duplicateCurrent && SelectedNodeRowIndex >= 0 && SelectedNodeRowIndex < SelectedChunk.Nodes.Count
                ? CloneNode(SelectedChunk.Nodes[SelectedNodeRowIndex])
                : new ParticleNodeEntry();
            SelectedChunk.Nodes.Add(node);
            RefreshSelectedSection(false);
        }

        private void DeleteNodeEntry()
        {
            if (SelectedChunk == null || SelectedNodeRowIndex < 0 || SelectedNodeRowIndex >= SelectedChunk.Nodes.Count)
                return;

            if (SelectedNodeRowIndex < SelectedChunk.Managers.Count)
                SelectedChunk.Managers.RemoveAt(SelectedNodeRowIndex);
            SelectedChunk.Nodes.RemoveAt(SelectedNodeRowIndex);
            RefreshSelectedSection(false);
            LoadSelectedNode();
        }

        private void AddListEntry<T>(List<T> list, T template, Func<T, T> clone) where T : class, new()
        {
            if (SelectedChunk == null || list == null)
                return;

            list.Add(template != null ? clone(template) : new T());
            RefreshSelectedSection(false);
        }

        private void DeleteListEntry<T>(List<T> list, int selectedIndex) where T : class
        {
            if (SelectedChunk == null || list == null || selectedIndex < 0 || selectedIndex >= list.Count)
                return;

            list.RemoveAt(selectedIndex);
            RefreshSelectedSection(true);
        }

        private void CopyClipboardEntry<T>(T entry, string entryType) where T : class
        {
            if (entry == null)
                return;

            copiedEntryType = entryType;
            copiedEntry = CloneCopiedEntry(entry);
        }

        private bool TryReadClipboardEntry<T>(string entryType, out T entry) where T : class
        {
            entry = null;
            if (copiedEntry == null || !string.Equals(copiedEntryType, entryType, StringComparison.Ordinal))
                return false;

            entry = CloneCopiedEntry(copiedEntry) as T;
            return entry != null;
        }

        private static object CloneCopiedEntry(object entry)
        {
            if (entry is ParticleManagerEntry) return CloneManager((ParticleManagerEntry)entry);
            if (entry is ParticleResourceEntry) return CloneResource((ParticleResourceEntry)entry);
            if (entry is ParticlePositionEntry) return ClonePosition((ParticlePositionEntry)entry);
            if (entry is ParticleForceFieldEntry) return CloneForceField((ParticleForceFieldEntry)entry);
            ParticleNodeClipboardEntry bundle = entry as ParticleNodeClipboardEntry;
            if (bundle != null)
            {
                return new ParticleNodeClipboardEntry
                {
                    Manager = bundle.Manager != null ? CloneManager(bundle.Manager) : null,
                    Node = bundle.Node != null ? CloneNode(bundle.Node) : null
                };
            }
            return null;
        }

        private void CopyManagerEntry() { CopyClipboardEntry(SelectedManagerEntry, "manager"); }

        private uint GetNextParticleEntryIndex()
        {
            if (SelectedChunk == null || SelectedChunk.Managers.Count == 0)
                return 0;

            return SelectedChunk.Managers[SelectedChunk.Managers.Count - 1].EntryIndex + 1;
        }

        private void PasteManagerEntry()
        {
            ParticleManagerEntry entry;
            if (!TryReadClipboardEntry("manager", out entry) || SelectedChunk == null)
                return;

            AddManagerEntry(entry);
        }

        private void CopyResourceEntry() { CopyClipboardEntry(SelectedResourceEntry, "resource"); }

        private void PasteResourceEntry()
        {
            ParticleResourceEntry entry;
            if (!TryReadClipboardEntry("resource", out entry) || SelectedChunk == null)
                return;

            AddListEntry(SelectedChunk.Resources, entry, CloneResource);
        }

        private void CopyPositionEntry() { CopyClipboardEntry(SelectedPositionEntry, "position"); }

        private void PastePositionEntry()
        {
            ParticlePositionEntry entry;
            if (!TryReadClipboardEntry("position", out entry) || SelectedChunk == null)
                return;

            AddListEntry(SelectedChunk.Positions, entry, ClonePosition);
        }

        private void CopyForceFieldEntry() { CopyClipboardEntry(SelectedForceFieldEntry, "forcefield"); }

        private void PasteForceFieldEntry()
        {
            ParticleForceFieldEntry entry;
            if (!TryReadClipboardEntry("forcefield", out entry) || SelectedChunk == null)
                return;

            AddListEntry(SelectedChunk.ForceFields, entry, CloneForceField);
        }

        private void CopyNodeEntry()
        {
            if (SelectedChunk == null || SelectedNodeRowIndex < 0 || SelectedNodeRowIndex >= SelectedChunk.Nodes.Count || SelectedNodeRowIndex >= SelectedChunk.Managers.Count)
                return;

            CopyClipboardEntry(new ParticleNodeClipboardEntry
            {
                Manager = CloneManager(SelectedChunk.Managers[SelectedNodeRowIndex]),
                Node = CloneNode(SelectedChunk.Nodes[SelectedNodeRowIndex])
            }, "nodebundle");
        }

        private void PasteNodeEntry()
        {
            ParticleNodeClipboardEntry entry;
            if (!TryReadClipboardEntry("nodebundle", out entry) || SelectedChunk == null || entry == null)
                return;

            ParticleManagerEntry manager = entry.Manager != null ? CloneManager(entry.Manager) : new ParticleManagerEntry();
            manager.EntryIndex = GetNextParticleEntryIndex();
            SelectedChunk.Managers.Add(manager);
            SelectedChunk.Nodes.Add(entry.Node != null ? CloneNode(entry.Node) : new ParticleNodeEntry());
            RefreshSelectedSection(false);
        }

        private static string GetNodeActionLabel(ParticleNodeAction action)
        {
            return action == ParticleNodeAction.On ? "Start" : action == ParticleNodeAction.Clear ? "Clear" : "Stop";
        }

        private static ParticleNodeAction ParseNodeActionLabel(string value)
        {
            if (value == "Clear") return ParticleNodeAction.Clear;
            return value == "Stop" || value == "Disabled / Off" ? ParticleNodeAction.Off : ParticleNodeAction.On;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.DefaultExt = ".xfbin";
                dialog.Filter = "XFBIN Files (*.xfbin)|*.xfbin";
                if (dialog.ShowDialog() == DialogResult.OK)
                    LoadFile(dialog.FileName);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e) { SaveFile(false); }
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e) { SaveFile(true); }
        private void closeToolStripMenuItem_Click(object sender, EventArgs e) { chunks.Clear(); filePath = ""; ResetUi(); }
        private void chunkComboBox_SelectedIndexChanged(object sender, EventArgs e) { if (!suppressChunkSelection) LoadSelectedChunk(); }
        private void saveChunkMetaButton_Click(object sender, EventArgs e) { ApplyChunkMetadata(); RefreshChunkList(chunkComboBox.SelectedIndex); }
        private void addChunkButton_Click(object sender, EventArgs e) { AddChunk(); }
        private void deleteChunkButton_Click(object sender, EventArgs e) { DeleteChunk(); }
        private void editReferencesButton_Click(object sender, EventArgs e) { EditReferences(); }
        private void managerListBox_SelectedIndexChanged(object sender, EventArgs e) { if (!suppressSectionSelection) LoadSelectedObjects(); }
        private void resourceListBox_SelectedIndexChanged(object sender, EventArgs e) { if (!suppressSectionSelection) LoadSelectedObjects(); }
        private void positionListBox_SelectedIndexChanged(object sender, EventArgs e) { if (!suppressSectionSelection) LoadSelectedObjects(); }
        private void forceFieldListBox_SelectedIndexChanged(object sender, EventArgs e) { if (!suppressSectionSelection) LoadSelectedObjects(); }
        private void nodeListBox_SelectedIndexChanged(object sender, EventArgs e) { if (suppressSectionSelection) return; if (lastNodeIndex >= 0 && lastNodeIndex != nodeListBox.SelectedIndex) ApplyNodeGrid(lastNodeIndex); LoadSelectedNode(); }

        private void nodeEventsGrid_SelectionChanged(object sender, EventArgs e)
        {
            nodeDeleteEventButton.Enabled = nodeEventsGrid.Enabled && nodeEventsGrid.SelectedRows.Count > 0;
        }

        private void nodeEventsGrid_CellValidated(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 1 || e.RowIndex >= nodeEventsGrid.Rows.Count)
                return;

            DataGridViewRow row = nodeEventsGrid.Rows[e.RowIndex];
            uint timeMilliseconds;
            if (row.Cells[1].Value != null && uint.TryParse(row.Cells[1].Value.ToString(), NumberStyles.Integer, CultureInfo.CurrentCulture, out timeMilliseconds) && timeMilliseconds <= 0x0FFFFFFFu)
                row.Cells[2].Value = timeMilliseconds / 33f;
        }

        private void managerAddButton_Click(object sender, EventArgs e) { AddManagerEntry(null); }
        private void managerCopyButton_Click(object sender, EventArgs e) { CopyManagerEntry(); }
        private void managerPasteButton_Click(object sender, EventArgs e) { PasteManagerEntry(); }
        private void managerDuplicateButton_Click(object sender, EventArgs e) { AddManagerEntry(SelectedManagerEntry); }
        private void managerDeleteButton_Click(object sender, EventArgs e) { DeleteManagerEntry(); }
        private void resourceAddButton_Click(object sender, EventArgs e) { AddListEntry(SelectedChunk != null ? SelectedChunk.Resources : null, null, CloneResource); }
        private void resourceCopyButton_Click(object sender, EventArgs e) { CopyResourceEntry(); }
        private void resourcePasteButton_Click(object sender, EventArgs e) { PasteResourceEntry(); }
        private void resourceDuplicateButton_Click(object sender, EventArgs e) { AddListEntry(SelectedChunk != null ? SelectedChunk.Resources : null, SelectedResourceEntry, CloneResource); }
        private void resourceDeleteButton_Click(object sender, EventArgs e) { DeleteListEntry(SelectedChunk != null ? SelectedChunk.Resources : null, SelectedResourceIndex); }
        private void positionAddButton_Click(object sender, EventArgs e) { AddListEntry(SelectedChunk != null ? SelectedChunk.Positions : null, null, ClonePosition); }
        private void positionCopyButton_Click(object sender, EventArgs e) { CopyPositionEntry(); }
        private void positionPasteButton_Click(object sender, EventArgs e) { PastePositionEntry(); }
        private void positionDuplicateButton_Click(object sender, EventArgs e) { AddListEntry(SelectedChunk != null ? SelectedChunk.Positions : null, SelectedPositionEntry, ClonePosition); }
        private void positionDeleteButton_Click(object sender, EventArgs e) { DeleteListEntry(SelectedChunk != null ? SelectedChunk.Positions : null, SelectedPositionIndex); }
        private void forceFieldAddButton_Click(object sender, EventArgs e) { AddListEntry(SelectedChunk != null ? SelectedChunk.ForceFields : null, null, CloneForceField); }
        private void forceFieldCopyButton_Click(object sender, EventArgs e) { CopyForceFieldEntry(); }
        private void forceFieldPasteButton_Click(object sender, EventArgs e) { PasteForceFieldEntry(); }
        private void forceFieldDuplicateButton_Click(object sender, EventArgs e) { AddListEntry(SelectedChunk != null ? SelectedChunk.ForceFields : null, SelectedForceFieldEntry, CloneForceField); }
        private void forceFieldDeleteButton_Click(object sender, EventArgs e) { DeleteListEntry(SelectedChunk != null ? SelectedChunk.ForceFields : null, SelectedForceFieldIndex); }
        private void nodeAddButton_Click(object sender, EventArgs e) { AddNodeEntry(false); }
        private void nodeCopyButton_Click(object sender, EventArgs e) { CopyNodeEntry(); }
        private void nodePasteButton_Click(object sender, EventArgs e) { PasteNodeEntry(); }
        private void nodeDuplicateButton_Click(object sender, EventArgs e) { AddNodeEntry(true); }
        private void nodeDeleteButton_Click(object sender, EventArgs e) { DeleteNodeEntry(); }
        private void nodeSaveButton_Click(object sender, EventArgs e) { ApplyNodeGrid(); RefreshSelectedSection(false); }
        private void nodeAddEventButton_Click(object sender, EventArgs e) { nodeEventsGrid.Rows.Add(GetNodeActionLabel(ParticleNodeAction.On), 0u, 0f); }
        private void nodeDeleteEventButton_Click(object sender, EventArgs e) { foreach (DataGridViewRow row in nodeEventsGrid.SelectedRows) if (!row.IsNewRow) nodeEventsGrid.Rows.Remove(row); }

        private static ParticleChunkState CreateDefaultChunk()
        {
            ParticleChunkState chunk = new ParticleChunkState
            {
                ChunkName = "new_particle",
                ChunkPath = @"c\particle\new_particle.max",
                Version = 121,
                VersionAttribute = 2024
            };

            for (int i = 0; i < chunk.Headers.Length; i++)
                chunk.Headers[i].Value = DefaultHeaderValues[i];

            return chunk;
        }

        private static ParticleChunkState CloneChunk(ParticleChunkState source)
        {
            ParticleChunkState clone = new ParticleChunkState
            {
                OriginalChunkName = source.OriginalChunkName,
                ChunkName = source.ChunkName,
                ChunkPath = source.ChunkPath,
                Version = source.Version,
                VersionAttribute = source.VersionAttribute,
                UsesVersion78Layout = source.UsesVersion78Layout,
                DeletePending = source.DeletePending
            };

            for (int i = 0; i < source.Headers.Length; i++)
            {
                clone.Headers[i].Value = source.Headers[i].Value;
                clone.Headers[i].Count = source.Headers[i].Count;
                clone.Headers[i].Size = source.Headers[i].Size;
            }

            clone.Managers.AddRange(source.Managers.Select(CloneManager));
            clone.Resources.AddRange(source.Resources.Select(CloneResource));
            clone.Positions.AddRange(source.Positions.Select(ClonePosition));
            clone.ForceFields.AddRange(source.ForceFields.Select(CloneForceField));
            clone.Nodes.AddRange(source.Nodes.Select(CloneNode));
            clone.References.AddRange(CloneReferences(source.References));
            clone.ExtendedData = source.ExtendedData != null ? (byte[])source.ExtendedData.Clone() : new byte[0];
            clone.CutoutData = source.CutoutData == null ? null : ReadCutoutData(BuildCutoutData(source.CutoutData));
            return clone;
        }

        private static ParticleManagerEntry CloneManager(ParticleManagerEntry entry)
        {
            return new ParticleManagerEntry
            {
                AnimationChunkIndex = entry.AnimationChunkIndex,
                EntryIndex = entry.EntryIndex,
                Reserved08Word0 = entry.Reserved08Word0,
                Reserved08Word1 = entry.Reserved08Word1,
                AllocationMode = entry.AllocationMode,
                SpawnType = entry.SpawnType,
                DirectionType = entry.DirectionType,
                ParticleInstanceMode = entry.ParticleInstanceMode,
                RotationType = entry.RotationType,
                ControlRate = entry.ControlRate,
                GeneratorFlags = entry.GeneratorFlags,
                ForceFieldMask = entry.ForceFieldMask,
                GeneratorEndTime = entry.GeneratorEndTime,
                Cutout = entry.Cutout,
                Reserved1F = entry.Reserved1F,
                ParticleCountOrRate = entry.ParticleCountOrRate,
                SpawnRadius = entry.SpawnRadius,
                SpawnRadiusRandomness = entry.SpawnRadiusRandomness,
                Lifetime = entry.Lifetime,
                Reserved2E = entry.Reserved2E,
                LifetimeRandomness = entry.LifetimeRandomness,
                InitialSpeed = entry.InitialSpeed,
                InitialSpeedRandomness = entry.InitialSpeedRandomness,
                EmissionAngle1 = entry.EmissionAngle1,
                EmissionAngle2 = entry.EmissionAngle2,
                EmissionAngle1Randomness = entry.EmissionAngle1Randomness,
                EmissionAngle2Randomness = entry.EmissionAngle2Randomness,
                FadeIn = entry.FadeIn,
                FadeOut = entry.FadeOut,
                ForceMultiplier = entry.ForceMultiplier,
                ForceRandomness = entry.ForceRandomness,
                StartScaleX = entry.StartScaleX,
                StartScaleY = entry.StartScaleY,
                StartScaleZ = entry.StartScaleZ,
                RandomScaleX = entry.RandomScaleX,
                RandomScaleY = entry.RandomScaleY,
                RandomScaleZ = entry.RandomScaleZ,
                MiddleScaleX = entry.MiddleScaleX,
                MiddleScaleY = entry.MiddleScaleY,
                MiddleScaleZ = entry.MiddleScaleZ,
                EndScaleX = entry.EndScaleX,
                EndScaleY = entry.EndScaleY,
                EndScaleZ = entry.EndScaleZ,
                ScaleInterpolationPoint = entry.ScaleInterpolationPoint,
                StartColorR = entry.StartColorR,
                StartColorG = entry.StartColorG,
                StartColorB = entry.StartColorB,
                StartColorA = entry.StartColorA,
                MiddleColorR = entry.MiddleColorR,
                MiddleColorG = entry.MiddleColorG,
                MiddleColorB = entry.MiddleColorB,
                MiddleColorA = entry.MiddleColorA,
                EndColorR = entry.EndColorR,
                EndColorG = entry.EndColorG,
                EndColorB = entry.EndColorB,
                EndColorA = entry.EndColorA,
                ColorInterpolationPoint = entry.ColorInterpolationPoint,
                FieldC4 = entry.FieldC4,
                FieldC8 = entry.FieldC8,
                FieldCC = entry.FieldCC,
            };
        }

        private static ParticleResourceEntry CloneResource(ParticleResourceEntry entry)
        {
            return new ParticleResourceEntry
            {
                EffectChunkIndex = entry.EffectChunkIndex,
                ParticleEntryIndex = entry.ParticleEntryIndex,
                Reserved08Word0 = entry.Reserved08Word0,
                Reserved08Word1 = entry.Reserved08Word1,
                Field10 = entry.Field10,
                Field14 = entry.Field14,
                DrawFlags = entry.DrawFlags,
                ResourceType = entry.ResourceType,
            };
        }

        private static ParticlePositionEntry ClonePosition(ParticlePositionEntry entry)
        {
            return new ParticlePositionEntry
            {
                CoordChunkIndex = entry.CoordChunkIndex,
                ParticleEntryIndex = entry.ParticleEntryIndex,
                Field08 = entry.Field08,
                Reserved0C = entry.Reserved0C,
                DirectionX = entry.DirectionX,
                DirectionY = entry.DirectionY,
                DirectionZ = entry.DirectionZ,
                NodeEnd = entry.NodeEnd,
                WorldSpace = entry.WorldSpace,
                Reserved24Word0 = entry.Reserved24Word0,
                Reserved24Word1 = entry.Reserved24Word1,
                Reserved24Word2 = entry.Reserved24Word2,
                ClumpChunkIndex = entry.ClumpChunkIndex,
                Field34 = entry.Field34,
                HasVersion78Fields = entry.HasVersion78Fields,
            };
        }

        private static ParticleForceFieldEntry CloneForceField(ParticleForceFieldEntry entry)
        {
            return new ParticleForceFieldEntry
            {
                CoordChunkIndex = entry.CoordChunkIndex,
                ParticleEntryIndex = entry.ParticleEntryIndex,
                Field08 = entry.Field08,
                Reserved0C = entry.Reserved0C,
                DirectionX = entry.DirectionX,
                DirectionY = entry.DirectionY,
                DirectionZ = entry.DirectionZ,
                NodeEnd = entry.NodeEnd,
                WorldSpace = entry.WorldSpace,
                Reserved24Word0 = entry.Reserved24Word0,
                Reserved24Word1 = entry.Reserved24Word1,
                Reserved24Word2 = entry.Reserved24Word2,
                CalcType = entry.CalcType,
                DirectionSpace = entry.DirectionSpace,
                UseRadius = entry.UseRadius,
                Reserved33 = entry.Reserved33,
                ForceScope = entry.ForceScope,
                Radius = entry.Radius,
                Falloff = entry.Falloff,
                Strength = entry.Strength,
                StrengthAdjustment = entry.StrengthAdjustment,
                Reserved48Word0 = entry.Reserved48Word0,
                Reserved48Word1 = entry.Reserved48Word1,
                RotationScaleX = entry.RotationScaleX,
                RotationScaleY = entry.RotationScaleY,
                RotationScaleZ = entry.RotationScaleZ,
                Field5C = entry.Field5C,
                ClumpChunkIndex = entry.ClumpChunkIndex,
                Field64 = entry.Field64,
                Reserved68Word0 = entry.Reserved68Word0,
                Reserved68Word1 = entry.Reserved68Word1,
                HasVersion78Fields = entry.HasVersion78Fields,
            };
        }

        private static ParticleNodeEntry CloneNode(ParticleNodeEntry entry)
        {
            ParticleNodeEntry clone = new ParticleNodeEntry();
            clone.Frames.AddRange(entry.Frames.Select(x => new ParticleFrameEntry { RawValue = x.RawValue }));
            clone.Padding = entry.Padding != null ? (byte[])entry.Padding.Clone() : new byte[0];
            return clone;
        }

        private static List<ParticleChunkReferenceEntry> CloneReferences(IEnumerable<ParticleChunkReferenceEntry> entries)
        {
            return entries.Select(x => new ParticleChunkReferenceEntry
            {
                Name = x.Name,
                Type = x.Type,
                Path = x.Path
            }).ToList();
        }

        private static string BuildChunkLabel(ParticleChunkState chunk)
        {
            string path = string.IsNullOrWhiteSpace(chunk.ChunkPath) ? "(no path)" : chunk.ChunkPath;
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0} | {1} | {2} | {3} | Links:{4} M:{5} R:{6} P:{7} F:{8} T:{9} Ext:{10}B",
                string.IsNullOrWhiteSpace(chunk.ChunkName) ? "(unnamed chunk)" : chunk.ChunkName,
                chunk.Version == 0 ? "version not supplied" : "v0x" + chunk.Version.ToString("X2", CultureInfo.InvariantCulture),
                chunk.UsesVersion78Layout ? "v0x78+ entry layout" : "legacy entry layout",
                path,
                chunk.References.Count,
                chunk.Managers.Count,
                chunk.Resources.Count,
                chunk.Positions.Count,
                chunk.ForceFields.Count,
                chunk.Nodes.Count,
                chunk.ExtendedData != null ? chunk.ExtendedData.Length : 0);
        }

        private static List<ParticleChunkReferenceEntry> ExtractReferenceEntries(XfbinParserPageDefinition definition, string chunkName, string chunkType)
        {
            List<ParticleChunkReferenceEntry> result = new List<ParticleChunkReferenceEntry>();
            if (definition == null || definition.ChunkMaps == null)
                return result;

            foreach (XfbinParserChunkMap map in definition.ChunkMaps)
            {
                if (map == null)
                    continue;
                if (string.Equals(map.Type, "nuccChunkNull", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(map.Type, "nuccChunkPage", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(map.Type, "nuccChunkIndex", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (string.Equals(map.Type, chunkType, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(map.Name, chunkName, StringComparison.OrdinalIgnoreCase))
                    continue;

                result.Add(new ParticleChunkReferenceEntry
                {
                    Name = map.Name ?? "",
                    Type = map.Type ?? "",
                    Path = map.Path ?? ""
                });
            }

            return result;
        }

        private static List<XfbinParserChunkMap> BuildReferenceChunkMaps(IEnumerable<ParticleChunkReferenceEntry> references)
        {
            return references.Select(x => new XfbinParserChunkMap
            {
                Name = x.Name ?? "",
                Type = x.Type ?? "",
                Path = x.Path ?? ""
            }).ToList();
        }

        private static string ResolveReferenceLabel(ParticleChunkState chunk, uint referenceIndex)
        {
            if (chunk == null)
                return "(none)";
            if (referenceIndex >= chunk.References.Count)
                return "(invalid index " + referenceIndex.ToString(CultureInfo.InvariantCulture) + ")";

            ParticleChunkReferenceEntry entry = chunk.References[(int)referenceIndex];
            string name = string.IsNullOrWhiteSpace(entry.Name) ? "(unnamed)" : entry.Name;
            return name + " [" + entry.Type + "]";
        }

        private static string ResolveReferenceLabel(ParticleChunkState chunk, int referenceIndex)
        {
            if (referenceIndex < 0)
                return "(none: " + referenceIndex.ToString(CultureInfo.InvariantCulture) + ")";
            return ResolveReferenceLabel(chunk, (uint)referenceIndex);
        }

        private static List<ParticleNodeEvent> DecodeNodeEvents(ParticleNodeEntry node)
        {
            List<ParticleNodeEvent> events = new List<ParticleNodeEvent>();
            if (node == null)
                return events;

            foreach (ParticleFrameEntry frame in node.Frames)
            {
                events.Add(new ParticleNodeEvent
                {
                    Action = (frame.RawValue & 0x80000000u) != 0 ? ParticleNodeAction.On : (frame.RawValue & 0x40000000u) != 0 ? ParticleNodeAction.Clear : ParticleNodeAction.Off,
                    TimeMilliseconds = frame.RawValue & 0x0FFFFFFFu,
                    PreservedFlags = frame.RawValue & ((frame.RawValue & 0x80000000u) != 0 ? 0x70000000u : 0x30000000u)
                });
            }

            return events;
        }

        private static ParticleNodeEntry EncodeNodeEvents(IEnumerable<ParticleNodeEvent> events)
        {
            ParticleNodeEntry node = new ParticleNodeEntry();
            foreach (ParticleNodeEvent particleEvent in events)
            {
                node.Frames.Add(new ParticleFrameEntry
                {
                    RawValue = (particleEvent.TimeMilliseconds & 0x0FFFFFFFu) | (particleEvent.PreservedFlags & (particleEvent.Action == ParticleNodeAction.On ? 0x70000000u : 0x30000000u)) | (particleEvent.Action == ParticleNodeAction.On ? 0x80000000u : particleEvent.Action == ParticleNodeAction.Clear ? 0x40000000u : 0u)
                });
            }

            return node;
        }

        private static bool TryParseChunk(XfbinBinaryChunkItem item, out ParticleChunkState chunk)
        {
            chunk = null;
            byte[] bytes = item.BinaryData;
            if (bytes == null || bytes.Length < HeaderTableSize)
                return false;

            ParticleChunkState state = new ParticleChunkState
            {
                OriginalChunkName = item.ChunkName ?? "",
                ChunkName = item.ChunkName ?? "",
                ChunkPath = item.ChunkPath ?? "",
                Version = item.Version,
                VersionAttribute = item.VersionAttribute
            };

            for (int i = 0; i < SectionCount; i++)
            {
                int headerOffset = i * 8;
                state.Headers[i].Value = ReadUInt32BE(bytes, headerOffset);
                state.Headers[i].Count = ReadUInt16BE(bytes, headerOffset + 4);
                state.Headers[i].Size = ReadUInt16BE(bytes, headerOffset + 6);
            }

            state.UsesVersion78Layout = state.Version == 0 ? DetectVersion78Layout(state) : state.Version > 0x77;
            state.Headers[0].Size = state.Headers[0].Count * ParticleManagerSize;
            state.Headers[1].Size = state.Headers[1].Count * ParticleResourceSize;
            state.Headers[2].Size = state.Headers[2].Count * (state.UsesVersion78Layout ? ParticlePositionSize : ParticlePositionLegacySize);
            state.Headers[3].Size = state.Headers[3].Count * (state.UsesVersion78Layout ? ParticleForceFieldSize : ParticleForceFieldLegacySize);

            int managerOffset = HeaderTableSize;
            int resourceOffset = managerOffset + state.Headers[0].Size;
            int positionOffset = resourceOffset + state.Headers[1].Size;
            int forceFieldOffset = positionOffset + state.Headers[2].Size;
            int nodeOffset = forceFieldOffset + state.Headers[3].Size;

            if (nodeOffset + state.Headers[4].Size > bytes.Length)
                return false;

            if (!TryParseManagers(bytes, managerOffset, state.Headers[0], state.Managers))
                return false;
            if (!TryParseResources(bytes, resourceOffset, state.Headers[1], state.Resources))
                return false;
            if (!TryParsePositions(bytes, positionOffset, state.Headers[2], state.Positions))
                return false;
            if (!TryParseForceFields(bytes, forceFieldOffset, state.Headers[3], state.ForceFields))
                return false;
            if (!TryParseNodes(bytes, nodeOffset, state.Headers[4], state.Nodes))
                return false;

            int extendedDataOffset = nodeOffset + state.Headers[4].Size;
            if (extendedDataOffset < bytes.Length)
            {
                state.ExtendedData = new byte[bytes.Length - extendedDataOffset];
                Buffer.BlockCopy(bytes, extendedDataOffset, state.ExtendedData, 0, state.ExtendedData.Length);
            }

            if (HasCutoutData(state))
            {
                try { state.CutoutData = ReadCutoutData(state.ExtendedData); }
                catch (InvalidDataException) { return false; }
            }

            chunk = state;
            return true;
        }

        private static byte[] BuildChunkData(ParticleChunkState chunk)
        {
            if (chunk.Version != 0)
                chunk.UsesVersion78Layout = chunk.Version > 0x77;
            byte[] managerBytes = BuildManagers(chunk.Managers);
            byte[] resourceBytes = BuildResources(chunk.Resources);
            byte[] positionBytes = BuildPositions(chunk.Positions, chunk.UsesVersion78Layout);
            byte[] forceFieldBytes = BuildForceFields(chunk.ForceFields, chunk.UsesVersion78Layout);
            byte[] nodeBytes = BuildNodes(chunk.Nodes);
            byte[] extendedData = chunk.CutoutData != null ? BuildCutoutData(chunk.CutoutData)
                : HasCutoutData(chunk) ? BuildCutoutData(new ParticleCutoutData()) : chunk.ExtendedData ?? new byte[0];

            byte[] output = new byte[HeaderTableSize + managerBytes.Length + resourceBytes.Length + positionBytes.Length + forceFieldBytes.Length + nodeBytes.Length + extendedData.Length];
            Buffer.BlockCopy(managerBytes, 0, output, HeaderTableSize, managerBytes.Length);
            Buffer.BlockCopy(resourceBytes, 0, output, HeaderTableSize + managerBytes.Length, resourceBytes.Length);
            Buffer.BlockCopy(positionBytes, 0, output, HeaderTableSize + managerBytes.Length + resourceBytes.Length, positionBytes.Length);
            Buffer.BlockCopy(forceFieldBytes, 0, output, HeaderTableSize + managerBytes.Length + resourceBytes.Length + positionBytes.Length, forceFieldBytes.Length);
            Buffer.BlockCopy(nodeBytes, 0, output, HeaderTableSize + managerBytes.Length + resourceBytes.Length + positionBytes.Length + forceFieldBytes.Length, nodeBytes.Length);
            Buffer.BlockCopy(extendedData, 0, output, HeaderTableSize + managerBytes.Length + resourceBytes.Length + positionBytes.Length + forceFieldBytes.Length + nodeBytes.Length, extendedData.Length);

            // Each section entry stores the section's total byte size (count x record size), as in every game file.
            WriteSectionHeader(output, 0x00, chunk.Headers[0].Value == 0 ? DefaultHeaderValues[0] : chunk.Headers[0].Value, chunk.Managers.Count, managerBytes.Length);
            WriteSectionHeader(output, 0x08, chunk.Headers[1].Value == 0 ? DefaultHeaderValues[1] : chunk.Headers[1].Value, chunk.Resources.Count, resourceBytes.Length);
            WriteSectionHeader(output, 0x10, chunk.Headers[2].Value == 0 ? DefaultHeaderValues[2] : chunk.Headers[2].Value, chunk.Positions.Count, positionBytes.Length);
            WriteSectionHeader(output, 0x18, chunk.Headers[3].Value == 0 ? DefaultHeaderValues[3] : chunk.Headers[3].Value, chunk.ForceFields.Count, forceFieldBytes.Length);
            WriteSectionHeader(output, 0x20, chunk.Headers[4].Value == 0 ? DefaultHeaderValues[4] : chunk.Headers[4].Value, chunk.Nodes.Count, nodeBytes.Length);
            return output;
        }

        private static void WriteSectionHeader(byte[] output, int offset, uint value, int count, int size)
        {
            WriteUInt32BE(output, offset, value);
            WriteUInt16BE(output, offset + 4, checked((ushort)count));
            WriteUInt16BE(output, offset + 6, checked((ushort)size));
        }

        private static bool DetectVersion78Layout(ParticleChunkState chunk)
        {
            if (chunk.Headers[2].Count > 0)
                return chunk.Headers[2].Size == ParticlePositionSize || chunk.Headers[2].Size == chunk.Headers[2].Count * ParticlePositionSize;
            if (chunk.Headers[3].Count > 0)
                return chunk.Headers[3].Size == ParticleForceFieldSize || chunk.Headers[3].Size == chunk.Headers[3].Count * ParticleForceFieldSize;
            return chunk.Version == 0 || chunk.Version > 0x77;
        }

        private static bool TryParseManagers(byte[] bytes, int offset, ParticleSectionHeaderState header, List<ParticleManagerEntry> output)
        {
            output.Clear();
            if (header.Count == 0)
                return header.Size == 0;
            if (header.Size != header.Count * ParticleManagerSize)
                return false;

            for (int i = 0; i < header.Count; i++)
            {
                int e = offset + i * ParticleManagerSize;
                var entry = new ParticleManagerEntry();
                entry.AnimationChunkIndex = ReadUInt32BE(bytes, e + 0x00);
                entry.EntryIndex = ReadUInt32BE(bytes, e + 0x04);
                entry.Reserved08Word0 = ReadUInt32BE(bytes, e + 0x08);
                entry.Reserved08Word1 = ReadUInt32BE(bytes, e + 0x0C);
                entry.AllocationMode = (ParticleEmitMode)bytes[e + 0x10];
                entry.SpawnType = (ParticleSpawnType)bytes[e + 0x11];
                entry.DirectionType = (ParticleDirectionType)bytes[e + 0x12];
                entry.ParticleInstanceMode = (ParticleFollowMode)bytes[e + 0x13];
                entry.RotationType = (ParticleRotationType)bytes[e + 0x14];
                entry.ControlRate = bytes[e + 0x15];
                entry.GeneratorFlags = (ParticleGeneratorFlags)ReadUInt16BE(bytes, e + 0x16);
                entry.ForceFieldMask = (ParticleForceScope)ReadUInt32BE(bytes, e + 0x18);
                entry.GeneratorEndTime = ReadInt16BE(bytes, e + 0x1C);
                entry.Cutout = bytes[e + 0x1E];
                entry.Reserved1F = bytes[e + 0x1F];
                entry.ParticleCountOrRate = ReadSingleBE(bytes, e + 0x20);
                entry.SpawnRadius = ReadSingleBE(bytes, e + 0x24);
                entry.SpawnRadiusRandomness = ReadSingleBE(bytes, e + 0x28);
                entry.Lifetime = ReadUInt16BE(bytes, e + 0x2C);
                entry.Reserved2E = ReadUInt16BE(bytes, e + 0x2E);
                entry.LifetimeRandomness = ReadSingleBE(bytes, e + 0x30);
                entry.InitialSpeed = ReadSingleBE(bytes, e + 0x34);
                entry.InitialSpeedRandomness = ReadSingleBE(bytes, e + 0x38);
                entry.EmissionAngle1 = ReadSingleBE(bytes, e + 0x3C);
                entry.EmissionAngle2 = ReadSingleBE(bytes, e + 0x40);
                entry.EmissionAngle1Randomness = ReadSingleBE(bytes, e + 0x44);
                entry.EmissionAngle2Randomness = ReadSingleBE(bytes, e + 0x48);
                entry.FadeIn = ReadSingleBE(bytes, e + 0x4C);
                entry.FadeOut = ReadSingleBE(bytes, e + 0x50);
                entry.ForceMultiplier = ReadSingleBE(bytes, e + 0x54);
                entry.ForceRandomness = ReadSingleBE(bytes, e + 0x58);
                entry.StartScaleX = ReadSingleBE(bytes, e + 0x5C);
                entry.StartScaleY = ReadSingleBE(bytes, e + 0x60);
                entry.StartScaleZ = ReadSingleBE(bytes, e + 0x64);
                entry.RandomScaleX = ReadSingleBE(bytes, e + 0x68);
                entry.RandomScaleY = ReadSingleBE(bytes, e + 0x6C);
                entry.RandomScaleZ = ReadSingleBE(bytes, e + 0x70);
                entry.MiddleScaleX = ReadSingleBE(bytes, e + 0x74);
                entry.MiddleScaleY = ReadSingleBE(bytes, e + 0x78);
                entry.MiddleScaleZ = ReadSingleBE(bytes, e + 0x7C);
                entry.EndScaleX = ReadSingleBE(bytes, e + 0x80);
                entry.EndScaleY = ReadSingleBE(bytes, e + 0x84);
                entry.EndScaleZ = ReadSingleBE(bytes, e + 0x88);
                entry.ScaleInterpolationPoint = ReadSingleBE(bytes, e + 0x8C);
                entry.StartColorR = ReadSingleBE(bytes, e + 0x90);
                entry.StartColorG = ReadSingleBE(bytes, e + 0x94);
                entry.StartColorB = ReadSingleBE(bytes, e + 0x98);
                entry.StartColorA = ReadSingleBE(bytes, e + 0x9C);
                entry.MiddleColorR = ReadSingleBE(bytes, e + 0xA0);
                entry.MiddleColorG = ReadSingleBE(bytes, e + 0xA4);
                entry.MiddleColorB = ReadSingleBE(bytes, e + 0xA8);
                entry.MiddleColorA = ReadSingleBE(bytes, e + 0xAC);
                entry.EndColorR = ReadSingleBE(bytes, e + 0xB0);
                entry.EndColorG = ReadSingleBE(bytes, e + 0xB4);
                entry.EndColorB = ReadSingleBE(bytes, e + 0xB8);
                entry.EndColorA = ReadSingleBE(bytes, e + 0xBC);
                entry.ColorInterpolationPoint = ReadSingleBE(bytes, e + 0xC0);
                entry.FieldC4 = ReadUInt32BE(bytes, e + 0xC4);
                entry.FieldC8 = ReadUInt32BE(bytes, e + 0xC8);
                entry.FieldCC = ReadUInt32BE(bytes, e + 0xCC);
                output.Add(entry);
            }
            return true;
        }

        private static bool TryParseResources(byte[] bytes, int offset, ParticleSectionHeaderState header, List<ParticleResourceEntry> output)
        {
            output.Clear();
            if (header.Count == 0)
                return header.Size == 0;
            if (header.Size != header.Count * ParticleResourceSize)
                return false;

            for (int i = 0; i < header.Count; i++)
            {
                int e = offset + i * ParticleResourceSize;
                var entry = new ParticleResourceEntry();
                entry.EffectChunkIndex = ReadUInt32BE(bytes, e + 0x00);
                entry.ParticleEntryIndex = ReadUInt32BE(bytes, e + 0x04);
                entry.Reserved08Word0 = ReadUInt32BE(bytes, e + 0x08);
                entry.Reserved08Word1 = ReadUInt32BE(bytes, e + 0x0C);
                entry.Field10 = ReadUInt32BE(bytes, e + 0x10);
                entry.Field14 = ReadUInt32BE(bytes, e + 0x14);
                entry.DrawFlags = (ParticleDrawFlags)ReadUInt32BE(bytes, e + 0x18);
                entry.ResourceType = (ParticleResourceType)ReadUInt32BE(bytes, e + 0x1C);
                output.Add(entry);
            }
            return true;
        }

        private static bool TryParsePositions(byte[] bytes, int offset, ParticleSectionHeaderState header, List<ParticlePositionEntry> output)
        {
            output.Clear();
            if (header.Count == 0)
                return header.Size == 0;
            bool hasVersion78Fields = header.Size == header.Count * ParticlePositionSize;
            int entrySize = hasVersion78Fields ? ParticlePositionSize : ParticlePositionLegacySize;
            if (header.Size != header.Count * entrySize)
                return false;

            for (int i = 0; i < header.Count; i++)
            {
                int e = offset + i * entrySize;
                var entry = new ParticlePositionEntry();
                entry.HasVersion78Fields = hasVersion78Fields;
                entry.CoordChunkIndex = ReadInt32BE(bytes, e + 0x00);
                entry.ParticleEntryIndex = ReadUInt32BE(bytes, e + 0x04);
                entry.Field08 = ReadUInt32BE(bytes, e + 0x08);
                entry.Reserved0C = ReadUInt32BE(bytes, e + 0x0C);
                entry.DirectionX = ReadSingleBE(bytes, e + 0x10);
                entry.DirectionY = ReadSingleBE(bytes, e + 0x14);
                entry.DirectionZ = ReadSingleBE(bytes, e + 0x18);
                entry.NodeEnd = ReadUInt32BE(bytes, e + 0x1C);
                entry.WorldSpace = ReadUInt32BE(bytes, e + 0x20);
                entry.Reserved24Word0 = ReadUInt32BE(bytes, e + 0x24);
                entry.Reserved24Word1 = ReadUInt32BE(bytes, e + 0x28);
                entry.Reserved24Word2 = ReadUInt32BE(bytes, e + 0x2C);
                if (hasVersion78Fields) entry.ClumpChunkIndex = ReadInt32BE(bytes, e + 0x30);
                if (hasVersion78Fields) entry.Field34 = ReadUInt32BE(bytes, e + 0x34);
                output.Add(entry);
            }
            return true;
        }

        private static bool TryParseForceFields(byte[] bytes, int offset, ParticleSectionHeaderState header, List<ParticleForceFieldEntry> output)
        {
            output.Clear();
            if (header.Count == 0)
                return header.Size == 0;
            bool hasVersion78Fields = header.Size == header.Count * ParticleForceFieldSize;
            int entrySize = hasVersion78Fields ? ParticleForceFieldSize : ParticleForceFieldLegacySize;
            if (header.Size != header.Count * entrySize)
                return false;

            for (int i = 0; i < header.Count; i++)
            {
                int e = offset + i * entrySize;
                var entry = new ParticleForceFieldEntry();
                entry.HasVersion78Fields = hasVersion78Fields;
                entry.CoordChunkIndex = ReadInt32BE(bytes, e + 0x00);
                entry.ParticleEntryIndex = ReadUInt32BE(bytes, e + 0x04);
                entry.Field08 = ReadUInt32BE(bytes, e + 0x08);
                entry.Reserved0C = ReadUInt32BE(bytes, e + 0x0C);
                entry.DirectionX = ReadSingleBE(bytes, e + 0x10);
                entry.DirectionY = ReadSingleBE(bytes, e + 0x14);
                entry.DirectionZ = ReadSingleBE(bytes, e + 0x18);
                entry.NodeEnd = ReadUInt32BE(bytes, e + 0x1C);
                entry.WorldSpace = ReadUInt32BE(bytes, e + 0x20);
                entry.Reserved24Word0 = ReadUInt32BE(bytes, e + 0x24);
                entry.Reserved24Word1 = ReadUInt32BE(bytes, e + 0x28);
                entry.Reserved24Word2 = ReadUInt32BE(bytes, e + 0x2C);
                entry.CalcType = (ParticleForceType)bytes[e + 0x30];
                entry.DirectionSpace = (ParticleSpace)bytes[e + 0x31];
                entry.UseRadius = (ParticleRadiusMode)bytes[e + 0x32];
                entry.Reserved33 = bytes[e + 0x33];
                entry.ForceScope = (ParticleForceScope)ReadUInt32BE(bytes, e + 0x34);
                entry.Radius = ReadSingleBE(bytes, e + 0x38);
                entry.Falloff = (ParticleForceFalloff)ReadUInt32BE(bytes, e + 0x3C);
                entry.Strength = ReadSingleBE(bytes, e + 0x40);
                entry.StrengthAdjustment = ReadSingleBE(bytes, e + 0x44);
                entry.Reserved48Word0 = ReadUInt32BE(bytes, e + 0x48);
                entry.Reserved48Word1 = ReadUInt32BE(bytes, e + 0x4C);
                entry.RotationScaleX = ReadSingleBE(bytes, e + 0x50);
                entry.RotationScaleY = ReadSingleBE(bytes, e + 0x54);
                entry.RotationScaleZ = ReadSingleBE(bytes, e + 0x58);
                entry.Field5C = ReadSingleBE(bytes, e + 0x5C);
                if (hasVersion78Fields) entry.ClumpChunkIndex = ReadInt32BE(bytes, e + 0x60);
                if (hasVersion78Fields) entry.Field64 = ReadUInt32BE(bytes, e + 0x64);
                if (hasVersion78Fields) entry.Reserved68Word0 = ReadUInt32BE(bytes, e + 0x68);
                if (hasVersion78Fields) entry.Reserved68Word1 = ReadUInt32BE(bytes, e + 0x6C);
                output.Add(entry);
            }
            return true;
        }

        private static bool TryParseNodes(byte[] bytes, int offset, ParticleSectionHeaderState header, List<ParticleNodeEntry> output)
        {
            output.Clear();
            int end = offset + header.Size;
            if (end > bytes.Length)
                return false;

            int current = offset;
            for (int i = 0; i < header.Count; i++)
            {
                if (current + 4 > end)
                    return false;

                uint frameCount = ReadUInt32BE(bytes, current);
                current += 4;
                if (frameCount > (end - current) / 4)
                    return false;

                ParticleNodeEntry entry = new ParticleNodeEntry();
                for (int frameIndex = 0; frameIndex < frameCount; frameIndex++)
                {
                    entry.Frames.Add(new ParticleFrameEntry
                    {
                        RawValue = ReadUInt32BE(bytes, current)
                    });
                    current += 4;
                }

                if (((frameCount * 4) + 4) % 8 != 0)
                {
                    if (current + 4 > end)
                        return false;
                    entry.Padding = new byte[4];
                    Buffer.BlockCopy(bytes, current, entry.Padding, 0, 4);
                    current += 4;
                }

                output.Add(entry);
            }

            return current == end;
        }

        private static byte[] BuildManagers(List<ParticleManagerEntry> entries)
        {
            byte[] output = new byte[entries.Count * ParticleManagerSize];
            for (int i = 0; i < entries.Count; i++)
            {
                ParticleManagerEntry entry = entries[i];
                int e = i * ParticleManagerSize;
                WriteUInt32BE(output, e + 0x00, entry.AnimationChunkIndex);
                WriteUInt32BE(output, e + 0x04, entry.EntryIndex);
                WriteUInt32BE(output, e + 0x08, entry.Reserved08Word0);
                WriteUInt32BE(output, e + 0x0C, entry.Reserved08Word1);
                output[e + 0x10] = (byte)entry.AllocationMode;
                output[e + 0x11] = (byte)entry.SpawnType;
                output[e + 0x12] = (byte)entry.DirectionType;
                output[e + 0x13] = (byte)entry.ParticleInstanceMode;
                output[e + 0x14] = (byte)entry.RotationType;
                output[e + 0x15] = entry.ControlRate;
                WriteUInt16BE(output, e + 0x16, (ushort)entry.GeneratorFlags);
                WriteUInt32BE(output, e + 0x18, (uint)entry.ForceFieldMask);
                WriteInt16BE(output, e + 0x1C, entry.GeneratorEndTime);
                output[e + 0x1E] = entry.Cutout;
                output[e + 0x1F] = entry.Reserved1F;
                WriteSingleBE(output, e + 0x20, entry.ParticleCountOrRate);
                WriteSingleBE(output, e + 0x24, entry.SpawnRadius);
                WriteSingleBE(output, e + 0x28, entry.SpawnRadiusRandomness);
                WriteUInt16BE(output, e + 0x2C, entry.Lifetime);
                WriteUInt16BE(output, e + 0x2E, entry.Reserved2E);
                WriteSingleBE(output, e + 0x30, entry.LifetimeRandomness);
                WriteSingleBE(output, e + 0x34, entry.InitialSpeed);
                WriteSingleBE(output, e + 0x38, entry.InitialSpeedRandomness);
                WriteSingleBE(output, e + 0x3C, entry.EmissionAngle1);
                WriteSingleBE(output, e + 0x40, entry.EmissionAngle2);
                WriteSingleBE(output, e + 0x44, entry.EmissionAngle1Randomness);
                WriteSingleBE(output, e + 0x48, entry.EmissionAngle2Randomness);
                WriteSingleBE(output, e + 0x4C, entry.FadeIn);
                WriteSingleBE(output, e + 0x50, entry.FadeOut);
                WriteSingleBE(output, e + 0x54, entry.ForceMultiplier);
                WriteSingleBE(output, e + 0x58, entry.ForceRandomness);
                WriteSingleBE(output, e + 0x5C, entry.StartScaleX);
                WriteSingleBE(output, e + 0x60, entry.StartScaleY);
                WriteSingleBE(output, e + 0x64, entry.StartScaleZ);
                WriteSingleBE(output, e + 0x68, entry.RandomScaleX);
                WriteSingleBE(output, e + 0x6C, entry.RandomScaleY);
                WriteSingleBE(output, e + 0x70, entry.RandomScaleZ);
                WriteSingleBE(output, e + 0x74, entry.MiddleScaleX);
                WriteSingleBE(output, e + 0x78, entry.MiddleScaleY);
                WriteSingleBE(output, e + 0x7C, entry.MiddleScaleZ);
                WriteSingleBE(output, e + 0x80, entry.EndScaleX);
                WriteSingleBE(output, e + 0x84, entry.EndScaleY);
                WriteSingleBE(output, e + 0x88, entry.EndScaleZ);
                WriteSingleBE(output, e + 0x8C, entry.ScaleInterpolationPoint);
                WriteSingleBE(output, e + 0x90, entry.StartColorR);
                WriteSingleBE(output, e + 0x94, entry.StartColorG);
                WriteSingleBE(output, e + 0x98, entry.StartColorB);
                WriteSingleBE(output, e + 0x9C, entry.StartColorA);
                WriteSingleBE(output, e + 0xA0, entry.MiddleColorR);
                WriteSingleBE(output, e + 0xA4, entry.MiddleColorG);
                WriteSingleBE(output, e + 0xA8, entry.MiddleColorB);
                WriteSingleBE(output, e + 0xAC, entry.MiddleColorA);
                WriteSingleBE(output, e + 0xB0, entry.EndColorR);
                WriteSingleBE(output, e + 0xB4, entry.EndColorG);
                WriteSingleBE(output, e + 0xB8, entry.EndColorB);
                WriteSingleBE(output, e + 0xBC, entry.EndColorA);
                WriteSingleBE(output, e + 0xC0, entry.ColorInterpolationPoint);
                WriteUInt32BE(output, e + 0xC4, entry.FieldC4);
                WriteUInt32BE(output, e + 0xC8, entry.FieldC8);
                WriteUInt32BE(output, e + 0xCC, entry.FieldCC);
            }
            return output;
        }

        private static byte[] BuildResources(List<ParticleResourceEntry> entries)
        {
            byte[] output = new byte[entries.Count * ParticleResourceSize];
            for (int i = 0; i < entries.Count; i++)
            {
                ParticleResourceEntry entry = entries[i];
                int e = i * ParticleResourceSize;
                WriteUInt32BE(output, e + 0x00, entry.EffectChunkIndex);
                WriteUInt32BE(output, e + 0x04, entry.ParticleEntryIndex);
                WriteUInt32BE(output, e + 0x08, entry.Reserved08Word0);
                WriteUInt32BE(output, e + 0x0C, entry.Reserved08Word1);
                WriteUInt32BE(output, e + 0x10, entry.Field10);
                WriteUInt32BE(output, e + 0x14, entry.Field14);
                WriteUInt32BE(output, e + 0x18, (uint)entry.DrawFlags);
                WriteUInt32BE(output, e + 0x1C, (uint)entry.ResourceType);
            }
            return output;
        }

        private static byte[] BuildPositions(List<ParticlePositionEntry> entries, bool usesVersion78Layout)
        {
            bool hasVersion78Fields = usesVersion78Layout;
            int entrySize = hasVersion78Fields ? ParticlePositionSize : ParticlePositionLegacySize;
            byte[] output = new byte[entries.Count * entrySize];
            for (int i = 0; i < entries.Count; i++)
            {
                ParticlePositionEntry entry = entries[i];
                int e = i * entrySize;
                WriteInt32BE(output, e + 0x00, entry.CoordChunkIndex);
                WriteUInt32BE(output, e + 0x04, entry.ParticleEntryIndex);
                WriteUInt32BE(output, e + 0x08, entry.Field08);
                WriteUInt32BE(output, e + 0x0C, entry.Reserved0C);
                WriteSingleBE(output, e + 0x10, entry.DirectionX);
                WriteSingleBE(output, e + 0x14, entry.DirectionY);
                WriteSingleBE(output, e + 0x18, entry.DirectionZ);
                WriteUInt32BE(output, e + 0x1C, entry.NodeEnd);
                WriteUInt32BE(output, e + 0x20, entry.WorldSpace);
                WriteUInt32BE(output, e + 0x24, entry.Reserved24Word0);
                WriteUInt32BE(output, e + 0x28, entry.Reserved24Word1);
                WriteUInt32BE(output, e + 0x2C, entry.Reserved24Word2);
                if (hasVersion78Fields) WriteInt32BE(output, e + 0x30, entry.ClumpChunkIndex);
                if (hasVersion78Fields) WriteUInt32BE(output, e + 0x34, entry.Field34);
            }
            return output;
        }

        private static byte[] BuildForceFields(List<ParticleForceFieldEntry> entries, bool usesVersion78Layout)
        {
            bool hasVersion78Fields = usesVersion78Layout;
            int entrySize = hasVersion78Fields ? ParticleForceFieldSize : ParticleForceFieldLegacySize;
            byte[] output = new byte[entries.Count * entrySize];
            for (int i = 0; i < entries.Count; i++)
            {
                ParticleForceFieldEntry entry = entries[i];
                int e = i * entrySize;
                WriteInt32BE(output, e + 0x00, entry.CoordChunkIndex);
                WriteUInt32BE(output, e + 0x04, entry.ParticleEntryIndex);
                WriteUInt32BE(output, e + 0x08, entry.Field08);
                WriteUInt32BE(output, e + 0x0C, entry.Reserved0C);
                WriteSingleBE(output, e + 0x10, entry.DirectionX);
                WriteSingleBE(output, e + 0x14, entry.DirectionY);
                WriteSingleBE(output, e + 0x18, entry.DirectionZ);
                WriteUInt32BE(output, e + 0x1C, entry.NodeEnd);
                WriteUInt32BE(output, e + 0x20, entry.WorldSpace);
                WriteUInt32BE(output, e + 0x24, entry.Reserved24Word0);
                WriteUInt32BE(output, e + 0x28, entry.Reserved24Word1);
                WriteUInt32BE(output, e + 0x2C, entry.Reserved24Word2);
                output[e + 0x30] = (byte)(sbyte)entry.CalcType;
                output[e + 0x31] = (byte)entry.DirectionSpace;
                output[e + 0x32] = (byte)entry.UseRadius;
                output[e + 0x33] = entry.Reserved33;
                WriteUInt32BE(output, e + 0x34, (uint)entry.ForceScope);
                WriteSingleBE(output, e + 0x38, entry.Radius);
                WriteUInt32BE(output, e + 0x3C, (uint)entry.Falloff);
                WriteSingleBE(output, e + 0x40, entry.Strength);
                WriteSingleBE(output, e + 0x44, entry.StrengthAdjustment);
                WriteUInt32BE(output, e + 0x48, entry.Reserved48Word0);
                WriteUInt32BE(output, e + 0x4C, entry.Reserved48Word1);
                WriteSingleBE(output, e + 0x50, entry.RotationScaleX);
                WriteSingleBE(output, e + 0x54, entry.RotationScaleY);
                WriteSingleBE(output, e + 0x58, entry.RotationScaleZ);
                WriteSingleBE(output, e + 0x5C, entry.Field5C);
                if (hasVersion78Fields) WriteInt32BE(output, e + 0x60, entry.ClumpChunkIndex);
                if (hasVersion78Fields) WriteUInt32BE(output, e + 0x64, entry.Field64);
                if (hasVersion78Fields) WriteUInt32BE(output, e + 0x68, entry.Reserved68Word0);
                if (hasVersion78Fields) WriteUInt32BE(output, e + 0x6C, entry.Reserved68Word1);
            }
            return output;
        }

        private static byte[] BuildNodes(List<ParticleNodeEntry> entries)
        {
            List<byte> output = new List<byte>();
            foreach (ParticleNodeEntry entry in entries)
            {
                byte[] countBytes = new byte[4];
                WriteUInt32BE(countBytes, 0, (uint)entry.Frames.Count);
                output.AddRange(countBytes);

                foreach (ParticleFrameEntry frame in entry.Frames)
                {
                    byte[] frameBytes = new byte[4];
                    WriteUInt32BE(frameBytes, 0, frame.RawValue);
                    output.AddRange(frameBytes);
                }

                if (((entry.Frames.Count * 4) + 4) % 8 != 0)
                    output.AddRange(entry.Padding != null && entry.Padding.Length == 4 ? entry.Padding : new byte[4]);
            }

            return output.ToArray();
        }

        private static bool HasCutoutData(ParticleChunkState chunk)
        {
            return chunk.Version >= 0x7B && chunk.Managers.Any(manager => manager.Cutout != 0 &&
                chunk.Resources.Any(resource => resource.ParticleEntryIndex == manager.EntryIndex));
        }

        private static ParticleCutoutData ReadCutoutData(byte[] bytes)
        {
            if (bytes.Length < 12) throw new InvalidDataException("Missing particle cutout size or entry count.");
            ulong size = ((ulong)ReadUInt32BE(bytes, 0) << 32) | ReadUInt32BE(bytes, 4);
            if (size < 4 || size > (ulong)(bytes.Length - 8)) throw new InvalidDataException("Invalid particle cutout size.");
            int end = 8 + (int)size;
            int offset = 8;
            var data = new ParticleCutoutData();
            uint entryCount = ReadCutoutCount(bytes, ref offset, end, 4);
            data.Entries = new ParticleCutoutEntry[entryCount];
            for (int i = 0; i < data.Entries.Length; i++)
            {
                var entry = new ParticleCutoutEntry();
                uint frameCount = ReadCutoutCount(bytes, ref offset, end, 12);
                entry.Frames = new ParticleCutoutFrame[frameCount];
                for (int j = 0; j < entry.Frames.Length; j++)
                {
                    if (end - offset < 12) throw new InvalidDataException("Truncated cutout frame.");
                    var frame = new ParticleCutoutFrame();
                    uint vertexCount = ReadCutoutCount(bytes, ref offset, end - 8, 44);
                    frame.Vertices = new ParticleCutoutVertex[vertexCount];
                    for (int k = 0; k < frame.Vertices.Length; k++)
                    {
                        frame.Vertices[k] = new ParticleCutoutVertex
                        {
                            PositionX = ReadSingleBE(bytes, offset), PositionY = ReadSingleBE(bytes, offset + 4), PositionZ = ReadSingleBE(bytes, offset + 8),
                            UV0U = ReadSingleBE(bytes, offset + 12), UV0V = ReadSingleBE(bytes, offset + 16),
                            UV1U = ReadSingleBE(bytes, offset + 20), UV1V = ReadSingleBE(bytes, offset + 24),
                            R = ReadSingleBE(bytes, offset + 28), G = ReadSingleBE(bytes, offset + 32), B = ReadSingleBE(bytes, offset + 36), A = ReadSingleBE(bytes, offset + 40)
                        };
                        offset += 44;
                    }
                    uint indexCount = ReadCutoutCount(bytes, ref offset, end - 4, 2);
                    frame.Indices = new ushort[indexCount];
                    for (int k = 0; k < frame.Indices.Length; k++, offset += 2)
                        frame.Indices[k] = ReadUInt16BE(bytes, offset);
                    frame.FrameIndex = ReadInt32BE(bytes, offset);
                    offset += 4;
                    entry.Frames[j] = frame;
                }
                data.Entries[i] = entry;
            }
            data.UnparsedTail = bytes.Skip(offset).Take(end - offset).ToArray();
            data.TrailingData = bytes.Skip(end).ToArray();
            return data;
        }

        private static uint ReadCutoutCount(byte[] bytes, ref int offset, int end, int stride)
        {
            if (end - offset < 4) throw new InvalidDataException("Truncated cutout count.");
            uint count = ReadUInt32BE(bytes, offset);
            offset += 4;
            if (count > (end - offset) / stride) throw new InvalidDataException("Cutout count exceeds block size.");
            return count;
        }

        private static byte[] BuildCutoutData(ParticleCutoutData data)
        {
            using (var stream = new MemoryStream())
            {
                Action<uint> word = value => { var bytes = new byte[4]; WriteUInt32BE(bytes, 0, value); stream.Write(bytes, 0, 4); };
                Action<float> single = value => { var bytes = new byte[4]; WriteSingleBE(bytes, 0, value); stream.Write(bytes, 0, 4); };
                word(0); word(0);
                var entries = data.Entries ?? new ParticleCutoutEntry[0];
                word((uint)entries.Length);
                foreach (var entry in entries)
                {
                    if (entry == null) throw new InvalidDataException("Cutout entries cannot be null.");
                    var frames = entry.Frames ?? new ParticleCutoutFrame[0];
                    word((uint)frames.Length);
                    foreach (var frame in frames)
                    {
                        if (frame == null) throw new InvalidDataException("Cutout frames cannot be null.");
                        var vertices = frame.Vertices ?? new ParticleCutoutVertex[0];
                        word((uint)vertices.Length);
                        foreach (var vertex in vertices)
                        {
                            if (vertex == null) throw new InvalidDataException("Cutout vertices cannot be null.");
                            single(vertex.PositionX); single(vertex.PositionY); single(vertex.PositionZ);
                            single(vertex.UV0U); single(vertex.UV0V); single(vertex.UV1U); single(vertex.UV1V);
                            single(vertex.R); single(vertex.G); single(vertex.B); single(vertex.A);
                        }
                        var indices = frame.Indices ?? new ushort[0];
                        word((uint)indices.Length);
                        foreach (ushort index in indices) { stream.WriteByte((byte)(index >> 8)); stream.WriteByte((byte)index); }
                        word(unchecked((uint)frame.FrameIndex));
                    }
                }
                var tail = data.UnparsedTail ?? new byte[0];
                stream.Write(tail, 0, tail.Length);
                long size = stream.Length - 8;
                var trailing = data.TrailingData ?? new byte[0];
                stream.Write(trailing, 0, trailing.Length);
                var output = stream.ToArray();
                WriteUInt32BE(output, 0, (uint)(size >> 32));
                WriteUInt32BE(output, 4, (uint)size);
                return output;
            }
        }

        private static uint ReadUInt32BE(byte[] bytes, int offset) => (uint)((bytes[offset] << 24) | (bytes[offset + 1] << 16) | (bytes[offset + 2] << 8) | bytes[offset + 3]);
        private static int ReadInt32BE(byte[] bytes, int offset) => unchecked((int)ReadUInt32BE(bytes, offset));
        private static ushort ReadUInt16BE(byte[] bytes, int offset) => (ushort)((bytes[offset] << 8) | bytes[offset + 1]);
        private static short ReadInt16BE(byte[] bytes, int offset) => (short)ReadUInt16BE(bytes, offset);
        private static float ReadSingleBE(byte[] bytes, int offset)
        {
            byte[] buffer = { bytes[offset + 3], bytes[offset + 2], bytes[offset + 1], bytes[offset] };
            return BitConverter.ToSingle(buffer, 0);
        }

        private static float ReadHalfBE(byte[] bytes, int offset)
        {
            ushort value = ReadUInt16BE(bytes, offset);
            int sign = (value >> 15) & 1;
            int exponent = (value >> 10) & 0x1F;
            int fraction = value & 0x3FF;
            double result;

            if (exponent == 0)
                result = fraction == 0 ? 0.0 : Math.Pow(2, -14) * (fraction / 1024.0);
            else if (exponent == 31)
                result = fraction == 0 ? double.PositiveInfinity : double.NaN;
            else
                result = Math.Pow(2, exponent - 15) * (1.0 + (fraction / 1024.0));

            return (float)(sign == 0 ? result : -result);
        }

        private static void WriteUInt32BE(byte[] bytes, int offset, uint value)
        {
            bytes[offset] = (byte)(value >> 24);
            bytes[offset + 1] = (byte)(value >> 16);
            bytes[offset + 2] = (byte)(value >> 8);
            bytes[offset + 3] = (byte)value;
        }

        private static void WriteInt32BE(byte[] bytes, int offset, int value) => WriteUInt32BE(bytes, offset, unchecked((uint)value));

        private static ushort ToNormalizedUInt16(float value)
        {
            float clamped = Math.Max(0f, Math.Min(1f, value));
            return (ushort)Math.Round(clamped * ushort.MaxValue, MidpointRounding.AwayFromZero);
        }

        private static void WriteUInt16BE(byte[] bytes, int offset, ushort value)
        {
            bytes[offset] = (byte)(value >> 8);
            bytes[offset + 1] = (byte)value;
        }

        private static void WriteInt16BE(byte[] bytes, int offset, short value) => WriteUInt16BE(bytes, offset, unchecked((ushort)value));
        private static void WriteSingleBE(byte[] bytes, int offset, float value)
        {
            byte[] buffer = BitConverter.GetBytes(value);
            bytes[offset] = buffer[3];
            bytes[offset + 1] = buffer[2];
            bytes[offset + 2] = buffer[1];
            bytes[offset + 3] = buffer[0];
        }

        private static void WriteHalfBE(byte[] bytes, int offset, float value)
        {
            WriteUInt16BE(bytes, offset, SingleToHalf(value));
        }

        private static ushort SingleToHalf(float value)
        {
            uint bits = BitConverter.ToUInt32(BitConverter.GetBytes(value), 0);
            uint sign = (bits >> 16) & 0x8000u;
            uint exponent = (bits >> 23) & 0xFFu;
            uint mantissa = bits & 0x7FFFFFu;

            if (exponent == 255)
                return (ushort)(sign | 0x7C00u | (mantissa == 0 ? 0u : 1u));

            int halfExponent = (int)exponent - 127 + 15;
            if (halfExponent >= 31)
                return (ushort)(sign | 0x7C00u);
            if (halfExponent <= 0)
            {
                if (halfExponent < -10)
                    return (ushort)sign;
                mantissa |= 0x800000u;
                return (ushort)(sign | (mantissa >> (1 - halfExponent + 13)));
            }

            return (ushort)(sign | ((uint)halfExponent << 10) | (mantissa >> 13));
        }
    }

    public enum ParticleEmitMode : byte
    {
        Continuous = 0,
        Burst = 1
    }

    [Flags]
    public enum ParticleGeneratorFlags : ushort
    {
        NoFlags = 0x00,
        RandomScaleXYZ = 0x01,
        UseColor = 0x02,
        ScaleAndColor = 0x03,
        SmoothPath = 0x10,
        PathAndScale = 0x11,
        PathAndColor = 0x12,
        AllFlags = 0x13
    }

    [Flags]
    public enum ParticleForceScope : uint
    {
        NoForces = 0x00000,
        OwnGenerator = 0x00001,
        ThisAnimation = 0x00100,
        GeneratorAnimation = 0x00101,
        WorldForces = 0x10000,
        GeneratorWorld = 0x10001,
        AnimationWorld = 0x10100,
        AllForces = 0x10101
    }

    [Flags]
    public enum ParticleDrawFlags : uint
    {
        NoDrawFlags = 0x00000,
        DrawColor = 0x00020,
        SortParticles = 0x00800,
        VertexColor = 0x10000
    }

    public enum ParticleSpace : byte
    {
        LocalSpace = 0,
        WorldSpace = 1
    }

    public enum ParticleRadiusMode : byte
    {
        Unlimited = 0,
        WithinRadius = 1
    }

    public enum ParticleResourceType : uint
    {
        Clump = 1,
        Animation = 2,
        Sprite3D = 3,
        Sprite2D = 4,
        Billboard = 5
    }

    public enum ParticleFollowMode : byte
    {
        Free = 0,
        Follow = 1,
        Inherit = 2
    }

    public enum ParticleSpawnType : byte
    {
        Point = 0,
        Circle = 1,
        Sphere = 2,
        TubeRandom = 3,
        TubeForward = 4,
        TubeReverse = 5
    }

    public enum ParticleDirectionType : byte
    {
        Outward = 0,
        Inward = 1,
        RandomDirection = 2,
        Cone = 3
    }

    public enum ParticleRotationType : byte
    {
        NoRotation = 0,
        RandomRotation = 1,
        Aligned = 2,
        AlignedRandom = 3
    }

    public enum ParticleForceType : sbyte
    {
        Orbit = 0,
        Speed = 1,
        Radial = 2,
        Move = 3,
        Rotate = 4,
        Scale = 5,
        Accelerate = 6
    }

    public enum ParticleForceFalloff : uint
    {
        Constant = 0,
        InwardFalloff = 1,
        OutwardFalloff = 2
    }

    internal sealed class ParticleSectionHeaderState
    {
        public uint Value { get; set; }
        public ushort Count { get; set; }
        public int Size { get; set; }
    }

    internal sealed class ParticleChunkState
    {
        public string OriginalChunkName { get; set; } = "";
        public string ChunkName { get; set; } = "";
        public string ChunkPath { get; set; } = "";
        public int Version { get; set; } = 121;
        public int VersionAttribute { get; set; } = 2024;
        public bool UsesVersion78Layout { get; set; } = true;
        public bool DeletePending { get; set; }
        public readonly ParticleSectionHeaderState[] Headers =
        {
            new ParticleSectionHeaderState(),
            new ParticleSectionHeaderState(),
            new ParticleSectionHeaderState(),
            new ParticleSectionHeaderState(),
            new ParticleSectionHeaderState()
        };
        public readonly List<ParticleManagerEntry> Managers = new List<ParticleManagerEntry>();
        public readonly List<ParticleResourceEntry> Resources = new List<ParticleResourceEntry>();
        public readonly List<ParticlePositionEntry> Positions = new List<ParticlePositionEntry>();
        public readonly List<ParticleForceFieldEntry> ForceFields = new List<ParticleForceFieldEntry>();
        public readonly List<ParticleNodeEntry> Nodes = new List<ParticleNodeEntry>();
        public readonly List<ParticleChunkReferenceEntry> References = new List<ParticleChunkReferenceEntry>();
        public byte[] ExtendedData { get; set; } = new byte[0];
        public ParticleCutoutData CutoutData { get; set; }
    }

    internal sealed class ParticleChunkReferenceEntry
    {
        public string Name { get; set; } = "";
        public string Type { get; set; } = "";
        public string Path { get; set; } = "";

        public override string ToString()
        {
            string name = string.IsNullOrWhiteSpace(Name) ? "(unnamed)" : Name;
            return name + " [" + Type + "]";
        }
    }

    internal enum ParticleNodeAction
    {
        Off = 0,
        On = 1,
        Clear = 2
    }

    internal sealed class ParticleNodeEvent
    {
        public ParticleNodeAction Action { get; set; }
        public uint TimeMilliseconds { get; set; }
        public uint PreservedFlags { get; set; }
        public float Frame => TimeMilliseconds / 33f;
    }

    internal sealed class ParticleManagerEntry
    {
        [Category(EffectFieldGroups.Links), DisplayName("Animation chunk"), Description("The animation this emitter belongs to. The first emitter links the whole effect to it.")]
        public uint AnimationChunkIndex { get; set; }
        [Category(EffectFieldGroups.Links), DisplayName("Emitter ID"), Description("ID that textures, spawn points and forces use to point at this emitter. Keep it equal to the emitter's place in the list (1 = first): the game links by list position. Connections also uses it to find cutout shapes.")]
        public uint EntryIndex { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 1"), Description("The game overwrites this when it loads the file, so the stored value has no effect. Saved unchanged.")]
        public uint Reserved08Word0 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 2"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved08Word1 { get; set; }
        [Category(EffectFieldGroups.Emission), DisplayName("Emit mode"), Description("Burst: emits Particle count particles at once each time the timeline starts it. Continuous: emits Particle count particles per second.")]
        public ParticleEmitMode AllocationMode { get; set; }
        [Category(EffectFieldGroups.Emission), DisplayName("Spawn shape"), Description("Where particles appear: a tiny point, a flat circle, a sphere, or a tube between spawn points (tubes need at least two spawn points).")]
        public ParticleSpawnType SpawnType { get; set; }
        [Category(EffectFieldGroups.DirectionAndSpeed), DisplayName("Direction"), Description("Which way particles move: away from the center, toward it, in a random direction, or inside a cone.")]
        public ParticleDirectionType DirectionType { get; set; }
        [Category(EffectFieldGroups.DirectionAndSpeed), DisplayName("Follow emitter"), Description("Free: particles stay where they spawned. Follow: they keep moving with the emitter. Inherit: they take the emitter's movement once, when they spawn.")]
        public ParticleFollowMode ParticleInstanceMode { get; set; }
        [Category(EffectFieldGroups.DirectionAndSpeed), DisplayName("Rotation"), Description("No rotation, a random rotation, aligned to the movement direction, or aligned plus a random spin.")]
        public ParticleRotationType RotationType { get; set; }
        [Category(EffectFieldGroups.Emission), DisplayName("Time rate"), Description("Particle updates per second. 0 uses the game's normal frame rate. Only the lowest 6 bits are used (0-63).")]
        public byte ControlRate { get; set; }
        [Category(EffectFieldGroups.Emission), DisplayName("Emitter options"), Description("Random size per axis: each axis gets its own random size. Use color: applies the color keys below. Smooth path: smooths tube movement.")]
        public ParticleGeneratorFlags GeneratorFlags { get; set; }
        [Category(EffectFieldGroups.ResponseToForces), DisplayName("Affected by forces"), Description("Which forces move these particles: this emitter's own forces, forces from the same animation, and/or world forces.")]
        public ParticleForceScope ForceFieldMask { get; set; }
        [Category(EffectFieldGroups.Emission), DisplayName("Emitter end time"), Description("-1 = keeps emitting while active. Otherwise the number of updates before the emitter stops on its own.")]
        public short GeneratorEndTime { get; set; }
        [Category(EffectFieldGroups.Emission), DisplayName("Use cutout shape"), Description("Non-zero draws particles with the cutout shapes from the Cutout shapes tab (Connections-format files only).")]
        public byte Cutout { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 3"), Description("No game code reads this value. Saved unchanged.")]
        public byte Reserved1F { get; set; }
        [Category(EffectFieldGroups.Emission), DisplayName("Particle count"), Description("Burst: how many particles to emit. Continuous: particles per second.")]
        public float ParticleCountOrRate { get; set; }
        [Category(EffectFieldGroups.Emission), DisplayName("Spawn radius"), Description("Size of the spawn circle or sphere. Scaled with the emitter. Not used by the Point shape.")]
        public float SpawnRadius { get; set; }
        [Category(EffectFieldGroups.Emission), DisplayName("Spawn depth"), Description("How far inside the radius particles may appear, as a fraction of it. 0 = only on the edge, 1 = anywhere inside.")]
        public float SpawnRadiusRandomness { get; set; }
        [Category(EffectFieldGroups.LifetimeAndFading), DisplayName("Lifetime"), Description("How long each particle lives, in updates. 0 creates no particles.")]
        public ushort Lifetime { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 4"), Description("No game code reads this value. Saved unchanged.")]
        public ushort Reserved2E { get; set; }
        [Category(EffectFieldGroups.LifetimeAndFading), DisplayName("Lifetime randomness"), Description("Adds up to this fraction of the lifetime at random (0.5 = up to 50% longer).")]
        public float LifetimeRandomness { get; set; }
        [Category(EffectFieldGroups.DirectionAndSpeed), DisplayName("Start speed"), Description("How fast particles move when they appear. Scaled with the emitter.")]
        public float InitialSpeed { get; set; }
        [Category(EffectFieldGroups.DirectionAndSpeed), DisplayName("Start speed randomness"), Description("Adds up to this fraction of the speed at random (0.5 = up to 50% faster).")]
        public float InitialSpeedRandomness { get; set; }
        [Category(EffectFieldGroups.DirectionAndSpeed), DisplayName("Cone angle 1"), Description("Half-width of the cone, in radians (0.5 is about 29 degrees). Only used when Direction is Cone.")]
        public float EmissionAngle1 { get; set; }
        [Category(EffectFieldGroups.DirectionAndSpeed), DisplayName("Cone angle 2"), Description("Half-width of the cone on the other axis, in radians. Only used when Direction is Cone.")]
        public float EmissionAngle2 { get; set; }
        [Category(EffectFieldGroups.DirectionAndSpeed), DisplayName("Cone angle 1 spread"), Description("Widens Cone angle 1 by this fraction (0.5 = 50% wider). Only used when Direction is Cone.")]
        public float EmissionAngle1Randomness { get; set; }
        [Category(EffectFieldGroups.DirectionAndSpeed), DisplayName("Cone angle 2 spread"), Description("Widens Cone angle 2 by this fraction. Only used when Direction is Cone.")]
        public float EmissionAngle2Randomness { get; set; }
        [Category(EffectFieldGroups.LifetimeAndFading), DisplayName("Fade in"), Description("Part of the lifetime spent fading in (0.2 = the first 20%). 0 = appears at full opacity.")]
        public float FadeIn { get; set; }
        [Category(EffectFieldGroups.LifetimeAndFading), DisplayName("Fade out"), Description("Part of the lifetime spent fading out at the end (0.3 = the last 30%).")]
        public float FadeOut { get; set; }
        [Category(EffectFieldGroups.ResponseToForces), DisplayName("Force response"), Description("How strongly particles react to forces. 1 = normal, 0 = not at all.")]
        public float ForceMultiplier { get; set; }
        [Category(EffectFieldGroups.ResponseToForces), DisplayName("Force response randomness"), Description("Adds a random amount up to this value to Force response for each particle.")]
        public float ForceRandomness { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("Start size X"), Description("Size when the particle appears, on the X axis.")]
        public float StartScaleX { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("Start size Y"), Description("Size when the particle appears, on the Y axis.")]
        public float StartScaleY { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("Start size Z"), Description("Size when the particle appears, on the Z axis.")]
        public float StartScaleZ { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("Random size X"), Description("Makes each particle up to this fraction bigger on X, at every size key.")]
        public float RandomScaleX { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("Random size Y"), Description("Makes each particle up to this fraction bigger on Y, at every size key.")]
        public float RandomScaleY { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("Random size Z"), Description("Makes each particle up to this fraction bigger on Z, at every size key.")]
        public float RandomScaleZ { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("Middle size X"), Description("Size at the Middle size point, on X.")]
        public float MiddleScaleX { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("Middle size Y"), Description("Size at the Middle size point, on Y.")]
        public float MiddleScaleY { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("Middle size Z"), Description("Size at the Middle size point, on Z.")]
        public float MiddleScaleZ { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("End size X"), Description("Size at the end of the lifetime, on X.")]
        public float EndScaleX { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("End size Y"), Description("Size at the end of the lifetime, on Y.")]
        public float EndScaleY { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("End size Z"), Description("Size at the end of the lifetime, on Z.")]
        public float EndScaleZ { get; set; }
        [Category(EffectFieldGroups.Size), DisplayName("Middle size point"), Description("When the middle size is reached, as a fraction of the lifetime (0.5 = halfway). 0 keeps the start size.")]
        public float ScaleInterpolationPoint { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Start color"), Description("Pick the start color. Sets Start red, green and blue; values above 1 show as full brightness."), RefreshProperties(RefreshProperties.All)]
        public System.Drawing.Color StartColor { get { return EffectColor.ToColor(StartColorR, StartColorG, StartColorB); } set { StartColorR = EffectColor.ToChannel(value.R); StartColorG = EffectColor.ToChannel(value.G); StartColorB = EffectColor.ToChannel(value.B); } }
        [Category(EffectFieldGroups.Color), DisplayName("Start red"), Description("Red at the start, 0-1. Colors only apply when Emitter options includes Use color.")]
        public float StartColorR { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Start green"), Description("Green at the start, 0-1.")]
        public float StartColorG { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Start blue"), Description("Blue at the start, 0-1.")]
        public float StartColorB { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Start opacity"), Description("Opacity at the start, 0-1. Always used, even without Use color.")]
        public float StartColorA { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Middle color"), Description("Pick the middle color. Sets Middle red, green and blue; values above 1 show as full brightness."), RefreshProperties(RefreshProperties.All)]
        public System.Drawing.Color MiddleColor { get { return EffectColor.ToColor(MiddleColorR, MiddleColorG, MiddleColorB); } set { MiddleColorR = EffectColor.ToChannel(value.R); MiddleColorG = EffectColor.ToChannel(value.G); MiddleColorB = EffectColor.ToChannel(value.B); } }
        [Category(EffectFieldGroups.Color), DisplayName("Middle red"), Description("Red at the Middle color point, 0-1.")]
        public float MiddleColorR { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Middle green"), Description("Green at the Middle color point, 0-1.")]
        public float MiddleColorG { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Middle blue"), Description("Blue at the Middle color point, 0-1.")]
        public float MiddleColorB { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Middle opacity"), Description("Opacity at the Middle color point, 0-1.")]
        public float MiddleColorA { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("End color"), Description("Pick the end color. Sets End red, green and blue; values above 1 show as full brightness."), RefreshProperties(RefreshProperties.All)]
        public System.Drawing.Color EndColor { get { return EffectColor.ToColor(EndColorR, EndColorG, EndColorB); } set { EndColorR = EffectColor.ToChannel(value.R); EndColorG = EffectColor.ToChannel(value.G); EndColorB = EffectColor.ToChannel(value.B); } }
        [Category(EffectFieldGroups.Color), DisplayName("End red"), Description("Red at the end of the lifetime, 0-1.")]
        public float EndColorR { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("End green"), Description("Green at the end of the lifetime, 0-1.")]
        public float EndColorG { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("End blue"), Description("Blue at the end of the lifetime, 0-1.")]
        public float EndColorB { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("End opacity"), Description("Opacity at the end of the lifetime, 0-1.")]
        public float EndColorA { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Middle color point"), Description("When the middle color is reached, as a fraction of the lifetime (0.5 = halfway).")]
        public float ColorInterpolationPoint { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 5"), Description("No game code reads this value. Saved unchanged.")]
        public uint FieldC4 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 6"), Description("No game code reads this value. Saved unchanged.")]
        public uint FieldC8 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 7"), Description("No game code reads this value. Saved unchanged.")]
        public uint FieldCC { get; set; }
    }

    internal sealed class ParticleResourceEntry
    {
        [Category(EffectFieldGroups.Links), DisplayName("Texture or model"), Description("The chunk this entry draws: a texture (sprite or billboard), a model or an animation.")]
        public uint EffectChunkIndex { get; set; }
        [Category(EffectFieldGroups.Links), DisplayName("Emitter"), Description("Which emitter uses this entry, by Emitter ID (1 = the first emitter in the list). If an emitter has several, each particle picks one at random.")]
        public uint ParticleEntryIndex { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 1"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved08Word0 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 2"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved08Word1 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 3"), Description("The game overwrites this when it loads the file, so the stored value has no effect. Saved unchanged.")]
        public uint Field10 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 4"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Field14 { get; set; }
        [Category(EffectFieldGroups.Drawing), DisplayName("Draw options"), Description("Draw color: lets the particle color tint the sprite. Sort particles: draws in a fixed order instead of by depth. Vertex color: uses per-corner colors. The lowest bits also pick the blend mode.")]
        public ParticleDrawFlags DrawFlags { get; set; }
        [Category(EffectFieldGroups.Drawing), DisplayName("Type"), Description("What the chunk is: a model (clump), an animation, a 3D sprite, a 2D sprite or a billboard.")]
        public ParticleResourceType ResourceType { get; set; }
    }

    internal sealed class ParticlePositionEntry
    {
        [Browsable(false)]
        public bool HasVersion78Fields { get; set; }
        [Category(EffectFieldGroups.Links), DisplayName("Bone"), Description("The bone (coord chunk) particles spawn from. None = the effect's origin.")]
        public int CoordChunkIndex { get; set; }
        [Category(EffectFieldGroups.Links), DisplayName("Emitter"), Description("Which emitter uses this spawn point, by Emitter ID (1 = the first emitter in the list).")]
        public uint ParticleEntryIndex { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 1"), Description("The game overwrites this when it loads the file, so the stored value has no effect. Saved unchanged.")]
        public uint Field08 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 2"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved0C { get; set; }
        [Category(EffectFieldGroups.SpawnPoint), DisplayName("Direction X"), Description("Direction particles shoot toward (used by the Cone direction). 0, 0, 0 means straight forward.")]
        public float DirectionX { get; set; }
        [Category(EffectFieldGroups.SpawnPoint), DisplayName("Direction Y"), Description("Direction particles shoot toward, Y part.")]
        public float DirectionY { get; set; }
        [Category(EffectFieldGroups.SpawnPoint), DisplayName("Direction Z"), Description("Direction particles shoot toward, Z part.")]
        public float DirectionZ { get; set; }
        [Category(EffectFieldGroups.SpawnPoint), DisplayName("Ends a tube"), Description("Non-zero marks the last spawn point of a tube. Tube shapes move between the spawn points before it.")]
        public uint NodeEnd { get; set; }
        [Category(EffectFieldGroups.SpawnPoint), DisplayName("Use world axes"), Description("Non-zero keeps the direction in world axes instead of turning with the bone. The spawn point still follows the bone's position.")]
        public uint WorldSpace { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 3"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved24Word0 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 4"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved24Word1 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 5"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved24Word2 { get; set; }
        [Category(EffectFieldGroups.Links), DisplayName("Model"), Description("The model (clump) the bone belongs to. None = look the bone up by name only.")]
        public int ClumpChunkIndex { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 6"), Description("The game overwrites this when it loads the file, so the stored value has no effect. Saved unchanged.")]
        public uint Field34 { get; set; }
    }

    internal sealed class ParticleForceFieldEntry
    {
        [Browsable(false)]
        public bool HasVersion78Fields { get; set; }
        [Category(EffectFieldGroups.Links), DisplayName("Bone"), Description("The bone (coord chunk) at the center of the force. None = the effect's origin.")]
        public int CoordChunkIndex { get; set; }
        [Category(EffectFieldGroups.Links), DisplayName("Emitter"), Description("Which emitter owns this force, by Emitter ID (1 = the first emitter in the list).")]
        public uint ParticleEntryIndex { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 1"), Description("The game overwrites this when it loads the file, so the stored value has no effect. Saved unchanged.")]
        public uint Field08 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 2"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved0C { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Direction X"), Description("Direction of the force, or the axis particles orbit around.")]
        public float DirectionX { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Direction Y"), Description("Direction of the force, Y part.")]
        public float DirectionY { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Direction Z"), Description("Direction of the force, Z part.")]
        public float DirectionZ { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 3"), Description("Shared with spawn points, but forces never use it. Saved unchanged.")]
        public uint NodeEnd { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 4"), Description("Shared with spawn points, but forces use Direction space instead. Saved unchanged.")]
        public uint WorldSpace { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 5"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved24Word0 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 6"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved24Word1 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 7"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved24Word2 { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Force type"), Description("Orbit: circles around the axis. Speed: changes speed. Radial: pushes away from the center. Move: pushes along the direction. Rotate / Scale: spins or grows particles by Rotate or scale XYZ. Accelerate: speeds them up along the direction.")]
        public ParticleForceType CalcType { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Direction space"), Description("Local: the direction turns with the bone. World: the direction uses world axes.")]
        public ParticleSpace DirectionSpace { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Range"), Description("Unlimited: affects particles at any distance. Within radius: only inside Radius, weakened by Falloff.")]
        public ParticleRadiusMode UseRadius { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 8"), Description("No game code reads this value. Saved unchanged.")]
        public byte Reserved33 { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Affects"), Description("Which particles this force can move: this emitter's, the same animation's and/or every particle in the world.")]
        public ParticleForceScope ForceScope { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Radius"), Description("Reach of the force. Only used when Range is Within radius.")]
        public float Radius { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Falloff"), Description("Constant: same strength everywhere. Inward falloff: weaker toward the edge. Outward falloff: weaker toward the center. Only used when Range is Within radius.")]
        public ParticleForceFalloff Falloff { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Strength"), Description("How strong the force is.")]
        public float Strength { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Strength adjustment"), Description("Multiplies Strength by 1 + this value (0.5 = 50% stronger).")]
        public float StrengthAdjustment { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 9"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved48Word0 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 10"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public uint Reserved48Word1 { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Rotate or scale X"), Description("For the Rotate type: spin per update on X. For the Scale type: growth per update on X. Other types ignore it.")]
        public float RotationScaleX { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Rotate or scale Y"), Description("Rotate or Scale type only, Y part.")]
        public float RotationScaleY { get; set; }
        [Category(EffectFieldGroups.Force), DisplayName("Rotate or scale Z"), Description("Rotate or Scale type only, Z part.")]
        public float RotationScaleZ { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 11"), Description("The game copies this value but no effect from it was found. Saved unchanged.")]
        public float Field5C { get; set; }
        [Category(EffectFieldGroups.Links), DisplayName("Model"), Description("The model (clump) the bone belongs to. None = look the bone up by name only.")]
        public int ClumpChunkIndex { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 12"), Description("The game overwrites this when it loads the file, so the stored value has no effect. Saved unchanged.")]
        public uint Field64 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 13"), Description("The game skips this value when it loads the file. Saved unchanged.")]
        public uint Reserved68Word0 { get; set; }
        [Category(EffectFieldGroups.Unused), DisplayName("Unused 14"), Description("The game skips this value when it loads the file. Saved unchanged.")]
        public uint Reserved68Word1 { get; set; }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public sealed class ParticleCutoutData
    {
        public ParticleCutoutEntry[] Entries { get; set; } = new ParticleCutoutEntry[0];
        [Description("Unknown extension bytes inside the size-prefixed cutout block. Preserved when saving.")]
        public byte[] UnparsedTail { get; set; } = new byte[0];
        [Browsable(false)]
        public byte[] TrailingData { get; set; } = new byte[0];
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public sealed class ParticleCutoutEntry
    {
        public ParticleCutoutFrame[] Frames { get; set; } = new ParticleCutoutFrame[0];
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public sealed class ParticleCutoutFrame
    {
        public ParticleCutoutVertex[] Vertices { get; set; } = new ParticleCutoutVertex[0];
        public ushort[] Indices { get; set; } = new ushort[0];
        [Description("-1 uses this frame's geometry; otherwise references another frame.")]
        public int FrameIndex { get; set; } = -1;
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public sealed class ParticleCutoutVertex
    {
        [Category(EffectFieldGroups.Shape), DisplayName("Position X"), Description("Corner position, X.")]
        public float PositionX { get; set; }
        [Category(EffectFieldGroups.Shape), DisplayName("Position Y"), Description("Corner position, Y.")]
        public float PositionY { get; set; }
        [Category(EffectFieldGroups.Shape), DisplayName("Position Z"), Description("Corner position, Z.")]
        public float PositionZ { get; set; }
        [Category(EffectFieldGroups.Texture), DisplayName("Texture U"), Description("Horizontal texture position, 0-1.")]
        public float UV0U { get; set; }
        [Category(EffectFieldGroups.Texture), DisplayName("Texture V"), Description("Vertical texture position, 0-1.")]
        public float UV0V { get; set; }
        [Category(EffectFieldGroups.Texture), DisplayName("Second texture U"), Description("Second texture position. If the first corner's value is the largest possible number, the game leaves out the second texture.")]
        public float UV1U { get; set; }
        [Category(EffectFieldGroups.Texture), DisplayName("Second texture V"), Description("Second texture position, vertical.")]
        public float UV1V { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Red"), Description("Corner color, 0-1.")]
        public float R { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Green"), Description("Corner color, 0-1.")]
        public float G { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Blue"), Description("Corner color, 0-1.")]
        public float B { get; set; }
        [Category(EffectFieldGroups.Color), DisplayName("Opacity"), Description("Corner opacity, 0-1.")]
        public float A { get; set; }
    }

    internal sealed class ParticleFrameEntry
    {
        public uint RawValue { get; set; }
    }

    internal sealed class ParticleNodeEntry
    {
        public readonly List<ParticleFrameEntry> Frames = new List<ParticleFrameEntry>();
        public byte[] Padding { get; set; } = new byte[0];
    }
}
