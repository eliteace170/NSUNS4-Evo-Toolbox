namespace NSUNS4_Character_Manager
{
    partial class Tool_SurvivalParamEditor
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
            this.upButton = new System.Windows.Forms.Button();
            this.downButton = new System.Windows.Forms.Button();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.courseGroup = new System.Windows.Forms.GroupBox();
            this.idLabel = new System.Windows.Forms.Label();
            this.idBox = new System.Windows.Forms.TextBox();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.rankLabel = new System.Windows.Forms.Label();
            this.rankCombo = new System.Windows.Forms.ComboBox();
            this.orderLabel = new System.Windows.Forms.Label();
            this.orderBox = new System.Windows.Forms.NumericUpDown();
            this.flagLabel = new System.Windows.Forms.Label();
            this.flagBox = new System.Windows.Forms.NumericUpDown();
            this.ruleLabel = new System.Windows.Forms.Label();
            this.ruleCombo = new System.Windows.Forms.ComboBox();
            this.ruleNoteLabel = new System.Windows.Forms.Label();
            this.battlesGroup = new System.Windows.Forms.GroupBox();
            this.battleLabel1 = new System.Windows.Forms.Label();
            this.battleBox1 = new System.Windows.Forms.TextBox();
            this.battleLabel2 = new System.Windows.Forms.Label();
            this.battleBox2 = new System.Windows.Forms.TextBox();
            this.battleLabel3 = new System.Windows.Forms.Label();
            this.battleBox3 = new System.Windows.Forms.TextBox();
            this.battleLabel4 = new System.Windows.Forms.Label();
            this.battleBox4 = new System.Windows.Forms.TextBox();
            this.battleLabel5 = new System.Windows.Forms.Label();
            this.battleBox5 = new System.Windows.Forms.TextBox();
            this.battleLabel6 = new System.Windows.Forms.Label();
            this.battleBox6 = new System.Windows.Forms.TextBox();
            this.battleLabel7 = new System.Windows.Forms.Label();
            this.battleBox7 = new System.Windows.Forms.TextBox();
            this.battleLabel8 = new System.Windows.Forms.Label();
            this.battleBox8 = new System.Windows.Forms.TextBox();
            this.battleLabel9 = new System.Windows.Forms.Label();
            this.battleBox9 = new System.Windows.Forms.TextBox();
            this.battleLabel10 = new System.Windows.Forms.Label();
            this.battleBox10 = new System.Windows.Forms.TextBox();
            this.battleLabel11 = new System.Windows.Forms.Label();
            this.battleBox11 = new System.Windows.Forms.TextBox();
            this.battleLabel12 = new System.Windows.Forms.Label();
            this.battleBox12 = new System.Windows.Forms.TextBox();
            this.unusedGroup = new System.Windows.Forms.GroupBox();
            this.unused1Label = new System.Windows.Forms.Label();
            this.unused1Box = new System.Windows.Forms.NumericUpDown();
            this.unused2Label = new System.Windows.Forms.Label();
            this.unused2Box = new System.Windows.Forms.NumericUpDown();
            this.unused3Label = new System.Windows.Forms.Label();
            this.unused3Box = new System.Windows.Forms.NumericUpDown();
            this.saveEntryButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.listButtonsPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.courseGroup.SuspendLayout();
            this.battlesGroup.SuspendLayout();
            this.unusedGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.flagBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused1Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused2Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused3Box)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(860, 24);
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
            this.statusStrip1.Size = new System.Drawing.Size(860, 22);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            // 
            // statusLabel
            // 
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open survivalParam.xfbin (data/duel/WIN64) to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Name = "statusLabel";
            // 
            // leftPanel
            // 
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Padding = new System.Windows.Forms.Padding(8, 6, 4, 6);
            this.leftPanel.Size = new System.Drawing.Size(290, 464);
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
            // listButtonsPanel
            // 
            this.listButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listButtonsPanel.Size = new System.Drawing.Size(278, 66);
            this.listButtonsPanel.Name = "listButtonsPanel";
            this.leftPanel.Controls.Add(this.listButtonsPanel);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(0, 4);
            this.addButton.Size = new System.Drawing.Size(136, 28);
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Name = "addButton";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            this.listButtonsPanel.Controls.Add(this.addButton);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(140, 4);
            this.deleteButton.Size = new System.Drawing.Size(136, 28);
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            this.listButtonsPanel.Controls.Add(this.deleteButton);
            // 
            // upButton
            // 
            this.upButton.Location = new System.Drawing.Point(0, 36);
            this.upButton.Size = new System.Drawing.Size(136, 28);
            this.upButton.Text = "Move up";
            this.upButton.UseVisualStyleBackColor = true;
            this.upButton.Name = "upButton";
            this.upButton.Click += new System.EventHandler(this.upButton_Click);
            this.listButtonsPanel.Controls.Add(this.upButton);
            // 
            // downButton
            // 
            this.downButton.Location = new System.Drawing.Point(140, 36);
            this.downButton.Size = new System.Drawing.Size(136, 28);
            this.downButton.Text = "Move down";
            this.downButton.UseVisualStyleBackColor = true;
            this.downButton.Name = "downButton";
            this.downButton.Click += new System.EventHandler(this.downButton_Click);
            this.listButtonsPanel.Controls.Add(this.downButton);
            // 
            // rightPanel
            // 
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Padding = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.rightPanel.Name = "rightPanel";
            // 
            // courseGroup
            // 
            this.courseGroup.Location = new System.Drawing.Point(4, 6);
            this.courseGroup.Size = new System.Drawing.Size(558, 166);
            this.courseGroup.Text = "Course";
            this.courseGroup.Name = "courseGroup";
            this.rightPanel.Controls.Add(this.courseGroup);
            // 
            // idLabel
            // 
            this.idLabel.Location = new System.Drawing.Point(12, 25);
            this.idLabel.Size = new System.Drawing.Size(110, 17);
            this.idLabel.Text = "Course ID";
            this.idLabel.Name = "idLabel";
            this.courseGroup.Controls.Add(this.idLabel);
            // 
            // idBox
            // 
            this.idBox.Location = new System.Drawing.Point(126, 22);
            this.idBox.MaxLength = 63;
            this.idBox.Size = new System.Drawing.Size(150, 23);
            this.idBox.Name = "idBox";
            this.courseGroup.Controls.Add(this.idBox);
            // 
            // nameLabel
            // 
            this.nameLabel.Location = new System.Drawing.Point(290, 25);
            this.nameLabel.Size = new System.Drawing.Size(110, 17);
            this.nameLabel.Text = "Name message ID";
            this.nameLabel.Name = "nameLabel";
            this.courseGroup.Controls.Add(this.nameLabel);
            // 
            // nameBox
            // 
            this.nameBox.Location = new System.Drawing.Point(404, 22);
            this.nameBox.MaxLength = 63;
            this.nameBox.Size = new System.Drawing.Size(142, 23);
            this.nameBox.Name = "nameBox";
            this.courseGroup.Controls.Add(this.nameBox);
            // 
            // rankLabel
            // 
            this.rankLabel.Location = new System.Drawing.Point(12, 55);
            this.rankLabel.Size = new System.Drawing.Size(110, 17);
            this.rankLabel.Text = "Rank";
            this.rankLabel.Name = "rankLabel";
            this.courseGroup.Controls.Add(this.rankLabel);
            // 
            // rankCombo
            // 
            this.rankCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.rankCombo.DropDownWidth = 360;
            this.rankCombo.FormattingEnabled = true;
            this.rankCombo.Location = new System.Drawing.Point(126, 52);
            this.rankCombo.Size = new System.Drawing.Size(420, 23);
            this.rankCombo.Name = "rankCombo";
            this.courseGroup.Controls.Add(this.rankCombo);
            this.rankCombo.Items.AddRange(new object[] {
            "0 - No rank",
            "1 - Rank 1 (open from the start)",
            "2 - Rank 2 (opens when every rank 1 course is cleared)",
            "3 - Rank 3 (opens when every rank 2 course is cleared)",
            "4 - Ultimate (plays the BATTLE_ULTIMATE_ battles)"});
            // 
            // orderLabel
            // 
            this.orderLabel.Location = new System.Drawing.Point(12, 85);
            this.orderLabel.Size = new System.Drawing.Size(110, 17);
            this.orderLabel.Text = "List order";
            this.orderLabel.Name = "orderLabel";
            this.courseGroup.Controls.Add(this.orderLabel);
            // 
            // orderBox
            // 
            this.orderBox.Location = new System.Drawing.Point(126, 82);
            this.orderBox.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.orderBox.Minimum = new decimal(new int[] { 999, 0, 0, -2147483648 });
            this.orderBox.Size = new System.Drawing.Size(80, 23);
            this.orderBox.Name = "orderBox";
            this.courseGroup.Controls.Add(this.orderBox);
            // 
            // flagLabel
            // 
            this.flagLabel.Location = new System.Drawing.Point(290, 85);
            this.flagLabel.Size = new System.Drawing.Size(110, 17);
            this.flagLabel.Text = "Clear flag";
            this.flagLabel.Name = "flagLabel";
            this.courseGroup.Controls.Add(this.flagLabel);
            // 
            // flagBox
            // 
            this.flagBox.Location = new System.Drawing.Point(404, 82);
            this.flagBox.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.flagBox.Size = new System.Drawing.Size(80, 23);
            this.flagBox.Name = "flagBox";
            this.courseGroup.Controls.Add(this.flagBox);
            // 
            // ruleLabel
            // 
            this.ruleLabel.Location = new System.Drawing.Point(12, 115);
            this.ruleLabel.Size = new System.Drawing.Size(110, 17);
            this.ruleLabel.Text = "Special rule";
            this.ruleLabel.Name = "ruleLabel";
            this.courseGroup.Controls.Add(this.ruleLabel);
            // 
            // ruleCombo
            // 
            this.ruleCombo.FormattingEnabled = true;
            this.ruleCombo.Location = new System.Drawing.Point(126, 112);
            this.ruleCombo.MaxLength = 63;
            this.ruleCombo.Size = new System.Drawing.Size(250, 23);
            this.ruleCombo.Name = "ruleCombo";
            this.courseGroup.Controls.Add(this.ruleCombo);
            this.ruleCombo.Items.AddRange(new object[] {
            "",
            "NOT_GUARD",
            "BREAK_UP",
            "ATK_UP_TWICE",
            "HEAL_CHAKRA_UP",
            "TOURNAMENT_TIME_30",
            "THROW_ATK_UP",
            "ALWAYS_CHAKRA_DOWN",
            "CHAKRACHARGE_USE_LIFE_DOWN",
            "SKILL_ATK_UP",
            "ENM_ABSORPTION_LIFE",
            "ALWAYS_USE_AWAKE"});
            // 
            // ruleNoteLabel
            // 
            this.ruleNoteLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.ruleNoteLabel.Location = new System.Drawing.Point(382, 115);
            this.ruleNoteLabel.Size = new System.Drawing.Size(170, 40);
            this.ruleNoteLabel.Text = "Empty = no special rule";
            this.ruleNoteLabel.Name = "ruleNoteLabel";
            this.courseGroup.Controls.Add(this.ruleNoteLabel);
            // 
            // battlesGroup
            // 
            this.battlesGroup.Location = new System.Drawing.Point(4, 176);
            this.battlesGroup.Size = new System.Drawing.Size(558, 214);
            this.battlesGroup.Text = "Battles (played in order; the list ends at the first empty box)";
            this.battlesGroup.Name = "battlesGroup";
            this.rightPanel.Controls.Add(this.battlesGroup);
            // 
            // battleLabel1
            // 
            this.battleLabel1.Location = new System.Drawing.Point(12, 27);
            this.battleLabel1.Size = new System.Drawing.Size(62, 17);
            this.battleLabel1.Text = "Battle 1";
            this.battleLabel1.Name = "battleLabel1";
            this.battlesGroup.Controls.Add(this.battleLabel1);
            // 
            // battleBox1
            // 
            this.battleBox1.Location = new System.Drawing.Point(78, 24);
            this.battleBox1.MaxLength = 63;
            this.battleBox1.Size = new System.Drawing.Size(190, 23);
            this.battleBox1.Name = "battleBox1";
            this.battlesGroup.Controls.Add(this.battleBox1);
            // 
            // battleLabel2
            // 
            this.battleLabel2.Location = new System.Drawing.Point(12, 58);
            this.battleLabel2.Size = new System.Drawing.Size(62, 17);
            this.battleLabel2.Text = "Battle 2";
            this.battleLabel2.Name = "battleLabel2";
            this.battlesGroup.Controls.Add(this.battleLabel2);
            // 
            // battleBox2
            // 
            this.battleBox2.Location = new System.Drawing.Point(78, 55);
            this.battleBox2.MaxLength = 63;
            this.battleBox2.Size = new System.Drawing.Size(190, 23);
            this.battleBox2.Name = "battleBox2";
            this.battlesGroup.Controls.Add(this.battleBox2);
            // 
            // battleLabel3
            // 
            this.battleLabel3.Location = new System.Drawing.Point(12, 89);
            this.battleLabel3.Size = new System.Drawing.Size(62, 17);
            this.battleLabel3.Text = "Battle 3";
            this.battleLabel3.Name = "battleLabel3";
            this.battlesGroup.Controls.Add(this.battleLabel3);
            // 
            // battleBox3
            // 
            this.battleBox3.Location = new System.Drawing.Point(78, 86);
            this.battleBox3.MaxLength = 63;
            this.battleBox3.Size = new System.Drawing.Size(190, 23);
            this.battleBox3.Name = "battleBox3";
            this.battlesGroup.Controls.Add(this.battleBox3);
            // 
            // battleLabel4
            // 
            this.battleLabel4.Location = new System.Drawing.Point(12, 120);
            this.battleLabel4.Size = new System.Drawing.Size(62, 17);
            this.battleLabel4.Text = "Battle 4";
            this.battleLabel4.Name = "battleLabel4";
            this.battlesGroup.Controls.Add(this.battleLabel4);
            // 
            // battleBox4
            // 
            this.battleBox4.Location = new System.Drawing.Point(78, 117);
            this.battleBox4.MaxLength = 63;
            this.battleBox4.Size = new System.Drawing.Size(190, 23);
            this.battleBox4.Name = "battleBox4";
            this.battlesGroup.Controls.Add(this.battleBox4);
            // 
            // battleLabel5
            // 
            this.battleLabel5.Location = new System.Drawing.Point(12, 151);
            this.battleLabel5.Size = new System.Drawing.Size(62, 17);
            this.battleLabel5.Text = "Battle 5";
            this.battleLabel5.Name = "battleLabel5";
            this.battlesGroup.Controls.Add(this.battleLabel5);
            // 
            // battleBox5
            // 
            this.battleBox5.Location = new System.Drawing.Point(78, 148);
            this.battleBox5.MaxLength = 63;
            this.battleBox5.Size = new System.Drawing.Size(190, 23);
            this.battleBox5.Name = "battleBox5";
            this.battlesGroup.Controls.Add(this.battleBox5);
            // 
            // battleLabel6
            // 
            this.battleLabel6.Location = new System.Drawing.Point(12, 182);
            this.battleLabel6.Size = new System.Drawing.Size(62, 17);
            this.battleLabel6.Text = "Battle 6";
            this.battleLabel6.Name = "battleLabel6";
            this.battlesGroup.Controls.Add(this.battleLabel6);
            // 
            // battleBox6
            // 
            this.battleBox6.Location = new System.Drawing.Point(78, 179);
            this.battleBox6.MaxLength = 63;
            this.battleBox6.Size = new System.Drawing.Size(190, 23);
            this.battleBox6.Name = "battleBox6";
            this.battlesGroup.Controls.Add(this.battleBox6);
            // 
            // battleLabel7
            // 
            this.battleLabel7.Location = new System.Drawing.Point(288, 27);
            this.battleLabel7.Size = new System.Drawing.Size(62, 17);
            this.battleLabel7.Text = "Battle 7";
            this.battleLabel7.Name = "battleLabel7";
            this.battlesGroup.Controls.Add(this.battleLabel7);
            // 
            // battleBox7
            // 
            this.battleBox7.Location = new System.Drawing.Point(354, 24);
            this.battleBox7.MaxLength = 63;
            this.battleBox7.Size = new System.Drawing.Size(190, 23);
            this.battleBox7.Name = "battleBox7";
            this.battlesGroup.Controls.Add(this.battleBox7);
            // 
            // battleLabel8
            // 
            this.battleLabel8.Location = new System.Drawing.Point(288, 58);
            this.battleLabel8.Size = new System.Drawing.Size(62, 17);
            this.battleLabel8.Text = "Battle 8";
            this.battleLabel8.Name = "battleLabel8";
            this.battlesGroup.Controls.Add(this.battleLabel8);
            // 
            // battleBox8
            // 
            this.battleBox8.Location = new System.Drawing.Point(354, 55);
            this.battleBox8.MaxLength = 63;
            this.battleBox8.Size = new System.Drawing.Size(190, 23);
            this.battleBox8.Name = "battleBox8";
            this.battlesGroup.Controls.Add(this.battleBox8);
            // 
            // battleLabel9
            // 
            this.battleLabel9.Location = new System.Drawing.Point(288, 89);
            this.battleLabel9.Size = new System.Drawing.Size(62, 17);
            this.battleLabel9.Text = "Battle 9";
            this.battleLabel9.Name = "battleLabel9";
            this.battlesGroup.Controls.Add(this.battleLabel9);
            // 
            // battleBox9
            // 
            this.battleBox9.Location = new System.Drawing.Point(354, 86);
            this.battleBox9.MaxLength = 63;
            this.battleBox9.Size = new System.Drawing.Size(190, 23);
            this.battleBox9.Name = "battleBox9";
            this.battlesGroup.Controls.Add(this.battleBox9);
            // 
            // battleLabel10
            // 
            this.battleLabel10.Location = new System.Drawing.Point(288, 120);
            this.battleLabel10.Size = new System.Drawing.Size(62, 17);
            this.battleLabel10.Text = "Battle 10";
            this.battleLabel10.Name = "battleLabel10";
            this.battlesGroup.Controls.Add(this.battleLabel10);
            // 
            // battleBox10
            // 
            this.battleBox10.Location = new System.Drawing.Point(354, 117);
            this.battleBox10.MaxLength = 63;
            this.battleBox10.Size = new System.Drawing.Size(190, 23);
            this.battleBox10.Name = "battleBox10";
            this.battlesGroup.Controls.Add(this.battleBox10);
            // 
            // battleLabel11
            // 
            this.battleLabel11.Location = new System.Drawing.Point(288, 151);
            this.battleLabel11.Size = new System.Drawing.Size(62, 17);
            this.battleLabel11.Text = "Battle 11";
            this.battleLabel11.Name = "battleLabel11";
            this.battlesGroup.Controls.Add(this.battleLabel11);
            // 
            // battleBox11
            // 
            this.battleBox11.Location = new System.Drawing.Point(354, 148);
            this.battleBox11.MaxLength = 63;
            this.battleBox11.Size = new System.Drawing.Size(190, 23);
            this.battleBox11.Name = "battleBox11";
            this.battlesGroup.Controls.Add(this.battleBox11);
            // 
            // battleLabel12
            // 
            this.battleLabel12.Location = new System.Drawing.Point(288, 182);
            this.battleLabel12.Size = new System.Drawing.Size(62, 17);
            this.battleLabel12.Text = "Battle 12";
            this.battleLabel12.Name = "battleLabel12";
            this.battlesGroup.Controls.Add(this.battleLabel12);
            // 
            // battleBox12
            // 
            this.battleBox12.Location = new System.Drawing.Point(354, 179);
            this.battleBox12.MaxLength = 63;
            this.battleBox12.Size = new System.Drawing.Size(190, 23);
            this.battleBox12.Name = "battleBox12";
            this.battlesGroup.Controls.Add(this.battleBox12);
            // 
            // unusedGroup
            // 
            this.unusedGroup.Location = new System.Drawing.Point(4, 394);
            this.unusedGroup.Size = new System.Drawing.Size(380, 58);
            this.unusedGroup.Text = "Unused (the game never reads these)";
            this.unusedGroup.Name = "unusedGroup";
            this.rightPanel.Controls.Add(this.unusedGroup);
            // 
            // unused1Label
            // 
            this.unused1Label.Location = new System.Drawing.Point(10, 27);
            this.unused1Label.Size = new System.Drawing.Size(56, 17);
            this.unused1Label.Text = "Value 1";
            this.unused1Label.Name = "unused1Label";
            this.unusedGroup.Controls.Add(this.unused1Label);
            // 
            // unused1Box
            // 
            this.unused1Box.Location = new System.Drawing.Point(70, 24);
            this.unused1Box.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.unused1Box.Minimum = new decimal(new int[] { 2147483647, 0, 0, -2147483648 });
            this.unused1Box.Size = new System.Drawing.Size(56, 23);
            this.unused1Box.Name = "unused1Box";
            this.unusedGroup.Controls.Add(this.unused1Box);
            // 
            // unused2Label
            // 
            this.unused2Label.Location = new System.Drawing.Point(130, 27);
            this.unused2Label.Size = new System.Drawing.Size(56, 17);
            this.unused2Label.Text = "Value 2";
            this.unused2Label.Name = "unused2Label";
            this.unusedGroup.Controls.Add(this.unused2Label);
            // 
            // unused2Box
            // 
            this.unused2Box.Location = new System.Drawing.Point(190, 24);
            this.unused2Box.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.unused2Box.Minimum = new decimal(new int[] { 2147483647, 0, 0, -2147483648 });
            this.unused2Box.Size = new System.Drawing.Size(56, 23);
            this.unused2Box.Name = "unused2Box";
            this.unusedGroup.Controls.Add(this.unused2Box);
            // 
            // unused3Label
            // 
            this.unused3Label.Location = new System.Drawing.Point(250, 27);
            this.unused3Label.Size = new System.Drawing.Size(56, 17);
            this.unused3Label.Text = "Value 3";
            this.unused3Label.Name = "unused3Label";
            this.unusedGroup.Controls.Add(this.unused3Label);
            // 
            // unused3Box
            // 
            this.unused3Box.Location = new System.Drawing.Point(310, 24);
            this.unused3Box.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.unused3Box.Minimum = new decimal(new int[] { 2147483647, 0, 0, -2147483648 });
            this.unused3Box.Size = new System.Drawing.Size(56, 23);
            this.unused3Box.Name = "unused3Box";
            this.unusedGroup.Controls.Add(this.unused3Box);
            // 
            // saveEntryButton
            // 
            this.saveEntryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.saveEntryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveEntryButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.saveEntryButton.ForeColor = System.Drawing.Color.White;
            this.saveEntryButton.Location = new System.Drawing.Point(426, 414);
            this.saveEntryButton.Size = new System.Drawing.Size(136, 32);
            this.saveEntryButton.Text = "Save entry";
            this.saveEntryButton.UseVisualStyleBackColor = false;
            this.saveEntryButton.Name = "saveEntryButton";
            this.saveEntryButton.Click += new System.EventHandler(this.saveEntryButton_Click);
            this.rightPanel.Controls.Add(this.saveEntryButton);
            this.toolTip1.SetToolTip(this.addButton, "Add a course after the selected one, copied from it, with the next free clear flag.");
            this.toolTip1.SetToolTip(this.deleteButton, "Remove the selected course.");
            this.toolTip1.SetToolTip(this.upButton, "Move the selected course up. The game sorts each rank by List order, not by file order.");
            this.toolTip1.SetToolTip(this.downButton, "Move the selected course down.");
            this.toolTip1.SetToolTip(this.idLabel, "The course's own ID. Each course needs a different one.");
            this.toolTip1.SetToolTip(this.idBox, "The course's own ID, e.g. SURVIVAL_001.");
            this.toolTip1.SetToolTip(this.nameLabel, "Message ID of the course name in the course list. Locked courses show ??? instead.");
            this.toolTip1.SetToolTip(this.nameBox, "Message ID of the course name, e.g. Survival_sys_060.");
            this.toolTip1.SetToolTip(this.rankLabel, "Which rank list the course is in.");
            this.toolTip1.SetToolTip(this.rankCombo, "Rank 1 is open from the start. Clearing every course of rank 1 opens rank 2, and rank 2 opens rank 3. Rank 4 courses ignore their battle list and play the BATTLE_ULTIMATE_ battles instead.");
            this.toolTip1.SetToolTip(this.orderLabel, "Position of the course in its rank's list. Lower comes first.");
            this.toolTip1.SetToolTip(this.orderBox, "Position of the course in its rank's list. Lower comes first.");
            this.toolTip1.SetToolTip(this.flagLabel, "Save data flag that records the course as cleared. Each course needs a different number.");
            this.toolTip1.SetToolTip(this.flagBox, "Save data flag that records the course as cleared. Each course needs a different number (stock: 0-14).");
            this.toolTip1.SetToolTip(this.ruleLabel, "Duel setting applied to every battle of the course and shown in the course list. Empty = no special rule.");
            this.toolTip1.SetToolTip(this.ruleCombo, "Duel setting ID, e.g. NOT_GUARD. Pick one from the list or type another. Empty = no special rule.");
            this.toolTip1.SetToolTip(this.battleBox1, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox2, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox3, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox4, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox5, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox6, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox7, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox8, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox9, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox10, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox11, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.battleBox12, "Battle ID from the adventure battle param, e.g. BATTLE_SURVIVAL_01.");
            this.toolTip1.SetToolTip(this.saveEntryButton, "Apply these fields to the selected course. Save the file afterwards.");
            // 
            // Tool_SurvivalParamEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 510);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(876, 549);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Survival Course Editor";
            this.Load += new System.EventHandler(this.Tool_SurvivalParamEditor_Load);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Tool_SurvivalParamEditor";
            ((System.ComponentModel.ISupportInitialize)(this.orderBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.flagBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused1Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused2Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused3Box)).EndInit();
            this.unusedGroup.ResumeLayout(false);
            this.battlesGroup.ResumeLayout(false);
            this.courseGroup.ResumeLayout(false);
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
        private System.Windows.Forms.Button upButton;
        private System.Windows.Forms.Button downButton;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.GroupBox courseGroup;
        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.TextBox idBox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.Label rankLabel;
        private System.Windows.Forms.ComboBox rankCombo;
        private System.Windows.Forms.Label orderLabel;
        private System.Windows.Forms.NumericUpDown orderBox;
        private System.Windows.Forms.Label flagLabel;
        private System.Windows.Forms.NumericUpDown flagBox;
        private System.Windows.Forms.Label ruleLabel;
        private System.Windows.Forms.ComboBox ruleCombo;
        private System.Windows.Forms.Label ruleNoteLabel;
        private System.Windows.Forms.GroupBox battlesGroup;
        private System.Windows.Forms.Label battleLabel1;
        private System.Windows.Forms.TextBox battleBox1;
        private System.Windows.Forms.Label battleLabel2;
        private System.Windows.Forms.TextBox battleBox2;
        private System.Windows.Forms.Label battleLabel3;
        private System.Windows.Forms.TextBox battleBox3;
        private System.Windows.Forms.Label battleLabel4;
        private System.Windows.Forms.TextBox battleBox4;
        private System.Windows.Forms.Label battleLabel5;
        private System.Windows.Forms.TextBox battleBox5;
        private System.Windows.Forms.Label battleLabel6;
        private System.Windows.Forms.TextBox battleBox6;
        private System.Windows.Forms.Label battleLabel7;
        private System.Windows.Forms.TextBox battleBox7;
        private System.Windows.Forms.Label battleLabel8;
        private System.Windows.Forms.TextBox battleBox8;
        private System.Windows.Forms.Label battleLabel9;
        private System.Windows.Forms.TextBox battleBox9;
        private System.Windows.Forms.Label battleLabel10;
        private System.Windows.Forms.TextBox battleBox10;
        private System.Windows.Forms.Label battleLabel11;
        private System.Windows.Forms.TextBox battleBox11;
        private System.Windows.Forms.Label battleLabel12;
        private System.Windows.Forms.TextBox battleBox12;
        private System.Windows.Forms.GroupBox unusedGroup;
        private System.Windows.Forms.Label unused1Label;
        private System.Windows.Forms.NumericUpDown unused1Box;
        private System.Windows.Forms.Label unused2Label;
        private System.Windows.Forms.NumericUpDown unused2Box;
        private System.Windows.Forms.Label unused3Label;
        private System.Windows.Forms.NumericUpDown unused3Box;
        private System.Windows.Forms.Button saveEntryButton;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
