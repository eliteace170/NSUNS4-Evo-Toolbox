namespace NSUNS4_Character_Manager
{
    partial class Tool_CcAdjustParamEditor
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.settingsGrid = new System.Windows.Forms.DataGridView();
            this.groupColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.settingColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.internalNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.valueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.readColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.filterPanel = new System.Windows.Forms.Panel();
            this.searchLabel = new System.Windows.Forms.Label();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.groupLabel = new System.Windows.Forms.Label();
            this.groupCombo = new System.Windows.Forms.ComboBox();
            this.unreadCheck = new System.Windows.Forms.CheckBox();
            this.bottomPanel = new System.Windows.Forms.Panel();
            this.countLabel = new System.Windows.Forms.Label();
            this.newNameLabel = new System.Windows.Forms.Label();
            this.newNameBox = new System.Windows.Forms.TextBox();
            this.addButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.settingsGrid)).BeginInit();
            this.filterPanel.SuspendLayout();
            this.bottomPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 24);
            this.menuStrip1.TabIndex = 2;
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
            this.statusStrip1.Location = new System.Drawing.Point(0, 578);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(900, 22);
            this.statusStrip1.TabIndex = 1;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(885, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open ccAdjustParamAT_Data.xfbin to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mainPanel
            // 
            this.mainPanel.Controls.Add(this.settingsGrid);
            this.mainPanel.Controls.Add(this.filterPanel);
            this.mainPanel.Controls.Add(this.bottomPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 24);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.mainPanel.Size = new System.Drawing.Size(900, 554);
            this.mainPanel.TabIndex = 0;
            // 
            // settingsGrid
            // 
            this.settingsGrid.AllowUserToAddRows = false;
            this.settingsGrid.AllowUserToDeleteRows = false;
            this.settingsGrid.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.settingsGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.settingsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.settingsGrid.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.settingsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.settingsGrid.ColumnHeadersHeight = 26;
            this.settingsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.settingsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.groupColumn,
            this.settingColumn,
            this.internalNameColumn,
            this.typeColumn,
            this.valueColumn,
            this.readColumn});
            this.settingsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.settingsGrid.EnableHeadersVisualStyles = false;
            this.settingsGrid.Location = new System.Drawing.Point(8, 42);
            this.settingsGrid.MultiSelect = false;
            this.settingsGrid.Name = "settingsGrid";
            this.settingsGrid.RowHeadersVisible = false;
            this.settingsGrid.RowTemplate.Height = 23;
            this.settingsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.settingsGrid.Size = new System.Drawing.Size(884, 468);
            this.settingsGrid.TabIndex = 0;
            this.settingsGrid.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.settingsGrid_CellFormatting);
            this.settingsGrid.CellToolTipTextNeeded += new System.Windows.Forms.DataGridViewCellToolTipTextNeededEventHandler(this.settingsGrid_CellToolTipTextNeeded);
            this.settingsGrid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.settingsGrid_CellValueChanged);
            this.settingsGrid.CurrentCellDirtyStateChanged += new System.EventHandler(this.settingsGrid_CurrentCellDirtyStateChanged);
            this.settingsGrid.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.settingsGrid_DataError);
            // 
            // groupColumn
            // 
            this.groupColumn.DataPropertyName = "Group";
            this.groupColumn.HeaderText = "Group";
            this.groupColumn.Name = "groupColumn";
            this.groupColumn.ReadOnly = true;
            this.groupColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.groupColumn.ToolTipText = "Which part of the game reads the setting.";
            this.groupColumn.Width = 110;
            // 
            // settingColumn
            // 
            this.settingColumn.DataPropertyName = "Setting";
            this.settingColumn.HeaderText = "Setting";
            this.settingColumn.Name = "settingColumn";
            this.settingColumn.ReadOnly = true;
            this.settingColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.settingColumn.ToolTipText = "Setting name, spelled out from the game\'s internal name.";
            this.settingColumn.Width = 240;
            // 
            // internalNameColumn
            // 
            this.internalNameColumn.DataPropertyName = "InternalName";
            this.internalNameColumn.HeaderText = "Internal name";
            this.internalNameColumn.Name = "internalNameColumn";
            this.internalNameColumn.ReadOnly = true;
            this.internalNameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.internalNameColumn.ToolTipText = "The name the game hashes to find this setting. Empty when the name is not known.";
            this.internalNameColumn.Width = 400;
            // 
            // typeColumn
            // 
            this.typeColumn.DataPropertyName = "TypeText";
            this.typeColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.typeColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.typeColumn.HeaderText = "Type";
            this.typeColumn.Items.AddRange(new object[] {
            "Decimal",
            "Whole number",
            "Positive whole number",
            "On/off",
            "On/off (option)",
            "Text",
            "List choice"});
            this.typeColumn.Name = "typeColumn";
            this.typeColumn.ToolTipText = "How the game reads the value. All values are stored as decimals in the file.";
            this.typeColumn.Width = 145;
            // 
            // valueColumn
            // 
            this.valueColumn.DataPropertyName = "ValueText";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.valueColumn.DefaultCellStyle = dataGridViewCellStyle6;
            this.valueColumn.HeaderText = "Value";
            this.valueColumn.Name = "valueColumn";
            this.valueColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.valueColumn.ToolTipText = "The setting\'s value. On/off settings take On or Off.";
            this.valueColumn.Width = 80;
            // 
            // readColumn
            // 
            this.readColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.readColumn.MinimumWidth = 92;
            this.readColumn.DataPropertyName = "ReadText";
            this.readColumn.HeaderText = "Read by game";
            this.readColumn.Name = "readColumn";
            this.readColumn.ReadOnly = true;
            this.readColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.readColumn.ToolTipText = "Yes if the Storm 4 / Evo executable looks this setting up. Settings it never look" +
    "s up have no effect.";
            this.readColumn.Width = 92;
            // 
            // filterPanel
            // 
            this.filterPanel.Controls.Add(this.searchLabel);
            this.filterPanel.Controls.Add(this.searchBox);
            this.filterPanel.Controls.Add(this.groupLabel);
            this.filterPanel.Controls.Add(this.groupCombo);
            this.filterPanel.Controls.Add(this.unreadCheck);
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterPanel.Location = new System.Drawing.Point(8, 6);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Size = new System.Drawing.Size(884, 36);
            this.filterPanel.TabIndex = 1;
            // 
            // searchLabel
            // 
            this.searchLabel.Location = new System.Drawing.Point(0, 9);
            this.searchLabel.Name = "searchLabel";
            this.searchLabel.Size = new System.Drawing.Size(46, 17);
            this.searchLabel.TabIndex = 0;
            this.searchLabel.Text = "Search";
            // 
            // searchBox
            // 
            this.searchBox.Location = new System.Drawing.Point(48, 6);
            this.searchBox.Name = "searchBox";
            this.searchBox.Size = new System.Drawing.Size(230, 23);
            this.searchBox.TabIndex = 1;
            this.toolTip1.SetToolTip(this.searchBox, "Show only settings whose name contains this text.");
            this.searchBox.TextChanged += new System.EventHandler(this.filter_Changed);
            // 
            // groupLabel
            // 
            this.groupLabel.Location = new System.Drawing.Point(296, 9);
            this.groupLabel.Name = "groupLabel";
            this.groupLabel.Size = new System.Drawing.Size(42, 17);
            this.groupLabel.TabIndex = 2;
            this.groupLabel.Text = "Group";
            // 
            // groupCombo
            // 
            this.groupCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.groupCombo.FormattingEnabled = true;
            this.groupCombo.Location = new System.Drawing.Point(340, 6);
            this.groupCombo.Name = "groupCombo";
            this.groupCombo.Size = new System.Drawing.Size(180, 23);
            this.groupCombo.TabIndex = 3;
            this.toolTip1.SetToolTip(this.groupCombo, "Show only one group of settings.");
            this.groupCombo.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // unreadCheck
            // 
            this.unreadCheck.Checked = true;
            this.unreadCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.unreadCheck.Location = new System.Drawing.Point(540, 7);
            this.unreadCheck.Name = "unreadCheck";
            this.unreadCheck.Size = new System.Drawing.Size(260, 22);
            this.unreadCheck.TabIndex = 4;
            this.unreadCheck.Text = "Show settings the game never reads";
            this.toolTip1.SetToolTip(this.unreadCheck, "The file has settings the executable never looks up. Changing them has no effect." +
        "");
            this.unreadCheck.UseVisualStyleBackColor = true;
            this.unreadCheck.CheckedChanged += new System.EventHandler(this.filter_Changed);
            // 
            // bottomPanel
            // 
            this.bottomPanel.Controls.Add(this.countLabel);
            this.bottomPanel.Controls.Add(this.newNameLabel);
            this.bottomPanel.Controls.Add(this.newNameBox);
            this.bottomPanel.Controls.Add(this.addButton);
            this.bottomPanel.Controls.Add(this.deleteButton);
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Location = new System.Drawing.Point(8, 510);
            this.bottomPanel.Name = "bottomPanel";
            this.bottomPanel.Size = new System.Drawing.Size(884, 38);
            this.bottomPanel.TabIndex = 2;
            // 
            // countLabel
            // 
            this.countLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.countLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.countLabel.Location = new System.Drawing.Point(3, 11);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(302, 17);
            this.countLabel.TabIndex = 0;
            this.countLabel.Text = "No file open";
            // 
            // newNameLabel
            // 
            this.newNameLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.newNameLabel.Location = new System.Drawing.Point(330, 12);
            this.newNameLabel.Name = "newNameLabel";
            this.newNameLabel.Size = new System.Drawing.Size(90, 17);
            this.newNameLabel.TabIndex = 1;
            this.newNameLabel.Text = "Internal name";
            this.toolTip1.SetToolTip(this.newNameLabel, "To add a setting, type its exact internal name (e.g. DLG_FREEBATTLE_PARAM_FBP_GUA" +
        "RD_DMG_RATE). The game finds settings by the name\'s hash.");
            // 
            // newNameBox
            // 
            this.newNameBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.newNameBox.Location = new System.Drawing.Point(422, 8);
            this.newNameBox.Name = "newNameBox";
            this.newNameBox.Size = new System.Drawing.Size(230, 23);
            this.newNameBox.TabIndex = 2;
            // 
            // addButton
            // 
            this.addButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.addButton.Location = new System.Drawing.Point(656, 6);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(110, 28);
            this.addButton.TabIndex = 3;
            this.addButton.Text = "Add setting";
            this.toolTip1.SetToolTip(this.addButton, "Add a setting with the internal name typed on the left.");
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.deleteButton.Location = new System.Drawing.Point(772, 6);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(110, 28);
            this.deleteButton.TabIndex = 4;
            this.deleteButton.Text = "Delete setting";
            this.toolTip1.SetToolTip(this.deleteButton, "Remove the selected setting from the file. The game then uses its built-in defaul" +
        "t.");
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // Tool_CcAdjustParamEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(916, 400);
            this.Name = "Tool_CcAdjustParamEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Adjust Param Editor";
            this.Load += new System.EventHandler(this.Tool_CcAdjustParamEditor_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.settingsGrid)).EndInit();
            this.filterPanel.ResumeLayout(false);
            this.filterPanel.PerformLayout();
            this.bottomPanel.ResumeLayout(false);
            this.bottomPanel.PerformLayout();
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
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.DataGridView settingsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn groupColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn settingColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn internalNameColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn typeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valueColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn readColumn;
        private System.Windows.Forms.Panel filterPanel;
        private System.Windows.Forms.Label searchLabel;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.Label groupLabel;
        private System.Windows.Forms.ComboBox groupCombo;
        private System.Windows.Forms.CheckBox unreadCheck;
        private System.Windows.Forms.Panel bottomPanel;
        private System.Windows.Forms.Label countLabel;
        private System.Windows.Forms.Label newNameLabel;
        private System.Windows.Forms.TextBox newNameBox;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
