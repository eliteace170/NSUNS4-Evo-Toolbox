namespace NSUNS4_Character_Manager
{
    partial class Tool_SupportActionParamEditor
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
            this.rightPanel = new System.Windows.Forms.Panel();
            this.entryGroup = new System.Windows.Forms.GroupBox();
            this.applyPanel = new System.Windows.Forms.Panel();
            this.characterLabel = new System.Windows.Forms.Label();
            this.characterBox = new System.Windows.Forms.NumericUpDown();
            this.characterNameLabel = new System.Windows.Forms.Label();
            this.slot1Label = new System.Windows.Forms.Label();
            this.slot1Combo = new System.Windows.Forms.ComboBox();
            this.slot2Label = new System.Windows.Forms.Label();
            this.slot2Combo = new System.Windows.Forms.ComboBox();
            this.slot3Label = new System.Windows.Forms.Label();
            this.slot3Combo = new System.Windows.Forms.ComboBox();
            this.slot4Label = new System.Windows.Forms.Label();
            this.slot4Combo = new System.Windows.Forms.ComboBox();
            this.slot5Label = new System.Windows.Forms.Label();
            this.slot5Combo = new System.Windows.Forms.ComboBox();
            this.noteLabel = new System.Windows.Forms.Label();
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
            this.applyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.characterBox)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(640, 24);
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
            this.statusStrip1.Location = new System.Drawing.Point(0, 358);
            this.statusStrip1.Size = new System.Drawing.Size(640, 22);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            // 
            // statusLabel
            // 
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open supportActionParam.xfbin to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Name = "statusLabel";
            // 
            // leftPanel
            // 
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Padding = new System.Windows.Forms.Padding(8, 6, 4, 6);
            this.leftPanel.Size = new System.Drawing.Size(220, 334);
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
            this.countLabel.Size = new System.Drawing.Size(208, 22);
            this.countLabel.Text = "No file open";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.countLabel.Name = "countLabel";
            this.leftPanel.Controls.Add(this.countLabel);
            // 
            // searchPanel
            // 
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.searchPanel.Size = new System.Drawing.Size(208, 30);
            this.searchPanel.Name = "searchPanel";
            this.leftPanel.Controls.Add(this.searchPanel);
            // 
            // searchBox
            // 
            this.searchBox.Location = new System.Drawing.Point(0, 4);
            this.searchBox.Size = new System.Drawing.Size(150, 23);
            this.searchBox.Name = "searchBox";
            this.searchBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchBox_KeyDown);
            this.searchPanel.Controls.Add(this.searchBox);
            // 
            // findButton
            // 
            this.findButton.Location = new System.Drawing.Point(154, 3);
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
            this.listButtonsPanel.Size = new System.Drawing.Size(208, 36);
            this.listButtonsPanel.Name = "listButtonsPanel";
            this.leftPanel.Controls.Add(this.listButtonsPanel);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(0, 4);
            this.addButton.Size = new System.Drawing.Size(100, 28);
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Name = "addButton";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            this.listButtonsPanel.Controls.Add(this.addButton);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(104, 4);
            this.deleteButton.Size = new System.Drawing.Size(100, 28);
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
            // entryGroup
            // 
            this.entryGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entryGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.entryGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.entryGroup.Text = "Support actions";
            this.entryGroup.Name = "entryGroup";
            this.rightPanel.Controls.Add(this.entryGroup);
            // 
            // applyPanel
            // 
            this.applyPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.applyPanel.Size = new System.Drawing.Size(408, 38);
            this.applyPanel.Name = "applyPanel";
            this.rightPanel.Controls.Add(this.applyPanel);
            // 
            // characterLabel
            // 
            this.characterLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.characterLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.characterLabel.Location = new System.Drawing.Point(12, 29);
            this.characterLabel.Size = new System.Drawing.Size(96, 17);
            this.characterLabel.Text = "Characode ID";
            this.characterLabel.Name = "characterLabel";
            this.entryGroup.Controls.Add(this.characterLabel);
            // 
            // characterBox
            // 
            this.characterBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.characterBox.Location = new System.Drawing.Point(112, 26);
            this.characterBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.characterBox.Size = new System.Drawing.Size(80, 23);
            this.characterBox.Name = "characterBox";
            this.characterBox.ValueChanged += new System.EventHandler(this.characterBox_ValueChanged);
            this.entryGroup.Controls.Add(this.characterBox);
            // 
            // characterNameLabel
            // 
            this.characterNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.characterNameLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.characterNameLabel.Location = new System.Drawing.Point(198, 29);
            this.characterNameLabel.Size = new System.Drawing.Size(180, 17);
            this.characterNameLabel.Name = "characterNameLabel";
            this.entryGroup.Controls.Add(this.characterNameLabel);
            // 
            // slot1Label
            // 
            this.slot1Label.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.slot1Label.ForeColor = System.Drawing.SystemColors.ControlText;
            this.slot1Label.Location = new System.Drawing.Point(12, 67);
            this.slot1Label.Size = new System.Drawing.Size(96, 17);
            this.slot1Label.Text = "Action 1";
            this.slot1Label.Name = "slot1Label";
            this.entryGroup.Controls.Add(this.slot1Label);
            // 
            // slot1Combo
            // 
            this.slot1Combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.slot1Combo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.slot1Combo.FormattingEnabled = true;
            this.slot1Combo.Location = new System.Drawing.Point(112, 64);
            this.slot1Combo.MaxDropDownItems = 16;
            this.slot1Combo.Size = new System.Drawing.Size(266, 23);
            this.slot1Combo.Name = "slot1Combo";
            this.entryGroup.Controls.Add(this.slot1Combo);
            this.slot1Combo.Items.AddRange(new object[] {
            "None",
            "0 - Normal support attack",
            "1 - Support entry",
            "2 - Support entry (alternate)",
            "3 - Strike Back",
            "4 - Dash Cut",
            "5 - Secret Technique Substitution",
            "6 - Charge Guard",
            "7 - Cover Fire",
            "8 - Combo Support",
            "9 - Falling Substitute",
            "10 - Counterattack Substitute",
            "11 - Break Guard",
            "12 - Charge Assist"});
            // 
            // slot2Label
            // 
            this.slot2Label.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.slot2Label.ForeColor = System.Drawing.SystemColors.ControlText;
            this.slot2Label.Location = new System.Drawing.Point(12, 99);
            this.slot2Label.Size = new System.Drawing.Size(96, 17);
            this.slot2Label.Text = "Action 2";
            this.slot2Label.Name = "slot2Label";
            this.entryGroup.Controls.Add(this.slot2Label);
            // 
            // slot2Combo
            // 
            this.slot2Combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.slot2Combo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.slot2Combo.FormattingEnabled = true;
            this.slot2Combo.Location = new System.Drawing.Point(112, 96);
            this.slot2Combo.MaxDropDownItems = 16;
            this.slot2Combo.Size = new System.Drawing.Size(266, 23);
            this.slot2Combo.Name = "slot2Combo";
            this.entryGroup.Controls.Add(this.slot2Combo);
            this.slot2Combo.Items.AddRange(new object[] {
            "None",
            "0 - Normal support attack",
            "1 - Support entry",
            "2 - Support entry (alternate)",
            "3 - Strike Back",
            "4 - Dash Cut",
            "5 - Secret Technique Substitution",
            "6 - Charge Guard",
            "7 - Cover Fire",
            "8 - Combo Support",
            "9 - Falling Substitute",
            "10 - Counterattack Substitute",
            "11 - Break Guard",
            "12 - Charge Assist"});
            // 
            // slot3Label
            // 
            this.slot3Label.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.slot3Label.ForeColor = System.Drawing.SystemColors.ControlText;
            this.slot3Label.Location = new System.Drawing.Point(12, 131);
            this.slot3Label.Size = new System.Drawing.Size(96, 17);
            this.slot3Label.Text = "Action 3";
            this.slot3Label.Name = "slot3Label";
            this.entryGroup.Controls.Add(this.slot3Label);
            // 
            // slot3Combo
            // 
            this.slot3Combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.slot3Combo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.slot3Combo.FormattingEnabled = true;
            this.slot3Combo.Location = new System.Drawing.Point(112, 128);
            this.slot3Combo.MaxDropDownItems = 16;
            this.slot3Combo.Size = new System.Drawing.Size(266, 23);
            this.slot3Combo.Name = "slot3Combo";
            this.entryGroup.Controls.Add(this.slot3Combo);
            this.slot3Combo.Items.AddRange(new object[] {
            "None",
            "0 - Normal support attack",
            "1 - Support entry",
            "2 - Support entry (alternate)",
            "3 - Strike Back",
            "4 - Dash Cut",
            "5 - Secret Technique Substitution",
            "6 - Charge Guard",
            "7 - Cover Fire",
            "8 - Combo Support",
            "9 - Falling Substitute",
            "10 - Counterattack Substitute",
            "11 - Break Guard",
            "12 - Charge Assist"});
            // 
            // slot4Label
            // 
            this.slot4Label.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.slot4Label.ForeColor = System.Drawing.SystemColors.ControlText;
            this.slot4Label.Location = new System.Drawing.Point(12, 163);
            this.slot4Label.Size = new System.Drawing.Size(96, 17);
            this.slot4Label.Text = "Action 4";
            this.slot4Label.Name = "slot4Label";
            this.entryGroup.Controls.Add(this.slot4Label);
            // 
            // slot4Combo
            // 
            this.slot4Combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.slot4Combo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.slot4Combo.FormattingEnabled = true;
            this.slot4Combo.Location = new System.Drawing.Point(112, 160);
            this.slot4Combo.MaxDropDownItems = 16;
            this.slot4Combo.Size = new System.Drawing.Size(266, 23);
            this.slot4Combo.Name = "slot4Combo";
            this.entryGroup.Controls.Add(this.slot4Combo);
            this.slot4Combo.Items.AddRange(new object[] {
            "None",
            "0 - Normal support attack",
            "1 - Support entry",
            "2 - Support entry (alternate)",
            "3 - Strike Back",
            "4 - Dash Cut",
            "5 - Secret Technique Substitution",
            "6 - Charge Guard",
            "7 - Cover Fire",
            "8 - Combo Support",
            "9 - Falling Substitute",
            "10 - Counterattack Substitute",
            "11 - Break Guard",
            "12 - Charge Assist"});
            // 
            // slot5Label
            // 
            this.slot5Label.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.slot5Label.ForeColor = System.Drawing.SystemColors.ControlText;
            this.slot5Label.Location = new System.Drawing.Point(12, 195);
            this.slot5Label.Size = new System.Drawing.Size(96, 17);
            this.slot5Label.Text = "Action 5";
            this.slot5Label.Name = "slot5Label";
            this.entryGroup.Controls.Add(this.slot5Label);
            // 
            // slot5Combo
            // 
            this.slot5Combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.slot5Combo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.slot5Combo.FormattingEnabled = true;
            this.slot5Combo.Location = new System.Drawing.Point(112, 192);
            this.slot5Combo.MaxDropDownItems = 16;
            this.slot5Combo.Size = new System.Drawing.Size(266, 23);
            this.slot5Combo.Name = "slot5Combo";
            this.entryGroup.Controls.Add(this.slot5Combo);
            this.slot5Combo.Items.AddRange(new object[] {
            "None",
            "0 - Normal support attack",
            "1 - Support entry",
            "2 - Support entry (alternate)",
            "3 - Strike Back",
            "4 - Dash Cut",
            "5 - Secret Technique Substitution",
            "6 - Charge Guard",
            "7 - Cover Fire",
            "8 - Combo Support",
            "9 - Falling Substitute",
            "10 - Counterattack Substitute",
            "11 - Break Guard",
            "12 - Charge Assist"});
            // 
            // noteLabel
            // 
            this.noteLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.noteLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.noteLabel.Location = new System.Drawing.Point(12, 230);
            this.noteLabel.Text = "Stock characters have Counterattack Substitute, Falling Substitute and one of types 3 to 8, 11 or 12. The character select screen shows the first of types 3 to 12 it finds.";
            this.noteLabel.Name = "noteLabel";
            this.entryGroup.Controls.Add(this.noteLabel);
            this.noteLabel.Size = new System.Drawing.Size(380, 50);
            // 
            // applyHintLabel
            // 
            this.applyHintLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.applyHintLabel.Location = new System.Drawing.Point(2, 11);
            this.applyHintLabel.Size = new System.Drawing.Size(250, 17);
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
            this.saveEntryButton.Location = new System.Drawing.Point(276, 5);
            this.saveEntryButton.Size = new System.Drawing.Size(130, 28);
            this.saveEntryButton.Text = "Save entry";
            this.saveEntryButton.Name = "saveEntryButton";
            this.saveEntryButton.Click += new System.EventHandler(this.saveEntryButton_Click);
            this.applyPanel.Controls.Add(this.saveEntryButton);
            this.toolTip1.SetToolTip(this.searchBox, "Type a characode ID or character code and press Enter.");
            this.toolTip1.SetToolTip(this.addButton, "Add a copy of the selected character's entry. Set its characode ID, then click Save entry.");
            this.toolTip1.SetToolTip(this.deleteButton, "Remove the selected entry. That character then has no support actions.");
            this.toolTip1.SetToolTip(this.characterLabel, "The character these support actions belong to (its ID in characode.bin.xfbin).");
            this.toolTip1.SetToolTip(this.characterNameLabel, "Character code of this characode ID.");
            this.toolTip1.SetToolTip(this.slot1Label, "One of the support actions this character can do. The order of the five slots does not matter.");
            this.toolTip1.SetToolTip(this.slot2Label, "One of the support actions this character can do. The order of the five slots does not matter.");
            this.toolTip1.SetToolTip(this.slot3Label, "One of the support actions this character can do. The order of the five slots does not matter.");
            this.toolTip1.SetToolTip(this.slot4Label, "One of the support actions this character can do. The order of the five slots does not matter.");
            this.toolTip1.SetToolTip(this.slot5Label, "One of the support actions this character can do. The order of the five slots does not matter.");
            this.toolTip1.SetToolTip(this.saveEntryButton, "Keep the edits to this entry. Save the file to write them.");
            // 
            // Tool_SupportActionParamEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 380);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(656, 419);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Support Action Editor";
            this.Load += new System.EventHandler(this.Tool_SupportActionParamEditor_Load);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Tool_SupportActionParamEditor";
            ((System.ComponentModel.ISupportInitialize)(this.characterBox)).EndInit();
            this.applyPanel.ResumeLayout(false);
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
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.GroupBox entryGroup;
        private System.Windows.Forms.Panel applyPanel;
        private System.Windows.Forms.Label characterLabel;
        private System.Windows.Forms.NumericUpDown characterBox;
        private System.Windows.Forms.Label characterNameLabel;
        private System.Windows.Forms.Label slot1Label;
        private System.Windows.Forms.ComboBox slot1Combo;
        private System.Windows.Forms.Label slot2Label;
        private System.Windows.Forms.ComboBox slot2Combo;
        private System.Windows.Forms.Label slot3Label;
        private System.Windows.Forms.ComboBox slot3Combo;
        private System.Windows.Forms.Label slot4Label;
        private System.Windows.Forms.ComboBox slot4Combo;
        private System.Windows.Forms.Label slot5Label;
        private System.Windows.Forms.ComboBox slot5Combo;
        private System.Windows.Forms.Label noteLabel;
        private System.Windows.Forms.Label applyHintLabel;
        private System.Windows.Forms.Button saveEntryButton;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
