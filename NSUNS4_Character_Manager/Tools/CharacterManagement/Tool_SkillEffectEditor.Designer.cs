namespace NSUNS4_Character_Manager
{
    partial class Tool_SkillEffectEditor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.openMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.skillList = new System.Windows.Forms.ListBox();
            this.skillButtons = new System.Windows.Forms.TableLayoutPanel();
            this.addSkillButton = new System.Windows.Forms.Button();
            this.duplicateSkillButton = new System.Windows.Forms.Button();
            this.deleteSkillButton = new System.Windows.Forms.Button();
            this.copySkillButton = new System.Windows.Forms.Button();
            this.pasteSkillButton = new System.Windows.Forms.Button();
            this.skillsLabel = new System.Windows.Forms.Label();
            this.mainSplit = new System.Windows.Forms.SplitContainer();
            this.structureTree = new System.Windows.Forms.TreeView();
            this.treeMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addActionItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addAnimationItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addSoundItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addCameraItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addHitItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addEventItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addEffectItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addHomingItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addDecalItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addSkillHitItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addFilesItem = new System.Windows.Forms.ToolStripMenuItem();
            this.treeMenuSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.duplicateNodeItem = new System.Windows.Forms.ToolStripMenuItem();
            this.moveUpItem = new System.Windows.Forms.ToolStripMenuItem();
            this.moveDownItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteNodeItem = new System.Windows.Forms.ToolStripMenuItem();
            this.treeButtons = new System.Windows.Forms.TableLayoutPanel();
            this.addNodeButton = new System.Windows.Forms.Button();
            this.moveUpButton = new System.Windows.Forms.Button();
            this.moveDownButton = new System.Windows.Forms.Button();
            this.deleteNodeButton = new System.Windows.Forms.Button();
            this.structureLabel = new System.Windows.Forms.Label();
            this.detailTabs = new System.Windows.Forms.TabControl();
            this.settingsTab = new System.Windows.Forms.TabPage();
            this.propertyGrid = new System.Windows.Forms.PropertyGrid();
            this.xmlTab = new System.Windows.Forms.TabPage();
            this.xmlBox = new System.Windows.Forms.TextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.skillButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).BeginInit();
            this.mainSplit.Panel1.SuspendLayout();
            this.mainSplit.Panel2.SuspendLayout();
            this.mainSplit.SuspendLayout();
            this.treeMenu.SuspendLayout();
            this.treeButtons.SuspendLayout();
            this.detailTabs.SuspendLayout();
            this.settingsTab.SuspendLayout();
            this.xmlTab.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenu});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1004, 24);
            this.menuStrip1.TabIndex = 0;
            //
            // fileMenu
            //
            this.fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openMenuItem,
            this.saveMenuItem,
            this.saveAsMenuItem,
            this.closeMenuItem});
            this.fileMenu.Name = "fileMenu";
            this.fileMenu.Size = new System.Drawing.Size(37, 20);
            this.fileMenu.Text = "File";
            //
            // openMenuItem
            //
            this.openMenuItem.Name = "openMenuItem";
            this.openMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openMenuItem.Size = new System.Drawing.Size(180, 22);
            this.openMenuItem.Text = "Open...";
            this.openMenuItem.Click += new System.EventHandler(this.openMenuItem_Click);
            //
            // saveMenuItem
            //
            this.saveMenuItem.Name = "saveMenuItem";
            this.saveMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveMenuItem.Size = new System.Drawing.Size(180, 22);
            this.saveMenuItem.Text = "Save";
            this.saveMenuItem.Click += new System.EventHandler(this.saveMenuItem_Click);
            //
            // saveAsMenuItem
            //
            this.saveAsMenuItem.Name = "saveAsMenuItem";
            this.saveAsMenuItem.Size = new System.Drawing.Size(180, 22);
            this.saveAsMenuItem.Text = "Save As...";
            this.saveAsMenuItem.Click += new System.EventHandler(this.saveAsMenuItem_Click);
            //
            // closeMenuItem
            //
            this.closeMenuItem.Name = "closeMenuItem";
            this.closeMenuItem.Size = new System.Drawing.Size(180, 22);
            this.closeMenuItem.Text = "Close file";
            this.closeMenuItem.Click += new System.EventHandler(this.closeMenuItem_Click);
            //
            // leftPanel
            //
            this.leftPanel.Controls.Add(this.skillList);
            this.leftPanel.Controls.Add(this.skillButtons);
            this.leftPanel.Controls.Add(this.skillsLabel);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Location = new System.Drawing.Point(0, 24);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Padding = new System.Windows.Forms.Padding(4, 2, 2, 4);
            this.leftPanel.Size = new System.Drawing.Size(236, 615);
            this.leftPanel.TabIndex = 1;
            //
            // skillList
            //
            this.skillList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.skillList.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.skillList.FormattingEnabled = true;
            this.skillList.IntegralHeight = false;
            this.skillList.ItemHeight = 15;
            this.skillList.Location = new System.Drawing.Point(4, 22);
            this.skillList.Name = "skillList";
            this.skillList.Size = new System.Drawing.Size(230, 529);
            this.skillList.TabIndex = 1;
            this.toolTip1.SetToolTip(this.skillList, "Every skill (XML chunk) in the file. A * marks skills changed since the last save.");
            this.skillList.SelectedIndexChanged += new System.EventHandler(this.skillList_SelectedIndexChanged);
            //
            // skillButtons
            //
            this.skillButtons.ColumnCount = 3;
            this.skillButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.skillButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.skillButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.skillButtons.Controls.Add(this.addSkillButton, 0, 0);
            this.skillButtons.Controls.Add(this.duplicateSkillButton, 1, 0);
            this.skillButtons.Controls.Add(this.deleteSkillButton, 2, 0);
            this.skillButtons.Controls.Add(this.copySkillButton, 0, 1);
            this.skillButtons.Controls.Add(this.pasteSkillButton, 1, 1);
            this.skillButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.skillButtons.Location = new System.Drawing.Point(4, 551);
            this.skillButtons.Name = "skillButtons";
            this.skillButtons.RowCount = 2;
            this.skillButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.skillButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.skillButtons.Size = new System.Drawing.Size(230, 60);
            this.skillButtons.TabIndex = 2;
            //
            // addSkillButton
            //
            this.addSkillButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addSkillButton.Location = new System.Drawing.Point(1, 2);
            this.addSkillButton.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.addSkillButton.Name = "addSkillButton";
            this.addSkillButton.Size = new System.Drawing.Size(74, 26);
            this.addSkillButton.TabIndex = 0;
            this.addSkillButton.Text = "Add";
            this.toolTip1.SetToolTip(this.addSkillButton, "Adds a new skill with one action. Rename it with Skill ID.");
            this.addSkillButton.UseVisualStyleBackColor = true;
            this.addSkillButton.Click += new System.EventHandler(this.addSkillButton_Click);
            //
            // duplicateSkillButton
            //
            this.duplicateSkillButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.duplicateSkillButton.Location = new System.Drawing.Point(77, 2);
            this.duplicateSkillButton.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.duplicateSkillButton.Name = "duplicateSkillButton";
            this.duplicateSkillButton.Size = new System.Drawing.Size(74, 26);
            this.duplicateSkillButton.TabIndex = 1;
            this.duplicateSkillButton.Text = "Duplicate";
            this.toolTip1.SetToolTip(this.duplicateSkillButton, "Adds a copy of the selected skill with a new ID.");
            this.duplicateSkillButton.UseVisualStyleBackColor = true;
            this.duplicateSkillButton.Click += new System.EventHandler(this.duplicateSkillButton_Click);
            //
            // deleteSkillButton
            //
            this.deleteSkillButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deleteSkillButton.Location = new System.Drawing.Point(153, 2);
            this.deleteSkillButton.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.deleteSkillButton.Name = "deleteSkillButton";
            this.deleteSkillButton.Size = new System.Drawing.Size(76, 26);
            this.deleteSkillButton.TabIndex = 2;
            this.deleteSkillButton.Text = "Delete";
            this.toolTip1.SetToolTip(this.deleteSkillButton, "Removes the selected skill from the file when you save.");
            this.deleteSkillButton.UseVisualStyleBackColor = true;
            this.deleteSkillButton.Click += new System.EventHandler(this.deleteSkillButton_Click);
            //
            // copySkillButton
            //
            this.copySkillButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.copySkillButton.Location = new System.Drawing.Point(1, 32);
            this.copySkillButton.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.copySkillButton.Name = "copySkillButton";
            this.copySkillButton.Size = new System.Drawing.Size(74, 26);
            this.copySkillButton.TabIndex = 3;
            this.copySkillButton.Text = "Copy";
            this.toolTip1.SetToolTip(this.copySkillButton, "Copies the selected skill's XML to the clipboard, so you can paste it into another _x file.");
            this.copySkillButton.UseVisualStyleBackColor = true;
            this.copySkillButton.Click += new System.EventHandler(this.copySkillButton_Click);
            //
            // pasteSkillButton
            //
            this.pasteSkillButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pasteSkillButton.Location = new System.Drawing.Point(77, 32);
            this.pasteSkillButton.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.pasteSkillButton.Name = "pasteSkillButton";
            this.pasteSkillButton.Size = new System.Drawing.Size(74, 26);
            this.pasteSkillButton.TabIndex = 4;
            this.pasteSkillButton.Text = "Paste";
            this.toolTip1.SetToolTip(this.pasteSkillButton, "Adds the skill XML on the clipboard as a new skill.");
            this.pasteSkillButton.UseVisualStyleBackColor = true;
            this.pasteSkillButton.Click += new System.EventHandler(this.pasteSkillButton_Click);
            //
            // skillsLabel
            //
            this.skillsLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.skillsLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.skillsLabel.Location = new System.Drawing.Point(4, 2);
            this.skillsLabel.Name = "skillsLabel";
            this.skillsLabel.Size = new System.Drawing.Size(230, 20);
            this.skillsLabel.TabIndex = 0;
            this.skillsLabel.Text = "Skills in this file";
            this.skillsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // mainSplit
            //
            this.mainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSplit.Location = new System.Drawing.Point(236, 24);
            this.mainSplit.Name = "mainSplit";
            //
            // mainSplit.Panel1
            //
            this.mainSplit.Panel1.Controls.Add(this.structureTree);
            this.mainSplit.Panel1.Controls.Add(this.treeButtons);
            this.mainSplit.Panel1.Controls.Add(this.structureLabel);
            this.mainSplit.Panel1.Padding = new System.Windows.Forms.Padding(2, 2, 0, 4);
            //
            // mainSplit.Panel2
            //
            this.mainSplit.Panel2.Controls.Add(this.detailTabs);
            this.mainSplit.Panel2.Padding = new System.Windows.Forms.Padding(0, 2, 4, 4);
            this.mainSplit.Size = new System.Drawing.Size(768, 615);
            this.mainSplit.SplitterDistance = 330;
            this.mainSplit.TabIndex = 2;
            //
            // structureTree
            //
            this.structureTree.ContextMenuStrip = this.treeMenu;
            this.structureTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.structureTree.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.structureTree.FullRowSelect = true;
            this.structureTree.HideSelection = false;
            this.structureTree.Location = new System.Drawing.Point(2, 22);
            this.structureTree.Name = "structureTree";
            this.structureTree.ShowNodeToolTips = true;
            this.structureTree.Size = new System.Drawing.Size(328, 559);
            this.structureTree.TabIndex = 1;
            this.structureTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.structureTree_AfterSelect);
            this.structureTree.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.structureTree_NodeMouseClick);
            //
            // treeMenu
            //
            this.treeMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addActionItem,
            this.addAnimationItem,
            this.addSoundItem,
            this.addCameraItem,
            this.addHitItem,
            this.addEventItem,
            this.addEffectItem,
            this.addHomingItem,
            this.addDecalItem,
            this.addSkillHitItem,
            this.addFilesItem,
            this.treeMenuSeparator,
            this.duplicateNodeItem,
            this.moveUpItem,
            this.moveDownItem,
            this.deleteNodeItem});
            this.treeMenu.Name = "treeMenu";
            this.treeMenu.Size = new System.Drawing.Size(211, 340);
            this.treeMenu.Opening += new System.ComponentModel.CancelEventHandler(this.treeMenu_Opening);
            //
            // addActionItem
            //
            this.addActionItem.Name = "addActionItem";
            this.addActionItem.Size = new System.Drawing.Size(210, 22);
            this.addActionItem.Text = "Add action";
            this.addActionItem.ToolTipText = "Adds an action with the next free ID (the game has room for actions 0 to 8).";
            this.addActionItem.Click += new System.EventHandler(this.addActionItem_Click);
            //
            // addAnimationItem
            //
            this.addAnimationItem.Name = "addAnimationItem";
            this.addAnimationItem.Size = new System.Drawing.Size(210, 22);
            this.addAnimationItem.Text = "Add animation";
            this.addAnimationItem.Click += new System.EventHandler(this.addAnimationItem_Click);
            //
            // addSoundItem
            //
            this.addSoundItem.Name = "addSoundItem";
            this.addSoundItem.Size = new System.Drawing.Size(210, 22);
            this.addSoundItem.Text = "Add sound";
            this.addSoundItem.Click += new System.EventHandler(this.addSoundItem_Click);
            //
            // addCameraItem
            //
            this.addCameraItem.Name = "addCameraItem";
            this.addCameraItem.Size = new System.Drawing.Size(210, 22);
            this.addCameraItem.Text = "Add camera shake";
            this.addCameraItem.Click += new System.EventHandler(this.addCameraItem_Click);
            //
            // addHitItem
            //
            this.addHitItem.Name = "addHitItem";
            this.addHitItem.Size = new System.Drawing.Size(210, 22);
            this.addHitItem.Text = "Add hit";
            this.addHitItem.Click += new System.EventHandler(this.addHitItem_Click);
            //
            // addEventItem
            //
            this.addEventItem.Name = "addEventItem";
            this.addEventItem.Size = new System.Drawing.Size(210, 22);
            this.addEventItem.Text = "Add event";
            this.addEventItem.Click += new System.EventHandler(this.addEventItem_Click);
            //
            // addEffectItem
            //
            this.addEffectItem.Name = "addEffectItem";
            this.addEffectItem.Size = new System.Drawing.Size(210, 22);
            this.addEffectItem.Text = "Add effect to event";
            this.addEffectItem.ToolTipText = "An event has room for 2 effects.";
            this.addEffectItem.Click += new System.EventHandler(this.addEffectItem_Click);
            //
            // addHomingItem
            //
            this.addHomingItem.Name = "addHomingItem";
            this.addHomingItem.Size = new System.Drawing.Size(210, 22);
            this.addHomingItem.Text = "Add homing";
            this.addHomingItem.Click += new System.EventHandler(this.addHomingItem_Click);
            //
            // addDecalItem
            //
            this.addDecalItem.Name = "addDecalItem";
            this.addDecalItem.Size = new System.Drawing.Size(210, 22);
            this.addDecalItem.Text = "Add decal";
            this.addDecalItem.Click += new System.EventHandler(this.addDecalItem_Click);
            //
            // addSkillHitItem
            //
            this.addSkillHitItem.Name = "addSkillHitItem";
            this.addSkillHitItem.Size = new System.Drawing.Size(210, 22);
            this.addSkillHitItem.Text = "Add skill hit";
            this.addSkillHitItem.ToolTipText = "The skill's own collision and damage settings.";
            this.addSkillHitItem.Click += new System.EventHandler(this.addSkillHitItem_Click);
            //
            // addFilesItem
            //
            this.addFilesItem.Name = "addFilesItem";
            this.addFilesItem.Size = new System.Drawing.Size(210, 22);
            this.addFilesItem.Text = "Add files to load";
            this.addFilesItem.Click += new System.EventHandler(this.addFilesItem_Click);
            //
            // treeMenuSeparator
            //
            this.treeMenuSeparator.Name = "treeMenuSeparator";
            this.treeMenuSeparator.Size = new System.Drawing.Size(207, 6);
            //
            // duplicateNodeItem
            //
            this.duplicateNodeItem.Name = "duplicateNodeItem";
            this.duplicateNodeItem.Size = new System.Drawing.Size(210, 22);
            this.duplicateNodeItem.Text = "Duplicate";
            this.duplicateNodeItem.Click += new System.EventHandler(this.duplicateNodeItem_Click);
            //
            // moveUpItem
            //
            this.moveUpItem.Name = "moveUpItem";
            this.moveUpItem.Size = new System.Drawing.Size(210, 22);
            this.moveUpItem.Text = "Move up";
            this.moveUpItem.Click += new System.EventHandler(this.moveUpButton_Click);
            //
            // moveDownItem
            //
            this.moveDownItem.Name = "moveDownItem";
            this.moveDownItem.Size = new System.Drawing.Size(210, 22);
            this.moveDownItem.Text = "Move down";
            this.moveDownItem.Click += new System.EventHandler(this.moveDownButton_Click);
            //
            // deleteNodeItem
            //
            this.deleteNodeItem.Name = "deleteNodeItem";
            this.deleteNodeItem.Size = new System.Drawing.Size(210, 22);
            this.deleteNodeItem.Text = "Delete";
            this.deleteNodeItem.Click += new System.EventHandler(this.deleteNodeButton_Click);
            //
            // treeButtons
            //
            this.treeButtons.ColumnCount = 4;
            this.treeButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.treeButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.treeButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.treeButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.treeButtons.Controls.Add(this.addNodeButton, 0, 0);
            this.treeButtons.Controls.Add(this.moveUpButton, 1, 0);
            this.treeButtons.Controls.Add(this.moveDownButton, 2, 0);
            this.treeButtons.Controls.Add(this.deleteNodeButton, 3, 0);
            this.treeButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.treeButtons.Location = new System.Drawing.Point(2, 581);
            this.treeButtons.Name = "treeButtons";
            this.treeButtons.RowCount = 1;
            this.treeButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.treeButtons.Size = new System.Drawing.Size(328, 30);
            this.treeButtons.TabIndex = 2;
            //
            // addNodeButton
            //
            this.addNodeButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addNodeButton.Location = new System.Drawing.Point(1, 2);
            this.addNodeButton.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.addNodeButton.Name = "addNodeButton";
            this.addNodeButton.Size = new System.Drawing.Size(80, 26);
            this.addNodeButton.TabIndex = 0;
            this.addNodeButton.Text = "Add ▾";
            this.toolTip1.SetToolTip(this.addNodeButton, "Add an action, or an animation, sound, hit, event and so on to the selected action. Right-clicking the tree shows the same menu.");
            this.addNodeButton.UseVisualStyleBackColor = true;
            this.addNodeButton.Click += new System.EventHandler(this.addNodeButton_Click);
            //
            // moveUpButton
            //
            this.moveUpButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.moveUpButton.Location = new System.Drawing.Point(83, 2);
            this.moveUpButton.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.moveUpButton.Name = "moveUpButton";
            this.moveUpButton.Size = new System.Drawing.Size(80, 26);
            this.moveUpButton.TabIndex = 1;
            this.moveUpButton.Text = "Up";
            this.toolTip1.SetToolTip(this.moveUpButton, "Moves the selected entry up. Order only matters for the two effects of an event.");
            this.moveUpButton.UseVisualStyleBackColor = true;
            this.moveUpButton.Click += new System.EventHandler(this.moveUpButton_Click);
            //
            // moveDownButton
            //
            this.moveDownButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.moveDownButton.Location = new System.Drawing.Point(165, 2);
            this.moveDownButton.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.moveDownButton.Name = "moveDownButton";
            this.moveDownButton.Size = new System.Drawing.Size(80, 26);
            this.moveDownButton.TabIndex = 2;
            this.moveDownButton.Text = "Down";
            this.toolTip1.SetToolTip(this.moveDownButton, "Moves the selected entry down.");
            this.moveDownButton.UseVisualStyleBackColor = true;
            this.moveDownButton.Click += new System.EventHandler(this.moveDownButton_Click);
            //
            // deleteNodeButton
            //
            this.deleteNodeButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deleteNodeButton.Location = new System.Drawing.Point(247, 2);
            this.deleteNodeButton.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.deleteNodeButton.Name = "deleteNodeButton";
            this.deleteNodeButton.Size = new System.Drawing.Size(80, 26);
            this.deleteNodeButton.TabIndex = 3;
            this.deleteNodeButton.Text = "Delete";
            this.toolTip1.SetToolTip(this.deleteNodeButton, "Deletes the selected entry from the skill.");
            this.deleteNodeButton.UseVisualStyleBackColor = true;
            this.deleteNodeButton.Click += new System.EventHandler(this.deleteNodeButton_Click);
            //
            // structureLabel
            //
            this.structureLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.structureLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.structureLabel.Location = new System.Drawing.Point(2, 2);
            this.structureLabel.Name = "structureLabel";
            this.structureLabel.Size = new System.Drawing.Size(328, 20);
            this.structureLabel.TabIndex = 0;
            this.structureLabel.Text = "Skill structure";
            this.structureLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTip1.SetToolTip(this.structureLabel, "Red entries have something the game will misread; select one to see why under Notes.");
            //
            // detailTabs
            //
            this.detailTabs.Controls.Add(this.settingsTab);
            this.detailTabs.Controls.Add(this.xmlTab);
            this.detailTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailTabs.Location = new System.Drawing.Point(0, 2);
            this.detailTabs.Name = "detailTabs";
            this.detailTabs.SelectedIndex = 0;
            this.detailTabs.Size = new System.Drawing.Size(430, 609);
            this.detailTabs.TabIndex = 0;
            this.detailTabs.SelectedIndexChanged += new System.EventHandler(this.detailTabs_SelectedIndexChanged);
            //
            // settingsTab
            //
            this.settingsTab.Controls.Add(this.propertyGrid);
            this.settingsTab.Location = new System.Drawing.Point(4, 22);
            this.settingsTab.Name = "settingsTab";
            this.settingsTab.Size = new System.Drawing.Size(422, 583);
            this.settingsTab.TabIndex = 0;
            this.settingsTab.Text = "Settings";
            this.settingsTab.UseVisualStyleBackColor = true;
            //
            // propertyGrid
            //
            this.propertyGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid.HelpVisible = true;
            this.propertyGrid.Location = new System.Drawing.Point(0, 0);
            this.propertyGrid.Name = "propertyGrid";
            this.propertyGrid.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGrid.Size = new System.Drawing.Size(422, 583);
            this.propertyGrid.TabIndex = 0;
            this.propertyGrid.ToolbarVisible = false;
            this.propertyGrid.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.propertyGrid_PropertyValueChanged);
            //
            // xmlTab
            //
            this.xmlTab.Controls.Add(this.xmlBox);
            this.xmlTab.Location = new System.Drawing.Point(4, 22);
            this.xmlTab.Name = "xmlTab";
            this.xmlTab.Size = new System.Drawing.Size(422, 583);
            this.xmlTab.TabIndex = 1;
            this.xmlTab.Text = "XML (read only)";
            this.xmlTab.UseVisualStyleBackColor = true;
            //
            // xmlBox
            //
            this.xmlBox.BackColor = System.Drawing.SystemColors.Window;
            this.xmlBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xmlBox.Font = new System.Drawing.Font("Consolas", 9F);
            this.xmlBox.Location = new System.Drawing.Point(0, 0);
            this.xmlBox.Multiline = true;
            this.xmlBox.Name = "xmlBox";
            this.xmlBox.ReadOnly = true;
            this.xmlBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.xmlBox.Size = new System.Drawing.Size(422, 583);
            this.xmlBox.TabIndex = 0;
            this.xmlBox.WordWrap = false;
            //
            // statusStrip1
            //
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 639);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1004, 22);
            this.statusStrip1.TabIndex = 3;
            //
            // statusLabel
            //
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(989, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open a skill file (*_x.xfbin) with File > Open.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // Tool_SkillEffectEditor
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1004, 661);
            this.Controls.Add(this.mainSplit);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(820, 480);
            this.Name = "Tool_SkillEffectEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Skill Effect Editor (_x.xfbin)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Tool_SkillEffectEditor_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.leftPanel.ResumeLayout(false);
            this.skillButtons.ResumeLayout(false);
            this.mainSplit.Panel1.ResumeLayout(false);
            this.mainSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).EndInit();
            this.mainSplit.ResumeLayout(false);
            this.treeMenu.ResumeLayout(false);
            this.treeButtons.ResumeLayout(false);
            this.detailTabs.ResumeLayout(false);
            this.settingsTab.ResumeLayout(false);
            this.xmlTab.ResumeLayout(false);
            this.xmlTab.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem openMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeMenuItem;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.ListBox skillList;
        private System.Windows.Forms.TableLayoutPanel skillButtons;
        private System.Windows.Forms.Button addSkillButton;
        private System.Windows.Forms.Button duplicateSkillButton;
        private System.Windows.Forms.Button deleteSkillButton;
        private System.Windows.Forms.Button copySkillButton;
        private System.Windows.Forms.Button pasteSkillButton;
        private System.Windows.Forms.Label skillsLabel;
        private System.Windows.Forms.SplitContainer mainSplit;
        private System.Windows.Forms.TreeView structureTree;
        private System.Windows.Forms.ContextMenuStrip treeMenu;
        private System.Windows.Forms.ToolStripMenuItem addActionItem;
        private System.Windows.Forms.ToolStripMenuItem addAnimationItem;
        private System.Windows.Forms.ToolStripMenuItem addSoundItem;
        private System.Windows.Forms.ToolStripMenuItem addCameraItem;
        private System.Windows.Forms.ToolStripMenuItem addHitItem;
        private System.Windows.Forms.ToolStripMenuItem addEventItem;
        private System.Windows.Forms.ToolStripMenuItem addEffectItem;
        private System.Windows.Forms.ToolStripMenuItem addHomingItem;
        private System.Windows.Forms.ToolStripMenuItem addDecalItem;
        private System.Windows.Forms.ToolStripMenuItem addSkillHitItem;
        private System.Windows.Forms.ToolStripMenuItem addFilesItem;
        private System.Windows.Forms.ToolStripSeparator treeMenuSeparator;
        private System.Windows.Forms.ToolStripMenuItem duplicateNodeItem;
        private System.Windows.Forms.ToolStripMenuItem moveUpItem;
        private System.Windows.Forms.ToolStripMenuItem moveDownItem;
        private System.Windows.Forms.ToolStripMenuItem deleteNodeItem;
        private System.Windows.Forms.TableLayoutPanel treeButtons;
        private System.Windows.Forms.Button addNodeButton;
        private System.Windows.Forms.Button moveUpButton;
        private System.Windows.Forms.Button moveDownButton;
        private System.Windows.Forms.Button deleteNodeButton;
        private System.Windows.Forms.Label structureLabel;
        private System.Windows.Forms.TabControl detailTabs;
        private System.Windows.Forms.TabPage settingsTab;
        private System.Windows.Forms.PropertyGrid propertyGrid;
        private System.Windows.Forms.TabPage xmlTab;
        private System.Windows.Forms.TextBox xmlBox;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
