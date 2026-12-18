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
			System.Windows.Forms.DataGridViewCellStyle alternatingStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle presetStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle characterStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle normalAlphaStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle alternateAlphaStyle = new System.Windows.Forms.DataGridViewCellStyle();
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
			this.viewMenu = new System.Windows.Forms.ToolStripMenuItem();
			this.decimalMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.hexMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.openMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.saveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.saveAsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.closeMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolPanel = new System.Windows.Forms.Panel();
			this.searchBox = new System.Windows.Forms.TextBox();
			this.findButton = new System.Windows.Forms.Button();
			this.addButton = new System.Windows.Forms.Button();
			this.duplicateButton = new System.Windows.Forms.Button();
			this.deleteButton = new System.Windows.Forms.Button();
			this.hintLabel = new System.Windows.Forms.Label();
			this.colorGrid = new System.Windows.Forms.DataGridView();
			this.presetColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.characterColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.normalColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.normalAlphaColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.alternateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.alternateAlphaColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.gridMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.addMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.copyColorsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.pasteColorsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.duplicateMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.deleteMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.statusStrip1 = new System.Windows.Forms.StatusStrip();
			this.countLabel = new System.Windows.Forms.ToolStripStatusLabel();
			this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
			this.colorDialog1 = new System.Windows.Forms.ColorDialog();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.menuStrip1.SuspendLayout();
			this.toolPanel.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.colorGrid)).BeginInit();
			this.gridMenu.SuspendLayout();
			this.statusStrip1.SuspendLayout();
			this.SuspendLayout();
			//
			// menuStrip1
			//
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.fileMenu,
			this.viewMenu});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(544, 24);
			this.menuStrip1.TabIndex = 0;
			//
			// fileMenu
			//
			this.fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.openMenuItem,
			this.saveMenuItem,
			this.saveAsMenuItem,
			this.closeMenuItem});
			this.fileMenu.Name = "fileMenu";
			this.fileMenu.Size = new System.Drawing.Size(37, 20);
			this.fileMenu.Text = "File";
			//
			// viewMenu
			//
			this.viewMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.decimalMenuItem,
			this.hexMenuItem});
			this.viewMenu.Name = "viewMenu";
			this.viewMenu.Size = new System.Drawing.Size(44, 20);
			this.viewMenu.Text = "View";
			//
			// decimalMenuItem
			//
			this.decimalMenuItem.Checked = true;
			this.decimalMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
			this.decimalMenuItem.Name = "decimalMenuItem";
			this.decimalMenuItem.Size = new System.Drawing.Size(180, 22);
			this.decimalMenuItem.Text = "Show numbers in decimal";
			this.decimalMenuItem.ToolTipText = "Preset ID and Alpha are shown and typed as normal numbers.";
			this.decimalMenuItem.Click += new System.EventHandler(this.decimalMenuItem_Click);
			//
			// hexMenuItem
			//
			this.hexMenuItem.Name = "hexMenuItem";
			this.hexMenuItem.Size = new System.Drawing.Size(180, 22);
			this.hexMenuItem.Text = "Show numbers in hex";
			this.hexMenuItem.ToolTipText = "Preset ID and Alpha are shown and typed in hex (0x prefix optional).";
			this.hexMenuItem.Click += new System.EventHandler(this.hexMenuItem_Click);
			//
			// openMenuItem
			//
			this.openMenuItem.Name = "openMenuItem";
			this.openMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
			this.openMenuItem.Size = new System.Drawing.Size(155, 22);
			this.openMenuItem.Text = "Open";
			this.openMenuItem.Click += new System.EventHandler(this.openMenuItem_Click);
			//
			// saveMenuItem
			//
			this.saveMenuItem.Name = "saveMenuItem";
			this.saveMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
			this.saveMenuItem.Size = new System.Drawing.Size(155, 22);
			this.saveMenuItem.Text = "Save";
			this.saveMenuItem.Click += new System.EventHandler(this.saveMenuItem_Click);
			//
			// saveAsMenuItem
			//
			this.saveAsMenuItem.Name = "saveAsMenuItem";
			this.saveAsMenuItem.Size = new System.Drawing.Size(155, 22);
			this.saveAsMenuItem.Text = "Save As...";
			this.saveAsMenuItem.Click += new System.EventHandler(this.saveAsMenuItem_Click);
			//
			// closeMenuItem
			//
			this.closeMenuItem.Name = "closeMenuItem";
			this.closeMenuItem.Size = new System.Drawing.Size(155, 22);
			this.closeMenuItem.Text = "Close file";
			this.closeMenuItem.Click += new System.EventHandler(this.closeMenuItem_Click);
			//
			// toolPanel
			//
			this.toolPanel.Controls.Add(this.searchBox);
			this.toolPanel.Controls.Add(this.findButton);
			this.toolPanel.Controls.Add(this.addButton);
			this.toolPanel.Controls.Add(this.duplicateButton);
			this.toolPanel.Controls.Add(this.deleteButton);
			this.toolPanel.Dock = System.Windows.Forms.DockStyle.Top;
			this.toolPanel.Location = new System.Drawing.Point(0, 24);
			this.toolPanel.Name = "toolPanel";
			this.toolPanel.Size = new System.Drawing.Size(544, 32);
			this.toolPanel.TabIndex = 1;
			//
			// searchBox
			//
			this.searchBox.Location = new System.Drawing.Point(8, 6);
			this.searchBox.Name = "searchBox";
			this.searchBox.Size = new System.Drawing.Size(150, 20);
			this.searchBox.TabIndex = 0;
			this.toolTip1.SetToolTip(this.searchBox, "Type a preset ID or character code (for example 2nrt), then press Enter.");
			this.searchBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchBox_KeyDown);
			//
			// findButton
			//
			this.findButton.Location = new System.Drawing.Point(162, 4);
			this.findButton.Name = "findButton";
			this.findButton.Size = new System.Drawing.Size(60, 24);
			this.findButton.TabIndex = 1;
			this.findButton.Text = "Find";
			this.findButton.UseVisualStyleBackColor = true;
			this.findButton.Click += new System.EventHandler(this.findButton_Click);
			//
			// addButton
			//
			this.addButton.Location = new System.Drawing.Point(290, 4);
			this.addButton.Name = "addButton";
			this.addButton.Size = new System.Drawing.Size(80, 24);
			this.addButton.TabIndex = 2;
			this.addButton.Text = "Add";
			this.toolTip1.SetToolTip(this.addButton, "Adds a costume with the next free preset ID and the default purple.");
			this.addButton.UseVisualStyleBackColor = true;
			this.addButton.Click += new System.EventHandler(this.addButton_Click);
			//
			// duplicateButton
			//
			this.duplicateButton.Location = new System.Drawing.Point(372, 4);
			this.duplicateButton.Name = "duplicateButton";
			this.duplicateButton.Size = new System.Drawing.Size(80, 24);
			this.duplicateButton.TabIndex = 3;
			this.duplicateButton.Text = "Duplicate";
			this.duplicateButton.UseVisualStyleBackColor = true;
			this.duplicateButton.Click += new System.EventHandler(this.duplicateButton_Click);
			//
			// deleteButton
			//
			this.deleteButton.Location = new System.Drawing.Point(454, 4);
			this.deleteButton.Name = "deleteButton";
			this.deleteButton.Size = new System.Drawing.Size(80, 24);
			this.deleteButton.TabIndex = 4;
			this.deleteButton.Text = "Delete";
			this.deleteButton.UseVisualStyleBackColor = true;
			this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
			//
			// hintLabel
			//
			this.hintLabel.Dock = System.Windows.Forms.DockStyle.Top;
			this.hintLabel.ForeColor = System.Drawing.Color.DimGray;
			this.hintLabel.Location = new System.Drawing.Point(0, 56);
			this.hintLabel.Name = "hintLabel";
			this.hintLabel.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
			this.hintLabel.Size = new System.Drawing.Size(544, 30);
			this.hintLabel.TabIndex = 2;
			this.hintLabel.Text = "Double-click a colour to change it. The flash uses the alternate colour when the character wears its alternate texture. Costumes not listed flash purple.";
			this.hintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			//
			// colorGrid
			//
			this.colorGrid.AllowUserToAddRows = false;
			this.colorGrid.AllowUserToDeleteRows = false;
			this.colorGrid.AllowUserToResizeRows = false;
			alternatingStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
			this.colorGrid.AlternatingRowsDefaultCellStyle = alternatingStyle;
			this.colorGrid.BackgroundColor = System.Drawing.SystemColors.Window;
			this.colorGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.colorGrid.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
			headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
			headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
			headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
			headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
			this.colorGrid.ColumnHeadersDefaultCellStyle = headerStyle;
			this.colorGrid.ColumnHeadersHeight = 28;
			this.colorGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			this.colorGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.colorGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
			this.presetColumn,
			this.characterColumn,
			this.normalColumn,
			this.normalAlphaColumn,
			this.alternateColumn,
			this.alternateAlphaColumn});
			this.colorGrid.ContextMenuStrip = this.gridMenu;
			this.colorGrid.Dock = System.Windows.Forms.DockStyle.Fill;
			this.colorGrid.EnableHeadersVisualStyles = false;
			this.colorGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(224)))), ((int)(((byte)(230)))));
			this.colorGrid.Location = new System.Drawing.Point(0, 86);
			this.colorGrid.MultiSelect = false;
			this.colorGrid.Name = "colorGrid";
			this.colorGrid.RowHeadersVisible = false;
			this.colorGrid.RowTemplate.Height = 24;
			this.colorGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.colorGrid.Size = new System.Drawing.Size(544, 453);
			this.colorGrid.TabIndex = 3;
			this.colorGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.colorGrid_CellDoubleClick);
			this.colorGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.colorGrid_CellEndEdit);
			this.colorGrid.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.colorGrid_CellMouseDown);
			this.colorGrid.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.colorGrid_CellValidating);
			this.colorGrid.SelectionChanged += new System.EventHandler(this.colorGrid_SelectionChanged);
			//
			// presetColumn
			//
			presetStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.presetColumn.DefaultCellStyle = presetStyle;
			this.presetColumn.HeaderText = "Preset ID";
			this.presetColumn.MaxInputLength = 11;
			this.presetColumn.Name = "presetColumn";
			this.presetColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.presetColumn.ToolTipText = "Costume preset ID from playerSettingParam. Click to edit.";
			this.presetColumn.Width = 80;
			//
			// characterColumn
			//
			characterStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			characterStyle.ForeColor = System.Drawing.Color.DimGray;
			this.characterColumn.DefaultCellStyle = characterStyle;
			this.characterColumn.HeaderText = "Costume";
			this.characterColumn.Name = "characterColumn";
			this.characterColumn.ReadOnly = true;
			this.characterColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.characterColumn.ToolTipText = "Costume code of this preset in playerSettingParam.";
			this.characterColumn.Width = 90;
			//
			// normalColumn
			//
			this.normalColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.normalColumn.HeaderText = "Normal colour";
			this.normalColumn.Name = "normalColumn";
			this.normalColumn.ReadOnly = true;
			this.normalColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.normalColumn.ToolTipText = "Break flash colour with the normal texture. Double-click to change.";
			//
			// normalAlphaColumn
			//
			normalAlphaStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.normalAlphaColumn.DefaultCellStyle = normalAlphaStyle;
			this.normalAlphaColumn.HeaderText = "Alpha";
			this.normalAlphaColumn.MaxInputLength = 4;
			this.normalAlphaColumn.Name = "normalAlphaColumn";
			this.normalAlphaColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.normalAlphaColumn.ToolTipText = "Alpha stored with this colour, 0-255. Click to edit. The game does not read it (stock values 0, 1 or 255).";
			this.normalAlphaColumn.Width = 60;
			//
			// alternateColumn
			//
			this.alternateColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.alternateColumn.HeaderText = "Alternate texture colour";
			this.alternateColumn.Name = "alternateColumn";
			this.alternateColumn.ReadOnly = true;
			this.alternateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.alternateColumn.ToolTipText = "Break flash colour when the alternate texture is worn. Double-click to change.";
			//
			// alternateAlphaColumn
			//
			alternateAlphaStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.alternateAlphaColumn.DefaultCellStyle = alternateAlphaStyle;
			this.alternateAlphaColumn.HeaderText = "Alpha";
			this.alternateAlphaColumn.MaxInputLength = 4;
			this.alternateAlphaColumn.Name = "alternateAlphaColumn";
			this.alternateAlphaColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.alternateAlphaColumn.ToolTipText = "Alpha stored with this colour, 0-255. Click to edit. The game does not read it (stock values 0, 1 or 255).";
			this.alternateAlphaColumn.Width = 60;
			//
			// gridMenu
			//
			this.gridMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.addMenuItem,
			this.copyColorsMenuItem,
			this.pasteColorsMenuItem,
			this.duplicateMenuItem,
			this.deleteMenuItem});
			this.gridMenu.Name = "gridMenu";
			this.gridMenu.Size = new System.Drawing.Size(150, 114);
			this.gridMenu.Opening += new System.ComponentModel.CancelEventHandler(this.gridMenu_Opening);
			//
			// addMenuItem
			//
			this.addMenuItem.Name = "addMenuItem";
			this.addMenuItem.Size = new System.Drawing.Size(149, 22);
			this.addMenuItem.Text = "Add";
			this.addMenuItem.Click += new System.EventHandler(this.addButton_Click);
			//
			// copyColorsMenuItem
			//
			this.copyColorsMenuItem.Name = "copyColorsMenuItem";
			this.copyColorsMenuItem.Size = new System.Drawing.Size(149, 22);
			this.copyColorsMenuItem.Text = "Copy colours";
			this.copyColorsMenuItem.Click += new System.EventHandler(this.copyColorsMenuItem_Click);
			//
			// pasteColorsMenuItem
			//
			this.pasteColorsMenuItem.Enabled = false;
			this.pasteColorsMenuItem.Name = "pasteColorsMenuItem";
			this.pasteColorsMenuItem.Size = new System.Drawing.Size(149, 22);
			this.pasteColorsMenuItem.Text = "Paste colours";
			this.pasteColorsMenuItem.Click += new System.EventHandler(this.pasteColorsMenuItem_Click);
			//
			// duplicateMenuItem
			//
			this.duplicateMenuItem.Name = "duplicateMenuItem";
			this.duplicateMenuItem.Size = new System.Drawing.Size(149, 22);
			this.duplicateMenuItem.Text = "Duplicate";
			this.duplicateMenuItem.Click += new System.EventHandler(this.duplicateButton_Click);
			//
			// deleteMenuItem
			//
			this.deleteMenuItem.Name = "deleteMenuItem";
			this.deleteMenuItem.Size = new System.Drawing.Size(149, 22);
			this.deleteMenuItem.Text = "Delete";
			this.deleteMenuItem.Click += new System.EventHandler(this.deleteButton_Click);
			//
			// statusStrip1
			//
			this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.countLabel,
			this.statusLabel});
			this.statusStrip1.Location = new System.Drawing.Point(0, 539);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new System.Drawing.Size(544, 22);
			this.statusStrip1.TabIndex = 4;
			//
			// countLabel
			//
			this.countLabel.Name = "countLabel";
			this.countLabel.Size = new System.Drawing.Size(80, 17);
			this.countLabel.Text = "No file open";
			//
			// statusLabel
			//
			this.statusLabel.Name = "statusLabel";
			this.statusLabel.Size = new System.Drawing.Size(449, 17);
			this.statusLabel.Spring = true;
			this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			//
			// colorDialog1
			//
			this.colorDialog1.AnyColor = true;
			this.colorDialog1.FullOpen = true;
			//
			// Tool_CostumeBreakColorParamEditor
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(664, 561);
			this.Controls.Add(this.colorGrid);
			this.Controls.Add(this.hintLabel);
			this.Controls.Add(this.toolPanel);
			this.Controls.Add(this.statusStrip1);
			this.Controls.Add(this.menuStrip1);
			this.MainMenuStrip = this.menuStrip1;
			this.MinimumSize = new System.Drawing.Size(680, 300);
			this.Name = "Tool_CostumeBreakColorParamEditor";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Costume Break Color Editor";
			this.Load += new System.EventHandler(this.Tool_CostumeBreakColorParamEditor_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.toolPanel.ResumeLayout(false);
			this.toolPanel.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.colorGrid)).EndInit();
			this.gridMenu.ResumeLayout(false);
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.ToolStripMenuItem fileMenu;
		private System.Windows.Forms.ToolStripMenuItem viewMenu;
		private System.Windows.Forms.ToolStripMenuItem decimalMenuItem;
		private System.Windows.Forms.ToolStripMenuItem hexMenuItem;
		private System.Windows.Forms.ToolStripMenuItem openMenuItem;
		private System.Windows.Forms.ToolStripMenuItem saveMenuItem;
		private System.Windows.Forms.ToolStripMenuItem saveAsMenuItem;
		private System.Windows.Forms.ToolStripMenuItem closeMenuItem;
		private System.Windows.Forms.Panel toolPanel;
		private System.Windows.Forms.TextBox searchBox;
		private System.Windows.Forms.Button findButton;
		private System.Windows.Forms.Button addButton;
		private System.Windows.Forms.Button duplicateButton;
		private System.Windows.Forms.Button deleteButton;
		private System.Windows.Forms.Label hintLabel;
		private System.Windows.Forms.DataGridView colorGrid;
		private System.Windows.Forms.DataGridViewTextBoxColumn presetColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn characterColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn normalColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn normalAlphaColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn alternateColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn alternateAlphaColumn;
		private System.Windows.Forms.ContextMenuStrip gridMenu;
		private System.Windows.Forms.ToolStripMenuItem addMenuItem;
		private System.Windows.Forms.ToolStripMenuItem copyColorsMenuItem;
		private System.Windows.Forms.ToolStripMenuItem pasteColorsMenuItem;
		private System.Windows.Forms.ToolStripMenuItem duplicateMenuItem;
		private System.Windows.Forms.ToolStripMenuItem deleteMenuItem;
		private System.Windows.Forms.StatusStrip statusStrip1;
		private System.Windows.Forms.ToolStripStatusLabel countLabel;
		private System.Windows.Forms.ToolStripStatusLabel statusLabel;
		private System.Windows.Forms.ColorDialog colorDialog1;
		private System.Windows.Forms.ToolTip toolTip1;
	}
}
