namespace NSUNS4_Character_Manager
{
    partial class Tool_PairSpSkillCombinationParamEditor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.entryList = new System.Windows.Forms.ListBox();
            this.countLabel = new System.Windows.Forms.Label();
            this.searchPanel = new System.Windows.Forms.Panel();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.findButton = new System.Windows.Forms.Button();
            this.listButtonsPanel = new System.Windows.Forms.Panel();
            this.addButton = new System.Windows.Forms.Button();
            this.duplicateButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.upButton = new System.Windows.Forms.Button();
            this.downButton = new System.Windows.Forms.Button();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.membersGroup = new System.Windows.Forms.GroupBox();
            this.ultimateGroup = new System.Windows.Forms.GroupBox();
            this.unusedGroup = new System.Windows.Forms.GroupBox();
            this.applyPanel = new System.Windows.Forms.Panel();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.ultimateLabel = new System.Windows.Forms.Label();
            this.ultimateNumber = new System.Windows.Forms.NumericUpDown();
            this.requirementLabel = new System.Windows.Forms.Label();
            this.teamSizeLabel = new System.Windows.Forms.Label();
            this.teamSizeCombo = new System.Windows.Forms.ComboBox();
            this.sharedAnimCheck = new System.Windows.Forms.CheckBox();
            this.supportAnimCheck = new System.Windows.Forms.CheckBox();
            this.memberList = new System.Windows.Forms.ListBox();
            this.memberEditPanel = new System.Windows.Forms.Panel();
            this.memberCombo = new System.Windows.Forms.ComboBox();
            this.addMemberButton = new System.Windows.Forms.Button();
            this.removeMemberButton = new System.Windows.Forms.Button();
            this.memberHelpLabel = new System.Windows.Forms.Label();
            this.unused1Label = new System.Windows.Forms.Label();
            this.unused1Box = new System.Windows.Forms.NumericUpDown();
            this.unused2Label = new System.Windows.Forms.Label();
            this.unused2Box = new System.Windows.Forms.NumericUpDown();
            this.applyHintLabel = new System.Windows.Forms.Label();
            this.saveEntryButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.searchPanel.SuspendLayout();
            this.listButtonsPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.membersGroup.SuspendLayout();
            this.ultimateGroup.SuspendLayout();
            this.unusedGroup.SuspendLayout();
            this.applyPanel.SuspendLayout();
            this.memberEditPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ultimateNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused1Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused2Box)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(900, 24);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenuItem});
            // 
            // fileMenuItem
            // 
            this.fileMenuItem.Text = "&File";
            this.fileMenuItem.Name = "fileMenuItem";
            this.fileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openMenuItem,
            this.saveMenuItem,
            this.saveAsMenuItem,
            this.closeMenuItem});
            // 
            // openMenuItem
            // 
            this.openMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openMenuItem.Text = "&Open...";
            this.openMenuItem.Name = "openMenuItem";
            this.openMenuItem.Click += new System.EventHandler(this.openMenuItem_Click);
            // 
            // saveMenuItem
            // 
            this.saveMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveMenuItem.Text = "&Save";
            this.saveMenuItem.Name = "saveMenuItem";
            this.saveMenuItem.Click += new System.EventHandler(this.saveMenuItem_Click);
            // 
            // saveAsMenuItem
            // 
            this.saveAsMenuItem.Text = "Save &As...";
            this.saveAsMenuItem.Name = "saveAsMenuItem";
            this.saveAsMenuItem.Click += new System.EventHandler(this.saveAsMenuItem_Click);
            // 
            // closeMenuItem
            // 
            this.closeMenuItem.Text = "&Close file";
            this.closeMenuItem.Name = "closeMenuItem";
            this.closeMenuItem.Click += new System.EventHandler(this.closeMenuItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 498);
            this.statusStrip1.Size = new System.Drawing.Size(900, 22);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            // 
            // statusLabel
            // 
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open pairSpSkillCombinationParam.xfbin to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Name = "statusLabel";
            // 
            // leftPanel
            // 
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Padding = new System.Windows.Forms.Padding(8, 6, 4, 6);
            this.leftPanel.Size = new System.Drawing.Size(290, 474);
            this.leftPanel.Name = "leftPanel";
            // 
            // entryList
            // 
            this.entryList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entryList.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.entryList.FormattingEnabled = true;
            this.entryList.IntegralHeight = false;
            this.entryList.ItemHeight = 17;
            this.entryList.Name = "entryList";
            this.entryList.SelectedIndexChanged += new System.EventHandler(this.entryList_SelectedIndexChanged);
            this.leftPanel.Controls.Add(this.entryList);
            // 
            // countLabel
            // 
            this.countLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.countLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.countLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.countLabel.Size = new System.Drawing.Size(278, 22);
            this.countLabel.Text = "No file open";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.countLabel.Name = "countLabel";
            this.leftPanel.Controls.Add(this.countLabel);
            // 
            // searchPanel
            // 
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.searchPanel.Size = new System.Drawing.Size(278, 30);
            this.searchPanel.Name = "searchPanel";
            this.leftPanel.Controls.Add(this.searchPanel);
            // 
            // searchBox
            // 
            this.searchBox.Location = new System.Drawing.Point(0, 4);
            this.searchBox.Size = new System.Drawing.Size(220, 23);
            this.searchBox.Name = "searchBox";
            this.searchBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchBox_KeyDown);
            this.searchPanel.Controls.Add(this.searchBox);
            // 
            // findButton
            // 
            this.findButton.Location = new System.Drawing.Point(224, 3);
            this.findButton.Size = new System.Drawing.Size(54, 25);
            this.findButton.Text = "Find";
            this.findButton.UseVisualStyleBackColor = true;
            this.findButton.Name = "findButton";
            this.findButton.Click += new System.EventHandler(this.findButton_Click);
            this.searchPanel.Controls.Add(this.findButton);
            // 
            // listButtonsPanel
            // 
            this.listButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listButtonsPanel.Size = new System.Drawing.Size(278, 68);
            this.listButtonsPanel.Name = "listButtonsPanel";
            this.leftPanel.Controls.Add(this.listButtonsPanel);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(0, 4);
            this.addButton.Size = new System.Drawing.Size(90, 28);
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Name = "addButton";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            this.listButtonsPanel.Controls.Add(this.addButton);
            // 
            // duplicateButton
            // 
            this.duplicateButton.Location = new System.Drawing.Point(94, 4);
            this.duplicateButton.Size = new System.Drawing.Size(90, 28);
            this.duplicateButton.Text = "Duplicate";
            this.duplicateButton.UseVisualStyleBackColor = true;
            this.duplicateButton.Name = "duplicateButton";
            this.duplicateButton.Click += new System.EventHandler(this.duplicateButton_Click);
            this.listButtonsPanel.Controls.Add(this.duplicateButton);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(188, 4);
            this.deleteButton.Size = new System.Drawing.Size(90, 28);
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            this.listButtonsPanel.Controls.Add(this.deleteButton);
            // 
            // upButton
            // 
            this.upButton.Location = new System.Drawing.Point(0, 36);
            this.upButton.Size = new System.Drawing.Size(137, 28);
            this.upButton.Text = "Move up";
            this.upButton.UseVisualStyleBackColor = true;
            this.upButton.Name = "upButton";
            this.upButton.Click += new System.EventHandler(this.upButton_Click);
            this.listButtonsPanel.Controls.Add(this.upButton);
            // 
            // downButton
            // 
            this.downButton.Location = new System.Drawing.Point(141, 36);
            this.downButton.Size = new System.Drawing.Size(137, 28);
            this.downButton.Text = "Move down";
            this.downButton.UseVisualStyleBackColor = true;
            this.downButton.Name = "downButton";
            this.downButton.Click += new System.EventHandler(this.downButton_Click);
            this.listButtonsPanel.Controls.Add(this.downButton);
            // 
            // rightPanel
            // 
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Padding = new System.Windows.Forms.Padding(4, 6, 8, 4);
            this.rightPanel.Name = "rightPanel";
            // 
            // membersGroup
            // 
            this.membersGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.membersGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.membersGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.membersGroup.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this.membersGroup.Text = "Characters that can use it (up to 20)";
            this.membersGroup.Name = "membersGroup";
            this.rightPanel.Controls.Add(this.membersGroup);
            // 
            // ultimateGroup
            // 
            this.ultimateGroup.Dock = System.Windows.Forms.DockStyle.Top;
            this.ultimateGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.ultimateGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.ultimateGroup.Size = new System.Drawing.Size(598, 184);
            this.ultimateGroup.Text = "Team ultimate";
            this.ultimateGroup.Name = "ultimateGroup";
            this.rightPanel.Controls.Add(this.ultimateGroup);
            // 
            // unusedGroup
            // 
            this.unusedGroup.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.unusedGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.unusedGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.unusedGroup.Size = new System.Drawing.Size(598, 56);
            this.unusedGroup.Text = "Unused (the game never reads these; saved unchanged)";
            this.unusedGroup.Name = "unusedGroup";
            this.rightPanel.Controls.Add(this.unusedGroup);
            // 
            // applyPanel
            // 
            this.applyPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.applyPanel.Size = new System.Drawing.Size(598, 38);
            this.applyPanel.Name = "applyPanel";
            this.rightPanel.Controls.Add(this.applyPanel);
            // 
            // nameLabel
            // 
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nameLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.nameLabel.Location = new System.Drawing.Point(12, 27);
            this.nameLabel.Size = new System.Drawing.Size(130, 17);
            this.nameLabel.Text = "Name message ID";
            this.nameLabel.Name = "nameLabel";
            this.ultimateGroup.Controls.Add(this.nameLabel);
            // 
            // nameBox
            // 
            this.nameBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nameBox.Location = new System.Drawing.Point(146, 24);
            this.nameBox.MaxLength = 63;
            this.nameBox.Size = new System.Drawing.Size(170, 23);
            this.nameBox.Name = "nameBox";
            this.ultimateGroup.Controls.Add(this.nameBox);
            // 
            // ultimateLabel
            // 
            this.ultimateLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ultimateLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ultimateLabel.Location = new System.Drawing.Point(12, 57);
            this.ultimateLabel.Size = new System.Drawing.Size(130, 17);
            this.ultimateLabel.Text = "Ultimate";
            this.ultimateLabel.Name = "ultimateLabel";
            this.ultimateGroup.Controls.Add(this.ultimateLabel);
            // 
            // ultimateNumber
            // 
            this.ultimateNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ultimateNumber.Location = new System.Drawing.Point(146, 54);
            this.ultimateNumber.Maximum = new decimal(new int[] { 46, 0, 0, 0 });
            this.ultimateNumber.Size = new System.Drawing.Size(70, 23);
            this.ultimateNumber.Name = "ultimateNumber";
            this.ultimateNumber.ValueChanged += new System.EventHandler(this.ultimateNumber_ValueChanged);
            this.ultimateGroup.Controls.Add(this.ultimateNumber);
            // 
            // requirementLabel
            // 
            this.requirementLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.requirementLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.requirementLabel.Location = new System.Drawing.Point(222, 57);
            this.requirementLabel.Size = new System.Drawing.Size(360, 17);
            this.requirementLabel.Text = "";
            this.requirementLabel.Name = "requirementLabel";
            this.ultimateGroup.Controls.Add(this.requirementLabel);
            // 
            // teamSizeLabel
            // 
            this.teamSizeLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.teamSizeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.teamSizeLabel.Location = new System.Drawing.Point(12, 87);
            this.teamSizeLabel.Size = new System.Drawing.Size(130, 17);
            this.teamSizeLabel.Text = "Team size";
            this.teamSizeLabel.Name = "teamSizeLabel";
            this.ultimateGroup.Controls.Add(this.teamSizeLabel);
            // 
            // teamSizeCombo
            // 
            this.teamSizeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.teamSizeCombo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.teamSizeCombo.FormattingEnabled = true;
            this.teamSizeCombo.Location = new System.Drawing.Point(146, 84);
            this.teamSizeCombo.Size = new System.Drawing.Size(170, 23);
            this.teamSizeCombo.Name = "teamSizeCombo";
            this.ultimateGroup.Controls.Add(this.teamSizeCombo);
            this.teamSizeCombo.Items.AddRange(new object[] {
            "2 - Two characters",
            "3 - Three characters"});
            // 
            // sharedAnimCheck
            // 
            this.sharedAnimCheck.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.sharedAnimCheck.ForeColor = System.Drawing.SystemColors.ControlText;
            this.sharedAnimCheck.Location = new System.Drawing.Point(14, 118);
            this.sharedAnimCheck.Size = new System.Drawing.Size(300, 22);
            this.sharedAnimCheck.Text = "Use the shared animation file";
            this.sharedAnimCheck.UseVisualStyleBackColor = true;
            this.sharedAnimCheck.Name = "sharedAnimCheck";
            this.ultimateGroup.Controls.Add(this.sharedAnimCheck);
            // 
            // supportAnimCheck
            // 
            this.supportAnimCheck.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.supportAnimCheck.ForeColor = System.Drawing.SystemColors.ControlText;
            this.supportAnimCheck.Location = new System.Drawing.Point(14, 146);
            this.supportAnimCheck.Size = new System.Drawing.Size(300, 22);
            this.supportAnimCheck.Text = "Support members animate";
            this.supportAnimCheck.UseVisualStyleBackColor = true;
            this.supportAnimCheck.Name = "supportAnimCheck";
            this.ultimateGroup.Controls.Add(this.supportAnimCheck);
            // 
            // memberList
            // 
            this.memberList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memberList.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.memberList.ForeColor = System.Drawing.SystemColors.ControlText;
            this.memberList.FormattingEnabled = true;
            this.memberList.IntegralHeight = false;
            this.memberList.ItemHeight = 17;
            this.memberList.Name = "memberList";
            this.membersGroup.Controls.Add(this.memberList);
            // 
            // memberEditPanel
            // 
            this.memberEditPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.memberEditPanel.Size = new System.Drawing.Size(250, 150);
            this.memberEditPanel.Name = "memberEditPanel";
            this.membersGroup.Controls.Add(this.memberEditPanel);
            // 
            // memberCombo
            // 
            this.memberCombo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.memberCombo.FormattingEnabled = true;
            this.memberCombo.Location = new System.Drawing.Point(10, 2);
            this.memberCombo.Size = new System.Drawing.Size(236, 23);
            this.memberCombo.DropDownWidth = 236;
            this.memberCombo.Name = "memberCombo";
            this.memberEditPanel.Controls.Add(this.memberCombo);
            // 
            // addMemberButton
            // 
            this.addMemberButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.addMemberButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.addMemberButton.Location = new System.Drawing.Point(10, 32);
            this.addMemberButton.Size = new System.Drawing.Size(116, 28);
            this.addMemberButton.Text = "Add character";
            this.addMemberButton.UseVisualStyleBackColor = true;
            this.addMemberButton.Name = "addMemberButton";
            this.addMemberButton.Click += new System.EventHandler(this.addMemberButton_Click);
            this.memberEditPanel.Controls.Add(this.addMemberButton);
            // 
            // removeMemberButton
            // 
            this.removeMemberButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.removeMemberButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.removeMemberButton.Location = new System.Drawing.Point(130, 32);
            this.removeMemberButton.Size = new System.Drawing.Size(116, 28);
            this.removeMemberButton.Text = "Remove";
            this.removeMemberButton.UseVisualStyleBackColor = true;
            this.removeMemberButton.Name = "removeMemberButton";
            this.removeMemberButton.Click += new System.EventHandler(this.removeMemberButton_Click);
            this.memberEditPanel.Controls.Add(this.removeMemberButton);
            // 
            // memberHelpLabel
            // 
            this.memberHelpLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.memberHelpLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.memberHelpLabel.Location = new System.Drawing.Point(10, 68);
            this.memberHelpLabel.Size = new System.Drawing.Size(236, 80);
            this.memberHelpLabel.Text = "Names come from characode.bin.xfbin. A team matches when every member is in this list and the team size is right.";
            this.memberHelpLabel.Name = "memberHelpLabel";
            this.memberEditPanel.Controls.Add(this.memberHelpLabel);
            // 
            // unused1Label
            // 
            this.unused1Label.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.unused1Label.ForeColor = System.Drawing.SystemColors.ControlText;
            this.unused1Label.Location = new System.Drawing.Point(12, 25);
            this.unused1Label.Size = new System.Drawing.Size(60, 17);
            this.unused1Label.Text = "Value 1";
            this.unused1Label.Name = "unused1Label";
            this.unusedGroup.Controls.Add(this.unused1Label);
            // 
            // unused1Box
            // 
            this.unused1Box.DecimalPlaces = 3;
            this.unused1Box.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.unused1Box.Location = new System.Drawing.Point(74, 22);
            this.unused1Box.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.unused1Box.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.unused1Box.Size = new System.Drawing.Size(100, 23);
            this.unused1Box.Name = "unused1Box";
            this.unusedGroup.Controls.Add(this.unused1Box);
            // 
            // unused2Label
            // 
            this.unused2Label.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.unused2Label.ForeColor = System.Drawing.SystemColors.ControlText;
            this.unused2Label.Location = new System.Drawing.Point(194, 25);
            this.unused2Label.Size = new System.Drawing.Size(60, 17);
            this.unused2Label.Text = "Value 2";
            this.unused2Label.Name = "unused2Label";
            this.unusedGroup.Controls.Add(this.unused2Label);
            // 
            // unused2Box
            // 
            this.unused2Box.DecimalPlaces = 3;
            this.unused2Box.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.unused2Box.Location = new System.Drawing.Point(256, 22);
            this.unused2Box.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.unused2Box.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.unused2Box.Size = new System.Drawing.Size(100, 23);
            this.unused2Box.Name = "unused2Box";
            this.unusedGroup.Controls.Add(this.unused2Box);
            // 
            // applyHintLabel
            // 
            this.applyHintLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.applyHintLabel.Location = new System.Drawing.Point(2, 11);
            this.applyHintLabel.Size = new System.Drawing.Size(420, 17);
            this.applyHintLabel.Text = "Save entry keeps your edits. Save the file to write them.";
            this.applyHintLabel.Name = "applyHintLabel";
            this.applyPanel.Controls.Add(this.applyHintLabel);
            // 
            // saveEntryButton
            // 
            this.saveEntryButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.saveEntryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.saveEntryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveEntryButton.ForeColor = System.Drawing.Color.White;
            this.saveEntryButton.Location = new System.Drawing.Point(466, 5);
            this.saveEntryButton.Size = new System.Drawing.Size(130, 28);
            this.saveEntryButton.Text = "Save entry";
            this.saveEntryButton.Name = "saveEntryButton";
            this.saveEntryButton.Click += new System.EventHandler(this.saveEntryButton_Click);
            this.applyPanel.Controls.Add(this.saveEntryButton);
            this.toolTip1.SetToolTip(this.searchBox, "Type part of a name message ID or ultimate code and press Enter.");
            this.toolTip1.SetToolTip(this.addButton, "Add a new entry copied from the fields on the right.");
            this.toolTip1.SetToolTip(this.duplicateButton, "Add a copy of the selected entry at the end.");
            this.toolTip1.SetToolTip(this.deleteButton, "Remove the selected entry.");
            this.toolTip1.SetToolTip(this.upButton, "Move the selected entry up. The game refers to entries by position, so this changes which entry a saved team uses.");
            this.toolTip1.SetToolTip(this.downButton, "Move the selected entry down. The game refers to entries by position, so this changes which entry a saved team uses.");
            this.toolTip1.SetToolTip(this.membersGroup, "Every team member must be one of these characters. Order does not matter.");
            this.toolTip1.SetToolTip(this.nameLabel, "Message ID of the team ultimate name, shown in the pause menu move list (e.g. c_union_000).");
            this.toolTip1.SetToolTip(this.ultimateLabel, "Which of the game's 47 built-in team ultimates this entry plays. The list is fixed in the game: the name is the file prefix of its animations and sounds (e.g. 2nrt3sskprm_load, 2nrt3ssk_spl1.xfbin).");
            this.toolTip1.SetToolTip(this.requirementLabel, "The ultimate's file prefix, and the DLC and game version the game requires before it offers it. Fixed in the game, not in this file.");
            this.toolTip1.SetToolTip(this.teamSizeLabel, "How many characters the team must have. The game only matches teams with exactly this many members.");
            this.toolTip1.SetToolTip(this.sharedAnimCheck, "On: every member's ultimate animations come from data/spc/<ultimate>_spl1.xfbin, and each member gets its own animation slot. Off: each member uses the ultimate animations from its own files.");
            this.toolTip1.SetToolTip(this.supportAnimCheck, "Only works with the shared animation file. On: the other team members play their own animations during the ultimate (hidden if the file has none for them), and the alternate animation names are used.");
            this.toolTip1.SetToolTip(this.memberCombo, "Pick a character, or type its characode ID number.");
            this.toolTip1.SetToolTip(this.addMemberButton, "Add this character to the list (up to 20).");
            this.toolTip1.SetToolTip(this.removeMemberButton, "Remove the selected character from the list.");
            this.toolTip1.SetToolTip(this.unused1Label, "Decimal at +0x0C. The game copies it when loading but never reads it (30 in every stock entry).");
            this.toolTip1.SetToolTip(this.unused2Label, "Decimal at +0x10. The game copies it when loading but never reads it (30 in every stock entry).");
            this.toolTip1.SetToolTip(this.saveEntryButton, "Keep the edits to this entry. Save the file to write them.");
            // 
            // Tool_PairSpSkillCombinationParamEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 520);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(916, 559);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pair Ultimate Combination Editor (pairSpSkillCombinationParam.xfbin)";
            this.Load += new System.EventHandler(this.Tool_PairSpSkillCombinationParamEditor_Load);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Tool_PairSpSkillCombinationParamEditor";
            ((System.ComponentModel.ISupportInitialize)(this.ultimateNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused1Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused2Box)).EndInit();
            this.memberEditPanel.ResumeLayout(false);
            this.applyPanel.ResumeLayout(false);
            this.unusedGroup.ResumeLayout(false);
            this.ultimateGroup.ResumeLayout(false);
            this.membersGroup.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.listButtonsPanel.ResumeLayout(false);
            this.searchPanel.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.ListBox entryList;
        private System.Windows.Forms.Label countLabel;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.Button findButton;
        private System.Windows.Forms.Panel listButtonsPanel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button duplicateButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button upButton;
        private System.Windows.Forms.Button downButton;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.GroupBox membersGroup;
        private System.Windows.Forms.GroupBox ultimateGroup;
        private System.Windows.Forms.GroupBox unusedGroup;
        private System.Windows.Forms.Panel applyPanel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.Label ultimateLabel;
        private System.Windows.Forms.NumericUpDown ultimateNumber;
        private System.Windows.Forms.Label requirementLabel;
        private System.Windows.Forms.Label teamSizeLabel;
        private System.Windows.Forms.ComboBox teamSizeCombo;
        private System.Windows.Forms.CheckBox sharedAnimCheck;
        private System.Windows.Forms.CheckBox supportAnimCheck;
        private System.Windows.Forms.ListBox memberList;
        private System.Windows.Forms.Panel memberEditPanel;
        private System.Windows.Forms.ComboBox memberCombo;
        private System.Windows.Forms.Button addMemberButton;
        private System.Windows.Forms.Button removeMemberButton;
        private System.Windows.Forms.Label memberHelpLabel;
        private System.Windows.Forms.Label unused1Label;
        private System.Windows.Forms.NumericUpDown unused1Box;
        private System.Windows.Forms.Label unused2Label;
        private System.Windows.Forms.NumericUpDown unused2Box;
        private System.Windows.Forms.Label applyHintLabel;
        private System.Windows.Forms.Button saveEntryButton;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
