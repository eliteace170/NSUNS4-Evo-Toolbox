using System.Drawing;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Tools
{
    partial class Tool_PlayerDecalSettingEditor
    {
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.ToolTip toolTip1;
        private MenuStrip menuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openMenuItem;
        private ToolStripMenuItem saveMenuItem;
        private ToolStripMenuItem saveAsMenuItem;
        private ToolStripSeparator fileMenuSeparator;
        private ToolStripMenuItem closeFileMenuItem;
        private ToolStripButton sortTablesButton;
        private Label tableLabel;
        private ListBox tablesListBox;
        private Button addTableButton;
        private Button duplicateTableButton;
        private Button deleteTableButton;
        private Label entriesLabel;
        private ListBox entriesListBox;
        private Button addButton;
        private Button duplicateButton;
        private Button deleteButton;
        private GroupBox fieldsGroupBox;
        private Label decalNameLabel;
        private TextBox decalNameInput;
        private Panel entryFieldsPanel;
        private Button saveEntryButton;
        private Label entryIdLabel;
        private TextBox entryIdInput;
        private Label boneLabel;
        private ComboBox boneInput;
        private Label textureLabel;
        private ComboBox textureInput;
        private Label directionLabel;
        private ComboBox directionInput;
        private Label positionXLabel;
        private TextBox positionXInput;
        private Label positionYLabel;
        private TextBox positionYInput;
        private Label positionZLabel;
        private TextBox positionZInput;
        private Label unknown1CLabel;
        private TextBox unknown1CInput;
        private Label unknown20Label;
        private TextBox unknown20Input;
        private Label textureScaleLabel;
        private TextBox textureScaleInput;
        private Label unknown28Label;
        private TextBox unknown28Input;
        private Label rotationXDegreesLabel;
        private TextBox rotationXDegreesInput;
        private Label rotationYDegreesLabel;
        private TextBox rotationYDegreesInput;
        private Label rotationZDegreesLabel;
        private TextBox rotationZDegreesInput;
        private Label projectionDepthStartLabel;
        private TextBox projectionDepthStartInput;
        private Label projectionDepthEndLabel;
        private TextBox projectionDepthEndInput;
        private Label unknown40Label;
        private TextBox unknown40Input;
        private Button revertButton;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fileMenuSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.closeFileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sortTablesButton = new System.Windows.Forms.ToolStripButton();
            this.tableLabel = new System.Windows.Forms.Label();
            this.tablesListBox = new System.Windows.Forms.ListBox();
            this.addTableButton = new System.Windows.Forms.Button();
            this.duplicateTableButton = new System.Windows.Forms.Button();
            this.deleteTableButton = new System.Windows.Forms.Button();
            this.entriesLabel = new System.Windows.Forms.Label();
            this.entriesListBox = new System.Windows.Forms.ListBox();
            this.addButton = new System.Windows.Forms.Button();
            this.duplicateButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.fieldsGroupBox = new System.Windows.Forms.GroupBox();
            this.decalNameLabel = new System.Windows.Forms.Label();
            this.decalNameInput = new System.Windows.Forms.TextBox();
            this.entryFieldsPanel = new System.Windows.Forms.Panel();
            this.entryIdLabel = new System.Windows.Forms.Label();
            this.entryIdInput = new System.Windows.Forms.TextBox();
            this.boneLabel = new System.Windows.Forms.Label();
            this.boneInput = new System.Windows.Forms.ComboBox();
            this.textureLabel = new System.Windows.Forms.Label();
            this.textureInput = new System.Windows.Forms.ComboBox();
            this.directionLabel = new System.Windows.Forms.Label();
            this.directionInput = new System.Windows.Forms.ComboBox();
            this.positionXLabel = new System.Windows.Forms.Label();
            this.positionXInput = new System.Windows.Forms.TextBox();
            this.positionYLabel = new System.Windows.Forms.Label();
            this.positionYInput = new System.Windows.Forms.TextBox();
            this.positionZLabel = new System.Windows.Forms.Label();
            this.positionZInput = new System.Windows.Forms.TextBox();
            this.unknown1CLabel = new System.Windows.Forms.Label();
            this.unknown1CInput = new System.Windows.Forms.TextBox();
            this.unknown20Label = new System.Windows.Forms.Label();
            this.unknown20Input = new System.Windows.Forms.TextBox();
            this.textureScaleLabel = new System.Windows.Forms.Label();
            this.textureScaleInput = new System.Windows.Forms.TextBox();
            this.unknown28Label = new System.Windows.Forms.Label();
            this.unknown28Input = new System.Windows.Forms.TextBox();
            this.rotationXDegreesLabel = new System.Windows.Forms.Label();
            this.rotationXDegreesInput = new System.Windows.Forms.TextBox();
            this.rotationYDegreesLabel = new System.Windows.Forms.Label();
            this.rotationYDegreesInput = new System.Windows.Forms.TextBox();
            this.rotationZDegreesLabel = new System.Windows.Forms.Label();
            this.rotationZDegreesInput = new System.Windows.Forms.TextBox();
            this.projectionDepthStartLabel = new System.Windows.Forms.Label();
            this.projectionDepthStartInput = new System.Windows.Forms.TextBox();
            this.projectionDepthEndLabel = new System.Windows.Forms.Label();
            this.projectionDepthEndInput = new System.Windows.Forms.TextBox();
            this.unknown40Label = new System.Windows.Forms.Label();
            this.unknown40Input = new System.Windows.Forms.TextBox();
            this.saveEntryButton = new System.Windows.Forms.Button();
            this.revertButton = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip.SuspendLayout();
            this.fieldsGroupBox.SuspendLayout();
            this.entryFieldsPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "XFBIN files (*.xfbin)|*.xfbin";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.DefaultExt = "xfbin";
            this.saveFileDialog.Filter = "XFBIN files (*.xfbin)|*.xfbin";
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.sortTablesButton});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1054, 24);
            this.menuStrip.TabIndex = 0;
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openMenuItem,
            this.saveMenuItem,
            this.saveAsMenuItem,
            this.fileMenuSeparator,
            this.closeFileMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openMenuItem
            // 
            this.openMenuItem.Name = "openMenuItem";
            this.openMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openMenuItem.Size = new System.Drawing.Size(195, 22);
            this.openMenuItem.Text = "Open…";
            this.openMenuItem.Click += new System.EventHandler(this.OpenMenuItem_Click);
            // 
            // saveMenuItem
            // 
            this.saveMenuItem.Enabled = false;
            this.saveMenuItem.Name = "saveMenuItem";
            this.saveMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveMenuItem.Size = new System.Drawing.Size(195, 22);
            this.saveMenuItem.Text = "Save";
            this.saveMenuItem.Click += new System.EventHandler(this.SaveMenuItem_Click);
            // 
            // saveAsMenuItem
            // 
            this.saveAsMenuItem.Enabled = false;
            this.saveAsMenuItem.Name = "saveAsMenuItem";
            this.saveAsMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.saveAsMenuItem.Size = new System.Drawing.Size(195, 22);
            this.saveAsMenuItem.Text = "Save As…";
            this.saveAsMenuItem.Click += new System.EventHandler(this.SaveAsMenuItem_Click);
            // 
            // fileMenuSeparator
            // 
            this.fileMenuSeparator.Name = "fileMenuSeparator";
            this.fileMenuSeparator.Size = new System.Drawing.Size(192, 6);
            // 
            // closeFileMenuItem
            // 
            this.closeFileMenuItem.Enabled = false;
            this.closeFileMenuItem.Name = "closeFileMenuItem";
            this.closeFileMenuItem.Size = new System.Drawing.Size(195, 22);
            this.closeFileMenuItem.Text = "Close File";
            this.closeFileMenuItem.Click += new System.EventHandler(this.CloseFileMenuItem_Click);
            // 
            // sortTablesButton
            // 
            this.sortTablesButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.sortTablesButton.Name = "sortTablesButton";
            this.sortTablesButton.Size = new System.Drawing.Size(32, 19);
            this.sortTablesButton.Text = "Sort";
            this.sortTablesButton.ToolTipText = "Sort decal tables A-Z.";
            this.sortTablesButton.Click += new System.EventHandler(this.SortTablesButton_Click);
            // 
            // tableLabel
            // 
            this.tableLabel.Location = new System.Drawing.Point(12, 24);
            this.tableLabel.Name = "tableLabel";
            this.tableLabel.Size = new System.Drawing.Size(224, 18);
            this.tableLabel.TabIndex = 3;
            this.tableLabel.Text = "Decal tables";
            // 
            // tablesListBox
            // 
            this.tablesListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.tablesListBox.Enabled = false;
            this.tablesListBox.IntegralHeight = false;
            this.tablesListBox.ItemHeight = 15;
            this.tablesListBox.Location = new System.Drawing.Point(12, 45);
            this.tablesListBox.Name = "tablesListBox";
            this.tablesListBox.Size = new System.Drawing.Size(224, 369);
            this.tablesListBox.TabIndex = 4;
            this.tablesListBox.SelectedIndexChanged += new System.EventHandler(this.TablesListBox_SelectedIndexChanged);
            // 
            // addTableButton
            // 
            this.addTableButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.addTableButton.Enabled = false;
            this.addTableButton.Location = new System.Drawing.Point(12, 422);
            this.addTableButton.Name = "addTableButton";
            this.addTableButton.Size = new System.Drawing.Size(68, 26);
            this.addTableButton.TabIndex = 7;
            this.addTableButton.Text = "Add";
            this.addTableButton.UseVisualStyleBackColor = true;
            this.addTableButton.Click += new System.EventHandler(this.AddTableButton_Click);
            // 
            // duplicateTableButton
            // 
            this.duplicateTableButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.duplicateTableButton.Enabled = false;
            this.duplicateTableButton.Location = new System.Drawing.Point(86, 422);
            this.duplicateTableButton.Name = "duplicateTableButton";
            this.duplicateTableButton.Size = new System.Drawing.Size(76, 26);
            this.duplicateTableButton.TabIndex = 8;
            this.duplicateTableButton.Text = "Duplicate";
            this.duplicateTableButton.UseVisualStyleBackColor = true;
            this.duplicateTableButton.Click += new System.EventHandler(this.DuplicateTableButton_Click);
            // 
            // deleteTableButton
            // 
            this.deleteTableButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.deleteTableButton.Enabled = false;
            this.deleteTableButton.Location = new System.Drawing.Point(168, 422);
            this.deleteTableButton.Name = "deleteTableButton";
            this.deleteTableButton.Size = new System.Drawing.Size(68, 26);
            this.deleteTableButton.TabIndex = 9;
            this.deleteTableButton.Text = "Delete";
            this.deleteTableButton.UseVisualStyleBackColor = true;
            this.deleteTableButton.Click += new System.EventHandler(this.DeleteTableButton_Click);
            // 
            // entriesLabel
            // 
            this.entriesLabel.Location = new System.Drawing.Point(245, 24);
            this.entriesLabel.Name = "entriesLabel";
            this.entriesLabel.Size = new System.Drawing.Size(230, 18);
            this.entriesLabel.TabIndex = 10;
            this.entriesLabel.Text = "Table entries";
            // 
            // entriesListBox
            // 
            this.entriesListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.entriesListBox.IntegralHeight = false;
            this.entriesListBox.ItemHeight = 15;
            this.entriesListBox.Location = new System.Drawing.Point(248, 45);
            this.entriesListBox.Name = "entriesListBox";
            this.entriesListBox.Size = new System.Drawing.Size(230, 369);
            this.entriesListBox.TabIndex = 11;
            this.entriesListBox.SelectedIndexChanged += new System.EventHandler(this.EntriesListBox_SelectedIndexChanged);
            // 
            // addButton
            // 
            this.addButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.addButton.Enabled = false;
            this.addButton.Location = new System.Drawing.Point(248, 422);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(70, 26);
            this.addButton.TabIndex = 12;
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // duplicateButton
            // 
            this.duplicateButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.duplicateButton.Enabled = false;
            this.duplicateButton.Location = new System.Drawing.Point(324, 422);
            this.duplicateButton.Name = "duplicateButton";
            this.duplicateButton.Size = new System.Drawing.Size(78, 26);
            this.duplicateButton.TabIndex = 13;
            this.duplicateButton.Text = "Duplicate";
            this.duplicateButton.UseVisualStyleBackColor = true;
            this.duplicateButton.Click += new System.EventHandler(this.DuplicateButton_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.deleteButton.Enabled = false;
            this.deleteButton.Location = new System.Drawing.Point(408, 422);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(70, 26);
            this.deleteButton.TabIndex = 14;
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // fieldsGroupBox
            // 
            this.fieldsGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fieldsGroupBox.Controls.Add(this.decalNameLabel);
            this.fieldsGroupBox.Controls.Add(this.decalNameInput);
            this.fieldsGroupBox.Controls.Add(this.entryFieldsPanel);
            this.fieldsGroupBox.Controls.Add(this.saveEntryButton);
            this.fieldsGroupBox.Controls.Add(this.revertButton);
            this.fieldsGroupBox.Enabled = false;
            this.fieldsGroupBox.Location = new System.Drawing.Point(490, 34);
            this.fieldsGroupBox.Name = "fieldsGroupBox";
            this.fieldsGroupBox.Size = new System.Drawing.Size(552, 430);
            this.fieldsGroupBox.TabIndex = 15;
            this.fieldsGroupBox.TabStop = false;
            this.fieldsGroupBox.Text = "Decal details";
            // 
            // decalNameLabel
            // 
            this.decalNameLabel.Location = new System.Drawing.Point(14, 28);
            this.decalNameLabel.Name = "decalNameLabel";
            this.decalNameLabel.Size = new System.Drawing.Size(132, 20);
            this.decalNameLabel.TabIndex = 0;
            this.decalNameLabel.Text = "Decal name";
            // 
            // decalNameInput
            // 
            this.decalNameInput.Location = new System.Drawing.Point(149, 24);
            this.decalNameInput.Name = "decalNameInput";
            this.decalNameInput.Size = new System.Drawing.Size(287, 23);
            this.decalNameInput.TabIndex = 0;
            this.decalNameInput.TextChanged += new System.EventHandler(this.DecalNameInput_TextChanged);
            // 
            // entryFieldsPanel
            // 
            this.entryFieldsPanel.Controls.Add(this.entryIdLabel);
            this.entryFieldsPanel.Controls.Add(this.entryIdInput);
            this.entryFieldsPanel.Controls.Add(this.boneLabel);
            this.entryFieldsPanel.Controls.Add(this.boneInput);
            this.entryFieldsPanel.Controls.Add(this.textureLabel);
            this.entryFieldsPanel.Controls.Add(this.textureInput);
            this.entryFieldsPanel.Controls.Add(this.directionLabel);
            this.entryFieldsPanel.Controls.Add(this.directionInput);
            this.entryFieldsPanel.Controls.Add(this.positionXLabel);
            this.entryFieldsPanel.Controls.Add(this.positionXInput);
            this.entryFieldsPanel.Controls.Add(this.positionYLabel);
            this.entryFieldsPanel.Controls.Add(this.positionYInput);
            this.entryFieldsPanel.Controls.Add(this.positionZLabel);
            this.entryFieldsPanel.Controls.Add(this.positionZInput);
            this.entryFieldsPanel.Controls.Add(this.unknown1CLabel);
            this.entryFieldsPanel.Controls.Add(this.unknown1CInput);
            this.entryFieldsPanel.Controls.Add(this.unknown20Label);
            this.entryFieldsPanel.Controls.Add(this.unknown20Input);
            this.entryFieldsPanel.Controls.Add(this.textureScaleLabel);
            this.entryFieldsPanel.Controls.Add(this.textureScaleInput);
            this.entryFieldsPanel.Controls.Add(this.unknown28Label);
            this.entryFieldsPanel.Controls.Add(this.unknown28Input);
            this.entryFieldsPanel.Controls.Add(this.rotationXDegreesLabel);
            this.entryFieldsPanel.Controls.Add(this.rotationXDegreesInput);
            this.entryFieldsPanel.Controls.Add(this.rotationYDegreesLabel);
            this.entryFieldsPanel.Controls.Add(this.rotationYDegreesInput);
            this.entryFieldsPanel.Controls.Add(this.rotationZDegreesLabel);
            this.entryFieldsPanel.Controls.Add(this.rotationZDegreesInput);
            this.entryFieldsPanel.Controls.Add(this.projectionDepthStartLabel);
            this.entryFieldsPanel.Controls.Add(this.projectionDepthStartInput);
            this.entryFieldsPanel.Controls.Add(this.projectionDepthEndLabel);
            this.entryFieldsPanel.Controls.Add(this.projectionDepthEndInput);
            this.entryFieldsPanel.Controls.Add(this.unknown40Label);
            this.entryFieldsPanel.Controls.Add(this.unknown40Input);
            this.entryFieldsPanel.Location = new System.Drawing.Point(0, 57);
            this.entryFieldsPanel.Name = "entryFieldsPanel";
            this.entryFieldsPanel.Size = new System.Drawing.Size(550, 310);
            this.entryFieldsPanel.TabIndex = 1;
            // 
            // entryIdLabel
            // 
            this.entryIdLabel.Location = new System.Drawing.Point(14, 12);
            this.entryIdLabel.Name = "entryIdLabel";
            this.entryIdLabel.Size = new System.Drawing.Size(132, 20);
            this.entryIdLabel.TabIndex = 0;
            this.entryIdLabel.Text = "Entry ID";
            // 
            // entryIdInput
            // 
            this.entryIdInput.Location = new System.Drawing.Point(149, 8);
            this.entryIdInput.Name = "entryIdInput";
            this.entryIdInput.Size = new System.Drawing.Size(115, 23);
            this.entryIdInput.TabIndex = 1;
            this.entryIdInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // boneLabel
            // 
            this.boneLabel.Location = new System.Drawing.Point(14, 45);
            this.boneLabel.Name = "boneLabel";
            this.boneLabel.Size = new System.Drawing.Size(132, 20);
            this.boneLabel.TabIndex = 2;
            this.boneLabel.Text = "Bone";
            // 
            // boneInput
            // 
            this.boneInput.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.boneInput.DropDownWidth = 165;
            this.boneInput.Location = new System.Drawing.Point(149, 41);
            this.boneInput.Name = "boneInput";
            this.boneInput.Size = new System.Drawing.Size(115, 23);
            this.boneInput.TabIndex = 3;
            this.boneInput.SelectedIndexChanged += new System.EventHandler(this.Field_Changed);
            // 
            // textureLabel
            // 
            this.textureLabel.Location = new System.Drawing.Point(14, 78);
            this.textureLabel.Name = "textureLabel";
            this.textureLabel.Size = new System.Drawing.Size(132, 20);
            this.textureLabel.TabIndex = 4;
            this.textureLabel.Text = "Texture";
            // 
            // textureInput
            // 
            this.textureInput.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.textureInput.DropDownWidth = 165;
            this.textureInput.Location = new System.Drawing.Point(149, 74);
            this.textureInput.Name = "textureInput";
            this.textureInput.Size = new System.Drawing.Size(115, 23);
            this.textureInput.TabIndex = 5;
            this.textureInput.SelectedIndexChanged += new System.EventHandler(this.Field_Changed);
            // 
            // directionLabel
            // 
            this.directionLabel.Location = new System.Drawing.Point(14, 111);
            this.directionLabel.Name = "directionLabel";
            this.directionLabel.Size = new System.Drawing.Size(132, 20);
            this.directionLabel.TabIndex = 6;
            this.directionLabel.Text = "Projection direction";
            // 
            // directionInput
            // 
            this.directionInput.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.directionInput.DropDownWidth = 165;
            this.directionInput.Location = new System.Drawing.Point(149, 107);
            this.directionInput.Name = "directionInput";
            this.directionInput.Size = new System.Drawing.Size(115, 23);
            this.directionInput.TabIndex = 7;
            this.directionInput.SelectedIndexChanged += new System.EventHandler(this.Field_Changed);
            // 
            // positionXLabel
            // 
            this.positionXLabel.Location = new System.Drawing.Point(14, 144);
            this.positionXLabel.Name = "positionXLabel";
            this.positionXLabel.Size = new System.Drawing.Size(132, 20);
            this.positionXLabel.TabIndex = 8;
            this.positionXLabel.Text = "Position offset X";
            // 
            // positionXInput
            // 
            this.positionXInput.Location = new System.Drawing.Point(149, 140);
            this.positionXInput.Name = "positionXInput";
            this.positionXInput.Size = new System.Drawing.Size(115, 23);
            this.positionXInput.TabIndex = 9;
            this.positionXInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // positionYLabel
            // 
            this.positionYLabel.Location = new System.Drawing.Point(14, 177);
            this.positionYLabel.Name = "positionYLabel";
            this.positionYLabel.Size = new System.Drawing.Size(132, 20);
            this.positionYLabel.TabIndex = 10;
            this.positionYLabel.Text = "Position offset Y";
            // 
            // positionYInput
            // 
            this.positionYInput.Location = new System.Drawing.Point(149, 173);
            this.positionYInput.Name = "positionYInput";
            this.positionYInput.Size = new System.Drawing.Size(115, 23);
            this.positionYInput.TabIndex = 11;
            this.positionYInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // positionZLabel
            // 
            this.positionZLabel.Location = new System.Drawing.Point(14, 210);
            this.positionZLabel.Name = "positionZLabel";
            this.positionZLabel.Size = new System.Drawing.Size(132, 20);
            this.positionZLabel.TabIndex = 12;
            this.positionZLabel.Text = "Position offset Z";
            // 
            // positionZInput
            // 
            this.positionZInput.Location = new System.Drawing.Point(149, 206);
            this.positionZInput.Name = "positionZInput";
            this.positionZInput.Size = new System.Drawing.Size(115, 23);
            this.positionZInput.TabIndex = 13;
            this.positionZInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // unknown1CLabel
            // 
            this.unknown1CLabel.Location = new System.Drawing.Point(286, 177);
            this.unknown1CLabel.Name = "unknown1CLabel";
            this.unknown1CLabel.Size = new System.Drawing.Size(132, 20);
            this.unknown1CLabel.TabIndex = 26;
            this.unknown1CLabel.Text = "Unused 1";
            // 
            // unknown1CInput
            // 
            this.unknown1CInput.Location = new System.Drawing.Point(421, 173);
            this.unknown1CInput.Name = "unknown1CInput";
            this.unknown1CInput.Size = new System.Drawing.Size(115, 23);
            this.unknown1CInput.TabIndex = 27;
            this.unknown1CInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // unknown20Label
            // 
            this.unknown20Label.Location = new System.Drawing.Point(286, 210);
            this.unknown20Label.Name = "unknown20Label";
            this.unknown20Label.Size = new System.Drawing.Size(132, 20);
            this.unknown20Label.TabIndex = 28;
            this.unknown20Label.Text = "Unused 2";
            // 
            // unknown20Input
            // 
            this.unknown20Input.Location = new System.Drawing.Point(421, 206);
            this.unknown20Input.Name = "unknown20Input";
            this.unknown20Input.Size = new System.Drawing.Size(115, 23);
            this.unknown20Input.TabIndex = 29;
            this.unknown20Input.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // textureScaleLabel
            // 
            this.textureScaleLabel.Location = new System.Drawing.Point(14, 243);
            this.textureScaleLabel.Name = "textureScaleLabel";
            this.textureScaleLabel.Size = new System.Drawing.Size(132, 20);
            this.textureScaleLabel.TabIndex = 14;
            this.textureScaleLabel.Text = "Texture scale";
            // 
            // textureScaleInput
            // 
            this.textureScaleInput.Location = new System.Drawing.Point(149, 239);
            this.textureScaleInput.Name = "textureScaleInput";
            this.textureScaleInput.Size = new System.Drawing.Size(115, 23);
            this.textureScaleInput.TabIndex = 15;
            this.textureScaleInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // unknown28Label
            // 
            this.unknown28Label.Location = new System.Drawing.Point(286, 243);
            this.unknown28Label.Name = "unknown28Label";
            this.unknown28Label.Size = new System.Drawing.Size(132, 20);
            this.unknown28Label.TabIndex = 30;
            this.unknown28Label.Text = "Unused 3";
            // 
            // unknown28Input
            // 
            this.unknown28Input.Location = new System.Drawing.Point(421, 239);
            this.unknown28Input.Name = "unknown28Input";
            this.unknown28Input.Size = new System.Drawing.Size(115, 23);
            this.unknown28Input.TabIndex = 31;
            this.unknown28Input.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // rotationXDegreesLabel
            // 
            this.rotationXDegreesLabel.Location = new System.Drawing.Point(286, 12);
            this.rotationXDegreesLabel.Name = "rotationXDegreesLabel";
            this.rotationXDegreesLabel.Size = new System.Drawing.Size(132, 20);
            this.rotationXDegreesLabel.TabIndex = 16;
            this.rotationXDegreesLabel.Text = "Rotation X (degrees)";
            // 
            // rotationXDegreesInput
            // 
            this.rotationXDegreesInput.Location = new System.Drawing.Point(421, 8);
            this.rotationXDegreesInput.Name = "rotationXDegreesInput";
            this.rotationXDegreesInput.Size = new System.Drawing.Size(115, 23);
            this.rotationXDegreesInput.TabIndex = 17;
            this.rotationXDegreesInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // rotationYDegreesLabel
            // 
            this.rotationYDegreesLabel.Location = new System.Drawing.Point(286, 45);
            this.rotationYDegreesLabel.Name = "rotationYDegreesLabel";
            this.rotationYDegreesLabel.Size = new System.Drawing.Size(132, 20);
            this.rotationYDegreesLabel.TabIndex = 18;
            this.rotationYDegreesLabel.Text = "Rotation Y (degrees)";
            // 
            // rotationYDegreesInput
            // 
            this.rotationYDegreesInput.Location = new System.Drawing.Point(421, 41);
            this.rotationYDegreesInput.Name = "rotationYDegreesInput";
            this.rotationYDegreesInput.Size = new System.Drawing.Size(115, 23);
            this.rotationYDegreesInput.TabIndex = 19;
            this.rotationYDegreesInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // rotationZDegreesLabel
            // 
            this.rotationZDegreesLabel.Location = new System.Drawing.Point(286, 78);
            this.rotationZDegreesLabel.Name = "rotationZDegreesLabel";
            this.rotationZDegreesLabel.Size = new System.Drawing.Size(132, 20);
            this.rotationZDegreesLabel.TabIndex = 20;
            this.rotationZDegreesLabel.Text = "Rotation Z (degrees)";
            // 
            // rotationZDegreesInput
            // 
            this.rotationZDegreesInput.Location = new System.Drawing.Point(421, 74);
            this.rotationZDegreesInput.Name = "rotationZDegreesInput";
            this.rotationZDegreesInput.Size = new System.Drawing.Size(115, 23);
            this.rotationZDegreesInput.TabIndex = 21;
            this.rotationZDegreesInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // projectionDepthStartLabel
            // 
            this.projectionDepthStartLabel.Location = new System.Drawing.Point(286, 111);
            this.projectionDepthStartLabel.Name = "projectionDepthStartLabel";
            this.projectionDepthStartLabel.Size = new System.Drawing.Size(132, 20);
            this.projectionDepthStartLabel.TabIndex = 22;
            this.projectionDepthStartLabel.Text = "Projection depth start";
            // 
            // projectionDepthStartInput
            // 
            this.projectionDepthStartInput.Location = new System.Drawing.Point(421, 107);
            this.projectionDepthStartInput.Name = "projectionDepthStartInput";
            this.projectionDepthStartInput.Size = new System.Drawing.Size(115, 23);
            this.projectionDepthStartInput.TabIndex = 23;
            this.projectionDepthStartInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // projectionDepthEndLabel
            // 
            this.projectionDepthEndLabel.Location = new System.Drawing.Point(286, 144);
            this.projectionDepthEndLabel.Name = "projectionDepthEndLabel";
            this.projectionDepthEndLabel.Size = new System.Drawing.Size(132, 20);
            this.projectionDepthEndLabel.TabIndex = 24;
            this.projectionDepthEndLabel.Text = "Projection depth end";
            // 
            // projectionDepthEndInput
            // 
            this.projectionDepthEndInput.Location = new System.Drawing.Point(421, 140);
            this.projectionDepthEndInput.Name = "projectionDepthEndInput";
            this.projectionDepthEndInput.Size = new System.Drawing.Size(115, 23);
            this.projectionDepthEndInput.TabIndex = 25;
            this.projectionDepthEndInput.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // unknown40Label
            // 
            this.unknown40Label.Location = new System.Drawing.Point(286, 276);
            this.unknown40Label.Name = "unknown40Label";
            this.unknown40Label.Size = new System.Drawing.Size(132, 20);
            this.unknown40Label.TabIndex = 32;
            this.unknown40Label.Text = "Unused 4";
            // 
            // unknown40Input
            // 
            this.unknown40Input.Location = new System.Drawing.Point(421, 272);
            this.unknown40Input.Name = "unknown40Input";
            this.unknown40Input.Size = new System.Drawing.Size(115, 23);
            this.unknown40Input.TabIndex = 33;
            this.unknown40Input.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // saveEntryButton
            // 
            this.saveEntryButton.Enabled = false;
            this.saveEntryButton.Location = new System.Drawing.Point(358, 380);
            this.saveEntryButton.Name = "saveEntryButton";
            this.saveEntryButton.Size = new System.Drawing.Size(84, 26);
            this.saveEntryButton.TabIndex = 2;
            this.saveEntryButton.Text = "Save edits";
            this.saveEntryButton.UseVisualStyleBackColor = true;
            this.saveEntryButton.Click += new System.EventHandler(this.SaveEntryButton_Click);
            // 
            // revertButton
            // 
            this.revertButton.Enabled = false;
            this.revertButton.Location = new System.Drawing.Point(448, 380);
            this.revertButton.Name = "revertButton";
            this.revertButton.Size = new System.Drawing.Size(88, 26);
            this.revertButton.TabIndex = 3;
            this.revertButton.Text = "Discard edits";
            this.revertButton.UseVisualStyleBackColor = true;
            this.revertButton.Click += new System.EventHandler(this.RevertButton_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 463);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1054, 22);
            this.statusStrip.TabIndex = 16;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(184, 17);
            this.statusLabel.Text = "Open a playerDecalSetting XFBIN.";
            // 
            // Tool_PlayerDecalSettingEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.toolTip1.SetToolTip(this.decalNameLabel, "Model code this table belongs to. The game loads the table named <model code>_decalSetting.");
            this.toolTip1.SetToolTip(this.entryIdLabel, "ID of this decal. Each ID can only be used once per table.");
            this.toolTip1.SetToolTip(this.boneLabel, "Bone the decal is placed on.");
            this.toolTip1.SetToolTip(this.textureLabel, "Body Damage uses 1cmnbody_dmg_t1; Mud uses 1cmnmud.");
            this.toolTip1.SetToolTip(this.directionLabel, "Bone direction the decal is projected along.");
            this.toolTip1.SetToolTip(this.positionXLabel, "Added to the bone position.");
            this.toolTip1.SetToolTip(this.positionYLabel, "Added to the bone position.");
            this.toolTip1.SetToolTip(this.positionZLabel, "Added to the bone position.");
            this.toolTip1.SetToolTip(this.textureScaleLabel, "Size of the decal texture.");
            this.toolTip1.SetToolTip(this.rotationXDegreesLabel, "Rotation of the decal, in degrees.");
            this.toolTip1.SetToolTip(this.rotationYDegreesLabel, "Rotation of the decal, in degrees.");
            this.toolTip1.SetToolTip(this.rotationZDegreesLabel, "Rotation of the decal, in degrees.");
            this.toolTip1.SetToolTip(this.projectionDepthStartLabel, "How far in front of the surface the projection starts.");
            this.toolTip1.SetToolTip(this.projectionDepthEndLabel, "How far behind the surface the projection reaches.");
            this.toolTip1.SetToolTip(this.unknown1CLabel, "The game never reads this value. Saved as entered.");
            this.toolTip1.SetToolTip(this.unknown20Label, "The game never reads this value. Saved as entered.");
            this.toolTip1.SetToolTip(this.unknown28Label, "The game never reads this value. Saved as entered.");
            this.toolTip1.SetToolTip(this.unknown40Label, "The game never reads this value. Saved as entered.");
            this.ClientSize = new System.Drawing.Size(1054, 485);
            this.Controls.Add(this.tableLabel);
            this.Controls.Add(this.tablesListBox);
            this.Controls.Add(this.addTableButton);
            this.Controls.Add(this.duplicateTableButton);
            this.Controls.Add(this.deleteTableButton);
            this.Controls.Add(this.entriesLabel);
            this.Controls.Add(this.entriesListBox);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.duplicateButton);
            this.Controls.Add(this.deleteButton);
            this.Controls.Add(this.fieldsGroupBox);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1070, 524);
            this.Name = "Tool_PlayerDecalSettingEditor";
            this.Text = "Player Decal Settings Editor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Editor_FormClosing);
            this.Load += new System.EventHandler(this.Editor_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.fieldsGroupBox.ResumeLayout(false);
            this.fieldsGroupBox.PerformLayout();
            this.entryFieldsPanel.ResumeLayout(false);
            this.entryFieldsPanel.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
