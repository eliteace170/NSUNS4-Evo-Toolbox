namespace NSUNS4_Character_Manager
{
    partial class Tool_CostumeBreakColorParamEditor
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
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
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
            this.rightPanel = new System.Windows.Forms.Panel();
            this.entryGroup = new System.Windows.Forms.GroupBox();
            this.presetLabel = new System.Windows.Forms.Label();
            this.presetBox = new System.Windows.Forms.NumericUpDown();
            this.presetNameLabel = new System.Windows.Forms.Label();
            this.normalTitle = new System.Windows.Forms.Label();
            this.normalSwatch = new System.Windows.Forms.Panel();
            this.altTitle = new System.Windows.Forms.Label();
            this.altSwatch = new System.Windows.Forms.Panel();
            this.clickHelpLabel = new System.Windows.Forms.Label();
            this.defaultHelpLabel = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.searchPanel.SuspendLayout();
            this.listButtonsPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.entryGroup.SuspendLayout();
            this.normalSwatch.SuspendLayout();
            this.altSwatch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.presetBox)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(700, 24);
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
            this.statusStrip1.Location = new System.Drawing.Point(0, 438);
            this.statusStrip1.Size = new System.Drawing.Size(700, 22);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            // 
            // statusLabel
            // 
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open costumeBreakColorParam.xfbin to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Name = "statusLabel";
            // 
            // colorDialog1
            // 
            this.colorDialog1.AnyColor = true;
            this.colorDialog1.FullOpen = true;
            // 
            // leftPanel
            // 
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Padding = new System.Windows.Forms.Padding(8, 6, 4, 6);
            this.leftPanel.Size = new System.Drawing.Size(260, 414);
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
            this.countLabel.Size = new System.Drawing.Size(248, 22);
            this.countLabel.Text = "No file open";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.countLabel.Name = "countLabel";
            this.leftPanel.Controls.Add(this.countLabel);
            // 
            // searchPanel
            // 
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.searchPanel.Size = new System.Drawing.Size(248, 30);
            this.searchPanel.Name = "searchPanel";
            this.leftPanel.Controls.Add(this.searchPanel);
            // 
            // searchBox
            // 
            this.searchBox.Location = new System.Drawing.Point(0, 4);
            this.searchBox.Size = new System.Drawing.Size(190, 23);
            this.searchBox.Name = "searchBox";
            this.searchBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchBox_KeyDown);
            this.searchPanel.Controls.Add(this.searchBox);
            // 
            // findButton
            // 
            this.findButton.Location = new System.Drawing.Point(194, 3);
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
            this.listButtonsPanel.Size = new System.Drawing.Size(248, 36);
            this.listButtonsPanel.Name = "listButtonsPanel";
            this.leftPanel.Controls.Add(this.listButtonsPanel);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(0, 4);
            this.addButton.Size = new System.Drawing.Size(80, 28);
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Name = "addButton";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            this.listButtonsPanel.Controls.Add(this.addButton);
            // 
            // duplicateButton
            // 
            this.duplicateButton.Location = new System.Drawing.Point(84, 4);
            this.duplicateButton.Size = new System.Drawing.Size(80, 28);
            this.duplicateButton.Text = "Duplicate";
            this.duplicateButton.UseVisualStyleBackColor = true;
            this.duplicateButton.Name = "duplicateButton";
            this.duplicateButton.Click += new System.EventHandler(this.duplicateButton_Click);
            this.listButtonsPanel.Controls.Add(this.duplicateButton);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(168, 4);
            this.deleteButton.Size = new System.Drawing.Size(80, 28);
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            this.listButtonsPanel.Controls.Add(this.deleteButton);
            // 
            // rightPanel
            // 
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Padding = new System.Windows.Forms.Padding(4, 6, 8, 8);
            this.rightPanel.Name = "rightPanel";
            // 
            // entryGroup
            // 
            this.entryGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entryGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.entryGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.entryGroup.Text = "Armor break colour";
            this.entryGroup.Name = "entryGroup";
            this.rightPanel.Controls.Add(this.entryGroup);
            // 
            // presetLabel
            // 
            this.presetLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.presetLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.presetLabel.Location = new System.Drawing.Point(14, 30);
            this.presetLabel.Size = new System.Drawing.Size(116, 17);
            this.presetLabel.Text = "Costume preset ID";
            this.presetLabel.Name = "presetLabel";
            this.entryGroup.Controls.Add(this.presetLabel);
            // 
            // presetBox
            // 
            this.presetBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.presetBox.Location = new System.Drawing.Point(134, 27);
            this.presetBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.presetBox.Size = new System.Drawing.Size(90, 23);
            this.presetBox.Name = "presetBox";
            this.presetBox.ValueChanged += new System.EventHandler(this.presetBox_ValueChanged);
            this.entryGroup.Controls.Add(this.presetBox);
            // 
            // presetNameLabel
            // 
            this.presetNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.presetNameLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.presetNameLabel.Location = new System.Drawing.Point(230, 30);
            this.presetNameLabel.Size = new System.Drawing.Size(170, 17);
            this.presetNameLabel.Name = "presetNameLabel";
            this.entryGroup.Controls.Add(this.presetNameLabel);
            // 
            // normalTitle
            // 
            this.normalTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.normalTitle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.normalTitle.Location = new System.Drawing.Point(14, 68);
            this.normalTitle.Size = new System.Drawing.Size(186, 17);
            this.normalTitle.Text = "Normal colour";
            this.normalTitle.Name = "normalTitle";
            this.entryGroup.Controls.Add(this.normalTitle);
            // 
            // normalSwatch
            // 
            this.normalSwatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.normalSwatch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.normalSwatch.Location = new System.Drawing.Point(14, 90);
            this.normalSwatch.Size = new System.Drawing.Size(180, 110);
            this.normalSwatch.Name = "normalSwatch";
            this.normalSwatch.Click += new System.EventHandler(this.normalSwatch_Click);
            this.entryGroup.Controls.Add(this.normalSwatch);
            // 
            // altTitle
            // 
            this.altTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.altTitle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.altTitle.Location = new System.Drawing.Point(214, 68);
            this.altTitle.Size = new System.Drawing.Size(186, 17);
            this.altTitle.Text = "Alternate texture colour";
            this.altTitle.Name = "altTitle";
            this.entryGroup.Controls.Add(this.altTitle);
            // 
            // altSwatch
            // 
            this.altSwatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.altSwatch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.altSwatch.Location = new System.Drawing.Point(214, 90);
            this.altSwatch.Size = new System.Drawing.Size(180, 110);
            this.altSwatch.Name = "altSwatch";
            this.altSwatch.Click += new System.EventHandler(this.altSwatch_Click);
            this.entryGroup.Controls.Add(this.altSwatch);
            // 
            // clickHelpLabel
            // 
            this.clickHelpLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.clickHelpLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.clickHelpLabel.Location = new System.Drawing.Point(14, 208);
            this.clickHelpLabel.Size = new System.Drawing.Size(380, 17);
            this.clickHelpLabel.Text = "Click a colour to change it.";
            this.clickHelpLabel.Name = "clickHelpLabel";
            this.entryGroup.Controls.Add(this.clickHelpLabel);
            // 
            // defaultHelpLabel
            // 
            this.defaultHelpLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.defaultHelpLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.defaultHelpLabel.Location = new System.Drawing.Point(14, 228);
            this.defaultHelpLabel.Size = new System.Drawing.Size(380, 17);
            this.defaultHelpLabel.Text = "Costumes with no entry here flash the default purple.";
            this.defaultHelpLabel.Name = "defaultHelpLabel";
            this.entryGroup.Controls.Add(this.defaultHelpLabel);
            this.toolTip1.SetToolTip(this.searchBox, "Type a costume preset ID or character code and press Enter.");
            this.toolTip1.SetToolTip(this.addButton, "Add a new entry for the next free preset ID, in the default purple.");
            this.toolTip1.SetToolTip(this.duplicateButton, "Add a copy of the selected entry.");
            this.toolTip1.SetToolTip(this.deleteButton, "Remove the selected entry. That costume then uses the default purple.");
            this.toolTip1.SetToolTip(this.presetLabel, "The costume's preset ID from playerSettingParam. The game looks the colour up by the costume a character is wearing.");
            this.toolTip1.SetToolTip(this.presetNameLabel, "Character code of this preset in playerSettingParam.");
            this.toolTip1.SetToolTip(this.normalTitle, "Colour of the armor break flash when the character uses its normal texture. Click to change it.");
            this.toolTip1.SetToolTip(this.normalSwatch, "Colour of the armor break flash when the character uses its normal texture. Click to change it.");
            this.toolTip1.SetToolTip(this.altTitle, "Used instead when the character wears its alternate texture. Click to change it.");
            this.toolTip1.SetToolTip(this.altSwatch, "Used instead when the character wears its alternate texture. Click to change it.");
            // 
            // Tool_CostumeBreakColorParamEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 330);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(696, 369);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Costume Break Color Editor";
            this.Load += new System.EventHandler(this.Tool_CostumeBreakColorParamEditor_Load);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Tool_CostumeBreakColorParamEditor";
            ((System.ComponentModel.ISupportInitialize)(this.presetBox)).EndInit();
            this.altSwatch.ResumeLayout(false);
            this.normalSwatch.ResumeLayout(false);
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
        private System.Windows.Forms.ColorDialog colorDialog1;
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
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.GroupBox entryGroup;
        private System.Windows.Forms.Label presetLabel;
        private System.Windows.Forms.NumericUpDown presetBox;
        private System.Windows.Forms.Label presetNameLabel;
        private System.Windows.Forms.Label normalTitle;
        private System.Windows.Forms.Panel normalSwatch;
        private System.Windows.Forms.Label altTitle;
        private System.Windows.Forms.Panel altSwatch;
        private System.Windows.Forms.Label clickHelpLabel;
        private System.Windows.Forms.Label defaultHelpLabel;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
