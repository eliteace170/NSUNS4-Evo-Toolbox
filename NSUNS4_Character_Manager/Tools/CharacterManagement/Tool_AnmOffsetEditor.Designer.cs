namespace NSUNS4_Character_Manager
{
    partial class Tool_AnmOffsetEditor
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
            this.copyButton = new System.Windows.Forms.Button();
            this.pasteButton = new System.Windows.Forms.Button();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.rowsGrid = new System.Windows.Forms.DataGridView();
            this.typeColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.fromColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.startXColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.startYColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.startZColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.endXColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.endYColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.endZColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.animationTitleLabel = new System.Windows.Forms.Label();
            this.animationBox = new System.Windows.Forms.TextBox();
            this.opponentTitleLabel = new System.Windows.Forms.Label();
            this.opponentBox = new System.Windows.Forms.TextBox();
            this.saveEntryButton = new System.Windows.Forms.Button();
            this.helpLabel = new System.Windows.Forms.Label();
            this.rowButtonsPanel = new System.Windows.Forms.Panel();
            this.addRowButton = new System.Windows.Forms.Button();
            this.deleteRowButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.searchPanel.SuspendLayout();
            this.listButtonsPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.rowButtonsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rowsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(960, 24);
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
            this.statusStrip1.Size = new System.Drawing.Size(960, 22);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            // 
            // statusLabel
            // 
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open a character's _anmofs.xfbin (data/spc) to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Name = "statusLabel";
            // 
            // leftPanel
            // 
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Padding = new System.Windows.Forms.Padding(8, 6, 4, 6);
            this.leftPanel.Size = new System.Drawing.Size(300, 414);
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
            this.countLabel.Size = new System.Drawing.Size(288, 22);
            this.countLabel.Text = "No file open";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.countLabel.Name = "countLabel";
            this.leftPanel.Controls.Add(this.countLabel);
            // 
            // searchPanel
            // 
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.searchPanel.Size = new System.Drawing.Size(288, 30);
            this.searchPanel.Name = "searchPanel";
            this.leftPanel.Controls.Add(this.searchPanel);
            // 
            // searchBox
            // 
            this.searchBox.Location = new System.Drawing.Point(0, 4);
            this.searchBox.Size = new System.Drawing.Size(228, 23);
            this.searchBox.Name = "searchBox";
            this.searchBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchBox_KeyDown);
            this.searchPanel.Controls.Add(this.searchBox);
            // 
            // findButton
            // 
            this.findButton.Location = new System.Drawing.Point(232, 3);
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
            this.listButtonsPanel.Size = new System.Drawing.Size(288, 64);
            this.listButtonsPanel.Name = "listButtonsPanel";
            this.leftPanel.Controls.Add(this.listButtonsPanel);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(0, 2);
            this.addButton.Size = new System.Drawing.Size(142, 28);
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Name = "addButton";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            this.listButtonsPanel.Controls.Add(this.addButton);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(146, 2);
            this.deleteButton.Size = new System.Drawing.Size(142, 28);
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            this.listButtonsPanel.Controls.Add(this.deleteButton);
            // 
            // copyButton
            // 
            this.copyButton.Location = new System.Drawing.Point(0, 34);
            this.copyButton.Size = new System.Drawing.Size(142, 28);
            this.copyButton.Text = "Copy";
            this.copyButton.UseVisualStyleBackColor = true;
            this.copyButton.Name = "copyButton";
            this.copyButton.Click += new System.EventHandler(this.copyButton_Click);
            this.listButtonsPanel.Controls.Add(this.copyButton);
            // 
            // pasteButton
            // 
            this.pasteButton.Location = new System.Drawing.Point(146, 34);
            this.pasteButton.Size = new System.Drawing.Size(142, 28);
            this.pasteButton.Text = "Paste";
            this.pasteButton.UseVisualStyleBackColor = true;
            this.pasteButton.Name = "pasteButton";
            this.pasteButton.Click += new System.EventHandler(this.pasteButton_Click);
            this.listButtonsPanel.Controls.Add(this.pasteButton);
            // 
            // rightPanel
            // 
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Padding = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.rightPanel.Name = "rightPanel";
            // 
            // rowsGrid
            // 
            this.rowsGrid.AllowUserToAddRows = false;
            this.rowsGrid.AllowUserToDeleteRows = false;
            this.rowsGrid.AllowUserToResizeRows = false;
            this.rowsGrid.BackgroundColor = System.Drawing.SystemColors.Control;
            this.rowsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.rowsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rowsGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.rowsGrid.EnableHeadersVisualStyles = false;
            this.rowsGrid.RowHeadersVisible = false;
            this.rowsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.rowsGrid.Name = "rowsGrid";
            this.rowsGrid.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.rowsGrid_DataError);
            this.rowsGrid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.rowsGrid_CellValueChanged);
            this.rowsGrid.CurrentCellDirtyStateChanged += new System.EventHandler(this.rowsGrid_CurrentCellDirtyStateChanged);
            this.rightPanel.Controls.Add(this.rowsGrid);
            this.rowsGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.rowsGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.rowsGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.rowsGrid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.rowsGrid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            // 
            // typeColumn
            // 
            this.typeColumn.DataPropertyName = "TypeText";
            this.typeColumn.HeaderText = "Type";
            this.typeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.typeColumn.ToolTipText = "Position moves the opponent; Rotation turns it.";
            this.typeColumn.Width = 96;
            this.typeColumn.Name = "typeColumn";
            this.typeColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.typeColumn.Items.AddRange(new object[] {
            "Position",
            "Rotation"});
            // 
            // fromColumn
            // 
            this.fromColumn.DataPropertyName = "FrameMin";
            this.fromColumn.HeaderText = "From frame";
            this.fromColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.fromColumn.ToolTipText = "First frame of the animation this row covers.";
            this.fromColumn.Width = 84;
            this.fromColumn.Name = "fromColumn";
            // 
            // toColumn
            // 
            this.toColumn.DataPropertyName = "FrameMax";
            this.toColumn.HeaderText = "To frame";
            this.toColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.toColumn.ToolTipText = "Last frame this row covers.";
            this.toColumn.Width = 70;
            this.toColumn.Name = "toColumn";
            // 
            // startXColumn
            // 
            this.startXColumn.DataPropertyName = "StartX";
            this.startXColumn.HeaderText = "Start X";
            this.startXColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.startXColumn.ToolTipText = "Offset at the first frame.";
            this.startXColumn.Width = 66;
            this.startXColumn.Name = "startXColumn";
            // 
            // startYColumn
            // 
            this.startYColumn.DataPropertyName = "StartY";
            this.startYColumn.HeaderText = "Start Y";
            this.startYColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.startYColumn.ToolTipText = "Offset at the first frame.";
            this.startYColumn.Width = 66;
            this.startYColumn.Name = "startYColumn";
            // 
            // startZColumn
            // 
            this.startZColumn.DataPropertyName = "StartZ";
            this.startZColumn.HeaderText = "Start Z";
            this.startZColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.startZColumn.ToolTipText = "Offset at the first frame.";
            this.startZColumn.Width = 66;
            this.startZColumn.Name = "startZColumn";
            // 
            // endXColumn
            // 
            this.endXColumn.DataPropertyName = "EndX";
            this.endXColumn.HeaderText = "End X";
            this.endXColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.endXColumn.ToolTipText = "Offset at the last frame.";
            this.endXColumn.Width = 66;
            this.endXColumn.Name = "endXColumn";
            // 
            // endYColumn
            // 
            this.endYColumn.DataPropertyName = "EndY";
            this.endYColumn.HeaderText = "End Y";
            this.endYColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.endYColumn.ToolTipText = "Offset at the last frame.";
            this.endYColumn.Width = 66;
            this.endYColumn.Name = "endYColumn";
            // 
            // endZColumn
            // 
            this.endZColumn.DataPropertyName = "EndZ";
            this.endZColumn.HeaderText = "End Z";
            this.endZColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.endZColumn.ToolTipText = "Offset at the last frame.";
            this.endZColumn.Width = 66;
            this.endZColumn.Name = "endZColumn";
            this.rowsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.typeColumn,
            this.fromColumn,
            this.toColumn,
            this.startXColumn,
            this.startYColumn,
            this.startZColumn,
            this.endXColumn,
            this.endYColumn,
            this.endZColumn});
            // 
            // headerPanel
            // 
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Size = new System.Drawing.Size(640, 62);
            this.headerPanel.Name = "headerPanel";
            this.rightPanel.Controls.Add(this.headerPanel);
            // 
            // animationTitleLabel
            // 
            this.animationTitleLabel.Location = new System.Drawing.Point(0, 8);
            this.animationTitleLabel.Size = new System.Drawing.Size(68, 17);
            this.animationTitleLabel.Text = "Animation";
            this.animationTitleLabel.Name = "animationTitleLabel";
            this.headerPanel.Controls.Add(this.animationTitleLabel);
            // 
            // animationBox
            // 
            this.animationBox.Location = new System.Drawing.Point(70, 5);
            this.animationBox.MaxLength = 63;
            this.animationBox.Size = new System.Drawing.Size(200, 23);
            this.animationBox.Name = "animationBox";
            this.headerPanel.Controls.Add(this.animationBox);
            // 
            // opponentTitleLabel
            // 
            this.opponentTitleLabel.Location = new System.Drawing.Point(282, 8);
            this.opponentTitleLabel.Size = new System.Drawing.Size(62, 17);
            this.opponentTitleLabel.Text = "Opponent";
            this.opponentTitleLabel.Name = "opponentTitleLabel";
            this.headerPanel.Controls.Add(this.opponentTitleLabel);
            // 
            // opponentBox
            // 
            this.opponentBox.Location = new System.Drawing.Point(346, 5);
            this.opponentBox.MaxLength = 15;
            this.opponentBox.Size = new System.Drawing.Size(90, 23);
            this.opponentBox.Name = "opponentBox";
            this.headerPanel.Controls.Add(this.opponentBox);
            // 
            // saveEntryButton
            // 
            this.saveEntryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.saveEntryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveEntryButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.saveEntryButton.ForeColor = System.Drawing.Color.White;
            this.saveEntryButton.Location = new System.Drawing.Point(448, 3);
            this.saveEntryButton.Size = new System.Drawing.Size(110, 27);
            this.saveEntryButton.Text = "Save entry";
            this.saveEntryButton.UseVisualStyleBackColor = false;
            this.saveEntryButton.Name = "saveEntryButton";
            this.saveEntryButton.Click += new System.EventHandler(this.saveEntryButton_Click);
            this.headerPanel.Controls.Add(this.saveEntryButton);
            // 
            // helpLabel
            // 
            this.helpLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.helpLabel.Location = new System.Drawing.Point(0, 38);
            this.helpLabel.Size = new System.Drawing.Size(630, 17);
            this.helpLabel.Text = "Each row moves the opponent from its start to its end offset over the frames. Row edits apply straight away.";
            this.helpLabel.Name = "helpLabel";
            this.headerPanel.Controls.Add(this.helpLabel);
            // 
            // rowButtonsPanel
            // 
            this.rowButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.rowButtonsPanel.Size = new System.Drawing.Size(640, 38);
            this.rowButtonsPanel.Name = "rowButtonsPanel";
            this.rightPanel.Controls.Add(this.rowButtonsPanel);
            // 
            // addRowButton
            // 
            this.addRowButton.Location = new System.Drawing.Point(0, 6);
            this.addRowButton.Size = new System.Drawing.Size(96, 28);
            this.addRowButton.Text = "Add row";
            this.addRowButton.UseVisualStyleBackColor = true;
            this.addRowButton.Name = "addRowButton";
            this.addRowButton.Click += new System.EventHandler(this.addRowButton_Click);
            this.rowButtonsPanel.Controls.Add(this.addRowButton);
            // 
            // deleteRowButton
            // 
            this.deleteRowButton.Location = new System.Drawing.Point(100, 6);
            this.deleteRowButton.Size = new System.Drawing.Size(96, 28);
            this.deleteRowButton.Text = "Delete row";
            this.deleteRowButton.UseVisualStyleBackColor = true;
            this.deleteRowButton.Name = "deleteRowButton";
            this.deleteRowButton.Click += new System.EventHandler(this.deleteRowButton_Click);
            this.rowButtonsPanel.Controls.Add(this.deleteRowButton);
            this.toolTip1.SetToolTip(this.searchBox, "Type part of an animation name or opponent code (e.g. 5kgy) and press Enter.");
            this.toolTip1.SetToolTip(this.addButton, "Add an entry after the selected one, for the same animation and a new opponent.");
            this.toolTip1.SetToolTip(this.deleteButton, "Remove the selected entry.");
            this.toolTip1.SetToolTip(this.copyButton, "Copy the selected entry to the clipboard.");
            this.toolTip1.SetToolTip(this.pasteButton, "Paste an entry from the clipboard. An entry for the same animation and opponent is replaced; otherwise it is added.");
            this.toolTip1.SetToolTip(this.animationTitleLabel, "The animation of this character that moves the opponent (e.g. a grab or ultimate).");
            this.toolTip1.SetToolTip(this.animationBox, "Animation name, e.g. 2nrthold0. Click Save entry after changing it.");
            this.toolTip1.SetToolTip(this.opponentTitleLabel, "Character code of the opponent these offsets are for. The game loads them when this character fights that opponent.");
            this.toolTip1.SetToolTip(this.opponentBox, "Opponent character code, e.g. 5kgy. Click Save entry after changing it.");
            this.toolTip1.SetToolTip(this.saveEntryButton, "Apply the animation and opponent names. Row edits apply straight away. Save the file afterwards.");
            this.toolTip1.SetToolTip(this.addRowButton, "Add a row after the selected one, copied from it.");
            this.toolTip1.SetToolTip(this.deleteRowButton, "Remove the selected row.");
            // 
            // Tool_AnmOffsetEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 460);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(976, 499);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Animation Offset Editor";
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Tool_AnmOffsetEditor";
            ((System.ComponentModel.ISupportInitialize)(this.rowsGrid)).EndInit();
            this.rowButtonsPanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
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
        private System.Windows.Forms.Button copyButton;
        private System.Windows.Forms.Button pasteButton;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.DataGridView rowsGrid;
        private System.Windows.Forms.DataGridViewComboBoxColumn typeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fromColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn toColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn startXColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn startYColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn startZColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn endXColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn endYColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn endZColumn;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label animationTitleLabel;
        private System.Windows.Forms.TextBox animationBox;
        private System.Windows.Forms.Label opponentTitleLabel;
        private System.Windows.Forms.TextBox opponentBox;
        private System.Windows.Forms.Button saveEntryButton;
        private System.Windows.Forms.Label helpLabel;
        private System.Windows.Forms.Panel rowButtonsPanel;
        private System.Windows.Forms.Button addRowButton;
        private System.Windows.Forms.Button deleteRowButton;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
