namespace NSUNS4_Character_Manager
{
    partial class Tool_SelectStageEditor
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
            this.mainPanel = new System.Windows.Forms.Panel();
            this.stagesGrid = new System.Windows.Forms.DataGridView();
            this.idColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stageColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hellColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.countLabel = new System.Windows.Forms.Label();
            this.buttonsPanel = new System.Windows.Forms.Panel();
            this.addButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.upButton = new System.Windows.Forms.Button();
            this.downButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.buttonsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stagesGrid)).BeginInit();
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
            this.statusStrip1.Location = new System.Drawing.Point(0, 478);
            this.statusStrip1.Size = new System.Drawing.Size(700, 22);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            // 
            // statusLabel
            // 
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Open select_stage.xfbin to begin.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Name = "statusLabel";
            // 
            // mainPanel
            // 
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Padding = new System.Windows.Forms.Padding(8, 4, 8, 6);
            this.mainPanel.Name = "mainPanel";
            // 
            // stagesGrid
            // 
            this.stagesGrid.AllowUserToAddRows = false;
            this.stagesGrid.AllowUserToDeleteRows = false;
            this.stagesGrid.AllowUserToResizeRows = false;
            this.stagesGrid.BackgroundColor = System.Drawing.SystemColors.Control;
            this.stagesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.stagesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stagesGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.stagesGrid.EnableHeadersVisualStyles = false;
            this.stagesGrid.MultiSelect = false;
            this.stagesGrid.RowHeadersVisible = false;
            this.stagesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.stagesGrid.Name = "stagesGrid";
            this.stagesGrid.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.stagesGrid_DataError);
            this.stagesGrid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.stagesGrid_CellValueChanged);
            this.stagesGrid.CurrentCellDirtyStateChanged += new System.EventHandler(this.stagesGrid_CurrentCellDirtyStateChanged);
            this.mainPanel.Controls.Add(this.stagesGrid);
            this.stagesGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.stagesGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.stagesGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.stagesGrid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.stagesGrid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            // 
            // idColumn
            // 
            this.idColumn.DataPropertyName = "Id";
            this.idColumn.HeaderText = "Slot";
            this.idColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.idColumn.ToolTipText = "Position of the stage on the stage select screen (id in the file).";
            this.idColumn.Width = 60;
            this.idColumn.Name = "idColumn";
            // 
            // nameColumn
            // 
            this.nameColumn.DataPropertyName = "NameId";
            this.nameColumn.HeaderText = "Name message ID";
            this.nameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.nameColumn.ToolTipText = "Message ID of the stage name shown on the select screen, e.g. c_sta_73.";
            this.nameColumn.Width = 170;
            this.nameColumn.Name = "nameColumn";
            // 
            // stageColumn
            // 
            this.stageColumn.DataPropertyName = "StageId";
            this.stageColumn.HeaderText = "Stage";
            this.stageColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.stageColumn.ToolTipText = "Stage ID that is loaded, as named in StageInfo, e.g. STAGE_SD62B.";
            this.stageColumn.Width = 230;
            this.stageColumn.Name = "stageColumn";
            // 
            // hellColumn
            // 
            this.hellColumn.DataPropertyName = "Wall Break";
            this.hellColumn.HeaderText = "Wall Break";
            this.hellColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.hellColumn.ToolTipText = "The file's Wall Break flag. Off for every stock stage.";
            this.hellColumn.Width = 60;
            this.hellColumn.Name = "hellColumn";
            this.stageColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.stagesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idColumn,
            this.nameColumn,
            this.stageColumn,
            this.hellColumn});
            // 
            // countLabel
            // 
            this.countLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.countLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.countLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.countLabel.Size = new System.Drawing.Size(684, 24);
            this.countLabel.Text = "No file open";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.countLabel.Name = "countLabel";
            this.mainPanel.Controls.Add(this.countLabel);
            // 
            // buttonsPanel
            // 
            this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonsPanel.Size = new System.Drawing.Size(684, 38);
            this.buttonsPanel.Name = "buttonsPanel";
            this.mainPanel.Controls.Add(this.buttonsPanel);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(0, 6);
            this.addButton.Size = new System.Drawing.Size(96, 28);
            this.addButton.Text = "Add stage";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Name = "addButton";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            this.buttonsPanel.Controls.Add(this.addButton);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(100, 6);
            this.deleteButton.Size = new System.Drawing.Size(96, 28);
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            this.buttonsPanel.Controls.Add(this.deleteButton);
            // 
            // upButton
            // 
            this.upButton.Location = new System.Drawing.Point(200, 6);
            this.upButton.Size = new System.Drawing.Size(96, 28);
            this.upButton.Text = "Move up";
            this.upButton.UseVisualStyleBackColor = true;
            this.upButton.Name = "upButton";
            this.upButton.Click += new System.EventHandler(this.upButton_Click);
            this.buttonsPanel.Controls.Add(this.upButton);
            // 
            // downButton
            // 
            this.downButton.Location = new System.Drawing.Point(300, 6);
            this.downButton.Size = new System.Drawing.Size(96, 28);
            this.downButton.Text = "Move down";
            this.downButton.UseVisualStyleBackColor = true;
            this.downButton.Name = "downButton";
            this.downButton.Click += new System.EventHandler(this.downButton_Click);
            this.buttonsPanel.Controls.Add(this.downButton);
            this.toolTip1.SetToolTip(this.addButton, "Add a stage after the selected one, copied from it, with the next free slot number.");
            this.toolTip1.SetToolTip(this.deleteButton, "Remove the selected stage from the select screen.");
            this.toolTip1.SetToolTip(this.upButton, "Move the selected stage up the list.");
            this.toolTip1.SetToolTip(this.downButton, "Move the selected stage down the list.");
            // 
            // Tool_SelectStageEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 500);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(560, 360);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stage Select Editor";
            this.Load += new System.EventHandler(this.Tool_SelectStageEditor_Load);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Tool_SelectStageEditor";
            ((System.ComponentModel.ISupportInitialize)(this.stagesGrid)).EndInit();
            this.buttonsPanel.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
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
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.DataGridView stagesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn idColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stageColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn hellColumn;
        private System.Windows.Forms.Label countLabel;
        private System.Windows.Forms.Panel buttonsPanel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button upButton;
        private System.Windows.Forms.Button downButton;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
