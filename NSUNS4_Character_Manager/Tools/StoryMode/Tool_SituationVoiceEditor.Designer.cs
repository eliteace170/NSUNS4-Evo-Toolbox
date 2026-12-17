namespace NSUNS4_Character_Manager
{
    partial class Tool_SituationVoiceEditor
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
            this.deleteButton = new System.Windows.Forms.Button();
            this.upButton = new System.Windows.Forms.Button();
            this.downButton = new System.Windows.Forms.Button();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.entryGroup = new System.Windows.Forms.GroupBox();
            this.unusedGroup = new System.Windows.Forms.GroupBox();
            this.applyPanel = new System.Windows.Forms.Panel();
            this.groupStartCheck = new System.Windows.Forms.CheckBox();
            this.battleLabel = new System.Windows.Forms.Label();
            this.battleBox = new System.Windows.Forms.NumericUpDown();
            this.partLabel = new System.Windows.Forms.Label();
            this.partBox = new System.Windows.Forms.NumericUpDown();
            this.triggerLabel = new System.Windows.Forms.Label();
            this.triggerCombo = new System.Windows.Forms.ComboBox();
            this.optionLabel = new System.Windows.Forms.Label();
            this.optionCombo = new System.Windows.Forms.ComboBox();
            this.valueLabel = new System.Windows.Forms.Label();
            this.valueBox = new System.Windows.Forms.NumericUpDown();
            this.characterLabel = new System.Windows.Forms.Label();
            this.characterBox = new System.Windows.Forms.NumericUpDown();
            this.characterNameLabel = new System.Windows.Forms.Label();
            this.messageLabel = new System.Windows.Forms.Label();
            this.messageBox = new System.Windows.Forms.TextBox();
            this.displayLabel = new System.Windows.Forms.Label();
            this.displayCombo = new System.Windows.Forms.ComboBox();
            this.modeLabel = new System.Windows.Forms.Label();
            this.modeBox = new System.Windows.Forms.NumericUpDown();
            this.priorityLabel = new System.Windows.Forms.Label();
            this.priorityBox = new System.Windows.Forms.NumericUpDown();
            this.playedLabel = new System.Windows.Forms.Label();
            this.playedBox = new System.Windows.Forms.NumericUpDown();
            this.applyHintLabel = new System.Windows.Forms.Label();
            this.saveEntryButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.searchPanel.SuspendLayout();
            this.listButtonsPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.entryGroup.SuspendLayout();
            this.unusedGroup.SuspendLayout();
            this.applyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.battleBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.partBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.valueBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.characterBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.modeBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.priorityBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.playedBox)).BeginInit();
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
            this.statusStrip1.Location = new System.Drawing.Point(0, 488);
            this.statusStrip1.Size = new System.Drawing.Size(900, 22);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            // 
            // statusLabel
            // 
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open situationVoice.bin.xfbin to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Name = "statusLabel";
            // 
            // leftPanel
            // 
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Padding = new System.Windows.Forms.Padding(8, 6, 4, 6);
            this.leftPanel.Size = new System.Drawing.Size(420, 464);
            this.leftPanel.Name = "leftPanel";
            // 
            // entryList
            // 
            this.entryList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entryList.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.entryList.FormattingEnabled = true;
            this.entryList.HorizontalScrollbar = true;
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
            this.countLabel.Size = new System.Drawing.Size(408, 22);
            this.countLabel.Text = "No file open";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.countLabel.Name = "countLabel";
            this.leftPanel.Controls.Add(this.countLabel);
            // 
            // searchPanel
            // 
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.searchPanel.Size = new System.Drawing.Size(408, 30);
            this.searchPanel.Name = "searchPanel";
            this.leftPanel.Controls.Add(this.searchPanel);
            // 
            // searchBox
            // 
            this.searchBox.Location = new System.Drawing.Point(0, 4);
            this.searchBox.Size = new System.Drawing.Size(348, 23);
            this.searchBox.Name = "searchBox";
            this.searchBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchBox_KeyDown);
            this.searchPanel.Controls.Add(this.searchBox);
            // 
            // findButton
            // 
            this.findButton.Location = new System.Drawing.Point(352, 3);
            this.findButton.Size = new System.Drawing.Size(56, 25);
            this.findButton.Text = "Find";
            this.findButton.UseVisualStyleBackColor = true;
            this.findButton.Name = "findButton";
            this.findButton.Click += new System.EventHandler(this.findButton_Click);
            this.searchPanel.Controls.Add(this.findButton);
            // 
            // listButtonsPanel
            // 
            this.listButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listButtonsPanel.Size = new System.Drawing.Size(408, 36);
            this.listButtonsPanel.Name = "listButtonsPanel";
            this.leftPanel.Controls.Add(this.listButtonsPanel);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(0, 4);
            this.addButton.Size = new System.Drawing.Size(74, 28);
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Name = "addButton";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            this.listButtonsPanel.Controls.Add(this.addButton);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(78, 4);
            this.deleteButton.Size = new System.Drawing.Size(74, 28);
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            this.listButtonsPanel.Controls.Add(this.deleteButton);
            // 
            // upButton
            // 
            this.upButton.Location = new System.Drawing.Point(156, 4);
            this.upButton.Size = new System.Drawing.Size(82, 28);
            this.upButton.Text = "Move up";
            this.upButton.UseVisualStyleBackColor = true;
            this.upButton.Name = "upButton";
            this.upButton.Click += new System.EventHandler(this.upButton_Click);
            this.listButtonsPanel.Controls.Add(this.upButton);
            // 
            // downButton
            // 
            this.downButton.Location = new System.Drawing.Point(242, 4);
            this.downButton.Size = new System.Drawing.Size(82, 28);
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
            // entryGroup
            // 
            this.entryGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entryGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.entryGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.entryGroup.Text = "Voice line";
            this.entryGroup.Name = "entryGroup";
            this.rightPanel.Controls.Add(this.entryGroup);
            // 
            // unusedGroup
            // 
            this.unusedGroup.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.unusedGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.unusedGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.unusedGroup.Size = new System.Drawing.Size(460, 54);
            this.unusedGroup.Text = "Unused (the game overwrites it while playing)";
            this.unusedGroup.Name = "unusedGroup";
            this.rightPanel.Controls.Add(this.unusedGroup);
            // 
            // applyPanel
            // 
            this.applyPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.applyPanel.Size = new System.Drawing.Size(460, 38);
            this.applyPanel.Name = "applyPanel";
            this.rightPanel.Controls.Add(this.applyPanel);
            // 
            // groupStartCheck
            // 
            this.groupStartCheck.AutoSize = true;
            this.groupStartCheck.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupStartCheck.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupStartCheck.Location = new System.Drawing.Point(14, 26);
            this.groupStartCheck.Text = "First line of a battle";
            this.groupStartCheck.Name = "groupStartCheck";
            this.groupStartCheck.CheckedChanged += new System.EventHandler(this.groupStartCheck_CheckedChanged);
            this.entryGroup.Controls.Add(this.groupStartCheck);
            // 
            // battleLabel
            // 
            this.battleLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.battleLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.battleLabel.Location = new System.Drawing.Point(180, 29);
            this.battleLabel.Size = new System.Drawing.Size(44, 17);
            this.battleLabel.Text = "Battle";
            this.battleLabel.Name = "battleLabel";
            this.entryGroup.Controls.Add(this.battleLabel);
            // 
            // battleBox
            // 
            this.battleBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.battleBox.Location = new System.Drawing.Point(226, 26);
            this.battleBox.Maximum = new decimal(new int[] { 9998, 0, 0, 0 });
            this.battleBox.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.battleBox.Size = new System.Drawing.Size(70, 23);
            this.battleBox.Name = "battleBox";
            this.entryGroup.Controls.Add(this.battleBox);
            // 
            // partLabel
            // 
            this.partLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.partLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.partLabel.Location = new System.Drawing.Point(306, 29);
            this.partLabel.Size = new System.Drawing.Size(34, 17);
            this.partLabel.Text = "Part";
            this.partLabel.Name = "partLabel";
            this.entryGroup.Controls.Add(this.partLabel);
            // 
            // partBox
            // 
            this.partBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.partBox.Location = new System.Drawing.Point(342, 26);
            this.partBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.partBox.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.partBox.Size = new System.Drawing.Size(60, 23);
            this.partBox.Name = "partBox";
            this.entryGroup.Controls.Add(this.partBox);
            // 
            // triggerLabel
            // 
            this.triggerLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.triggerLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.triggerLabel.Location = new System.Drawing.Point(14, 65);
            this.triggerLabel.Size = new System.Drawing.Size(100, 17);
            this.triggerLabel.Text = "Trigger";
            this.triggerLabel.Name = "triggerLabel";
            this.entryGroup.Controls.Add(this.triggerLabel);
            // 
            // triggerCombo
            // 
            this.triggerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.triggerCombo.DropDownWidth = 300;
            this.triggerCombo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.triggerCombo.FormattingEnabled = true;
            this.triggerCombo.Location = new System.Drawing.Point(124, 62);
            this.triggerCombo.MaxDropDownItems = 20;
            this.triggerCombo.Size = new System.Drawing.Size(300, 23);
            this.triggerCombo.Name = "triggerCombo";
            this.entryGroup.Controls.Add(this.triggerCombo);
            this.triggerCombo.Items.AddRange(new object[] {
            "0 - Follow-up (after the line above)",
            "1 - Battle time reached (Value = frames)",
            "2 - Enemy health at or below Value",
            "3 - Player health at or below Value",
            "4 - Started by the battle script",
            "5 - Player support 1 enters",
            "6 - Player support 2 enters",
            "7 - Enemy support 1 enters",
            "8 - Enemy support 2 enters",
            "9 - Player uses a jutsu",
            "10 - Enemy uses a jutsu",
            "11 - Player uses an ultimate",
            "12 - Enemy uses an ultimate",
            "13 - Player's jutsu hits",
            "14 - Enemy's jutsu hits",
            "15 - Player support 1's jutsu hits",
            "16 - Player support 2's jutsu hits",
            "17 - Enemy support 1's jutsu hits",
            "18 - Enemy support 2's jutsu hits",
            "19 - Player plays animation Value",
            "20 - Enemy plays animation Value",
            "21 - Player's awakening becomes usable",
            "22 - Enemy's awakening becomes usable",
            "23 - Player awakens",
            "24 - Enemy awakens",
            "25 - Player support 2 is out",
            "26 - Right away",
            "27 - Player hasn't attacked after Value frames"});
            // 
            // optionLabel
            // 
            this.optionLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.optionLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.optionLabel.Location = new System.Drawing.Point(14, 99);
            this.optionLabel.Size = new System.Drawing.Size(100, 17);
            this.optionLabel.Text = "Option";
            this.optionLabel.Name = "optionLabel";
            this.entryGroup.Controls.Add(this.optionLabel);
            // 
            // optionCombo
            // 
            this.optionCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.optionCombo.DropDownWidth = 300;
            this.optionCombo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.optionCombo.FormattingEnabled = true;
            this.optionCombo.Location = new System.Drawing.Point(124, 96);
            this.optionCombo.Size = new System.Drawing.Size(300, 23);
            this.optionCombo.Name = "optionCombo";
            this.entryGroup.Controls.Add(this.optionCombo);
            this.optionCombo.Items.AddRange(new object[] {
            "0 - None",
            "1 - Wait Value frames before speaking",
            "26 - Player support 2 leaves after the line",
            "28 - Jutsu number must equal Value"});
            // 
            // valueLabel
            // 
            this.valueLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.valueLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.valueLabel.Location = new System.Drawing.Point(14, 133);
            this.valueLabel.Size = new System.Drawing.Size(100, 17);
            this.valueLabel.Text = "Value";
            this.valueLabel.Name = "valueLabel";
            this.entryGroup.Controls.Add(this.valueLabel);
            // 
            // valueBox
            // 
            this.valueBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.valueBox.Location = new System.Drawing.Point(124, 130);
            this.valueBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.valueBox.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.valueBox.Size = new System.Drawing.Size(100, 23);
            this.valueBox.Name = "valueBox";
            this.entryGroup.Controls.Add(this.valueBox);
            // 
            // characterLabel
            // 
            this.characterLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.characterLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.characterLabel.Location = new System.Drawing.Point(14, 167);
            this.characterLabel.Size = new System.Drawing.Size(100, 17);
            this.characterLabel.Text = "Character";
            this.characterLabel.Name = "characterLabel";
            this.entryGroup.Controls.Add(this.characterLabel);
            // 
            // characterBox
            // 
            this.characterBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.characterBox.Location = new System.Drawing.Point(124, 164);
            this.characterBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.characterBox.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.characterBox.Size = new System.Drawing.Size(100, 23);
            this.characterBox.Name = "characterBox";
            this.characterBox.ValueChanged += new System.EventHandler(this.characterBox_ValueChanged);
            this.entryGroup.Controls.Add(this.characterBox);
            // 
            // characterNameLabel
            // 
            this.characterNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.characterNameLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.characterNameLabel.Location = new System.Drawing.Point(230, 167);
            this.characterNameLabel.Size = new System.Drawing.Size(190, 17);
            this.characterNameLabel.Name = "characterNameLabel";
            this.entryGroup.Controls.Add(this.characterNameLabel);
            // 
            // messageLabel
            // 
            this.messageLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.messageLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.messageLabel.Location = new System.Drawing.Point(14, 201);
            this.messageLabel.Size = new System.Drawing.Size(100, 17);
            this.messageLabel.Text = "Message ID";
            this.messageLabel.Name = "messageLabel";
            this.entryGroup.Controls.Add(this.messageLabel);
            // 
            // messageBox
            // 
            this.messageBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.messageBox.Location = new System.Drawing.Point(124, 198);
            this.messageBox.MaxLength = 255;
            this.messageBox.Size = new System.Drawing.Size(300, 23);
            this.messageBox.Name = "messageBox";
            this.entryGroup.Controls.Add(this.messageBox);
            // 
            // displayLabel
            // 
            this.displayLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.displayLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.displayLabel.Location = new System.Drawing.Point(14, 235);
            this.displayLabel.Size = new System.Drawing.Size(100, 17);
            this.displayLabel.Text = "Display";
            this.displayLabel.Name = "displayLabel";
            this.entryGroup.Controls.Add(this.displayLabel);
            // 
            // displayCombo
            // 
            this.displayCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.displayCombo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.displayCombo.FormattingEnabled = true;
            this.displayCombo.Location = new System.Drawing.Point(124, 232);
            this.displayCombo.Size = new System.Drawing.Size(200, 23);
            this.displayCombo.Name = "displayCombo";
            this.entryGroup.Controls.Add(this.displayCombo);
            this.displayCombo.Items.AddRange(new object[] {
            "0 - Normal (100 frames)",
            "1 - Long (120 frames)"});
            // 
            // modeLabel
            // 
            this.modeLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.modeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.modeLabel.Location = new System.Drawing.Point(14, 269);
            this.modeLabel.Size = new System.Drawing.Size(100, 17);
            this.modeLabel.Text = "Line mode";
            this.modeLabel.Name = "modeLabel";
            this.entryGroup.Controls.Add(this.modeLabel);
            // 
            // modeBox
            // 
            this.modeBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.modeBox.Location = new System.Drawing.Point(124, 266);
            this.modeBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.modeBox.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.modeBox.Size = new System.Drawing.Size(100, 23);
            this.modeBox.Name = "modeBox";
            this.entryGroup.Controls.Add(this.modeBox);
            // 
            // priorityLabel
            // 
            this.priorityLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.priorityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.priorityLabel.Location = new System.Drawing.Point(14, 303);
            this.priorityLabel.Size = new System.Drawing.Size(100, 17);
            this.priorityLabel.Text = "Priority";
            this.priorityLabel.Name = "priorityLabel";
            this.entryGroup.Controls.Add(this.priorityLabel);
            // 
            // priorityBox
            // 
            this.priorityBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.priorityBox.Location = new System.Drawing.Point(124, 300);
            this.priorityBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.priorityBox.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.priorityBox.Size = new System.Drawing.Size(100, 23);
            this.priorityBox.Name = "priorityBox";
            this.entryGroup.Controls.Add(this.priorityBox);
            // 
            // playedLabel
            // 
            this.playedLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.playedLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.playedLabel.Location = new System.Drawing.Point(12, 25);
            this.playedLabel.Size = new System.Drawing.Size(90, 17);
            this.playedLabel.Text = "Played flag";
            this.playedLabel.Name = "playedLabel";
            this.unusedGroup.Controls.Add(this.playedLabel);
            // 
            // playedBox
            // 
            this.playedBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.playedBox.Location = new System.Drawing.Point(124, 22);
            this.playedBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.playedBox.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.playedBox.Size = new System.Drawing.Size(100, 23);
            this.playedBox.Name = "playedBox";
            this.unusedGroup.Controls.Add(this.playedBox);
            // 
            // applyHintLabel
            // 
            this.applyHintLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.applyHintLabel.Location = new System.Drawing.Point(2, 11);
            this.applyHintLabel.Size = new System.Drawing.Size(280, 17);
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
            this.saveEntryButton.Location = new System.Drawing.Point(328, 5);
            this.saveEntryButton.Size = new System.Drawing.Size(130, 28);
            this.saveEntryButton.Text = "Save entry";
            this.saveEntryButton.Name = "saveEntryButton";
            this.saveEntryButton.Click += new System.EventHandler(this.saveEntryButton_Click);
            this.applyPanel.Controls.Add(this.saveEntryButton);
            this.toolTip1.SetToolTip(this.searchBox, "Type part of a message ID (e.g. b0402) and press Enter.");
            this.toolTip1.SetToolTip(this.addButton, "Insert a copy of the selected line right after it.");
            this.toolTip1.SetToolTip(this.deleteButton, "Remove the selected line.");
            this.toolTip1.SetToolTip(this.upButton, "Move the selected line up. Order matters: follow-up lines belong to the line above them.");
            this.toolTip1.SetToolTip(this.downButton, "Move the selected line down.");
            this.toolTip1.SetToolTip(this.groupStartCheck, "Starts the lines of one battle. The game finds it by battle and part number, then reads every following line until the next first line.");
            this.toolTip1.SetToolTip(this.battleLabel, "Battle number the game looks for (story boss fights 0-31, Road to Boruto 200 and up).");
            this.toolTip1.SetToolTip(this.partLabel, "Part of that battle (phase).");
            this.toolTip1.SetToolTip(this.triggerLabel, "What makes the line play.");
            this.toolTip1.SetToolTip(this.optionLabel, "Extra rule for the line.");
            this.toolTip1.SetToolTip(this.valueLabel, "Number used by the trigger and option: frames, health, animation or jutsu number.");
            this.toolTip1.SetToolTip(this.characterLabel, "Characode ID the trigger checks (jutsu, ultimate, hit, animation and awakening triggers). 0 = any character.");
            this.toolTip1.SetToolTip(this.messageLabel, "Message ID of the line (messageInfo). Its subtitle and voice play.");
            this.toolTip1.SetToolTip(this.displayLabel, "How long the subtitle stays up.");
            this.toolTip1.SetToolTip(this.modeLabel, "Passed to the subtitle system (plus 1). Stock lines use 0.");
            this.toolTip1.SetToolTip(this.priorityLabel, "A line only plays if its priority is at least that of the line already playing.");
            this.toolTip1.SetToolTip(this.playedLabel, "Set by the game once the line has played. Stock files use 0.");
            this.toolTip1.SetToolTip(this.saveEntryButton, "Keep the edits to this line. Save the file to write them.");
            // 
            // Tool_SituationVoiceEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 510);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(916, 549);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Situation Voice Editor";
            this.Load += new System.EventHandler(this.Tool_SituationVoiceEditor_Load);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Tool_SituationVoiceEditor";
            ((System.ComponentModel.ISupportInitialize)(this.battleBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.partBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.valueBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.characterBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.modeBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.priorityBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.playedBox)).EndInit();
            this.applyPanel.ResumeLayout(false);
            this.unusedGroup.ResumeLayout(false);
            this.entryGroup.ResumeLayout(false);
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
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button upButton;
        private System.Windows.Forms.Button downButton;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.GroupBox entryGroup;
        private System.Windows.Forms.GroupBox unusedGroup;
        private System.Windows.Forms.Panel applyPanel;
        private System.Windows.Forms.CheckBox groupStartCheck;
        private System.Windows.Forms.Label battleLabel;
        private System.Windows.Forms.NumericUpDown battleBox;
        private System.Windows.Forms.Label partLabel;
        private System.Windows.Forms.NumericUpDown partBox;
        private System.Windows.Forms.Label triggerLabel;
        private System.Windows.Forms.ComboBox triggerCombo;
        private System.Windows.Forms.Label optionLabel;
        private System.Windows.Forms.ComboBox optionCombo;
        private System.Windows.Forms.Label valueLabel;
        private System.Windows.Forms.NumericUpDown valueBox;
        private System.Windows.Forms.Label characterLabel;
        private System.Windows.Forms.NumericUpDown characterBox;
        private System.Windows.Forms.Label characterNameLabel;
        private System.Windows.Forms.Label messageLabel;
        private System.Windows.Forms.TextBox messageBox;
        private System.Windows.Forms.Label displayLabel;
        private System.Windows.Forms.ComboBox displayCombo;
        private System.Windows.Forms.Label modeLabel;
        private System.Windows.Forms.NumericUpDown modeBox;
        private System.Windows.Forms.Label priorityLabel;
        private System.Windows.Forms.NumericUpDown priorityBox;
        private System.Windows.Forms.Label playedLabel;
        private System.Windows.Forms.NumericUpDown playedBox;
        private System.Windows.Forms.Label applyHintLabel;
        private System.Windows.Forms.Button saveEntryButton;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
