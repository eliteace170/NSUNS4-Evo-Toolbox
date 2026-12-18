using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace NSUNS4_Character_Manager
{
    // Editor for skill effect files (*_x.xfbin). Each skill is an XML chunk; the tree shows the parts
    // the game reads and the property grid edits them. Skills that are not changed are saved back
    // byte for byte, and every save is read back and checked before it replaces the file.
    public partial class Tool_SkillEffectEditor : Form
    {
        private const string BinaryChunkType = "nuccChunkBinary";

        private readonly List<SkillEntry> entries = new List<SkillEntry>();
        private readonly List<int> deletedSourceIndexes = new List<int>();
        private string filePath = "";
        private bool fileDirty;
        private bool filling;

        public Tool_SkillEffectEditor()
        {
            InitializeComponent();
            UpdateEnabled();
        }

        private SkillEntry CurrentEntry
        {
            get
            {
                int index = skillList.SelectedIndex;
                return index >= 0 && index < entries.Count ? entries[index] : null;
            }
        }

        private SkillNode CurrentNode
        {
            get { return structureTree.SelectedNode == null ? null : structureTree.SelectedNode.Tag as SkillNode; }
        }

        private void SetStatus(string text) { statusLabel.Text = text; }

        private void UpdateEnabled()
        {
            bool open = filePath.Length > 0;
            saveMenuItem.Enabled = open;
            saveAsMenuItem.Enabled = open;
            closeMenuItem.Enabled = open;
            addSkillButton.Enabled = open;
            pasteSkillButton.Enabled = open;
            bool selected = CurrentEntry != null;
            duplicateSkillButton.Enabled = selected && CurrentEntry.Readable;
            deleteSkillButton.Enabled = selected;
            copySkillButton.Enabled = selected;
            bool readable = selected && CurrentEntry.Readable;
            addNodeButton.Enabled = readable;
            moveUpButton.Enabled = readable && CurrentNode != null && !(CurrentNode is SkillRootNode);
            moveDownButton.Enabled = moveUpButton.Enabled;
            deleteNodeButton.Enabled = moveUpButton.Enabled;
        }

        // ------------------------------------------------------------------ open / close

        private void openMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscard()) return;
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Skill files (*_x.xfbin)|*_x.xfbin|XFBIN files (*.xfbin)|*.xfbin";
                if (dialog.ShowDialog() != DialogResult.OK) return;
                LoadFile(dialog.FileName);
            }
        }

        private void LoadFile(string path)
        {
            var loaded = new List<SkillEntry>();
            try
            {
                using (var backend = new XfbinParserBackend(path))
                {
                    List<XfbinBinaryChunkItem> chunks = backend.GetBinaryChunks();
                    for (int i = 0; i < chunks.Count; i++)
                    {
                        XfbinBinaryChunkItem chunk = chunks[i];
                        SkillEntry entry = SkillEntry.FromChunk(chunk.ChunkName, chunk.ChunkPath, chunk.BinaryData, chunk.Version, chunk.VersionAttribute);
                        entry.SourceIndex = i;
                        loaded.Add(entry);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the file: " + ex.Message, "Skill Effect Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (loaded.Count == 0)
            {
                MessageBox.Show("This file has no skill chunks.", "Skill Effect Editor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            entries.Clear();
            entries.AddRange(loaded);
            deletedSourceIndexes.Clear();
            filePath = path;
            fileDirty = false;
            Text = "Skill Effect Editor (_x.xfbin) - " + Path.GetFileName(path);
            RefreshSkillList(0);
            int unreadable = entries.Count(x => !x.Readable);
            SetStatus("Opened " + Path.GetFileName(path) + ": " + entries.Count + " skill(s)" +
                (unreadable > 0 ? ", " + unreadable + " with broken XML (shown read only and saved unchanged)." : "."));
        }

        private bool ConfirmDiscard()
        {
            if (!fileDirty) return true;
            DialogResult answer = MessageBox.Show("Save the changes to " + Path.GetFileName(filePath) + " first?", "Skill Effect Editor",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel) return false;
            if (answer == DialogResult.Yes) return SaveTo(filePath);
            return true;
        }

        private void closeMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscard()) return;
            entries.Clear();
            deletedSourceIndexes.Clear();
            filePath = "";
            fileDirty = false;
            Text = "Skill Effect Editor (_x.xfbin)";
            RefreshSkillList(-1);
            SetStatus("Open a skill file (*_x.xfbin) with File > Open.");
        }

        private void Tool_SkillEffectEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ConfirmDiscard()) e.Cancel = true;
        }

        // ------------------------------------------------------------------ skill list

        private string SkillListText(SkillEntry entry)
        {
            string text = entry.ChunkName;
            if (!entry.Readable) text += "  (broken XML)";
            if (entry.Dirty || entry.OriginalData == null) text += " *";
            return text;
        }

        private void RefreshSkillList(int select)
        {
            filling = true;
            skillList.BeginUpdate();
            skillList.Items.Clear();
            foreach (SkillEntry entry in entries) skillList.Items.Add(SkillListText(entry));
            skillList.EndUpdate();
            filling = false;
            skillsLabel.Text = "Skills in this file (" + entries.Count + ")";
            if (select >= entries.Count) select = entries.Count - 1;
            if (select >= 0) skillList.SelectedIndex = select;
            else ShowSkill(null);
        }

        private void RefreshSkillListText()
        {
            int index = skillList.SelectedIndex;
            if (index < 0 || index >= entries.Count) return;
            string text = SkillListText(entries[index]);
            if ((string)skillList.Items[index] != text)
            {
                filling = true;
                skillList.Items[index] = text;
                filling = false;
            }
        }

        private void skillList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (filling) return;
            ShowSkill(CurrentEntry);
        }

        private string UniqueChunkName(string wanted, SkillEntry except = null)
        {
            string name = wanted;
            int n = 2;
            while (entries.Any(x => x != except && string.Equals(x.ChunkName, name, StringComparison.OrdinalIgnoreCase)))
                name = wanted + "_" + (n++).ToString(CultureInfo.InvariantCulture);
            return name;
        }

        private string RenameCheck(SkillEntry entry, string name)
        {
            if (entries.Any(x => x != entry && string.Equals(x.ChunkName, name, StringComparison.OrdinalIgnoreCase)))
                return "Another skill in this file already uses the chunk name \"" + name + "\".";
            return null;
        }

        private SkillEntry Template()
        {
            return entries.FirstOrDefault(x => x.ChunkPath.Length > 0) ?? entries.FirstOrDefault();
        }

        private string PathFor(string name)
        {
            SkillEntry template = Template();
            string folder = "Z:/param/skill/e/";
            if (template != null && template.ChunkPath.Contains("/"))
                folder = template.ChunkPath.Substring(0, template.ChunkPath.LastIndexOf('/') + 1);
            return folder + name + ".xml";
        }

        private void AddEntryFromText(string text, string wantedName)
        {
            var entry = new SkillEntry();
            if (!entry.LoadDocument(text)) throw new InvalidOperationException(entry.ReadError);
            SkillEntry template = Template();
            string oldId = entry.SkillId;
            string name = UniqueChunkName(wantedName.Length > 0 ? wantedName : "new_skill");
            entry.ChunkName = name;
            entry.ChunkPath = PathFor(name);
            entry.Version = template != null ? template.Version : 99;
            entry.VersionAttribute = template != null ? template.VersionAttribute : 0;
            entry.Text = text;
            if (oldId != name) entry.Root.SetAttribute("id", name);
            entry.Dirty = true;
            int at = Math.Max(0, skillList.SelectedIndex) + 1;
            if (entries.Count == 0) at = 0;
            entries.Insert(Math.Min(at, entries.Count), entry);
            fileDirty = true;
            RefreshSkillList(entries.IndexOf(entry));
        }

        private void addSkillButton_Click(object sender, EventArgs e)
        {
            AddEntryFromText(SkillEntry.NewSkillText("new_skill"), "new_skill");
            SetStatus("Added a new skill. Set its Skill ID in the settings.");
        }

        private void duplicateSkillButton_Click(object sender, EventArgs e)
        {
            SkillEntry entry = CurrentEntry;
            if (entry == null || !entry.Readable) return;
            AddEntryFromText(entry.CurrentText(), entry.SkillId + "_copy");
            SetStatus("Duplicated " + entry.ChunkName + ".");
        }

        private void deleteSkillButton_Click(object sender, EventArgs e)
        {
            SkillEntry entry = CurrentEntry;
            if (entry == null) return;
            if (MessageBox.Show("Delete the skill \"" + entry.ChunkName + "\" from this file?", "Skill Effect Editor",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int index = skillList.SelectedIndex;
            if (entry.SourceIndex >= 0) deletedSourceIndexes.Add(entry.SourceIndex);
            entries.RemoveAt(index);
            fileDirty = true;
            RefreshSkillList(index);
            SetStatus("Deleted " + entry.ChunkName + ". Save the file to keep this.");
        }

        private void copySkillButton_Click(object sender, EventArgs e)
        {
            SkillEntry entry = CurrentEntry;
            if (entry == null) return;
            Clipboard.SetText(entry.CurrentText());
            SetStatus("Copied " + entry.ChunkName + " to the clipboard.");
        }

        private void pasteSkillButton_Click(object sender, EventArgs e)
        {
            string text = Clipboard.ContainsText() ? Clipboard.GetText() : "";
            if (text.IndexOf("<Skill", StringComparison.Ordinal) < 0)
            {
                SetStatus("The clipboard does not hold a skill. Use Copy on a skill first.");
                return;
            }
            var probe = new SkillEntry();
            if (!probe.LoadDocument(text))
            {
                MessageBox.Show("The clipboard text is not a readable skill: " + probe.ReadError, "Skill Effect Editor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AddEntryFromText(text, probe.SkillId);
            SetStatus("Pasted " + CurrentEntry.ChunkName + ".");
        }

        // ------------------------------------------------------------------ tree

        private void ShowSkill(SkillEntry entry)
        {
            structureTree.BeginUpdate();
            structureTree.Nodes.Clear();
            propertyGrid.SelectedObject = null;
            if (entry != null)
            {
                if (!entry.Readable)
                {
                    var node = new TreeNode("This skill's XML is broken: " + entry.ReadError) { ForeColor = Color.Firebrick };
                    structureTree.Nodes.Add(node);
                }
                else
                {
                    TreeNode root = BuildTree(entry);
                    structureTree.Nodes.Add(root);
                    root.ExpandAll();
                    structureTree.SelectedNode = root;
                    root.EnsureVisible();
                }
            }
            structureTree.EndUpdate();
            ShowXml();
            UpdateEnabled();
        }

        private TreeNode MakeNode(SkillNode data)
        {
            var node = new TreeNode(data.Label) { Tag = data };
            StyleNode(node);
            return node;
        }

        private static void StyleNode(TreeNode node)
        {
            var data = node.Tag as SkillNode;
            if (data == null) return;
            string problems = data.ProblemText;
            node.Text = data.Label;
            node.ForeColor = problems.Length > 0 ? Color.Firebrick : SystemColors.WindowText;
            node.ToolTipText = problems;
        }

        private TreeNode BuildTree(SkillEntry entry)
        {
            TreeNode root = MakeNode(new SkillRootNode(entry, RenameCheck));
            foreach (XmlElement child in SkillXml.Elements(entry.Root))
            {
                switch (child.Name)
                {
                    case "Hit": root.Nodes.Add(MakeNode(new SkillHitNode(entry, child))); break;
                    case "Files": root.Nodes.Add(MakeNode(new FilesNode(entry, child))); break;
                    case "Class": break; // shown as "Special code" on the skill
                    case "Actions":
                        foreach (XmlElement action in SkillXml.Elements(child))
                        {
                            if (action.Name != "Action") { root.Nodes.Add(MakeNode(new OtherElementNode(entry, action))); continue; }
                            TreeNode actionNode = MakeNode(new ActionNode(entry, action));
                            foreach (XmlElement part in SkillXml.Elements(action))
                            {
                                SkillNode data = PartNode(entry, part);
                                if (data == null) continue;
                                TreeNode partNode = MakeNode(data);
                                if (part.Name == "Event")
                                    foreach (XmlElement effect in SkillXml.Elements(part))
                                        partNode.Nodes.Add(MakeNode(effect.Name == "Effect" ? (SkillNode)new EffectNode(entry, effect) : new OtherElementNode(entry, effect)));
                                actionNode.Nodes.Add(partNode);
                            }
                            root.Nodes.Add(actionNode);
                        }
                        break;
                    default: root.Nodes.Add(MakeNode(new OtherElementNode(entry, child))); break;
                }
            }
            return root;
        }

        // Elements inside an action that get their own tree entry. Single-value tags are settings of the action.
        private static SkillNode PartNode(SkillEntry entry, XmlElement part)
        {
            switch (part.Name)
            {
                case "Animation": return new AnimationNode(entry, part);
                case "SoundEffect": return new SoundNode(entry, part);
                case "CameraQuake": return new CameraQuakeNode(entry, part);
                case "Hit": return new ActionHitNode(entry, part);
                case "Event": return new EventNode(entry, part);
                case "SkillHoming": return new HomingNode(entry, part);
                case "SkillDecal": return new DecalNode(entry, part);
            }
            if (SkillCodes.ActionTags.Contains(part.Name) || SkillCodes.MovementValues.Contains(part.Name)) return null;
            return new OtherElementNode(entry, part);
        }

        private void RefreshTreeText()
        {
            structureTree.BeginUpdate();
            foreach (TreeNode node in AllNodes(structureTree.Nodes)) StyleNode(node);
            structureTree.EndUpdate();
        }

        private static IEnumerable<TreeNode> AllNodes(TreeNodeCollection nodes)
        {
            foreach (TreeNode node in nodes)
            {
                yield return node;
                foreach (TreeNode child in AllNodes(node.Nodes)) yield return child;
            }
        }

        private void structureTree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            propertyGrid.SelectedObject = CurrentNode;
            UpdateEnabled();
        }

        private void structureTree_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right) structureTree.SelectedNode = e.Node;
        }

        private void propertyGrid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            SkillEntry entry = CurrentEntry;
            if (entry == null) return;
            entry.Dirty = true;
            fileDirty = true;
            RefreshTreeText();
            RefreshSkillListText();
            ShowXml();
            propertyGrid.Refresh();
        }

        private void detailTabs_SelectedIndexChanged(object sender, EventArgs e) { ShowXml(); }

        private void ShowXml()
        {
            if (detailTabs.SelectedTab != xmlTab) return;
            SkillEntry entry = CurrentEntry;
            xmlBox.Text = entry == null ? "" : entry.CurrentText().Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\r\n");
        }

        // ------------------------------------------------------------------ tree editing

        private XmlElement SelectedAction()
        {
            for (TreeNode node = structureTree.SelectedNode; node != null; node = node.Parent)
            {
                var data = node.Tag as SkillNode;
                if (data != null && data.Element != null && data.Element.Name == "Action") return data.Element;
            }
            return null;
        }

        private XmlElement SelectedEvent()
        {
            for (TreeNode node = structureTree.SelectedNode; node != null; node = node.Parent)
            {
                var data = node.Tag as SkillNode;
                if (data != null && data.Element != null && data.Element.Name == "Event") return data.Element;
            }
            return null;
        }

        private void treeMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SkillEntry entry = CurrentEntry;
            if (entry == null || !entry.Readable) { e.Cancel = true; return; }
            bool inAction = SelectedAction() != null;
            XmlElement ev = SelectedEvent();
            addAnimationItem.Enabled = inAction;
            addSoundItem.Enabled = inAction;
            addCameraItem.Enabled = inAction;
            addHitItem.Enabled = inAction;
            addEventItem.Enabled = inAction;
            addHomingItem.Enabled = inAction;
            addDecalItem.Enabled = inAction;
            addEffectItem.Enabled = ev != null && SkillXml.Elements(ev, "Effect").Count() < 2;
            addSkillHitItem.Enabled = SkillXml.First(entry.Root, "Hit") == null;
            addFilesItem.Enabled = SkillXml.First(entry.Root, "Files") == null;
            bool editable = CurrentNode != null && !(CurrentNode is SkillRootNode);
            duplicateNodeItem.Enabled = editable;
            moveUpItem.Enabled = editable;
            moveDownItem.Enabled = editable;
            deleteNodeItem.Enabled = editable;
        }

        private void addNodeButton_Click(object sender, EventArgs e)
        {
            treeMenu.Show(addNodeButton, new Point(0, addNodeButton.Height));
        }

        // Rebuilds the tree after a structural change and selects the given element.
        private void AfterStructureChange(XmlElement select, string status)
        {
            SkillEntry entry = CurrentEntry;
            entry.SyncCounts();
            entry.Dirty = true;
            fileDirty = true;
            structureTree.BeginUpdate();
            structureTree.Nodes.Clear();
            TreeNode root = BuildTree(entry);
            structureTree.Nodes.Add(root);
            root.ExpandAll();
            structureTree.EndUpdate();
            TreeNode target = AllNodes(structureTree.Nodes).FirstOrDefault(n => n.Tag is SkillNode && ((SkillNode)n.Tag).Element == select) ?? root;
            structureTree.SelectedNode = target;
            target.EnsureVisible();
            RefreshSkillListText();
            ShowXml();
            UpdateEnabled();
            SetStatus(status);
        }

        private XmlElement AddToAction(string name, params string[] attributes)
        {
            XmlElement action = SelectedAction();
            if (action == null) { SetStatus("Select an action first."); return null; }
            XmlElement element = SkillXml.Add(action, name);
            for (int i = 0; i + 1 < attributes.Length; i += 2) element.SetAttribute(attributes[i], attributes[i + 1]);
            return element;
        }

        private void addActionItem_Click(object sender, EventArgs e)
        {
            SkillEntry entry = CurrentEntry;
            XmlElement actions = entry.Actions;
            if (actions == null)
            {
                actions = SkillXml.Add(entry.Root, "Actions");
                actions.SetAttribute("num", "0");
            }
            var used = new HashSet<string>(SkillXml.Elements(actions, "Action").Select(a => SkillXml.Get(a, "id")));
            int id = Enumerable.Range(0, 9).FirstOrDefault(i => !used.Contains(i.ToString(CultureInfo.InvariantCulture)));
            if (used.Contains(id.ToString(CultureInfo.InvariantCulture)))
            {
                MessageBox.Show("All 9 action slots (0 to 8) are in use.", "Skill Effect Editor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            XmlElement action = SkillXml.Add(actions, "Action");
            action.SetAttribute("id", id.ToString(CultureInfo.InvariantCulture));
            action.SetAttribute("type", "SKILL_ACTION_TYPE_NONE");
            AfterStructureChange(action, "Added action " + id + ".");
        }

        private void addAnimationItem_Click(object sender, EventArgs e)
        {
            XmlElement el = AddToAction("Animation", "chunk", "");
            if (el != null) AfterStructureChange(el, "Added an animation. Set its chunk name.");
        }

        private void addSoundItem_Click(object sender, EventArgs e)
        {
            XmlElement el = AddToAction("SoundEffect", "code", "", "delay", "0", "repeat", "1", "interval", "0");
            if (el != null) AfterStructureChange(el, "Added a sound. Pick its sound code.");
        }

        private void addCameraItem_Click(object sender, EventArgs e)
        {
            XmlElement el = AddToAction("CameraQuake", "HeightStrength", "5", "WidthStrength", "5", "QuakeTime", "10", "PerReduction", "1");
            if (el != null) AfterStructureChange(el, "Added a camera shake.");
        }

        private void addHitItem_Click(object sender, EventArgs e)
        {
            XmlElement el = AddToAction("Hit", "damageId", "DAMAGE_ID_NONE", "hitRadius", "50", "hitRadiusWorld", "50", "hitLimitV", "-1", "hitLimitH", "-1", "hitPoint", "1", "hitInterval", "0");
            if (el != null) AfterStructureChange(el, "Added a hit. Pick its damage ID.");
        }

        private void addEventItem_Click(object sender, EventArgs e)
        {
            XmlElement el = AddToAction("Event", "type", "SKILL_EVENT_TYPE_FRAME_ELAPSED", "arg", "30", "command", "SKILL_EVENT_COMMAND_KILL", "commandParameter", "0");
            if (el != null) AfterStructureChange(el, "Added an event: after 30 frames, remove the skill.");
        }

        private void addHomingItem_Click(object sender, EventArgs e)
        {
            XmlElement el = AddToAction("SkillHoming", "skillHomingActionNum", "-1");
            if (el != null) AfterStructureChange(el, "Added homing settings.");
        }

        private void addDecalItem_Click(object sender, EventArgs e)
        {
            XmlElement el = AddToAction("SkillDecal", "skillDecalType", "SKILL_DECAL_TYPE_HIT", "decalTextureName", "t01", "decalHeightScale", "1", "decalWidthScale", "1");
            if (el != null) AfterStructureChange(el, "Added a decal.");
        }

        private void addEffectItem_Click(object sender, EventArgs e)
        {
            XmlElement ev = SelectedEvent();
            if (ev == null) { SetStatus("Select an event first."); return; }
            if (SkillXml.Elements(ev, "Effect").Count() >= 2) { SetStatus("An event has room for 2 effects."); return; }
            XmlElement el = SkillXml.Add(ev, "Effect");
            el.SetAttribute("name", "");
            el.SetAttribute("shotType", "SKILL_SHOT_TYPE_DEFAULT");
            AfterStructureChange(el, "Added an effect. Set the effect skill to create.");
        }

        private void addSkillHitItem_Click(object sender, EventArgs e)
        {
            SkillEntry entry = CurrentEntry;
            if (SkillXml.First(entry.Root, "Hit") != null) return;
            XmlElement hit = SkillXml.Add(entry.Root, "Hit");
            hit.SetAttribute("radius", "50");
            hit.SetAttribute("worldHitRadius", "0");
            hit.SetAttribute("priorityCategory", "SKILL_PRIPRITY_CATEGORY_TOBIDOUGU_NORMAL");
            hit.SetAttribute("priorityOffset", "0");
            hit.SetAttribute("damageId", "DAMAGE_ID_NONE");
            while (SkillXml.Move(hit, -1)) { }
            AfterStructureChange(hit, "Added the skill hit.");
        }

        private void addFilesItem_Click(object sender, EventArgs e)
        {
            SkillEntry entry = CurrentEntry;
            if (SkillXml.First(entry.Root, "Files") != null) return;
            XmlElement files = SkillXml.Add(entry.Root, "Files");
            files.SetAttribute("num", "0");
            while (SkillXml.Move(files, -1)) { }
            if (SkillXml.First(entry.Root, "Hit") != null) SkillXml.Move(files, 1);
            AfterStructureChange(files, "Added a files list. Fill in File 1.");
        }

        private void duplicateNodeItem_Click(object sender, EventArgs e)
        {
            SkillNode node = CurrentNode;
            if (node == null || node is SkillRootNode) return;
            XmlElement original = node.Element;
            XmlElement parent = original.ParentNode as XmlElement;
            if (original.Name == "Hit" && parent == CurrentEntry.Root || original.Name == "Files")
            {
                SetStatus("A skill has only one " + (original.Name == "Files" ? "files list" : "skill hit") + ".");
                return;
            }
            if (original.Name == "Effect" && SkillXml.Elements(parent, "Effect").Count() >= 2)
            {
                SetStatus("An event has room for 2 effects.");
                return;
            }
            var copy = (XmlElement)original.CloneNode(true);
            if (original.Name == "Action")
            {
                var used = new HashSet<string>(SkillXml.Elements(parent, "Action").Select(a => SkillXml.Get(a, "id")));
                string free = Enumerable.Range(0, 9).Select(i => i.ToString(CultureInfo.InvariantCulture)).FirstOrDefault(i => !used.Contains(i));
                if (free == null) { SetStatus("All 9 action slots (0 to 8) are in use."); return; }
                copy.SetAttribute("id", free);
            }
            SkillXml.Insert(parent, copy, original);
            AfterStructureChange(copy, "Duplicated " + node.Label + ".");
        }

        private void MoveSelected(int direction)
        {
            SkillNode node = CurrentNode;
            if (node == null || node is SkillRootNode) return;
            if (!SkillXml.Move(node.Element, direction)) { SetStatus("It cannot move further."); return; }
            AfterStructureChange(node.Element, "Moved " + node.Label + ".");
        }

        private void moveUpButton_Click(object sender, EventArgs e) { MoveSelected(-1); }

        private void moveDownButton_Click(object sender, EventArgs e) { MoveSelected(1); }

        private void deleteNodeButton_Click(object sender, EventArgs e)
        {
            SkillNode node = CurrentNode;
            if (node == null || node is SkillRootNode) return;
            XmlElement parent = node.Element.ParentNode as XmlElement;
            string label = node.Label;
            SkillXml.Remove(node.Element);
            XmlElement select = parent;
            if (parent != null && parent.Name == "Actions") select = CurrentEntry.Root;
            AfterStructureChange(select, "Deleted " + label + ".");
        }

        // ------------------------------------------------------------------ save

        private void saveMenuItem_Click(object sender, EventArgs e) { SaveTo(filePath); }

        private void saveAsMenuItem_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Skill files (*_x.xfbin)|*_x.xfbin|XFBIN files (*.xfbin)|*.xfbin";
                dialog.FileName = Path.GetFileName(filePath);
                dialog.InitialDirectory = Path.GetDirectoryName(filePath);
                if (dialog.ShowDialog() != DialogResult.OK) return;
                SaveTo(dialog.FileName);
            }
        }

        // Builds the new file from the file on disk. Chunks are edited by their position, so files with two
        // chunks of the same name are handled safely: deleted skills are removed, changed and renamed skills
        // are rewritten, new skills are added, and untouched skills keep their exact bytes. The result is
        // read back and checked before it replaces anything.
        private byte[] BuildFile(out string error, out Dictionary<SkillEntry, int> savedIndexes)
        {
            error = null;
            savedIndexes = null;
            string temp = Path.Combine(Path.GetTempPath(), "skilleffect_" + Guid.NewGuid().ToString("N") + ".xfbin");
            try
            {
                using (var backend = new XfbinParserBackend(filePath))
                {
                    List<XfbinBinaryChunkItem> items = backend.GetBinaryChunks();
                    foreach (int index in deletedSourceIndexes)
                        if (index >= 0 && index < items.Count) backend.RemoveBinaryChunk(items[index]);
                    foreach (SkillEntry entry in entries)
                    {
                        if (entry.Readable && entry.Dirty) entry.SyncCounts();
                        if (entry.SourceIndex < 0)
                        {
                            backend.UpsertChunk(null, entry.ChunkName, BinaryChunkType, entry.ChunkPath, ".binary",
                                entry.BuildData(), entry.Version, entry.VersionAttribute);
                            continue;
                        }
                        if (entry.SourceIndex >= items.Count) throw new InvalidOperationException("The file changed on disk since it was opened. Open it again.");
                        XfbinBinaryChunkItem item = items[entry.SourceIndex];
                        if (item.ChunkName != entry.ChunkName || (item.ChunkPath ?? "") != entry.ChunkPath)
                            backend.RenameBinaryChunk(item, entry.ChunkName, entry.ChunkPath);
                        if (entry.Dirty) backend.ReplaceChunkData(item, entry.BuildData());
                    }
                    backend.RepackTo(temp);
                }
                byte[] built = File.ReadAllBytes(temp);
                error = Verify(temp, out savedIndexes);
                return error == null ? built : null;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return null;
            }
            finally
            {
                try { if (File.Exists(temp)) File.Delete(temp); } catch { }
            }
        }

        // Matches every skill to its chunk in the saved file (same name and path, in file order) and checks
        // that each chunk holds exactly the bytes the editor meant to write.
        private string Verify(string path, out Dictionary<SkillEntry, int> savedIndexes)
        {
            savedIndexes = new Dictionary<SkillEntry, int>();
            List<XfbinBinaryChunkItem> chunks;
            using (var backend = new XfbinParserBackend(path)) chunks = backend.GetBinaryChunks();
            if (chunks.Count != entries.Count)
                return "The saved file has " + chunks.Count + " skill chunks instead of " + entries.Count + ".";
            var used = new HashSet<int>();
            var ordered = entries.OrderBy(x => x.SourceIndex < 0 ? int.MaxValue : x.SourceIndex).ToList();
            foreach (SkillEntry entry in ordered)
            {
                int index = -1;
                for (int i = 0; i < chunks.Count; i++)
                    if (!used.Contains(i) && chunks[i].ChunkName == entry.ChunkName && (chunks[i].ChunkPath ?? "") == entry.ChunkPath) { index = i; break; }
                if (index < 0) return "The skill " + entry.ChunkName + " is missing from the saved file.";
                used.Add(index);
                savedIndexes[entry] = index;
                XfbinBinaryChunkItem chunk = chunks[index];
                byte[] expected = entry.BuildData();
                if (chunk.BinaryData == null || !chunk.BinaryData.SequenceEqual(expected))
                    return "The data of " + entry.ChunkName + " did not save correctly.";
                if (entry.Readable && (entry.Dirty || entry.SourceIndex < 0))
                {
                    var check = new SkillEntry();
                    if (!check.LoadDocument(SkillXml.ShiftJis.GetString(chunk.BinaryData, 4, chunk.BinaryData.Length - 4)))
                        return "The XML of " + entry.ChunkName + " could not be read back: " + check.ReadError;
                }
            }
            return null;
        }

        private bool SaveTo(string outputPath)
        {
            if (filePath.Length == 0) return false;
            string error;
            Dictionary<SkillEntry, int> savedIndexes;
            byte[] built = BuildFile(out error, out savedIndexes);
            if (built == null)
            {
                MessageBox.Show("Nothing was saved. " + error, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            try
            {
                if (File.Exists(outputPath) && string.Equals(Path.GetFullPath(outputPath), Path.GetFullPath(filePath), StringComparison.OrdinalIgnoreCase))
                    File.Copy(outputPath, outputPath + ".backup", true);
                File.WriteAllBytes(outputPath, built);
                if (!File.ReadAllBytes(outputPath).SequenceEqual(built))
                {
                    MessageBox.Show("The file on disk does not match what was written. Restore it from " + Path.GetFileName(outputPath) + ".backup.",
                        "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not write the file: " + ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            foreach (SkillEntry entry in entries)
            {
                byte[] data = entry.BuildData();
                entry.Text = entry.CurrentText();
                entry.OriginalData = data;
                entry.OriginalChunkName = entry.ChunkName;
                entry.SourceIndex = savedIndexes[entry];
                entry.Dirty = false;
            }
            deletedSourceIndexes.Clear();
            filePath = outputPath;
            fileDirty = false;
            Text = "Skill Effect Editor (_x.xfbin) - " + Path.GetFileName(outputPath);
            RefreshSkillList(skillList.SelectedIndex);
            SetStatus("Saved " + Path.GetFileName(outputPath) + " and checked it: " + entries.Count + " skill(s).");
            return true;
        }
    }
}
