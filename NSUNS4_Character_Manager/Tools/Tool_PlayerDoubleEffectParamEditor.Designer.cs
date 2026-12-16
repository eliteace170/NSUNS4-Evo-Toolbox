namespace NSUNS4_Character_Manager.Tools
{
    partial class Tool_PlayerDoubleEffectParamEditor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposeDocument();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sortEntriesButton = new System.Windows.Forms.ToolStripButton();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.mainSplit = new System.Windows.Forms.SplitContainer();
            this.listPanel = new System.Windows.Forms.Panel();
            this.entriesListBox = new System.Windows.Forms.ListBox();
            this.entryCountLabel = new System.Windows.Forms.Label();
            this.listButtonsPanel = new System.Windows.Forms.Panel();
            this.addButton = new System.Windows.Forms.Button();
            this.duplicateButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.copyEntryButton = new System.Windows.Forms.Button();
            this.pasteEntryButton = new System.Windows.Forms.Button();
            this.editorPanel = new System.Windows.Forms.Panel();
            this.doubleGroup = new System.Windows.Forms.GroupBox();
            this.characterIdNumericLabel = new System.Windows.Forms.Label();
            this.characterIdNumeric = new System.Windows.Forms.NumericUpDown();
            this.collisionRadiusTextBoxLabel = new System.Windows.Forms.Label();
            this.collisionRadiusTextBox = new System.Windows.Forms.TextBox();
            this.boneNameTextBoxLabel = new System.Windows.Forms.Label();
            this.boneNameTextBox = new System.Windows.Forms.TextBox();
            this.positionSourceComboBoxLabel = new System.Windows.Forms.Label();
            this.positionSourceComboBox = new System.Windows.Forms.ComboBox();
            this.movePlayerCheckBox = new System.Windows.Forms.CheckBox();
            this.effectGroup = new System.Windows.Forms.GroupBox();
            this.effectOnAppearCheckBox = new System.Windows.Forms.CheckBox();
            this.effectOnDisappearCheckBox = new System.Windows.Forms.CheckBox();
            this.effectSourceComboBoxLabel = new System.Windows.Forms.Label();
            this.effectSourceComboBox = new System.Windows.Forms.ComboBox();
            this.skillSlotTextBoxLabel = new System.Windows.Forms.Label();
            this.skillSlotTextBox = new System.Windows.Forms.TextBox();
            this.orientationComboBoxLabel = new System.Windows.Forms.Label();
            this.orientationComboBox = new System.Windows.Forms.ComboBox();
            this.heightOffsetTextBoxLabel = new System.Windows.Forms.Label();
            this.heightOffsetTextBox = new System.Windows.Forms.TextBox();
            this.soundEnabledCheckBox = new System.Windows.Forms.CheckBox();
            this.soundBankLabel = new System.Windows.Forms.Label();
            this.soundBankComboBox = new System.Windows.Forms.ComboBox();
            this.soundCueNumericLabel = new System.Windows.Forms.Label();
            this.soundCueNumeric = new System.Windows.Forms.NumericUpDown();
            this.soundDetailsLabel = new System.Windows.Forms.Label();
            this.animationGroup = new System.Windows.Forms.GroupBox();
            this.animationHelpLabel = new System.Windows.Forms.Label();
            this.animation1CheckBox = new System.Windows.Forms.CheckBox();
            this.animation1TextBox = new System.Windows.Forms.TextBox();
            this.animation2CheckBox = new System.Windows.Forms.CheckBox();
            this.animation2TextBox = new System.Windows.Forms.TextBox();
            this.animation3CheckBox = new System.Windows.Forms.CheckBox();
            this.animation3TextBox = new System.Windows.Forms.TextBox();
            this.animation4CheckBox = new System.Windows.Forms.CheckBox();
            this.animation4TextBox = new System.Windows.Forms.TextBox();
            this.animation5CheckBox = new System.Windows.Forms.CheckBox();
            this.animation5TextBox = new System.Windows.Forms.TextBox();
            this.unusedGroup = new System.Windows.Forms.GroupBox();
            this.unknown50TextBoxLabel = new System.Windows.Forms.Label();
            this.unknown50TextBox = new System.Windows.Forms.TextBox();
            this.unknown64NumericLabel = new System.Windows.Forms.Label();
            this.unknown64Numeric = new System.Windows.Forms.NumericUpDown();
            this.unknown68NumericLabel = new System.Windows.Forms.Label();
            this.unknown68Numeric = new System.Windows.Forms.NumericUpDown();
            this.unknown6CNumericLabel = new System.Windows.Forms.Label();
            this.unknown6CNumeric = new System.Windows.Forms.NumericUpDown();
            this.applyPanel = new System.Windows.Forms.Panel();
            this.applyHintLabel = new System.Windows.Forms.Label();
            this.applyButton = new System.Windows.Forms.Button();
            this.fieldToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.validationErrors = new System.Windows.Forms.ErrorProvider(this.components);
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).BeginInit();
            this.mainSplit.Panel1.SuspendLayout();
            this.mainSplit.Panel2.SuspendLayout();
            this.mainSplit.SuspendLayout();
            this.listPanel.SuspendLayout();
            this.listButtonsPanel.SuspendLayout();
            this.editorPanel.SuspendLayout();
            this.doubleGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.characterIdNumeric)).BeginInit();
            this.effectGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.soundCueNumeric)).BeginInit();
            this.animationGroup.SuspendLayout();
            this.unusedGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.unknown64Numeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unknown68Numeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unknown6CNumeric)).BeginInit();
            this.applyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.validationErrors)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenuItem,
            this.sortEntriesButton});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(930, 26);
            this.menuStrip.TabIndex = 0;
            // 
            // fileMenuItem
            // 
            this.fileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openMenuItem,
            this.saveMenuItem,
            this.saveAsMenuItem});
            this.fileMenuItem.Name = "fileMenuItem";
            this.fileMenuItem.Size = new System.Drawing.Size(37, 22);
            this.fileMenuItem.Text = "&File";
            // 
            // openMenuItem
            // 
            this.openMenuItem.Name = "openMenuItem";
            this.openMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openMenuItem.Size = new System.Drawing.Size(155, 22);
            this.openMenuItem.Text = "&Open...";
            this.openMenuItem.Click += new System.EventHandler(this.OpenMenuItem_Click);
            // 
            // saveMenuItem
            // 
            this.saveMenuItem.Name = "saveMenuItem";
            this.saveMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveMenuItem.Size = new System.Drawing.Size(155, 22);
            this.saveMenuItem.Text = "&Save";
            this.saveMenuItem.Click += new System.EventHandler(this.SaveMenuItem_Click);
            // 
            // saveAsMenuItem
            // 
            this.saveAsMenuItem.Name = "saveAsMenuItem";
            this.saveAsMenuItem.Size = new System.Drawing.Size(155, 22);
            this.saveAsMenuItem.Text = "Save &As...";
            this.saveAsMenuItem.Click += new System.EventHandler(this.SaveAsMenuItem_Click);
            // 
            // sortEntriesButton
            // 
            this.sortEntriesButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.sortEntriesButton.Name = "sortEntriesButton";
            this.sortEntriesButton.Size = new System.Drawing.Size(100, 19);
            this.sortEntriesButton.Text = "Sort by character";
            this.sortEntriesButton.ToolTipText = "Sort entries by character ID. Entries of the same character keep their order.";
            this.sortEntriesButton.Click += new System.EventHandler(this.SortEntriesButton_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 598);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(930, 22);
            this.statusStrip.TabIndex = 2;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(915, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open playerDoubleEffectParam.xfbin to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mainSplit
            // 
            this.mainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.mainSplit.Location = new System.Drawing.Point(0, 26);
            this.mainSplit.Name = "mainSplit";
            // 
            // mainSplit.Panel1
            // 
            this.mainSplit.Panel1.Controls.Add(this.listPanel);
            this.mainSplit.Panel1MinSize = 220;
            // 
            // mainSplit.Panel2
            // 
            this.mainSplit.Panel2.Controls.Add(this.editorPanel);
            this.mainSplit.Panel2.Controls.Add(this.applyPanel);
            this.mainSplit.Size = new System.Drawing.Size(930, 572);
            this.mainSplit.SplitterDistance = 300;
            this.mainSplit.TabIndex = 1;
            // 
            // listPanel
            // 
            this.listPanel.Controls.Add(this.entriesListBox);
            this.listPanel.Controls.Add(this.entryCountLabel);
            this.listPanel.Controls.Add(this.listButtonsPanel);
            this.listPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listPanel.Location = new System.Drawing.Point(0, 0);
            this.listPanel.Name = "listPanel";
            this.listPanel.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.listPanel.Size = new System.Drawing.Size(300, 572);
            this.listPanel.TabIndex = 0;
            // 
            // entriesListBox
            // 
            this.entriesListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entriesListBox.FormattingEnabled = true;
            this.entriesListBox.IntegralHeight = false;
            this.entriesListBox.ItemHeight = 15;
            this.entriesListBox.Location = new System.Drawing.Point(8, 24);
            this.entriesListBox.Name = "entriesListBox";
            this.entriesListBox.Size = new System.Drawing.Size(288, 480);
            this.entriesListBox.TabIndex = 0;
            this.entriesListBox.SelectedIndexChanged += new System.EventHandler(this.EntriesListBox_SelectedIndexChanged);
            this.entriesListBox.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.EntriesListBox_Format);
            // 
            // entryCountLabel
            // 
            this.entryCountLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.entryCountLabel.Location = new System.Drawing.Point(8, 4);
            this.entryCountLabel.Name = "entryCountLabel";
            this.entryCountLabel.Size = new System.Drawing.Size(288, 20);
            this.entryCountLabel.TabIndex = 1;
            this.entryCountLabel.Text = "No entries loaded";
            this.entryCountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // listButtonsPanel
            // 
            this.listButtonsPanel.Controls.Add(this.addButton);
            this.listButtonsPanel.Controls.Add(this.duplicateButton);
            this.listButtonsPanel.Controls.Add(this.deleteButton);
            this.listButtonsPanel.Controls.Add(this.copyEntryButton);
            this.listButtonsPanel.Controls.Add(this.pasteEntryButton);
            this.listButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listButtonsPanel.Location = new System.Drawing.Point(8, 504);
            this.listButtonsPanel.Name = "listButtonsPanel";
            this.listButtonsPanel.Size = new System.Drawing.Size(288, 64);
            this.listButtonsPanel.TabIndex = 2;
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(0, 4);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(84, 27);
            this.addButton.TabIndex = 0;
            this.addButton.Text = "Add";
            this.fieldToolTip.SetToolTip(this.addButton, "Insert a new empty entry after the selected one.");
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // duplicateButton
            // 
            this.duplicateButton.Location = new System.Drawing.Point(88, 4);
            this.duplicateButton.Name = "duplicateButton";
            this.duplicateButton.Size = new System.Drawing.Size(84, 27);
            this.duplicateButton.TabIndex = 1;
            this.duplicateButton.Text = "Duplicate";
            this.fieldToolTip.SetToolTip(this.duplicateButton, "Insert a copy of the selected entry after it.");
            this.duplicateButton.UseVisualStyleBackColor = true;
            this.duplicateButton.Click += new System.EventHandler(this.DuplicateButton_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(176, 4);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(84, 27);
            this.deleteButton.TabIndex = 2;
            this.deleteButton.Text = "Delete";
            this.fieldToolTip.SetToolTip(this.deleteButton, "Remove the selected entry.");
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // copyEntryButton
            // 
            this.copyEntryButton.Location = new System.Drawing.Point(0, 34);
            this.copyEntryButton.Name = "copyEntryButton";
            this.copyEntryButton.Size = new System.Drawing.Size(128, 27);
            this.copyEntryButton.TabIndex = 3;
            this.copyEntryButton.Text = "Copy";
            this.fieldToolTip.SetToolTip(this.copyEntryButton, "Copy the selected entry so it can be pasted into another open file.");
            this.copyEntryButton.UseVisualStyleBackColor = true;
            this.copyEntryButton.Click += new System.EventHandler(this.CopyEntryButton_Click);
            // 
            // pasteEntryButton
            // 
            this.pasteEntryButton.Location = new System.Drawing.Point(132, 34);
            this.pasteEntryButton.Name = "pasteEntryButton";
            this.pasteEntryButton.Size = new System.Drawing.Size(128, 27);
            this.pasteEntryButton.TabIndex = 4;
            this.pasteEntryButton.Text = "Paste";
            this.fieldToolTip.SetToolTip(this.pasteEntryButton, "Insert a copied entry after the selected one.");
            this.pasteEntryButton.UseVisualStyleBackColor = true;
            this.pasteEntryButton.Click += new System.EventHandler(this.PasteEntryButton_Click);
            // 
            // editorPanel
            // 
            this.editorPanel.AutoScroll = true;
            this.editorPanel.Controls.Add(this.doubleGroup);
            this.editorPanel.Controls.Add(this.effectGroup);
            this.editorPanel.Controls.Add(this.animationGroup);
            this.editorPanel.Controls.Add(this.unusedGroup);
            this.editorPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editorPanel.Location = new System.Drawing.Point(0, 0);
            this.editorPanel.Name = "editorPanel";
            this.editorPanel.Size = new System.Drawing.Size(626, 534);
            this.editorPanel.TabIndex = 0;
            // 
            // doubleGroup
            // 
            this.doubleGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.doubleGroup.Controls.Add(this.characterIdNumericLabel);
            this.doubleGroup.Controls.Add(this.characterIdNumeric);
            this.doubleGroup.Controls.Add(this.collisionRadiusTextBoxLabel);
            this.doubleGroup.Controls.Add(this.collisionRadiusTextBox);
            this.doubleGroup.Controls.Add(this.boneNameTextBoxLabel);
            this.doubleGroup.Controls.Add(this.boneNameTextBox);
            this.doubleGroup.Controls.Add(this.positionSourceComboBoxLabel);
            this.doubleGroup.Controls.Add(this.positionSourceComboBox);
            this.doubleGroup.Controls.Add(this.movePlayerCheckBox);
            this.doubleGroup.Location = new System.Drawing.Point(8, 4);
            this.doubleGroup.Name = "doubleGroup";
            this.doubleGroup.Size = new System.Drawing.Size(637, 114);
            this.doubleGroup.TabIndex = 0;
            this.doubleGroup.TabStop = false;
            this.doubleGroup.Text = "Double (clone)";
            // 
            // characterIdNumericLabel
            // 
            this.characterIdNumericLabel.Location = new System.Drawing.Point(12, 25);
            this.characterIdNumericLabel.Name = "characterIdNumericLabel";
            this.characterIdNumericLabel.Size = new System.Drawing.Size(130, 17);
            this.characterIdNumericLabel.TabIndex = 0;
            this.characterIdNumericLabel.Text = "Character ID";
            this.fieldToolTip.SetToolTip(this.characterIdNumericLabel, "Character the double belongs to.");
            // 
            // characterIdNumeric
            // 
            this.characterIdNumeric.Location = new System.Drawing.Point(145, 22);
            this.characterIdNumeric.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.characterIdNumeric.Minimum = new decimal(new int[] {
            -2147483648,
            -1,
            -1,
            -2147483648});
            this.characterIdNumeric.Name = "characterIdNumeric";
            this.characterIdNumeric.Size = new System.Drawing.Size(130, 23);
            this.characterIdNumeric.TabIndex = 1;
            this.characterIdNumeric.ValueChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // collisionRadiusTextBoxLabel
            // 
            this.collisionRadiusTextBoxLabel.Location = new System.Drawing.Point(297, 24);
            this.collisionRadiusTextBoxLabel.Name = "collisionRadiusTextBoxLabel";
            this.collisionRadiusTextBoxLabel.Size = new System.Drawing.Size(90, 17);
            this.collisionRadiusTextBoxLabel.TabIndex = 2;
            this.collisionRadiusTextBoxLabel.Text = "Collision radius";
            this.fieldToolTip.SetToolTip(this.collisionRadiusTextBoxLabel, "Size of the double\'s collision sphere when it pushes the player along. 0 or less " +
        "uses the player\'s body radius.");
            // 
            // collisionRadiusTextBox
            // 
            this.collisionRadiusTextBox.Location = new System.Drawing.Point(393, 22);
            this.collisionRadiusTextBox.Name = "collisionRadiusTextBox";
            this.collisionRadiusTextBox.Size = new System.Drawing.Size(182, 23);
            this.collisionRadiusTextBox.TabIndex = 3;
            this.collisionRadiusTextBox.TextChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // boneNameTextBoxLabel
            // 
            this.boneNameTextBoxLabel.Location = new System.Drawing.Point(12, 54);
            this.boneNameTextBoxLabel.Name = "boneNameTextBoxLabel";
            this.boneNameTextBoxLabel.Size = new System.Drawing.Size(130, 17);
            this.boneNameTextBoxLabel.TabIndex = 4;
            this.boneNameTextBoxLabel.Text = "Watched bone";
            this.fieldToolTip.SetToolTip(this.boneNameTextBoxLabel, "Full name of the bone or model part that is the double. The game shows the effect" +
        " when it appears or disappears.");
            // 
            // boneNameTextBox
            // 
            this.boneNameTextBox.Location = new System.Drawing.Point(145, 51);
            this.boneNameTextBox.Name = "boneNameTextBox";
            this.boneNameTextBox.Size = new System.Drawing.Size(430, 23);
            this.boneNameTextBox.TabIndex = 5;
            this.boneNameTextBox.TextChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // positionSourceComboBoxLabel
            // 
            this.positionSourceComboBoxLabel.Location = new System.Drawing.Point(12, 83);
            this.positionSourceComboBoxLabel.Name = "positionSourceComboBoxLabel";
            this.positionSourceComboBoxLabel.Size = new System.Drawing.Size(130, 17);
            this.positionSourceComboBoxLabel.TabIndex = 6;
            this.positionSourceComboBoxLabel.Text = "Follow position of";
            this.fieldToolTip.SetToolTip(this.positionSourceComboBoxLabel, "Which position the double tracks: the watched bone itself or its parent bone.");
            // 
            // positionSourceComboBox
            // 
            this.positionSourceComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.positionSourceComboBox.DropDownWidth = 260;
            this.positionSourceComboBox.FormattingEnabled = true;
            this.positionSourceComboBox.Items.AddRange(new object[] {
            "0 - Watched bone",
            "1 - Parent bone"});
            this.positionSourceComboBox.Location = new System.Drawing.Point(145, 80);
            this.positionSourceComboBox.Name = "positionSourceComboBox";
            this.positionSourceComboBox.Size = new System.Drawing.Size(130, 23);
            this.positionSourceComboBox.TabIndex = 7;
            this.positionSourceComboBox.SelectedIndexChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // movePlayerCheckBox
            // 
            this.movePlayerCheckBox.AutoSize = true;
            this.movePlayerCheckBox.Location = new System.Drawing.Point(300, 82);
            this.movePlayerCheckBox.Name = "movePlayerCheckBox";
            this.movePlayerCheckBox.Size = new System.Drawing.Size(251, 19);
            this.movePlayerCheckBox.TabIndex = 8;
            this.movePlayerCheckBox.Text = "Move player to the double when it appears";
            this.fieldToolTip.SetToolTip(this.movePlayerCheckBox, "When the double appears, the player is moved to its position.");
            this.movePlayerCheckBox.UseVisualStyleBackColor = true;
            this.movePlayerCheckBox.CheckedChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // effectGroup
            // 
            this.effectGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.effectGroup.Controls.Add(this.effectOnAppearCheckBox);
            this.effectGroup.Controls.Add(this.effectOnDisappearCheckBox);
            this.effectGroup.Controls.Add(this.effectSourceComboBoxLabel);
            this.effectGroup.Controls.Add(this.effectSourceComboBox);
            this.effectGroup.Controls.Add(this.skillSlotTextBoxLabel);
            this.effectGroup.Controls.Add(this.skillSlotTextBox);
            this.effectGroup.Controls.Add(this.orientationComboBoxLabel);
            this.effectGroup.Controls.Add(this.orientationComboBox);
            this.effectGroup.Controls.Add(this.heightOffsetTextBoxLabel);
            this.effectGroup.Controls.Add(this.heightOffsetTextBox);
            this.effectGroup.Controls.Add(this.soundEnabledCheckBox);
            this.effectGroup.Controls.Add(this.soundBankLabel);
            this.effectGroup.Controls.Add(this.soundBankComboBox);
            this.effectGroup.Controls.Add(this.soundCueNumericLabel);
            this.effectGroup.Controls.Add(this.soundCueNumeric);
            this.effectGroup.Controls.Add(this.soundDetailsLabel);
            this.effectGroup.Location = new System.Drawing.Point(8, 124);
            this.effectGroup.Name = "effectGroup";
            this.effectGroup.Size = new System.Drawing.Size(606, 192);
            this.effectGroup.TabIndex = 1;
            this.effectGroup.TabStop = false;
            this.effectGroup.Text = "Effect";
            // 
            // effectOnAppearCheckBox
            // 
            this.effectOnAppearCheckBox.AutoSize = true;
            this.effectOnAppearCheckBox.Location = new System.Drawing.Point(12, 26);
            this.effectOnAppearCheckBox.Name = "effectOnAppearCheckBox";
            this.effectOnAppearCheckBox.Size = new System.Drawing.Size(184, 19);
            this.effectOnAppearCheckBox.TabIndex = 0;
            this.effectOnAppearCheckBox.Text = "Play when the double appears";
            this.fieldToolTip.SetToolTip(this.effectOnAppearCheckBox, "Play the effect and sound when the watched bone becomes visible.");
            this.effectOnAppearCheckBox.UseVisualStyleBackColor = true;
            this.effectOnAppearCheckBox.CheckedChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // effectOnDisappearCheckBox
            // 
            this.effectOnDisappearCheckBox.AutoSize = true;
            this.effectOnDisappearCheckBox.Location = new System.Drawing.Point(202, 26);
            this.effectOnDisappearCheckBox.Name = "effectOnDisappearCheckBox";
            this.effectOnDisappearCheckBox.Size = new System.Drawing.Size(199, 19);
            this.effectOnDisappearCheckBox.TabIndex = 1;
            this.effectOnDisappearCheckBox.Text = "Play when the double disappears";
            this.fieldToolTip.SetToolTip(this.effectOnDisappearCheckBox, "Play the effect and sound when the watched bone becomes hidden.");
            this.effectOnDisappearCheckBox.UseVisualStyleBackColor = true;
            this.effectOnDisappearCheckBox.CheckedChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // effectSourceComboBoxLabel
            // 
            this.effectSourceComboBoxLabel.Location = new System.Drawing.Point(12, 54);
            this.effectSourceComboBoxLabel.Name = "effectSourceComboBoxLabel";
            this.effectSourceComboBoxLabel.Size = new System.Drawing.Size(130, 17);
            this.effectSourceComboBoxLabel.TabIndex = 2;
            this.effectSourceComboBoxLabel.Text = "Effect type";
            this.fieldToolTip.SetToolTip(this.effectSourceComboBoxLabel, "Where the effect comes from. Disabled plays no effect and no sound.");
            // 
            // effectSourceComboBox
            // 
            this.effectSourceComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.effectSourceComboBox.DropDownWidth = 430;
            this.effectSourceComboBox.FormattingEnabled = true;
            this.effectSourceComboBox.Items.AddRange(new object[] {
            "-1 - Disabled (no effect or sound)",
            "0 - Player effect",
            "1 - Common skill",
            "2 - Character skill"});
            this.effectSourceComboBox.Location = new System.Drawing.Point(145, 51);
            this.effectSourceComboBox.Name = "effectSourceComboBox";
            this.effectSourceComboBox.Size = new System.Drawing.Size(432, 23);
            this.effectSourceComboBox.TabIndex = 3;
            this.effectSourceComboBox.SelectedIndexChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // skillSlotTextBoxLabel
            // 
            this.skillSlotTextBoxLabel.Location = new System.Drawing.Point(12, 83);
            this.skillSlotTextBoxLabel.Name = "skillSlotTextBoxLabel";
            this.skillSlotTextBoxLabel.Size = new System.Drawing.Size(130, 17);
            this.skillSlotTextBoxLabel.TabIndex = 4;
            this.skillSlotTextBoxLabel.Text = "Effect name";
            this.fieldToolTip.SetToolTip(this.skillSlotTextBoxLabel, "Name of the effect or skill slot to play, e.g. DEFAULT_DOUBLE_EFFECT or EFFECT01." +
        "");
            // 
            // skillSlotTextBox
            // 
            this.skillSlotTextBox.Location = new System.Drawing.Point(145, 80);
            this.skillSlotTextBox.Name = "skillSlotTextBox";
            this.skillSlotTextBox.Size = new System.Drawing.Size(432, 23);
            this.skillSlotTextBox.TabIndex = 5;
            this.skillSlotTextBox.TextChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // orientationComboBoxLabel
            // 
            this.orientationComboBoxLabel.Location = new System.Drawing.Point(12, 112);
            this.orientationComboBoxLabel.Name = "orientationComboBoxLabel";
            this.orientationComboBoxLabel.Size = new System.Drawing.Size(130, 17);
            this.orientationComboBoxLabel.TabIndex = 6;
            this.orientationComboBoxLabel.Text = "Facing";
            this.fieldToolTip.SetToolTip(this.orientationComboBoxLabel, "Skill effects only: aim the effect at the player\'s spine, or use the double\'s own" +
        " direction.");
            // 
            // orientationComboBox
            // 
            this.orientationComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.orientationComboBox.DropDownWidth = 260;
            this.orientationComboBox.FormattingEnabled = true;
            this.orientationComboBox.Items.AddRange(new object[] {
            "-1 - Own direction",
            "0 - Aim at player",
            "1 - Own direction"});
            this.orientationComboBox.Location = new System.Drawing.Point(145, 109);
            this.orientationComboBox.Name = "orientationComboBox";
            this.orientationComboBox.Size = new System.Drawing.Size(177, 23);
            this.orientationComboBox.TabIndex = 7;
            this.orientationComboBox.SelectedIndexChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // heightOffsetTextBoxLabel
            // 
            this.heightOffsetTextBoxLabel.Location = new System.Drawing.Point(339, 115);
            this.heightOffsetTextBoxLabel.Name = "heightOffsetTextBoxLabel";
            this.heightOffsetTextBoxLabel.Size = new System.Drawing.Size(80, 17);
            this.heightOffsetTextBoxLabel.TabIndex = 8;
            this.heightOffsetTextBoxLabel.Text = "Height offset";
            this.fieldToolTip.SetToolTip(this.heightOffsetTextBoxLabel, "Raises (positive) or lowers (negative) the effect from the double\'s position.");
            // 
            // heightOffsetTextBox
            // 
            this.heightOffsetTextBox.Location = new System.Drawing.Point(425, 109);
            this.heightOffsetTextBox.Name = "heightOffsetTextBox";
            this.heightOffsetTextBox.Size = new System.Drawing.Size(152, 23);
            this.heightOffsetTextBox.TabIndex = 9;
            this.heightOffsetTextBox.TextChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // soundEnabledCheckBox
            // 
            this.soundEnabledCheckBox.AutoSize = true;
            this.soundEnabledCheckBox.Location = new System.Drawing.Point(407, 26);
            this.soundEnabledCheckBox.Name = "soundEnabledCheckBox";
            this.soundEnabledCheckBox.Size = new System.Drawing.Size(84, 19);
            this.soundEnabledCheckBox.TabIndex = 10;
            this.soundEnabledCheckBox.Text = "Play sound";
            this.fieldToolTip.SetToolTip(this.soundEnabledCheckBox, "Play a sound with the effect. Needs an effect type other than Disabled.");
            this.soundEnabledCheckBox.UseVisualStyleBackColor = true;
            this.soundEnabledCheckBox.CheckedChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // soundBankLabel
            // 
            this.soundBankLabel.Location = new System.Drawing.Point(12, 140);
            this.soundBankLabel.Name = "soundBankLabel";
            this.soundBankLabel.Size = new System.Drawing.Size(40, 17);
            this.soundBankLabel.TabIndex = 11;
            this.soundBankLabel.Text = "Bank";
            this.fieldToolTip.SetToolTip(this.soundBankLabel, "Sound bank the sound is in.");
            // 
            // soundBankComboBox
            // 
            this.soundBankComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.soundBankComboBox.DropDownWidth = 260;
            this.soundBankComboBox.FormattingEnabled = true;
            this.soundBankComboBox.Items.AddRange(new object[] {
            "0 - common",
            "1 - btlcmn",
            "2 - player_se_spl",
            "6 - pupSE",
            "7 - advSE"});
            this.soundBankComboBox.Location = new System.Drawing.Point(145, 141);
            this.soundBankComboBox.Name = "soundBankComboBox";
            this.soundBankComboBox.Size = new System.Drawing.Size(177, 23);
            this.soundBankComboBox.TabIndex = 12;
            this.soundBankComboBox.SelectedIndexChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // soundCueNumericLabel
            // 
            this.soundCueNumericLabel.Location = new System.Drawing.Point(356, 143);
            this.soundCueNumericLabel.Name = "soundCueNumericLabel";
            this.soundCueNumericLabel.Size = new System.Drawing.Size(63, 17);
            this.soundCueNumericLabel.TabIndex = 13;
            this.soundCueNumericLabel.Text = "Number";
            this.soundCueNumericLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.fieldToolTip.SetToolTip(this.soundCueNumericLabel, "Sound number inside the bank, 0 to 4095.");
            // 
            // soundCueNumeric
            // 
            this.soundCueNumeric.Location = new System.Drawing.Point(425, 143);
            this.soundCueNumeric.Maximum = new decimal(new int[] {
            4095,
            0,
            0,
            0});
            this.soundCueNumeric.Name = "soundCueNumeric";
            this.soundCueNumeric.Size = new System.Drawing.Size(152, 23);
            this.soundCueNumeric.TabIndex = 14;
            this.soundCueNumeric.ValueChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // soundDetailsLabel
            // 
            this.soundDetailsLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.soundDetailsLabel.Location = new System.Drawing.Point(494, 28);
            this.soundDetailsLabel.Name = "soundDetailsLabel";
            this.soundDetailsLabel.Size = new System.Drawing.Size(88, 17);
            this.soundDetailsLabel.TabIndex = 15;
            this.soundDetailsLabel.Text = "Sound disabled";
            // 
            // animationGroup
            // 
            this.animationGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.animationGroup.Controls.Add(this.animationHelpLabel);
            this.animationGroup.Controls.Add(this.animation1CheckBox);
            this.animationGroup.Controls.Add(this.animation1TextBox);
            this.animationGroup.Controls.Add(this.animation2CheckBox);
            this.animationGroup.Controls.Add(this.animation2TextBox);
            this.animationGroup.Controls.Add(this.animation3CheckBox);
            this.animationGroup.Controls.Add(this.animation3TextBox);
            this.animationGroup.Controls.Add(this.animation4CheckBox);
            this.animationGroup.Controls.Add(this.animation4TextBox);
            this.animationGroup.Controls.Add(this.animation5CheckBox);
            this.animationGroup.Controls.Add(this.animation5TextBox);
            this.animationGroup.Location = new System.Drawing.Point(8, 322);
            this.animationGroup.Name = "animationGroup";
            this.animationGroup.Size = new System.Drawing.Size(637, 124);
            this.animationGroup.TabIndex = 2;
            this.animationGroup.TabStop = false;
            this.animationGroup.Text = "Only during these animations";
            // 
            // animationHelpLabel
            // 
            this.animationHelpLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.animationHelpLabel.Location = new System.Drawing.Point(12, 20);
            this.animationHelpLabel.Name = "animationHelpLabel";
            this.animationHelpLabel.Size = new System.Drawing.Size(565, 17);
            this.animationHelpLabel.TabIndex = 0;
            this.animationHelpLabel.Text = "Names without PL_ANM_ (e.g. ATK01). With none ticked, it plays during any animati" +
    "on.";
            // 
            // animation1CheckBox
            // 
            this.animation1CheckBox.AutoSize = true;
            this.animation1CheckBox.Location = new System.Drawing.Point(12, 42);
            this.animation1CheckBox.Name = "animation1CheckBox";
            this.animation1CheckBox.Size = new System.Drawing.Size(32, 19);
            this.animation1CheckBox.TabIndex = 1;
            this.animation1CheckBox.Text = "1";
            this.fieldToolTip.SetToolTip(this.animation1CheckBox, "Tick to use this animation slot.");
            this.animation1CheckBox.UseVisualStyleBackColor = true;
            this.animation1CheckBox.CheckedChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // animation1TextBox
            // 
            this.animation1TextBox.Location = new System.Drawing.Point(52, 40);
            this.animation1TextBox.Name = "animation1TextBox";
            this.animation1TextBox.Size = new System.Drawing.Size(240, 23);
            this.animation1TextBox.TabIndex = 2;
            this.animation1TextBox.TextChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // animation2CheckBox
            // 
            this.animation2CheckBox.AutoSize = true;
            this.animation2CheckBox.Location = new System.Drawing.Point(302, 42);
            this.animation2CheckBox.Name = "animation2CheckBox";
            this.animation2CheckBox.Size = new System.Drawing.Size(32, 19);
            this.animation2CheckBox.TabIndex = 3;
            this.animation2CheckBox.Text = "2";
            this.fieldToolTip.SetToolTip(this.animation2CheckBox, "Tick to use this animation slot.");
            this.animation2CheckBox.UseVisualStyleBackColor = true;
            this.animation2CheckBox.CheckedChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // animation2TextBox
            // 
            this.animation2TextBox.Location = new System.Drawing.Point(342, 40);
            this.animation2TextBox.Name = "animation2TextBox";
            this.animation2TextBox.Size = new System.Drawing.Size(240, 23);
            this.animation2TextBox.TabIndex = 4;
            this.animation2TextBox.TextChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // animation3CheckBox
            // 
            this.animation3CheckBox.AutoSize = true;
            this.animation3CheckBox.Location = new System.Drawing.Point(12, 69);
            this.animation3CheckBox.Name = "animation3CheckBox";
            this.animation3CheckBox.Size = new System.Drawing.Size(32, 19);
            this.animation3CheckBox.TabIndex = 5;
            this.animation3CheckBox.Text = "3";
            this.fieldToolTip.SetToolTip(this.animation3CheckBox, "Tick to use this animation slot.");
            this.animation3CheckBox.UseVisualStyleBackColor = true;
            this.animation3CheckBox.CheckedChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // animation3TextBox
            // 
            this.animation3TextBox.Location = new System.Drawing.Point(52, 67);
            this.animation3TextBox.Name = "animation3TextBox";
            this.animation3TextBox.Size = new System.Drawing.Size(240, 23);
            this.animation3TextBox.TabIndex = 6;
            this.animation3TextBox.TextChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // animation4CheckBox
            // 
            this.animation4CheckBox.AutoSize = true;
            this.animation4CheckBox.Location = new System.Drawing.Point(302, 69);
            this.animation4CheckBox.Name = "animation4CheckBox";
            this.animation4CheckBox.Size = new System.Drawing.Size(32, 19);
            this.animation4CheckBox.TabIndex = 7;
            this.animation4CheckBox.Text = "4";
            this.fieldToolTip.SetToolTip(this.animation4CheckBox, "Tick to use this animation slot.");
            this.animation4CheckBox.UseVisualStyleBackColor = true;
            this.animation4CheckBox.CheckedChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // animation4TextBox
            // 
            this.animation4TextBox.Location = new System.Drawing.Point(342, 67);
            this.animation4TextBox.Name = "animation4TextBox";
            this.animation4TextBox.Size = new System.Drawing.Size(240, 23);
            this.animation4TextBox.TabIndex = 8;
            this.animation4TextBox.TextChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // animation5CheckBox
            // 
            this.animation5CheckBox.AutoSize = true;
            this.animation5CheckBox.Location = new System.Drawing.Point(12, 96);
            this.animation5CheckBox.Name = "animation5CheckBox";
            this.animation5CheckBox.Size = new System.Drawing.Size(32, 19);
            this.animation5CheckBox.TabIndex = 9;
            this.animation5CheckBox.Text = "5";
            this.fieldToolTip.SetToolTip(this.animation5CheckBox, "Tick to use this animation slot.");
            this.animation5CheckBox.UseVisualStyleBackColor = true;
            this.animation5CheckBox.CheckedChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // animation5TextBox
            // 
            this.animation5TextBox.Location = new System.Drawing.Point(52, 94);
            this.animation5TextBox.Name = "animation5TextBox";
            this.animation5TextBox.Size = new System.Drawing.Size(240, 23);
            this.animation5TextBox.TabIndex = 10;
            this.animation5TextBox.TextChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // unusedGroup
            // 
            this.unusedGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.unusedGroup.Controls.Add(this.unknown50TextBoxLabel);
            this.unusedGroup.Controls.Add(this.unknown50TextBox);
            this.unusedGroup.Controls.Add(this.unknown64NumericLabel);
            this.unusedGroup.Controls.Add(this.unknown64Numeric);
            this.unusedGroup.Controls.Add(this.unknown68NumericLabel);
            this.unusedGroup.Controls.Add(this.unknown68Numeric);
            this.unusedGroup.Controls.Add(this.unknown6CNumericLabel);
            this.unusedGroup.Controls.Add(this.unknown6CNumeric);
            this.unusedGroup.Location = new System.Drawing.Point(8, 452);
            this.unusedGroup.Name = "unusedGroup";
            this.unusedGroup.Size = new System.Drawing.Size(637, 56);
            this.unusedGroup.TabIndex = 3;
            this.unusedGroup.TabStop = false;
            this.unusedGroup.Text = "Unused (the game never reads these; saved unchanged)";
            // 
            // unknown50TextBoxLabel
            // 
            this.unknown50TextBoxLabel.Location = new System.Drawing.Point(12, 25);
            this.unknown50TextBoxLabel.Name = "unknown50TextBoxLabel";
            this.unknown50TextBoxLabel.Size = new System.Drawing.Size(55, 17);
            this.unknown50TextBoxLabel.TabIndex = 0;
            this.unknown50TextBoxLabel.Text = "Decimal";
            this.fieldToolTip.SetToolTip(this.unknown50TextBoxLabel, "Copied when the file loads but never used. 1 in every stock entry.");
            // 
            // unknown50TextBox
            // 
            this.unknown50TextBox.Location = new System.Drawing.Point(70, 22);
            this.unknown50TextBox.Name = "unknown50TextBox";
            this.unknown50TextBox.Size = new System.Drawing.Size(80, 23);
            this.unknown50TextBox.TabIndex = 1;
            this.unknown50TextBox.TextChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // unknown64NumericLabel
            // 
            this.unknown64NumericLabel.Location = new System.Drawing.Point(165, 25);
            this.unknown64NumericLabel.Name = "unknown64NumericLabel";
            this.unknown64NumericLabel.Size = new System.Drawing.Size(50, 17);
            this.unknown64NumericLabel.TabIndex = 2;
            this.unknown64NumericLabel.Text = "Value 1";
            this.fieldToolTip.SetToolTip(this.unknown64NumericLabel, "Copied when the file loads but never used. 0 in every stock entry.");
            // 
            // unknown64Numeric
            // 
            this.unknown64Numeric.Location = new System.Drawing.Point(217, 22);
            this.unknown64Numeric.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.unknown64Numeric.Minimum = new decimal(new int[] {
            -2147483648,
            -1,
            -1,
            -2147483648});
            this.unknown64Numeric.Name = "unknown64Numeric";
            this.unknown64Numeric.Size = new System.Drawing.Size(80, 23);
            this.unknown64Numeric.TabIndex = 3;
            this.unknown64Numeric.ValueChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // unknown68NumericLabel
            // 
            this.unknown68NumericLabel.Location = new System.Drawing.Point(305, 25);
            this.unknown68NumericLabel.Name = "unknown68NumericLabel";
            this.unknown68NumericLabel.Size = new System.Drawing.Size(50, 17);
            this.unknown68NumericLabel.TabIndex = 4;
            this.unknown68NumericLabel.Text = "Value 2";
            this.fieldToolTip.SetToolTip(this.unknown68NumericLabel, "Copied when the file loads but never used. 0 in every stock entry.");
            // 
            // unknown68Numeric
            // 
            this.unknown68Numeric.Location = new System.Drawing.Point(357, 22);
            this.unknown68Numeric.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.unknown68Numeric.Minimum = new decimal(new int[] {
            -2147483648,
            -1,
            -1,
            -2147483648});
            this.unknown68Numeric.Name = "unknown68Numeric";
            this.unknown68Numeric.Size = new System.Drawing.Size(80, 23);
            this.unknown68Numeric.TabIndex = 5;
            this.unknown68Numeric.ValueChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // unknown6CNumericLabel
            // 
            this.unknown6CNumericLabel.Location = new System.Drawing.Point(445, 25);
            this.unknown6CNumericLabel.Name = "unknown6CNumericLabel";
            this.unknown6CNumericLabel.Size = new System.Drawing.Size(50, 17);
            this.unknown6CNumericLabel.TabIndex = 6;
            this.unknown6CNumericLabel.Text = "Value 3";
            this.fieldToolTip.SetToolTip(this.unknown6CNumericLabel, "Copied when the file loads but never used. 0 in every stock entry.");
            // 
            // unknown6CNumeric
            // 
            this.unknown6CNumeric.Location = new System.Drawing.Point(497, 22);
            this.unknown6CNumeric.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.unknown6CNumeric.Minimum = new decimal(new int[] {
            -2147483648,
            -1,
            -1,
            -2147483648});
            this.unknown6CNumeric.Name = "unknown6CNumeric";
            this.unknown6CNumeric.Size = new System.Drawing.Size(80, 23);
            this.unknown6CNumeric.TabIndex = 7;
            this.unknown6CNumeric.ValueChanged += new System.EventHandler(this.EntryControl_Changed);
            // 
            // applyPanel
            // 
            this.applyPanel.Controls.Add(this.applyHintLabel);
            this.applyPanel.Controls.Add(this.applyButton);
            this.applyPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.applyPanel.Location = new System.Drawing.Point(0, 534);
            this.applyPanel.Name = "applyPanel";
            this.applyPanel.Size = new System.Drawing.Size(626, 38);
            this.applyPanel.TabIndex = 1;
            // 
            // applyHintLabel
            // 
            this.applyHintLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.applyHintLabel.Location = new System.Drawing.Point(8, 9);
            this.applyHintLabel.Name = "applyHintLabel";
            this.applyHintLabel.Size = new System.Drawing.Size(360, 17);
            this.applyHintLabel.TabIndex = 0;
            this.applyHintLabel.Text = "Edits are kept when you pick another entry or save.";
            // 
            // applyButton
            // 
            this.applyButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.applyButton.Location = new System.Drawing.Point(486, 6);
            this.applyButton.Name = "applyButton";
            this.applyButton.Size = new System.Drawing.Size(104, 27);
            this.applyButton.TabIndex = 1;
            this.applyButton.Text = "Save";
            this.applyButton.UseVisualStyleBackColor = true;
            this.applyButton.Click += new System.EventHandler(this.ApplyButton_Click);
            // 
            // validationErrors
            // 
            this.validationErrors.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.validationErrors.ContainerControl = this;
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "XFBIN files (*.xfbin)|*.xfbin";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Filter = "XFBIN files (*.xfbin)|*.xfbin";
            // 
            // Tool_PlayerDoubleEffectParamEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(930, 620);
            this.Controls.Add(this.mainSplit);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(946, 659);
            this.Name = "Tool_PlayerDoubleEffectParamEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Player Double Effect Editor";
            this.Load += new System.EventHandler(this.Tool_PlayerDoubleEffectParamEditor_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.mainSplit.Panel1.ResumeLayout(false);
            this.mainSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).EndInit();
            this.mainSplit.ResumeLayout(false);
            this.listPanel.ResumeLayout(false);
            this.listButtonsPanel.ResumeLayout(false);
            this.editorPanel.ResumeLayout(false);
            this.doubleGroup.ResumeLayout(false);
            this.doubleGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.characterIdNumeric)).EndInit();
            this.effectGroup.ResumeLayout(false);
            this.effectGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.soundCueNumeric)).EndInit();
            this.animationGroup.ResumeLayout(false);
            this.animationGroup.PerformLayout();
            this.unusedGroup.ResumeLayout(false);
            this.unusedGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.unknown64Numeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unknown68Numeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unknown6CNumeric)).EndInit();
            this.applyPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.validationErrors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsMenuItem;
        private System.Windows.Forms.ToolStripButton sortEntriesButton;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.SplitContainer mainSplit;
        private System.Windows.Forms.Panel listPanel;
        private System.Windows.Forms.Panel editorPanel;
        private System.Windows.Forms.Panel applyPanel;
        private System.Windows.Forms.Label entryCountLabel;
        private System.Windows.Forms.ListBox entriesListBox;
        private System.Windows.Forms.Panel listButtonsPanel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button duplicateButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button copyEntryButton;
        private System.Windows.Forms.Button pasteEntryButton;
        private System.Windows.Forms.GroupBox doubleGroup;
        private System.Windows.Forms.Label characterIdNumericLabel;
        private System.Windows.Forms.NumericUpDown characterIdNumeric;
        private System.Windows.Forms.Label collisionRadiusTextBoxLabel;
        private System.Windows.Forms.TextBox collisionRadiusTextBox;
        private System.Windows.Forms.Label boneNameTextBoxLabel;
        private System.Windows.Forms.TextBox boneNameTextBox;
        private System.Windows.Forms.Label positionSourceComboBoxLabel;
        private System.Windows.Forms.ComboBox positionSourceComboBox;
        private System.Windows.Forms.CheckBox movePlayerCheckBox;
        private System.Windows.Forms.GroupBox effectGroup;
        private System.Windows.Forms.CheckBox effectOnAppearCheckBox;
        private System.Windows.Forms.CheckBox effectOnDisappearCheckBox;
        private System.Windows.Forms.Label effectSourceComboBoxLabel;
        private System.Windows.Forms.ComboBox effectSourceComboBox;
        private System.Windows.Forms.Label skillSlotTextBoxLabel;
        private System.Windows.Forms.TextBox skillSlotTextBox;
        private System.Windows.Forms.Label orientationComboBoxLabel;
        private System.Windows.Forms.ComboBox orientationComboBox;
        private System.Windows.Forms.Label heightOffsetTextBoxLabel;
        private System.Windows.Forms.TextBox heightOffsetTextBox;
        private System.Windows.Forms.CheckBox soundEnabledCheckBox;
        private System.Windows.Forms.Label soundBankLabel;
        private System.Windows.Forms.ComboBox soundBankComboBox;
        private System.Windows.Forms.Label soundCueNumericLabel;
        private System.Windows.Forms.NumericUpDown soundCueNumeric;
        private System.Windows.Forms.Label soundDetailsLabel;
        private System.Windows.Forms.GroupBox animationGroup;
        private System.Windows.Forms.Label animationHelpLabel;
        private System.Windows.Forms.CheckBox animation1CheckBox;
        private System.Windows.Forms.TextBox animation1TextBox;
        private System.Windows.Forms.CheckBox animation2CheckBox;
        private System.Windows.Forms.TextBox animation2TextBox;
        private System.Windows.Forms.CheckBox animation3CheckBox;
        private System.Windows.Forms.TextBox animation3TextBox;
        private System.Windows.Forms.CheckBox animation4CheckBox;
        private System.Windows.Forms.TextBox animation4TextBox;
        private System.Windows.Forms.CheckBox animation5CheckBox;
        private System.Windows.Forms.TextBox animation5TextBox;
        private System.Windows.Forms.GroupBox unusedGroup;
        private System.Windows.Forms.Label unknown50TextBoxLabel;
        private System.Windows.Forms.TextBox unknown50TextBox;
        private System.Windows.Forms.Label unknown64NumericLabel;
        private System.Windows.Forms.NumericUpDown unknown64Numeric;
        private System.Windows.Forms.Label unknown68NumericLabel;
        private System.Windows.Forms.NumericUpDown unknown68Numeric;
        private System.Windows.Forms.Label unknown6CNumericLabel;
        private System.Windows.Forms.NumericUpDown unknown6CNumeric;
        private System.Windows.Forms.Label applyHintLabel;
        private System.Windows.Forms.Button applyButton;
        private System.Windows.Forms.ToolTip fieldToolTip;
        private System.Windows.Forms.ErrorProvider validationErrors;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
