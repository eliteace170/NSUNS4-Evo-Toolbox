namespace NSUNS4_Character_Manager
{
    partial class Tool_HugeAwakeComboCameraParamEditor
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
            this.deleteButton = new System.Windows.Forms.Button();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.cameraPanel = new System.Windows.Forms.Panel();
            this.characterPanel = new System.Windows.Forms.Panel();
            this.applyPanel = new System.Windows.Forms.Panel();
            this.characterLabel = new System.Windows.Forms.Label();
            this.characterBox = new System.Windows.Forms.NumericUpDown();
            this.characterNameLabel = new System.Windows.Forms.Label();
            this.attackGroup = new System.Windows.Forms.GroupBox();
            this.attackDistanceLabel = new System.Windows.Forms.Label();
            this.attackDistanceBox = new System.Windows.Forms.NumericUpDown();
            this.attackHeightLabel = new System.Windows.Forms.Label();
            this.attackHeightBox = new System.Windows.Forms.NumericUpDown();
            this.attackLookAtLabel = new System.Windows.Forms.Label();
            this.attackLookAtBox = new System.Windows.Forms.NumericUpDown();
            this.attackAngleLabel = new System.Windows.Forms.Label();
            this.attackAngleBox = new System.Windows.Forms.NumericUpDown();
            this.attackFovLabel = new System.Windows.Forms.Label();
            this.attackFovBox = new System.Windows.Forms.NumericUpDown();
            this.hitGroup = new System.Windows.Forms.GroupBox();
            this.hitDistanceLabel = new System.Windows.Forms.Label();
            this.hitDistanceBox = new System.Windows.Forms.NumericUpDown();
            this.hitHeightLabel = new System.Windows.Forms.Label();
            this.hitHeightBox = new System.Windows.Forms.NumericUpDown();
            this.hitLookAtLabel = new System.Windows.Forms.Label();
            this.hitLookAtBox = new System.Windows.Forms.NumericUpDown();
            this.hitAngleLabel = new System.Windows.Forms.Label();
            this.hitAngleBox = new System.Windows.Forms.NumericUpDown();
            this.hitFovLabel = new System.Windows.Forms.Label();
            this.hitFovBox = new System.Windows.Forms.NumericUpDown();
            this.noteLabel = new System.Windows.Forms.Label();
            this.applyHintLabel = new System.Windows.Forms.Label();
            this.saveEntryButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.listButtonsPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.cameraPanel.SuspendLayout();
            this.characterPanel.SuspendLayout();
            this.applyPanel.SuspendLayout();
            this.attackGroup.SuspendLayout();
            this.hitGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.characterBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.attackDistanceBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.attackHeightBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.attackLookAtBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.attackAngleBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.attackFovBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitDistanceBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitHeightBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitLookAtBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitAngleBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitFovBox)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(720, 24);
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
            this.statusStrip1.Location = new System.Drawing.Point(0, 338);
            this.statusStrip1.Size = new System.Drawing.Size(720, 22);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            // 
            // statusLabel
            // 
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open hugeAwakeComboCameraParam.xfbin to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Name = "statusLabel";
            // 
            // leftPanel
            // 
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Padding = new System.Windows.Forms.Padding(8, 6, 4, 6);
            this.leftPanel.Size = new System.Drawing.Size(200, 314);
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
            this.countLabel.Size = new System.Drawing.Size(188, 22);
            this.countLabel.Text = "No file open";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.countLabel.Name = "countLabel";
            this.leftPanel.Controls.Add(this.countLabel);
            // 
            // listButtonsPanel
            // 
            this.listButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listButtonsPanel.Size = new System.Drawing.Size(188, 36);
            this.listButtonsPanel.Name = "listButtonsPanel";
            this.leftPanel.Controls.Add(this.listButtonsPanel);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(0, 4);
            this.addButton.Size = new System.Drawing.Size(92, 28);
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Name = "addButton";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            this.listButtonsPanel.Controls.Add(this.addButton);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(96, 4);
            this.deleteButton.Size = new System.Drawing.Size(92, 28);
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            this.listButtonsPanel.Controls.Add(this.deleteButton);
            // 
            // rightPanel
            // 
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Padding = new System.Windows.Forms.Padding(4, 6, 8, 4);
            this.rightPanel.Name = "rightPanel";
            // 
            // cameraPanel
            // 
            this.cameraPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cameraPanel.Name = "cameraPanel";
            this.rightPanel.Controls.Add(this.cameraPanel);
            // 
            // characterPanel
            // 
            this.characterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.characterPanel.Size = new System.Drawing.Size(508, 36);
            this.characterPanel.Name = "characterPanel";
            this.rightPanel.Controls.Add(this.characterPanel);
            // 
            // applyPanel
            // 
            this.applyPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.applyPanel.Size = new System.Drawing.Size(508, 38);
            this.applyPanel.Name = "applyPanel";
            this.rightPanel.Controls.Add(this.applyPanel);
            // 
            // characterLabel
            // 
            this.characterLabel.Location = new System.Drawing.Point(2, 9);
            this.characterLabel.Size = new System.Drawing.Size(64, 17);
            this.characterLabel.Text = "Character";
            this.characterLabel.Name = "characterLabel";
            this.characterPanel.Controls.Add(this.characterLabel);
            // 
            // characterBox
            // 
            this.characterBox.Location = new System.Drawing.Point(70, 6);
            this.characterBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.characterBox.Size = new System.Drawing.Size(90, 23);
            this.characterBox.Name = "characterBox";
            this.characterBox.ValueChanged += new System.EventHandler(this.characterBox_ValueChanged);
            this.characterPanel.Controls.Add(this.characterBox);
            // 
            // characterNameLabel
            // 
            this.characterNameLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.characterNameLabel.Location = new System.Drawing.Point(166, 9);
            this.characterNameLabel.Size = new System.Drawing.Size(200, 17);
            this.characterNameLabel.Name = "characterNameLabel";
            this.characterPanel.Controls.Add(this.characterNameLabel);
            // 
            // attackGroup
            // 
            this.attackGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.attackGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.attackGroup.Location = new System.Drawing.Point(0, 4);
            this.attackGroup.Size = new System.Drawing.Size(248, 200);
            this.attackGroup.Text = "When it performs the combo";
            this.attackGroup.Name = "attackGroup";
            this.cameraPanel.Controls.Add(this.attackGroup);
            // 
            // attackDistanceLabel
            // 
            this.attackDistanceLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.attackDistanceLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.attackDistanceLabel.Location = new System.Drawing.Point(12, 29);
            this.attackDistanceLabel.Size = new System.Drawing.Size(110, 17);
            this.attackDistanceLabel.Text = "Distance";
            this.attackDistanceLabel.Name = "attackDistanceLabel";
            this.attackGroup.Controls.Add(this.attackDistanceLabel);
            // 
            // attackDistanceBox
            // 
            this.attackDistanceBox.DecimalPlaces = 1;
            this.attackDistanceBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.attackDistanceBox.Location = new System.Drawing.Point(128, 26);
            this.attackDistanceBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.attackDistanceBox.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.attackDistanceBox.Size = new System.Drawing.Size(106, 23);
            this.attackDistanceBox.Name = "attackDistanceBox";
            this.attackGroup.Controls.Add(this.attackDistanceBox);
            // 
            // attackHeightLabel
            // 
            this.attackHeightLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.attackHeightLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.attackHeightLabel.Location = new System.Drawing.Point(12, 63);
            this.attackHeightLabel.Size = new System.Drawing.Size(110, 17);
            this.attackHeightLabel.Text = "Camera height";
            this.attackHeightLabel.Name = "attackHeightLabel";
            this.attackGroup.Controls.Add(this.attackHeightLabel);
            // 
            // attackHeightBox
            // 
            this.attackHeightBox.DecimalPlaces = 1;
            this.attackHeightBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.attackHeightBox.Location = new System.Drawing.Point(128, 60);
            this.attackHeightBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.attackHeightBox.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.attackHeightBox.Size = new System.Drawing.Size(106, 23);
            this.attackHeightBox.Name = "attackHeightBox";
            this.attackGroup.Controls.Add(this.attackHeightBox);
            // 
            // attackLookAtLabel
            // 
            this.attackLookAtLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.attackLookAtLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.attackLookAtLabel.Location = new System.Drawing.Point(12, 97);
            this.attackLookAtLabel.Size = new System.Drawing.Size(110, 17);
            this.attackLookAtLabel.Text = "Look-at height";
            this.attackLookAtLabel.Name = "attackLookAtLabel";
            this.attackGroup.Controls.Add(this.attackLookAtLabel);
            // 
            // attackLookAtBox
            // 
            this.attackLookAtBox.DecimalPlaces = 1;
            this.attackLookAtBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.attackLookAtBox.Location = new System.Drawing.Point(128, 94);
            this.attackLookAtBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.attackLookAtBox.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.attackLookAtBox.Size = new System.Drawing.Size(106, 23);
            this.attackLookAtBox.Name = "attackLookAtBox";
            this.attackGroup.Controls.Add(this.attackLookAtBox);
            // 
            // attackAngleLabel
            // 
            this.attackAngleLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.attackAngleLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.attackAngleLabel.Location = new System.Drawing.Point(12, 131);
            this.attackAngleLabel.Size = new System.Drawing.Size(110, 17);
            this.attackAngleLabel.Text = "Angle (degrees)";
            this.attackAngleLabel.Name = "attackAngleLabel";
            this.attackGroup.Controls.Add(this.attackAngleLabel);
            // 
            // attackAngleBox
            // 
            this.attackAngleBox.DecimalPlaces = 1;
            this.attackAngleBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.attackAngleBox.Location = new System.Drawing.Point(128, 128);
            this.attackAngleBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.attackAngleBox.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.attackAngleBox.Size = new System.Drawing.Size(106, 23);
            this.attackAngleBox.Name = "attackAngleBox";
            this.attackGroup.Controls.Add(this.attackAngleBox);
            // 
            // attackFovLabel
            // 
            this.attackFovLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.attackFovLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.attackFovLabel.Location = new System.Drawing.Point(12, 165);
            this.attackFovLabel.Size = new System.Drawing.Size(110, 17);
            this.attackFovLabel.Text = "Field of view";
            this.attackFovLabel.Name = "attackFovLabel";
            this.attackGroup.Controls.Add(this.attackFovLabel);
            // 
            // attackFovBox
            // 
            this.attackFovBox.DecimalPlaces = 1;
            this.attackFovBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.attackFovBox.Location = new System.Drawing.Point(128, 162);
            this.attackFovBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.attackFovBox.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.attackFovBox.Size = new System.Drawing.Size(106, 23);
            this.attackFovBox.Name = "attackFovBox";
            this.attackGroup.Controls.Add(this.attackFovBox);
            // 
            // hitGroup
            // 
            this.hitGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.hitGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.hitGroup.Location = new System.Drawing.Point(256, 4);
            this.hitGroup.Size = new System.Drawing.Size(248, 200);
            this.hitGroup.Text = "When it is hit by the combo";
            this.hitGroup.Name = "hitGroup";
            this.cameraPanel.Controls.Add(this.hitGroup);
            // 
            // hitDistanceLabel
            // 
            this.hitDistanceLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hitDistanceLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.hitDistanceLabel.Location = new System.Drawing.Point(12, 29);
            this.hitDistanceLabel.Size = new System.Drawing.Size(110, 17);
            this.hitDistanceLabel.Text = "Distance";
            this.hitDistanceLabel.Name = "hitDistanceLabel";
            this.hitGroup.Controls.Add(this.hitDistanceLabel);
            // 
            // hitDistanceBox
            // 
            this.hitDistanceBox.DecimalPlaces = 1;
            this.hitDistanceBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hitDistanceBox.Location = new System.Drawing.Point(128, 26);
            this.hitDistanceBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.hitDistanceBox.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.hitDistanceBox.Size = new System.Drawing.Size(106, 23);
            this.hitDistanceBox.Name = "hitDistanceBox";
            this.hitGroup.Controls.Add(this.hitDistanceBox);
            // 
            // hitHeightLabel
            // 
            this.hitHeightLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hitHeightLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.hitHeightLabel.Location = new System.Drawing.Point(12, 63);
            this.hitHeightLabel.Size = new System.Drawing.Size(110, 17);
            this.hitHeightLabel.Text = "Camera height";
            this.hitHeightLabel.Name = "hitHeightLabel";
            this.hitGroup.Controls.Add(this.hitHeightLabel);
            // 
            // hitHeightBox
            // 
            this.hitHeightBox.DecimalPlaces = 1;
            this.hitHeightBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hitHeightBox.Location = new System.Drawing.Point(128, 60);
            this.hitHeightBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.hitHeightBox.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.hitHeightBox.Size = new System.Drawing.Size(106, 23);
            this.hitHeightBox.Name = "hitHeightBox";
            this.hitGroup.Controls.Add(this.hitHeightBox);
            // 
            // hitLookAtLabel
            // 
            this.hitLookAtLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hitLookAtLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.hitLookAtLabel.Location = new System.Drawing.Point(12, 97);
            this.hitLookAtLabel.Size = new System.Drawing.Size(110, 17);
            this.hitLookAtLabel.Text = "Look-at height";
            this.hitLookAtLabel.Name = "hitLookAtLabel";
            this.hitGroup.Controls.Add(this.hitLookAtLabel);
            // 
            // hitLookAtBox
            // 
            this.hitLookAtBox.DecimalPlaces = 1;
            this.hitLookAtBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hitLookAtBox.Location = new System.Drawing.Point(128, 94);
            this.hitLookAtBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.hitLookAtBox.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.hitLookAtBox.Size = new System.Drawing.Size(106, 23);
            this.hitLookAtBox.Name = "hitLookAtBox";
            this.hitGroup.Controls.Add(this.hitLookAtBox);
            // 
            // hitAngleLabel
            // 
            this.hitAngleLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hitAngleLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.hitAngleLabel.Location = new System.Drawing.Point(12, 131);
            this.hitAngleLabel.Size = new System.Drawing.Size(110, 17);
            this.hitAngleLabel.Text = "Angle (degrees)";
            this.hitAngleLabel.Name = "hitAngleLabel";
            this.hitGroup.Controls.Add(this.hitAngleLabel);
            // 
            // hitAngleBox
            // 
            this.hitAngleBox.DecimalPlaces = 1;
            this.hitAngleBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hitAngleBox.Location = new System.Drawing.Point(128, 128);
            this.hitAngleBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.hitAngleBox.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.hitAngleBox.Size = new System.Drawing.Size(106, 23);
            this.hitAngleBox.Name = "hitAngleBox";
            this.hitGroup.Controls.Add(this.hitAngleBox);
            // 
            // hitFovLabel
            // 
            this.hitFovLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hitFovLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.hitFovLabel.Location = new System.Drawing.Point(12, 165);
            this.hitFovLabel.Size = new System.Drawing.Size(110, 17);
            this.hitFovLabel.Text = "Field of view";
            this.hitFovLabel.Name = "hitFovLabel";
            this.hitGroup.Controls.Add(this.hitFovLabel);
            // 
            // hitFovBox
            // 
            this.hitFovBox.DecimalPlaces = 1;
            this.hitFovBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hitFovBox.Location = new System.Drawing.Point(128, 162);
            this.hitFovBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.hitFovBox.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.hitFovBox.Size = new System.Drawing.Size(106, 23);
            this.hitFovBox.Name = "hitFovBox";
            this.hitGroup.Controls.Add(this.hitFovBox);
            // 
            // noteLabel
            // 
            this.noteLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.noteLabel.Location = new System.Drawing.Point(2, 210);
            this.noteLabel.Size = new System.Drawing.Size(500, 34);
            this.noteLabel.Text = "If both fighters are in huge awakening, the game pulls the camera further out.";
            this.noteLabel.Name = "noteLabel";
            this.cameraPanel.Controls.Add(this.noteLabel);
            // 
            // applyHintLabel
            // 
            this.applyHintLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.applyHintLabel.Location = new System.Drawing.Point(2, 11);
            this.applyHintLabel.Size = new System.Drawing.Size(300, 17);
            this.applyHintLabel.Text = "Save the file afterwards to write your edits.";
            this.applyHintLabel.Name = "applyHintLabel";
            this.applyPanel.Controls.Add(this.applyHintLabel);
            // 
            // saveEntryButton
            // 
            this.saveEntryButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.saveEntryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.saveEntryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveEntryButton.ForeColor = System.Drawing.Color.White;
            this.saveEntryButton.Location = new System.Drawing.Point(374, 5);
            this.saveEntryButton.Size = new System.Drawing.Size(130, 28);
            this.saveEntryButton.Text = "Save entry";
            this.saveEntryButton.Name = "saveEntryButton";
            this.saveEntryButton.Click += new System.EventHandler(this.saveEntryButton_Click);
            this.applyPanel.Controls.Add(this.saveEntryButton);
            this.toolTip1.SetToolTip(this.addButton, "Add a copy of the selected entry. Set its characode ID, then click Save entry.");
            this.toolTip1.SetToolTip(this.deleteButton, "Remove the selected entry. That character then uses the normal combo camera.");
            this.toolTip1.SetToolTip(this.characterLabel, "The huge awakening character this camera is for (characode ID). Only characters in huge awakening use this camera.");
            this.toolTip1.SetToolTip(this.characterNameLabel, "Character code of this characode ID in characode.bin.xfbin.");
            this.toolTip1.SetToolTip(this.attackGroup, "Used when this character, in huge awakening, is the one doing the combo.");
            this.toolTip1.SetToolTip(this.attackDistanceLabel, "How far the camera sits from the attacker, along the angle below.");
            this.toolTip1.SetToolTip(this.attackHeightLabel, "How high the camera sits above the attacker.");
            this.toolTip1.SetToolTip(this.attackLookAtLabel, "Height of the point the camera looks at, above the middle of both fighters.");
            this.toolTip1.SetToolTip(this.attackAngleLabel, "Angle of the camera around the attacker, in degrees. The camera turns toward it smoothly.");
            this.toolTip1.SetToolTip(this.attackFovLabel, "Field of view of the camera. Smaller zooms in.");
            this.toolTip1.SetToolTip(this.hitGroup, "Used when this character, in huge awakening, is hit by the other player's combo.");
            this.toolTip1.SetToolTip(this.hitDistanceLabel, "How far the camera sits from the attacker, along the angle below.");
            this.toolTip1.SetToolTip(this.hitHeightLabel, "How high the camera sits above the attacker.");
            this.toolTip1.SetToolTip(this.hitLookAtLabel, "Height of the point the camera looks at, above the middle of both fighters.");
            this.toolTip1.SetToolTip(this.hitAngleLabel, "Angle of the camera around the attacker, in degrees. The camera turns toward it smoothly.");
            this.toolTip1.SetToolTip(this.hitFovLabel, "Field of view of the camera. Smaller zooms in.");
            this.toolTip1.SetToolTip(this.saveEntryButton, "Keep the edits to this entry. Save the file to write them.");
            // 
            // Tool_HugeAwakeComboCameraParamEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 360);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(736, 399);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Huge Awakening Combo Camera Editor";
            this.Load += new System.EventHandler(this.Tool_HugeAwakeComboCameraParamEditor_Load);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Tool_HugeAwakeComboCameraParamEditor";
            ((System.ComponentModel.ISupportInitialize)(this.characterBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.attackDistanceBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.attackHeightBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.attackLookAtBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.attackAngleBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.attackFovBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitDistanceBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitHeightBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitLookAtBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitAngleBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitFovBox)).EndInit();
            this.hitGroup.ResumeLayout(false);
            this.attackGroup.ResumeLayout(false);
            this.applyPanel.ResumeLayout(false);
            this.characterPanel.ResumeLayout(false);
            this.cameraPanel.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.listButtonsPanel.ResumeLayout(false);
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
        private System.Windows.Forms.Panel listButtonsPanel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel cameraPanel;
        private System.Windows.Forms.Panel characterPanel;
        private System.Windows.Forms.Panel applyPanel;
        private System.Windows.Forms.Label characterLabel;
        private System.Windows.Forms.NumericUpDown characterBox;
        private System.Windows.Forms.Label characterNameLabel;
        private System.Windows.Forms.GroupBox attackGroup;
        private System.Windows.Forms.Label attackDistanceLabel;
        private System.Windows.Forms.NumericUpDown attackDistanceBox;
        private System.Windows.Forms.Label attackHeightLabel;
        private System.Windows.Forms.NumericUpDown attackHeightBox;
        private System.Windows.Forms.Label attackLookAtLabel;
        private System.Windows.Forms.NumericUpDown attackLookAtBox;
        private System.Windows.Forms.Label attackAngleLabel;
        private System.Windows.Forms.NumericUpDown attackAngleBox;
        private System.Windows.Forms.Label attackFovLabel;
        private System.Windows.Forms.NumericUpDown attackFovBox;
        private System.Windows.Forms.GroupBox hitGroup;
        private System.Windows.Forms.Label hitDistanceLabel;
        private System.Windows.Forms.NumericUpDown hitDistanceBox;
        private System.Windows.Forms.Label hitHeightLabel;
        private System.Windows.Forms.NumericUpDown hitHeightBox;
        private System.Windows.Forms.Label hitLookAtLabel;
        private System.Windows.Forms.NumericUpDown hitLookAtBox;
        private System.Windows.Forms.Label hitAngleLabel;
        private System.Windows.Forms.NumericUpDown hitAngleBox;
        private System.Windows.Forms.Label hitFovLabel;
        private System.Windows.Forms.NumericUpDown hitFovBox;
        private System.Windows.Forms.Label noteLabel;
        private System.Windows.Forms.Label applyHintLabel;
        private System.Windows.Forms.Button saveEntryButton;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
