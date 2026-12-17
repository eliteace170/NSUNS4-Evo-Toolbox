namespace NSUNS4_Character_Manager
{
    partial class Tool_MeDecalParamEditor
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
            this.listButtonsPanel = new System.Windows.Forms.Panel();
            this.addButton = new System.Windows.Forms.Button();
            this.duplicateButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.entryGroup = new System.Windows.Forms.GroupBox();
            this.idLabel = new System.Windows.Forms.Label();
            this.idBox = new System.Windows.Forms.NumericUpDown();
            this.fileLabel = new System.Windows.Forms.Label();
            this.fileBox = new System.Windows.Forms.TextBox();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.offsetLabel = new System.Windows.Forms.Label();
            this.offsetXLabel = new System.Windows.Forms.Label();
            this.offsetXBox = new System.Windows.Forms.NumericUpDown();
            this.offsetYLabel = new System.Windows.Forms.Label();
            this.offsetYBox = new System.Windows.Forms.NumericUpDown();
            this.offsetZLabel = new System.Windows.Forms.Label();
            this.offsetZBox = new System.Windows.Forms.NumericUpDown();
            this.widthLabel = new System.Windows.Forms.Label();
            this.widthBox = new System.Windows.Forms.NumericUpDown();
            this.heightLabel = new System.Windows.Forms.Label();
            this.heightBox = new System.Windows.Forms.NumericUpDown();
            this.rotationLabel = new System.Windows.Forms.Label();
            this.rotationBox = new System.Windows.Forms.NumericUpDown();
            this.applyPanel = new System.Windows.Forms.Panel();
            this.applyHintLabel = new System.Windows.Forms.Label();
            this.saveEntryButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.listButtonsPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.entryGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.idBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.offsetXBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.offsetYBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.offsetZBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.widthBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rotationBox)).BeginInit();
            this.applyPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(700, 24);
            this.menuStrip1.TabIndex = 3;
            // 
            // fileMenuItem
            // 
            this.fileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openMenuItem,
            this.saveMenuItem,
            this.saveAsMenuItem,
            this.closeMenuItem});
            this.fileMenuItem.Name = "fileMenuItem";
            this.fileMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileMenuItem.Text = "&File";
            // 
            // openMenuItem
            // 
            this.openMenuItem.Name = "openMenuItem";
            this.openMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openMenuItem.Size = new System.Drawing.Size(155, 22);
            this.openMenuItem.Text = "&Open...";
            this.openMenuItem.Click += new System.EventHandler(this.openMenuItem_Click);
            // 
            // saveMenuItem
            // 
            this.saveMenuItem.Name = "saveMenuItem";
            this.saveMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveMenuItem.Size = new System.Drawing.Size(155, 22);
            this.saveMenuItem.Text = "&Save";
            this.saveMenuItem.Click += new System.EventHandler(this.saveMenuItem_Click);
            // 
            // saveAsMenuItem
            // 
            this.saveAsMenuItem.Name = "saveAsMenuItem";
            this.saveAsMenuItem.Size = new System.Drawing.Size(155, 22);
            this.saveAsMenuItem.Text = "Save &As...";
            this.saveAsMenuItem.Click += new System.EventHandler(this.saveAsMenuItem_Click);
            // 
            // closeMenuItem
            // 
            this.closeMenuItem.Name = "closeMenuItem";
            this.closeMenuItem.Size = new System.Drawing.Size(155, 22);
            this.closeMenuItem.Text = "&Close file";
            this.closeMenuItem.Click += new System.EventHandler(this.closeMenuItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 358);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(700, 22);
            this.statusStrip1.TabIndex = 2;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(685, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open meDecalParam.bin.xfbin to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // leftPanel
            // 
            this.leftPanel.Controls.Add(this.entryList);
            this.leftPanel.Controls.Add(this.countLabel);
            this.leftPanel.Controls.Add(this.listButtonsPanel);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Location = new System.Drawing.Point(0, 24);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Padding = new System.Windows.Forms.Padding(8, 6, 4, 6);
            this.leftPanel.Size = new System.Drawing.Size(250, 334);
            this.leftPanel.TabIndex = 1;
            // 
            // entryList
            // 
            this.entryList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entryList.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.entryList.FormattingEnabled = true;
            this.entryList.IntegralHeight = false;
            this.entryList.ItemHeight = 17;
            this.entryList.Location = new System.Drawing.Point(8, 28);
            this.entryList.Name = "entryList";
            this.entryList.Size = new System.Drawing.Size(238, 264);
            this.entryList.TabIndex = 0;
            this.entryList.SelectedIndexChanged += new System.EventHandler(this.entryList_SelectedIndexChanged);
            // 
            // countLabel
            // 
            this.countLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.countLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.countLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.countLabel.Location = new System.Drawing.Point(8, 6);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(238, 22);
            this.countLabel.TabIndex = 1;
            this.countLabel.Text = "No file open";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // listButtonsPanel
            // 
            this.listButtonsPanel.Controls.Add(this.addButton);
            this.listButtonsPanel.Controls.Add(this.duplicateButton);
            this.listButtonsPanel.Controls.Add(this.deleteButton);
            this.listButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listButtonsPanel.Location = new System.Drawing.Point(8, 292);
            this.listButtonsPanel.Name = "listButtonsPanel";
            this.listButtonsPanel.Size = new System.Drawing.Size(238, 36);
            this.listButtonsPanel.TabIndex = 2;
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(0, 4);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(76, 28);
            this.addButton.TabIndex = 0;
            this.addButton.Text = "Add";
            this.toolTip1.SetToolTip(this.addButton, "Add a new decal with the next free ID, copied from the selected one.");
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // duplicateButton
            // 
            this.duplicateButton.Location = new System.Drawing.Point(80, 4);
            this.duplicateButton.Name = "duplicateButton";
            this.duplicateButton.Size = new System.Drawing.Size(76, 28);
            this.duplicateButton.TabIndex = 1;
            this.duplicateButton.Text = "Duplicate";
            this.toolTip1.SetToolTip(this.duplicateButton, "Add a copy of the selected decal. Change its ID before saving.");
            this.duplicateButton.UseVisualStyleBackColor = true;
            this.duplicateButton.Click += new System.EventHandler(this.duplicateButton_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(160, 4);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(76, 28);
            this.deleteButton.TabIndex = 2;
            this.deleteButton.Text = "Delete";
            this.toolTip1.SetToolTip(this.deleteButton, "Remove the selected decal. Animations that use its ID then show nothing.");
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // rightPanel
            // 
            this.rightPanel.Controls.Add(this.entryGroup);
            this.rightPanel.Controls.Add(this.applyPanel);
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Location = new System.Drawing.Point(250, 24);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.Padding = new System.Windows.Forms.Padding(4, 6, 8, 4);
            this.rightPanel.Size = new System.Drawing.Size(450, 334);
            this.rightPanel.TabIndex = 0;
            // 
            // entryGroup
            // 
            this.entryGroup.Controls.Add(this.idLabel);
            this.entryGroup.Controls.Add(this.idBox);
            this.entryGroup.Controls.Add(this.fileLabel);
            this.entryGroup.Controls.Add(this.fileBox);
            this.entryGroup.Controls.Add(this.nameLabel);
            this.entryGroup.Controls.Add(this.nameBox);
            this.entryGroup.Controls.Add(this.offsetLabel);
            this.entryGroup.Controls.Add(this.offsetXLabel);
            this.entryGroup.Controls.Add(this.offsetXBox);
            this.entryGroup.Controls.Add(this.offsetYLabel);
            this.entryGroup.Controls.Add(this.offsetYBox);
            this.entryGroup.Controls.Add(this.offsetZLabel);
            this.entryGroup.Controls.Add(this.offsetZBox);
            this.entryGroup.Controls.Add(this.widthLabel);
            this.entryGroup.Controls.Add(this.widthBox);
            this.entryGroup.Controls.Add(this.heightLabel);
            this.entryGroup.Controls.Add(this.heightBox);
            this.entryGroup.Controls.Add(this.rotationLabel);
            this.entryGroup.Controls.Add(this.rotationBox);
            this.entryGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entryGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.entryGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.entryGroup.Location = new System.Drawing.Point(4, 6);
            this.entryGroup.Name = "entryGroup";
            this.entryGroup.Size = new System.Drawing.Size(438, 286);
            this.entryGroup.TabIndex = 0;
            this.entryGroup.TabStop = false;
            this.entryGroup.Text = "Decal";
            // 
            // idLabel
            // 
            this.idLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.idLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.idLabel.Location = new System.Drawing.Point(12, 29);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(110, 17);
            this.idLabel.TabIndex = 0;
            this.idLabel.Text = "Decal ID";
            this.toolTip1.SetToolTip(this.idLabel, "The number animations use to place this decal. Each ID should be used once.");
            // 
            // idBox
            // 
            this.idBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.idBox.Location = new System.Drawing.Point(126, 26);
            this.idBox.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.idBox.Name = "idBox";
            this.idBox.Size = new System.Drawing.Size(90, 23);
            this.idBox.TabIndex = 1;
            // 
            // fileLabel
            // 
            this.fileLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.fileLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.fileLabel.Location = new System.Drawing.Point(12, 63);
            this.fileLabel.Name = "fileLabel";
            this.fileLabel.Size = new System.Drawing.Size(110, 17);
            this.fileLabel.TabIndex = 2;
            this.fileLabel.Text = "Texture file";
            this.toolTip1.SetToolTip(this.fileLabel, "The xfbin file that holds the decal texture, e.g. data/stage/sg07x.xfbin.");
            // 
            // fileBox
            // 
            this.fileBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.fileBox.Location = new System.Drawing.Point(126, 60);
            this.fileBox.MaxLength = 255;
            this.fileBox.Name = "fileBox";
            this.fileBox.Size = new System.Drawing.Size(300, 23);
            this.fileBox.TabIndex = 3;
            // 
            // nameLabel
            // 
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nameLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.nameLabel.Location = new System.Drawing.Point(12, 95);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(110, 17);
            this.nameLabel.TabIndex = 4;
            this.nameLabel.Text = "Texture name";
            this.toolTip1.SetToolTip(this.nameLabel, "Name of the decal texture inside that file, e.g. sg07x_decal_t01.");
            // 
            // nameBox
            // 
            this.nameBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nameBox.Location = new System.Drawing.Point(126, 92);
            this.nameBox.MaxLength = 255;
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(300, 23);
            this.nameBox.TabIndex = 5;
            // 
            // offsetLabel
            // 
            this.offsetLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.offsetLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.offsetLabel.Location = new System.Drawing.Point(12, 135);
            this.offsetLabel.Name = "offsetLabel";
            this.offsetLabel.Size = new System.Drawing.Size(110, 17);
            this.offsetLabel.TabIndex = 6;
            this.offsetLabel.Text = "Offset";
            this.toolTip1.SetToolTip(this.offsetLabel, "Where the decal is placed, from the character (or the bone the animation names), " +
        "turned to face the way the character faces. 0, 0, 0 = right on that point.");
            // 
            // offsetXLabel
            // 
            this.offsetXLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.offsetXLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.offsetXLabel.Location = new System.Drawing.Point(126, 135);
            this.offsetXLabel.Name = "offsetXLabel";
            this.offsetXLabel.Size = new System.Drawing.Size(14, 17);
            this.offsetXLabel.TabIndex = 7;
            this.offsetXLabel.Text = "X";
            // 
            // offsetXBox
            // 
            this.offsetXBox.DecimalPlaces = 2;
            this.offsetXBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.offsetXBox.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.offsetXBox.Location = new System.Drawing.Point(142, 132);
            this.offsetXBox.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.offsetXBox.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.offsetXBox.Name = "offsetXBox";
            this.offsetXBox.Size = new System.Drawing.Size(80, 23);
            this.offsetXBox.TabIndex = 8;
            // 
            // offsetYLabel
            // 
            this.offsetYLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.offsetYLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.offsetYLabel.Location = new System.Drawing.Point(228, 135);
            this.offsetYLabel.Name = "offsetYLabel";
            this.offsetYLabel.Size = new System.Drawing.Size(14, 17);
            this.offsetYLabel.TabIndex = 9;
            this.offsetYLabel.Text = "Y";
            // 
            // offsetYBox
            // 
            this.offsetYBox.DecimalPlaces = 2;
            this.offsetYBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.offsetYBox.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.offsetYBox.Location = new System.Drawing.Point(244, 132);
            this.offsetYBox.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.offsetYBox.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.offsetYBox.Name = "offsetYBox";
            this.offsetYBox.Size = new System.Drawing.Size(80, 23);
            this.offsetYBox.TabIndex = 10;
            // 
            // offsetZLabel
            // 
            this.offsetZLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.offsetZLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.offsetZLabel.Location = new System.Drawing.Point(330, 135);
            this.offsetZLabel.Name = "offsetZLabel";
            this.offsetZLabel.Size = new System.Drawing.Size(14, 17);
            this.offsetZLabel.TabIndex = 11;
            this.offsetZLabel.Text = "Z";
            // 
            // offsetZBox
            // 
            this.offsetZBox.DecimalPlaces = 2;
            this.offsetZBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.offsetZBox.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.offsetZBox.Location = new System.Drawing.Point(346, 132);
            this.offsetZBox.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.offsetZBox.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.offsetZBox.Name = "offsetZBox";
            this.offsetZBox.Size = new System.Drawing.Size(80, 23);
            this.offsetZBox.TabIndex = 12;
            // 
            // widthLabel
            // 
            this.widthLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.widthLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.widthLabel.Location = new System.Drawing.Point(156, 164);
            this.widthLabel.Name = "widthLabel";
            this.widthLabel.Size = new System.Drawing.Size(40, 17);
            this.widthLabel.TabIndex = 14;
            this.widthLabel.Text = "Width";
            // 
            // widthBox
            // 
            this.widthBox.DecimalPlaces = 3;
            this.widthBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.widthBox.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.widthBox.Location = new System.Drawing.Point(142, 182);
            this.widthBox.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.widthBox.Name = "widthBox";
            this.widthBox.Size = new System.Drawing.Size(80, 23);
            this.widthBox.TabIndex = 15;
            // 
            // heightLabel
            // 
            this.heightLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.heightLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.heightLabel.Location = new System.Drawing.Point(257, 164);
            this.heightLabel.Name = "heightLabel";
            this.heightLabel.Size = new System.Drawing.Size(44, 17);
            this.heightLabel.TabIndex = 16;
            this.heightLabel.Text = "Height";
            // 
            // heightBox
            // 
            this.heightBox.DecimalPlaces = 3;
            this.heightBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.heightBox.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.heightBox.Location = new System.Drawing.Point(244, 184);
            this.heightBox.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.heightBox.Name = "heightBox";
            this.heightBox.Size = new System.Drawing.Size(80, 23);
            this.heightBox.TabIndex = 17;
            // 
            // rotationLabel
            // 
            this.rotationLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rotationLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rotationLabel.Location = new System.Drawing.Point(354, 164);
            this.rotationLabel.Name = "rotationLabel";
            this.rotationLabel.Size = new System.Drawing.Size(57, 17);
            this.rotationLabel.TabIndex = 18;
            this.rotationLabel.Text = "Rotation";
            this.toolTip1.SetToolTip(this.rotationLabel, "Turns the decal around, in degrees. 0 = facing the same way as the character.");
            // 
            // rotationBox
            // 
            this.rotationBox.DecimalPlaces = 1;
            this.rotationBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rotationBox.Location = new System.Drawing.Point(346, 184);
            this.rotationBox.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.rotationBox.Minimum = new decimal(new int[] {
            360,
            0,
            0,
            -2147483648});
            this.rotationBox.Name = "rotationBox";
            this.rotationBox.Size = new System.Drawing.Size(80, 23);
            this.rotationBox.TabIndex = 19;
            // 
            // applyPanel
            // 
            this.applyPanel.Controls.Add(this.applyHintLabel);
            this.applyPanel.Controls.Add(this.saveEntryButton);
            this.applyPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.applyPanel.Location = new System.Drawing.Point(4, 292);
            this.applyPanel.Name = "applyPanel";
            this.applyPanel.Size = new System.Drawing.Size(438, 38);
            this.applyPanel.TabIndex = 1;
            // 
            // applyHintLabel
            // 
            this.applyHintLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.applyHintLabel.Location = new System.Drawing.Point(2, 11);
            this.applyHintLabel.Name = "applyHintLabel";
            this.applyHintLabel.Size = new System.Drawing.Size(270, 17);
            this.applyHintLabel.TabIndex = 0;
            this.applyHintLabel.Text = "Save the file afterwards to write your edits.";
            // 
            // saveEntryButton
            // 
            this.saveEntryButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.saveEntryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.saveEntryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveEntryButton.ForeColor = System.Drawing.Color.White;
            this.saveEntryButton.Location = new System.Drawing.Point(316, 5);
            this.saveEntryButton.Name = "saveEntryButton";
            this.saveEntryButton.Size = new System.Drawing.Size(130, 28);
            this.saveEntryButton.TabIndex = 1;
            this.saveEntryButton.Text = "Save entry";
            this.toolTip1.SetToolTip(this.saveEntryButton, "Keep the edits to this decal. Save the file to write them.");
            this.saveEntryButton.UseVisualStyleBackColor = false;
            this.saveEntryButton.Click += new System.EventHandler(this.saveEntryButton_Click);
            // 
            // Tool_MeDecalParamEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 380);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(716, 419);
            this.Name = "Tool_MeDecalParamEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Decal Param Editor";
            this.Load += new System.EventHandler(this.Tool_MeDecalParamEditor_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.leftPanel.ResumeLayout(false);
            this.listButtonsPanel.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.entryGroup.ResumeLayout(false);
            this.entryGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.idBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.offsetXBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.offsetYBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.offsetZBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.widthBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rotationBox)).EndInit();
            this.applyPanel.ResumeLayout(false);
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
        private System.Windows.Forms.Panel listButtonsPanel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button duplicateButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.GroupBox entryGroup;
        private System.Windows.Forms.Panel applyPanel;
        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.NumericUpDown idBox;
        private System.Windows.Forms.Label fileLabel;
        private System.Windows.Forms.TextBox fileBox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.Label offsetLabel;
        private System.Windows.Forms.Label offsetXLabel;
        private System.Windows.Forms.NumericUpDown offsetXBox;
        private System.Windows.Forms.Label offsetYLabel;
        private System.Windows.Forms.NumericUpDown offsetYBox;
        private System.Windows.Forms.Label offsetZLabel;
        private System.Windows.Forms.NumericUpDown offsetZBox;
        private System.Windows.Forms.Label widthLabel;
        private System.Windows.Forms.NumericUpDown widthBox;
        private System.Windows.Forms.Label heightLabel;
        private System.Windows.Forms.NumericUpDown heightBox;
        private System.Windows.Forms.Label rotationLabel;
        private System.Windows.Forms.NumericUpDown rotationBox;
        private System.Windows.Forms.Label applyHintLabel;
        private System.Windows.Forms.Button saveEntryButton;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
