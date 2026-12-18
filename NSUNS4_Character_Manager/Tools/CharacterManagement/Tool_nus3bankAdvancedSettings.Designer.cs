namespace NSUNS4_Character_Manager.Misc
{
    partial class Tool_nus3bankAdvancedSettings
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.headerLabel = new System.Windows.Forms.Label();
            this.hintLabel = new System.Windows.Forms.Label();
            this.settingsGrid = new System.Windows.Forms.DataGridView();
            this.groupColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.settingColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.applyButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.settingsGrid)).BeginInit();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // headerLabel
            //
            this.headerLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(77)))));
            this.headerLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.headerLabel.ForeColor = System.Drawing.Color.White;
            this.headerLabel.Location = new System.Drawing.Point(0, 0);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.headerLabel.Size = new System.Drawing.Size(584, 30);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "Sound";
            this.headerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hintLabel
            //
            this.hintLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.hintLabel.ForeColor = System.Drawing.Color.DimGray;
            this.hintLabel.Location = new System.Drawing.Point(0, 30);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.hintLabel.Size = new System.Drawing.Size(584, 34);
            this.hintLabel.TabIndex = 1;
            this.hintLabel.Text = "Every value stored for this sound. Edit a value in the Value column, then click Apply. Grey rows are values whose purpose was not identified; they are kept as entered.";
            this.hintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // settingsGrid
            //
            this.settingsGrid.AllowUserToAddRows = false;
            this.settingsGrid.AllowUserToDeleteRows = false;
            this.settingsGrid.AllowUserToResizeRows = false;
            this.settingsGrid.BackgroundColor = System.Drawing.SystemColors.Window;
            this.settingsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.settingsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.groupColumn,
            this.settingColumn,
            this.valueColumn});
            this.settingsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystrokeOrF2;
            this.settingsGrid.Location = new System.Drawing.Point(0, 64);
            this.settingsGrid.MultiSelect = false;
            this.settingsGrid.Name = "settingsGrid";
            this.settingsGrid.RowHeadersVisible = false;
            this.settingsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.settingsGrid.Size = new System.Drawing.Size(584, 333);
            this.settingsGrid.TabIndex = 2;
            this.settingsGrid.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.settingsGrid_CellValidating);
            this.settingsGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.settingsGrid_CellEndEdit);
            this.settingsGrid.CurrentCellChanged += new System.EventHandler(this.settingsGrid_CurrentCellChanged);
            //
            // groupColumn
            //
            this.groupColumn.HeaderText = "Group";
            this.groupColumn.Name = "groupColumn";
            this.groupColumn.ReadOnly = true;
            this.groupColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.groupColumn.Width = 150;
            //
            // settingColumn
            //
            this.settingColumn.HeaderText = "Setting";
            this.settingColumn.Name = "settingColumn";
            this.settingColumn.ReadOnly = true;
            this.settingColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.settingColumn.Width = 250;
            //
            // valueColumn
            //
            this.valueColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.valueColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.valueColumn.HeaderText = "Value";
            this.valueColumn.Name = "valueColumn";
            this.valueColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // descriptionLabel
            //
            this.descriptionLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.descriptionLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.descriptionLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.descriptionLabel.Location = new System.Drawing.Point(0, 397);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Padding = new System.Windows.Forms.Padding(6);
            this.descriptionLabel.Size = new System.Drawing.Size(584, 58);
            this.descriptionLabel.TabIndex = 3;
            this.descriptionLabel.Text = "Select a setting to see what it does.";
            //
            // buttonPanel
            //
            this.buttonPanel.Controls.Add(this.applyButton);
            this.buttonPanel.Controls.Add(this.cancelButton);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonPanel.Location = new System.Drawing.Point(0, 455);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(584, 40);
            this.buttonPanel.TabIndex = 4;
            //
            // applyButton
            //
            this.applyButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.applyButton.Location = new System.Drawing.Point(386, 6);
            this.applyButton.Name = "applyButton";
            this.applyButton.Size = new System.Drawing.Size(94, 28);
            this.applyButton.TabIndex = 0;
            this.applyButton.Text = "Apply";
            this.applyButton.UseVisualStyleBackColor = true;
            this.applyButton.Click += new System.EventHandler(this.applyButton_Click);
            //
            // cancelButton
            //
            this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(484, 6);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(94, 28);
            this.cancelButton.TabIndex = 1;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            //
            // Tool_nus3bankAdvancedSettings
            //
            this.AcceptButton = this.applyButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(584, 495);
            this.Controls.Add(this.settingsGrid);
            this.Controls.Add(this.hintLabel);
            this.Controls.Add(this.headerLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.buttonPanel);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(480, 360);
            this.Name = "Tool_nus3bankAdvancedSettings";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Advanced sound settings";
            ((System.ComponentModel.ISupportInitialize)(this.settingsGrid)).EndInit();
            this.buttonPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.DataGridView settingsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn groupColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn settingColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valueColumn;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Panel buttonPanel;
        private System.Windows.Forms.Button applyButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
