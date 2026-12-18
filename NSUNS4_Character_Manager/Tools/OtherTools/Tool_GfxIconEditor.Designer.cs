namespace NSUNS4_Character_Manager
{
    partial class Tool_GfxIconEditor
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fileSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.closeMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.iconList = new System.Windows.Forms.ListBox();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.countLabel = new System.Windows.Forms.Label();
            this.listButtonsPanel = new System.Windows.Forms.Panel();
            this.deleteButton = new System.Windows.Forms.Button();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.previewGroup = new System.Windows.Forms.GroupBox();
            this.previewBox = new System.Windows.Forms.PictureBox();
            this.textureGroup = new System.Windows.Forms.GroupBox();
            this.texturesGrid = new System.Windows.Forms.DataGridView();
            this.fileColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.widthColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.heightColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.foundColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textureButtonsPanel = new System.Windows.Forms.Panel();
            this.textureNoteLabel = new System.Windows.Forms.Label();
            this.addTextureButton = new System.Windows.Forms.Button();
            this.newTextureNameBox = new System.Windows.Forms.TextBox();
            this.iconGroup = new System.Windows.Forms.GroupBox();
            this.hintLabel = new System.Windows.Forms.Label();
            this.addIconButton = new System.Windows.Forms.Button();
            this.saveIconButton = new System.Windows.Forms.Button();
            this.heightBox = new System.Windows.Forms.NumericUpDown();
            this.heightLabel = new System.Windows.Forms.Label();
            this.widthBox = new System.Windows.Forms.NumericUpDown();
            this.widthLabel = new System.Windows.Forms.Label();
            this.yBox = new System.Windows.Forms.NumericUpDown();
            this.yLabel = new System.Windows.Forms.Label();
            this.xBox = new System.Windows.Forms.NumericUpDown();
            this.xLabel = new System.Windows.Forms.Label();
            this.textureCombo = new System.Windows.Forms.ComboBox();
            this.textureLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.nameLabel = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.listButtonsPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.previewGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.previewBox)).BeginInit();
            this.textureGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.texturesGrid)).BeginInit();
            this.textureButtonsPanel.SuspendLayout();
            this.iconGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.heightBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.widthBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xBox)).BeginInit();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(944, 24);
            this.menuStrip1.TabIndex = 0;
            //
            // fileMenuItem
            //
            this.fileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openMenuItem,
            this.saveMenuItem,
            this.saveAsMenuItem,
            this.fileSeparator,
            this.closeMenuItem});
            this.fileMenuItem.Name = "fileMenuItem";
            this.fileMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileMenuItem.Text = "File";
            //
            // openMenuItem
            //
            this.openMenuItem.Name = "openMenuItem";
            this.openMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openMenuItem.Size = new System.Drawing.Size(186, 22);
            this.openMenuItem.Text = "Open...";
            this.openMenuItem.Click += new System.EventHandler(this.openMenuItem_Click);
            //
            // saveMenuItem
            //
            this.saveMenuItem.Name = "saveMenuItem";
            this.saveMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveMenuItem.Size = new System.Drawing.Size(186, 22);
            this.saveMenuItem.Text = "Save";
            this.saveMenuItem.Click += new System.EventHandler(this.saveMenuItem_Click);
            //
            // saveAsMenuItem
            //
            this.saveAsMenuItem.Name = "saveAsMenuItem";
            this.saveAsMenuItem.Size = new System.Drawing.Size(186, 22);
            this.saveAsMenuItem.Text = "Save as...";
            this.saveAsMenuItem.Click += new System.EventHandler(this.saveAsMenuItem_Click);
            //
            // fileSeparator
            //
            this.fileSeparator.Name = "fileSeparator";
            this.fileSeparator.Size = new System.Drawing.Size(183, 6);
            //
            // closeMenuItem
            //
            this.closeMenuItem.Name = "closeMenuItem";
            this.closeMenuItem.Size = new System.Drawing.Size(186, 22);
            this.closeMenuItem.Text = "Close file";
            this.closeMenuItem.Click += new System.EventHandler(this.closeMenuItem_Click);
            //
            // statusStrip1
            //
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 599);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(944, 22);
            this.statusStrip1.TabIndex = 3;
            //
            // statusLabel
            //
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(197, 17);
            this.statusLabel.Text = "Open a GFX icon file (charicon_s.gfx).";
            //
            // leftPanel
            //
            this.leftPanel.Controls.Add(this.iconList);
            this.leftPanel.Controls.Add(this.searchBox);
            this.leftPanel.Controls.Add(this.countLabel);
            this.leftPanel.Controls.Add(this.listButtonsPanel);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Location = new System.Drawing.Point(0, 24);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Padding = new System.Windows.Forms.Padding(6, 6, 0, 6);
            this.leftPanel.Size = new System.Drawing.Size(210, 575);
            this.leftPanel.TabIndex = 1;
            //
            // iconList
            //
            this.iconList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.iconList.IntegralHeight = false;
            this.iconList.ItemHeight = 15;
            this.iconList.Location = new System.Drawing.Point(6, 29);
            this.iconList.Name = "iconList";
            this.iconList.Size = new System.Drawing.Size(204, 487);
            this.iconList.TabIndex = 1;
            this.iconList.SelectedIndexChanged += new System.EventHandler(this.iconList_SelectedIndexChanged);
            //
            // searchBox
            //
            this.searchBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.searchBox.Location = new System.Drawing.Point(6, 6);
            this.searchBox.Name = "searchBox";
            this.searchBox.Size = new System.Drawing.Size(204, 23);
            this.searchBox.TabIndex = 0;
            this.toolTip1.SetToolTip(this.searchBox, "Type part of an icon name to filter the list.");
            this.searchBox.TextChanged += new System.EventHandler(this.searchBox_TextChanged);
            //
            // countLabel
            //
            this.countLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.countLabel.Location = new System.Drawing.Point(6, 516);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(204, 19);
            this.countLabel.TabIndex = 2;
            this.countLabel.Text = "0 icons";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // listButtonsPanel
            //
            this.listButtonsPanel.Controls.Add(this.deleteButton);
            this.listButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listButtonsPanel.Location = new System.Drawing.Point(6, 535);
            this.listButtonsPanel.Name = "listButtonsPanel";
            this.listButtonsPanel.Size = new System.Drawing.Size(204, 34);
            this.listButtonsPanel.TabIndex = 3;
            //
            // deleteButton
            //
            this.deleteButton.Location = new System.Drawing.Point(0, 4);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(204, 28);
            this.deleteButton.TabIndex = 0;
            this.deleteButton.Text = "Delete icon";
            this.toolTip1.SetToolTip(this.deleteButton, "Removes the selected icon from the list. Its picture area is removed too when no other icon uses it.");
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            //
            // rightPanel
            //
            this.rightPanel.Controls.Add(this.previewGroup);
            this.rightPanel.Controls.Add(this.textureGroup);
            this.rightPanel.Controls.Add(this.iconGroup);
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Location = new System.Drawing.Point(210, 24);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.Padding = new System.Windows.Forms.Padding(6);
            this.rightPanel.Size = new System.Drawing.Size(734, 575);
            this.rightPanel.TabIndex = 2;
            //
            // previewGroup
            //
            this.previewGroup.Controls.Add(this.previewBox);
            this.previewGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewGroup.Location = new System.Drawing.Point(6, 104);
            this.previewGroup.Name = "previewGroup";
            this.previewGroup.Size = new System.Drawing.Size(722, 331);
            this.previewGroup.TabIndex = 1;
            this.previewGroup.TabStop = false;
            this.previewGroup.Text = "Texture";
            //
            // previewBox
            //
            this.previewBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.previewBox.Cursor = System.Windows.Forms.Cursors.Cross;
            this.previewBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewBox.Location = new System.Drawing.Point(3, 19);
            this.previewBox.Name = "previewBox";
            this.previewBox.Size = new System.Drawing.Size(716, 309);
            this.previewBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.previewBox.TabIndex = 0;
            this.previewBox.TabStop = false;
            this.toolTip1.SetToolTip(this.previewBox, "Click an icon to select it. Drag to draw a new area for the icon fields.");
            this.previewBox.Paint += new System.Windows.Forms.PaintEventHandler(this.previewBox_Paint);
            this.previewBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.previewBox_MouseDown);
            this.previewBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.previewBox_MouseMove);
            this.previewBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.previewBox_MouseUp);
            //
            // textureGroup
            //
            this.textureGroup.Controls.Add(this.texturesGrid);
            this.textureGroup.Controls.Add(this.textureButtonsPanel);
            this.textureGroup.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.textureGroup.Location = new System.Drawing.Point(6, 435);
            this.textureGroup.Name = "textureGroup";
            this.textureGroup.Size = new System.Drawing.Size(722, 134);
            this.textureGroup.TabIndex = 2;
            this.textureGroup.TabStop = false;
            this.textureGroup.Text = "Textures (DDS atlases)";
            //
            // texturesGrid
            //
            this.texturesGrid.AllowUserToAddRows = false;
            this.texturesGrid.AllowUserToDeleteRows = false;
            this.texturesGrid.AllowUserToResizeRows = false;
            this.texturesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.texturesGrid.BackgroundColor = System.Drawing.SystemColors.Window;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(236)))), ((int)(((byte)(242)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(48)))), ((int)(((byte)(60)))));
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.texturesGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            this.texturesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.texturesGrid.ColumnHeadersHeight = 24;
            this.texturesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fileColumn,
            this.widthColumn,
            this.heightColumn,
            this.foundColumn});
            this.texturesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.texturesGrid.EnableHeadersVisualStyles = false;
            this.texturesGrid.Location = new System.Drawing.Point(3, 19);
            this.texturesGrid.MultiSelect = false;
            this.texturesGrid.Name = "texturesGrid";
            this.texturesGrid.RowHeadersVisible = false;
            this.texturesGrid.RowTemplate.Height = 22;
            this.texturesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.texturesGrid.Size = new System.Drawing.Size(566, 112);
            this.texturesGrid.TabIndex = 0;
            this.texturesGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.texturesGrid_CellEndEdit);
            this.texturesGrid.SelectionChanged += new System.EventHandler(this.texturesGrid_SelectionChanged);
            //
            // fileColumn
            //
            this.fileColumn.FillWeight = 220F;
            this.fileColumn.HeaderText = "File";
            this.fileColumn.Name = "fileColumn";
            this.fileColumn.ToolTipText = "DDS file name the game loads. It comes from an xfbin of the same name next to the GFX (charicon_s_I1.dds -> charicon_s_I1.xfbin).";
            //
            // widthColumn
            //
            this.widthColumn.FillWeight = 70F;
            this.widthColumn.HeaderText = "Width";
            this.widthColumn.Name = "widthColumn";
            this.widthColumn.ToolTipText = "Width the atlas is drawn at, in pixels. Match the DDS width.";
            //
            // heightColumn
            //
            this.heightColumn.FillWeight = 70F;
            this.heightColumn.HeaderText = "Height";
            this.heightColumn.Name = "heightColumn";
            this.heightColumn.ToolTipText = "Height the atlas is drawn at, in pixels. Match the DDS height.";
            //
            // foundColumn
            //
            this.foundColumn.FillWeight = 110F;
            this.foundColumn.HeaderText = "Preview";
            this.foundColumn.Name = "foundColumn";
            this.foundColumn.ReadOnly = true;
            this.foundColumn.ToolTipText = "Whether the picture was found next to the GFX file for the preview.";
            //
            // textureButtonsPanel
            //
            this.textureButtonsPanel.Controls.Add(this.textureNoteLabel);
            this.textureButtonsPanel.Controls.Add(this.addTextureButton);
            this.textureButtonsPanel.Controls.Add(this.newTextureNameBox);
            this.textureButtonsPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.textureButtonsPanel.Location = new System.Drawing.Point(569, 19);
            this.textureButtonsPanel.Name = "textureButtonsPanel";
            this.textureButtonsPanel.Size = new System.Drawing.Size(150, 112);
            this.textureButtonsPanel.TabIndex = 1;
            //
            // textureNoteLabel
            //
            this.textureNoteLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.textureNoteLabel.Location = new System.Drawing.Point(8, 62);
            this.textureNoteLabel.Name = "textureNoteLabel";
            this.textureNoteLabel.Size = new System.Drawing.Size(140, 48);
            this.textureNoteLabel.TabIndex = 1;
            this.textureNoteLabel.Text = "A new texture also needs its xfbin (same name) in the GFX folder.";
            //
            // addTextureButton
            //
            this.addTextureButton.Location = new System.Drawing.Point(8, 31);
            this.addTextureButton.Name = "addTextureButton";
            this.addTextureButton.Size = new System.Drawing.Size(138, 28);
            this.addTextureButton.TabIndex = 1;
            this.addTextureButton.Text = "Add texture";
            this.toolTip1.SetToolTip(this.addTextureButton, "Adds another DDS atlas with the file name typed above, for when the existing ones are full.");
            this.addTextureButton.UseVisualStyleBackColor = true;
            this.addTextureButton.Click += new System.EventHandler(this.addTextureButton_Click);
            //
            // newTextureNameBox
            //
            this.newTextureNameBox.Location = new System.Drawing.Point(8, 4);
            this.newTextureNameBox.MaxLength = 250;
            this.newTextureNameBox.Name = "newTextureNameBox";
            this.newTextureNameBox.Size = new System.Drawing.Size(138, 23);
            this.newTextureNameBox.TabIndex = 0;
            this.toolTip1.SetToolTip(this.newTextureNameBox, "File name of the new texture, e.g. charicon_s_I50.dds (.dds is added if left out).");
            //
            // iconGroup
            //
            this.iconGroup.Controls.Add(this.hintLabel);
            this.iconGroup.Controls.Add(this.addIconButton);
            this.iconGroup.Controls.Add(this.saveIconButton);
            this.iconGroup.Controls.Add(this.heightBox);
            this.iconGroup.Controls.Add(this.heightLabel);
            this.iconGroup.Controls.Add(this.widthBox);
            this.iconGroup.Controls.Add(this.widthLabel);
            this.iconGroup.Controls.Add(this.yBox);
            this.iconGroup.Controls.Add(this.yLabel);
            this.iconGroup.Controls.Add(this.xBox);
            this.iconGroup.Controls.Add(this.xLabel);
            this.iconGroup.Controls.Add(this.textureCombo);
            this.iconGroup.Controls.Add(this.textureLabel);
            this.iconGroup.Controls.Add(this.nameBox);
            this.iconGroup.Controls.Add(this.nameLabel);
            this.iconGroup.Dock = System.Windows.Forms.DockStyle.Top;
            this.iconGroup.Location = new System.Drawing.Point(6, 6);
            this.iconGroup.Name = "iconGroup";
            this.iconGroup.Size = new System.Drawing.Size(722, 98);
            this.iconGroup.TabIndex = 0;
            this.iconGroup.TabStop = false;
            this.iconGroup.Text = "Icon";
            //
            // hintLabel
            //
            this.hintLabel.AutoSize = true;
            this.hintLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.hintLabel.Location = new System.Drawing.Point(9, 74);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(418, 15);
            this.hintLabel.TabIndex = 14;
            this.hintLabel.Text = "Click an icon on the texture to select it, or drag on the texture to draw a new area.";
            //
            // addIconButton
            //
            this.addIconButton.Location = new System.Drawing.Point(584, 51);
            this.addIconButton.Name = "addIconButton";
            this.addIconButton.Size = new System.Drawing.Size(128, 28);
            this.addIconButton.TabIndex = 13;
            this.addIconButton.Text = "Add as new icon";
            this.toolTip1.SetToolTip(this.addIconButton, "Adds a new icon with this name, texture and area at the end of the list.");
            this.addIconButton.UseVisualStyleBackColor = true;
            this.addIconButton.Click += new System.EventHandler(this.addIconButton_Click);
            //
            // saveIconButton
            //
            this.saveIconButton.Location = new System.Drawing.Point(584, 18);
            this.saveIconButton.Name = "saveIconButton";
            this.saveIconButton.Size = new System.Drawing.Size(128, 28);
            this.saveIconButton.TabIndex = 12;
            this.saveIconButton.Text = "Save icon";
            this.toolTip1.SetToolTip(this.saveIconButton, "Applies these values to the selected icon. Use File > Save to write the file.");
            this.saveIconButton.UseVisualStyleBackColor = true;
            this.saveIconButton.Click += new System.EventHandler(this.saveIconButton_Click);
            //
            // heightBox
            //
            this.heightBox.Location = new System.Drawing.Point(486, 44);
            this.heightBox.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.heightBox.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.heightBox.Name = "heightBox";
            this.heightBox.Size = new System.Drawing.Size(70, 23);
            this.heightBox.TabIndex = 11;
            this.toolTip1.SetToolTip(this.heightBox, "Height of the icon in pixels.");
            this.heightBox.Value = new decimal(new int[] {
            128,
            0,
            0,
            0});
            this.heightBox.ValueChanged += new System.EventHandler(this.areaBox_ValueChanged);
            //
            // heightLabel
            //
            this.heightLabel.AutoSize = true;
            this.heightLabel.Location = new System.Drawing.Point(435, 47);
            this.heightLabel.Name = "heightLabel";
            this.heightLabel.Size = new System.Drawing.Size(46, 15);
            this.heightLabel.TabIndex = 10;
            this.heightLabel.Text = "Height:";
            //
            // widthBox
            //
            this.widthBox.Location = new System.Drawing.Point(355, 44);
            this.widthBox.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.widthBox.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.widthBox.Name = "widthBox";
            this.widthBox.Size = new System.Drawing.Size(70, 23);
            this.widthBox.TabIndex = 9;
            this.toolTip1.SetToolTip(this.widthBox, "Width of the icon in pixels.");
            this.widthBox.Value = new decimal(new int[] {
            128,
            0,
            0,
            0});
            this.widthBox.ValueChanged += new System.EventHandler(this.areaBox_ValueChanged);
            //
            // widthLabel
            //
            this.widthLabel.AutoSize = true;
            this.widthLabel.Location = new System.Drawing.Point(307, 47);
            this.widthLabel.Name = "widthLabel";
            this.widthLabel.Size = new System.Drawing.Size(42, 15);
            this.widthLabel.TabIndex = 8;
            this.widthLabel.Text = "Width:";
            //
            // yBox
            //
            this.yBox.Location = new System.Drawing.Point(204, 44);
            this.yBox.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.yBox.Name = "yBox";
            this.yBox.Size = new System.Drawing.Size(70, 23);
            this.yBox.TabIndex = 7;
            this.toolTip1.SetToolTip(this.yBox, "Top edge of the icon on the texture, in pixels.");
            this.yBox.ValueChanged += new System.EventHandler(this.areaBox_ValueChanged);
            //
            // yLabel
            //
            this.yLabel.AutoSize = true;
            this.yLabel.Location = new System.Drawing.Point(184, 47);
            this.yLabel.Name = "yLabel";
            this.yLabel.Size = new System.Drawing.Size(17, 15);
            this.yLabel.TabIndex = 6;
            this.yLabel.Text = "Y:";
            //
            // xBox
            //
            this.xBox.Location = new System.Drawing.Point(64, 44);
            this.xBox.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.xBox.Name = "xBox";
            this.xBox.Size = new System.Drawing.Size(70, 23);
            this.xBox.TabIndex = 5;
            this.toolTip1.SetToolTip(this.xBox, "Left edge of the icon on the texture, in pixels.");
            this.xBox.ValueChanged += new System.EventHandler(this.areaBox_ValueChanged);
            //
            // xLabel
            //
            this.xLabel.AutoSize = true;
            this.xLabel.Location = new System.Drawing.Point(9, 47);
            this.xLabel.Name = "xLabel";
            this.xLabel.Size = new System.Drawing.Size(17, 15);
            this.xLabel.TabIndex = 4;
            this.xLabel.Text = "X:";
            //
            // textureCombo
            //
            this.textureCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.textureCombo.Location = new System.Drawing.Point(355, 16);
            this.textureCombo.Name = "textureCombo";
            this.textureCombo.Size = new System.Drawing.Size(201, 23);
            this.textureCombo.TabIndex = 3;
            this.toolTip1.SetToolTip(this.textureCombo, "The DDS atlas the icon is cut from.");
            this.textureCombo.SelectedIndexChanged += new System.EventHandler(this.textureCombo_SelectedIndexChanged);
            //
            // textureLabel
            //
            this.textureLabel.AutoSize = true;
            this.textureLabel.Location = new System.Drawing.Point(296, 19);
            this.textureLabel.Name = "textureLabel";
            this.textureLabel.Size = new System.Drawing.Size(48, 15);
            this.textureLabel.TabIndex = 2;
            this.textureLabel.Text = "Texture:";
            //
            // nameBox
            //
            this.nameBox.Location = new System.Drawing.Point(64, 16);
            this.nameBox.MaxLength = 63;
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(210, 23);
            this.nameBox.TabIndex = 1;
            this.toolTip1.SetToolTip(this.nameBox, "The name the game looks the icon up by (frame label), e.g. the character's icon name from the roster files.");
            //
            // nameLabel
            //
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(9, 19);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(42, 15);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Name:";
            //
            // Tool_GfxIconEditor
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 621);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.Name = "Tool_GfxIconEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GFX Icon Editor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Tool_GfxIconEditor_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.leftPanel.ResumeLayout(false);
            this.leftPanel.PerformLayout();
            this.listButtonsPanel.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.previewGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.previewBox)).EndInit();
            this.textureGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.texturesGrid)).EndInit();
            this.textureButtonsPanel.ResumeLayout(false);
            this.iconGroup.ResumeLayout(false);
            this.iconGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.heightBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.widthBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsMenuItem;
        private System.Windows.Forms.ToolStripSeparator fileSeparator;
        private System.Windows.Forms.ToolStripMenuItem closeMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.ListBox iconList;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.Label countLabel;
        private System.Windows.Forms.Panel listButtonsPanel;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.GroupBox previewGroup;
        private System.Windows.Forms.PictureBox previewBox;
        private System.Windows.Forms.GroupBox textureGroup;
        private System.Windows.Forms.DataGridView texturesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn fileColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn widthColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn heightColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn foundColumn;
        private System.Windows.Forms.Panel textureButtonsPanel;
        private System.Windows.Forms.Label textureNoteLabel;
        private System.Windows.Forms.Button addTextureButton;
        private System.Windows.Forms.TextBox newTextureNameBox;
        private System.Windows.Forms.GroupBox iconGroup;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.Button addIconButton;
        private System.Windows.Forms.Button saveIconButton;
        private System.Windows.Forms.NumericUpDown heightBox;
        private System.Windows.Forms.Label heightLabel;
        private System.Windows.Forms.NumericUpDown widthBox;
        private System.Windows.Forms.Label widthLabel;
        private System.Windows.Forms.NumericUpDown yBox;
        private System.Windows.Forms.Label yLabel;
        private System.Windows.Forms.NumericUpDown xBox;
        private System.Windows.Forms.Label xLabel;
        private System.Windows.Forms.ComboBox textureCombo;
        private System.Windows.Forms.Label textureLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
