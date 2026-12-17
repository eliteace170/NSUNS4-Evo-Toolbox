namespace NSUNS4_Character_Manager.Tools
{
    partial class Tool_AwakeAuraEditor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Characode_text = new System.Windows.Forms.TextBox();
            this.SkillFile_text = new System.Windows.Forms.TextBox();
            this.Effect_text = new System.Windows.Forms.TextBox();
            this.MainBone_text = new System.Windows.Forms.TextBox();
            this.SecondBone_text = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.pasteButton = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.Search_TB = new System.Windows.Forms.TextBox();
            this.Search = new System.Windows.Forms.Button();
            this.components = new System.ComponentModel.Container();
            this.awakeCheck = new System.Windows.Forms.CheckBox();
            this.normalCheck = new System.Windows.Forms.CheckBox();
            this.mainPrefixCheck = new System.Windows.Forms.CheckBox();
            this.secondPrefixCheck = new System.Windows.Forms.CheckBox();
            this.placementLabel = new System.Windows.Forms.Label();
            this.placementComboBox = new System.Windows.Forms.ComboBox();
            this.altTextureCheck = new System.Windows.Forms.CheckBox();
            this.unused1Label = new System.Windows.Forms.Label();
            this.unused1Box = new System.Windows.Forms.NumericUpDown();
            this.unused2Label = new System.Windows.Forms.Label();
            this.unused2Box = new System.Windows.Forms.NumericUpDown();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.unused1Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused2Box)).BeginInit();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 15;
            this.listBox1.Location = new System.Drawing.Point(0, 27);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(178, 268);
            this.listBox1.TabIndex = 2;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("CC2 RocknRoll Latin DB", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(620, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.closeFileToolStripMenuItem});
            this.fileToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.saveAsToolStripMenuItem.Text = "Save as";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // closeFileToolStripMenuItem
            // 
            this.closeFileToolStripMenuItem.Name = "closeFileToolStripMenuItem";
            this.closeFileToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.closeFileToolStripMenuItem.Text = "Close file";
            this.closeFileToolStripMenuItem.Click += new System.EventHandler(this.closeFileToolStripMenuItem_Click);
            // 
            // Characode_text
            // 
            this.Characode_text.Location = new System.Drawing.Point(261, 27);
            this.Characode_text.Name = "Characode_text";
            this.Characode_text.Size = new System.Drawing.Size(355, 23);
            this.Characode_text.TabIndex = 4;
            // 
            // SkillFile_text
            // 
            this.SkillFile_text.Location = new System.Drawing.Point(261, 53);
            this.SkillFile_text.Name = "SkillFile_text";
            this.SkillFile_text.Size = new System.Drawing.Size(355, 23);
            this.SkillFile_text.TabIndex = 5;
            // 
            // Effect_text
            // 
            this.Effect_text.Location = new System.Drawing.Point(261, 79);
            this.Effect_text.Name = "Effect_text";
            this.Effect_text.Size = new System.Drawing.Size(355, 23);
            this.Effect_text.TabIndex = 6;
            // 
            // MainBone_text
            // 
            this.MainBone_text.Location = new System.Drawing.Point(261, 105);
            this.MainBone_text.Name = "MainBone_text";
            this.MainBone_text.Size = new System.Drawing.Size(355, 23);
            this.MainBone_text.TabIndex = 7;
            // 
            // SecondBone_text
            // 
            this.SecondBone_text.Location = new System.Drawing.Point(261, 131);
            this.SecondBone_text.Name = "SecondBone_text";
            this.SecondBone_text.Size = new System.Drawing.Size(355, 23);
            this.SecondBone_text.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(193, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 15);
            this.label1.TabIndex = 11;
            this.label1.Text = "Characode";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(210, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 15);
            this.label2.TabIndex = 12;
            this.label2.Text = "Skill file";
            this.toolTip1.SetToolTip(this.label2, "Skill file (in data/skill/) that holds the effect.");
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(219, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 15);
            this.label3.TabIndex = 13;
            this.label3.Text = "Effect";
            this.toolTip1.SetToolTip(this.label3, "Effect name inside the skill file.");
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(193, 108);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 15);
            this.label4.TabIndex = 14;
            this.label4.Text = "Main bone";
            this.toolTip1.SetToolTip(this.label4, "Bone the effect is attached to.");
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(181, 134);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 15);
            this.label5.TabIndex = 15;
            this.label5.Text = "Second bone";
            this.toolTip1.SetToolTip(this.label5, "Second bone. Only used when Placement is \"Stretched between main and second bone\".");
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1, 297);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(58, 23);
            this.button1.TabIndex = 16;
            this.button1.Text = "Copy";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // pasteButton
            //
            this.pasteButton.Location = new System.Drawing.Point(59, 297);
            this.pasteButton.Name = "pasteButton";
            this.pasteButton.Size = new System.Drawing.Size(59, 23);
            this.pasteButton.TabIndex = 34;
            this.pasteButton.Text = "Paste";
            this.pasteButton.UseVisualStyleBackColor = true;
            this.pasteButton.Click += new System.EventHandler(this.pasteButton_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(183, 295);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(433, 45);
            this.button2.TabIndex = 17;
            this.button2.Text = "Save entry";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(118, 297);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(60, 23);
            this.button3.TabIndex = 18;
            this.button3.Text = "Delete";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Search_TB
            // 
            this.Search_TB.Location = new System.Drawing.Point(2, 320);
            this.Search_TB.MaxLength = 15;
            this.Search_TB.Name = "Search_TB";
            this.Search_TB.Size = new System.Drawing.Size(84, 23);
            this.Search_TB.TabIndex = 30;
            // 
            // Search
            // 
            this.Search.Location = new System.Drawing.Point(87, 320);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(91, 23);
            this.Search.TabIndex = 29;
            this.Search.Text = "Search";
            this.Search.UseVisualStyleBackColor = true;
            this.Search.Click += new System.EventHandler(this.Search_Click);
            // 
            // awakeCheck
            // 
            this.awakeCheck.AutoSize = true;
            this.awakeCheck.Location = new System.Drawing.Point(261, 160);
            this.awakeCheck.Name = "awakeCheck";
            this.awakeCheck.TabIndex = 31;
            this.awakeCheck.Text = "Show while awakened";
            this.awakeCheck.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.awakeCheck, "Show this effect while the character is awakened.");
            // 
            // normalCheck
            // 
            this.normalCheck.AutoSize = true;
            this.normalCheck.Location = new System.Drawing.Point(425, 160);
            this.normalCheck.Name = "normalCheck";
            this.normalCheck.TabIndex = 32;
            this.normalCheck.Text = "Show while not awakened";
            this.normalCheck.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.normalCheck, "Show this effect while the character is not awakened. Ignored when \"Show while awakened\" is also on.\nWith both off, the effect only appears when the character's own code turns on its special aura.");
            // 
            // mainPrefixCheck
            // 
            this.mainPrefixCheck.AutoSize = true;
            this.mainPrefixCheck.Location = new System.Drawing.Point(261, 185);
            this.mainPrefixCheck.Name = "mainPrefixCheck";
            this.mainPrefixCheck.TabIndex = 33;
            this.mainPrefixCheck.Text = "Model code on main bone";
            this.mainPrefixCheck.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.mainPrefixCheck, "Put the character's model code (for example \"2nrt00t0 \") in front of the Main bone name, so the bone is found on that model.");
            // 
            // secondPrefixCheck
            // 
            this.secondPrefixCheck.AutoSize = true;
            this.secondPrefixCheck.Location = new System.Drawing.Point(425, 185);
            this.secondPrefixCheck.Name = "secondPrefixCheck";
            this.secondPrefixCheck.TabIndex = 34;
            this.secondPrefixCheck.Text = "Model code on second bone";
            this.secondPrefixCheck.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.secondPrefixCheck, "Put the character's model code (for example \"2nrt00t0 \") in front of the Second bone name.");
            // 
            // placementLabel
            // 
            this.placementLabel.AutoSize = true;
            this.placementLabel.Location = new System.Drawing.Point(196, 213);
            this.placementLabel.Name = "placementLabel";
            this.placementLabel.TabIndex = 35;
            this.placementLabel.Text = "Placement";
            this.toolTip1.SetToolTip(this.placementLabel, "Where the effect sits:\nAttached to main bone - follows the Main bone.\nOn the ground under the character - placed at the character's ground position.\nStretched between main and second bone - placed from the Main bone toward the Second bone (used for Susanoo).");
            // 
            // placementComboBox
            // 
            this.placementComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.placementComboBox.FormattingEnabled = true;
            this.placementComboBox.Items.AddRange(new object[] {
            "Attached to main bone",
            "On the ground under the character",
            "Stretched between main and second bone"});
            this.placementComboBox.Location = new System.Drawing.Point(261, 210);
            this.placementComboBox.Name = "placementComboBox";
            this.placementComboBox.Size = new System.Drawing.Size(355, 23);
            this.placementComboBox.TabIndex = 36;
            this.toolTip1.SetToolTip(this.placementComboBox, "Where the effect sits:\nAttached to main bone - follows the Main bone.\nOn the ground under the character - placed at the character's ground position.\nStretched between main and second bone - placed from the Main bone toward the Second bone (used for Susanoo).");
            // 
            // altTextureCheck
            // 
            this.altTextureCheck.AutoSize = true;
            this.altTextureCheck.Location = new System.Drawing.Point(261, 238);
            this.altTextureCheck.Name = "altTextureCheck";
            this.altTextureCheck.TabIndex = 37;
            this.altTextureCheck.Text = "Alternate texture";
            this.altTextureCheck.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.altTextureCheck, "When on, the effect switches to its alternate texture while the character uses alternate texture 1.");
            // 
            // unused1Label
            // 
            this.unused1Label.AutoSize = true;
            this.unused1Label.Location = new System.Drawing.Point(261, 266);
            this.unused1Label.Name = "unused1Label";
            this.unused1Label.TabIndex = 38;
            this.unused1Label.Text = "Unused 1";
            this.toolTip1.SetToolTip(this.unused1Label, "The game never reads this value (it is 0 in every stock entry). Saved as entered.");
            // 
            // unused1Box
            // 
            this.unused1Box.Location = new System.Drawing.Point(318, 263);
            this.unused1Box.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.unused1Box.Minimum = new decimal(new int[] {
            -2147483648,
            0,
            0,
            -2147483648});
            this.unused1Box.Name = "unused1Box";
            this.unused1Box.Size = new System.Drawing.Size(90, 23);
            this.unused1Box.TabIndex = 39;
            this.toolTip1.SetToolTip(this.unused1Box, "The game never reads this value (it is 0 in every stock entry). Saved as entered.");
            // 
            // unused2Label
            // 
            this.unused2Label.AutoSize = true;
            this.unused2Label.Location = new System.Drawing.Point(425, 266);
            this.unused2Label.Name = "unused2Label";
            this.unused2Label.TabIndex = 40;
            this.unused2Label.Text = "Unused 2";
            this.toolTip1.SetToolTip(this.unused2Label, "The game never reads this value (it is 0 in every stock entry). Saved as entered.");
            // 
            // unused2Box
            // 
            this.unused2Box.Location = new System.Drawing.Point(482, 263);
            this.unused2Box.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.unused2Box.Minimum = new decimal(new int[] {
            -2147483648,
            0,
            0,
            -2147483648});
            this.unused2Box.Name = "unused2Box";
            this.unused2Box.Size = new System.Drawing.Size(90, 23);
            this.unused2Box.TabIndex = 41;
            this.toolTip1.SetToolTip(this.unused2Box, "The game never reads this value (it is 0 in every stock entry). Saved as entered.");
            // 
            // toolTip1
            // 
            this.toolTip1.AutoPopDelay = 30000;
            this.toolTip1.InitialDelay = 300;
            this.toolTip1.ReshowDelay = 100;
            // 
            // Tool_AwakeAuraEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 345);
            this.Controls.Add(this.unused2Box);
            this.Controls.Add(this.unused2Label);
            this.Controls.Add(this.unused1Box);
            this.Controls.Add(this.unused1Label);
            this.Controls.Add(this.altTextureCheck);
            this.Controls.Add(this.placementComboBox);
            this.Controls.Add(this.placementLabel);
            this.Controls.Add(this.secondPrefixCheck);
            this.Controls.Add(this.mainPrefixCheck);
            this.Controls.Add(this.normalCheck);
            this.Controls.Add(this.awakeCheck);
            this.Controls.Add(this.Search_TB);
            this.Controls.Add(this.Search);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.pasteButton);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SecondBone_text);
            this.Controls.Add(this.MainBone_text);
            this.Controls.Add(this.Effect_text);
            this.Controls.Add(this.SkillFile_text);
            this.Controls.Add(this.Characode_text);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "Tool_AwakeAuraEditor";
            this.Text = "AwakeAura Editor";
            this.Load += new System.EventHandler(this.Tool_AwakeAuraEditor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.unused1Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unused2Box)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeFileToolStripMenuItem;
        private System.Windows.Forms.TextBox Characode_text;
        private System.Windows.Forms.TextBox SkillFile_text;
        private System.Windows.Forms.TextBox Effect_text;
        private System.Windows.Forms.TextBox MainBone_text;
        private System.Windows.Forms.TextBox SecondBone_text;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button pasteButton;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox Search_TB;
        private System.Windows.Forms.Button Search;
        private System.Windows.Forms.CheckBox awakeCheck;
        private System.Windows.Forms.CheckBox normalCheck;
        private System.Windows.Forms.CheckBox mainPrefixCheck;
        private System.Windows.Forms.CheckBox secondPrefixCheck;
        private System.Windows.Forms.Label placementLabel;
        private System.Windows.Forms.ComboBox placementComboBox;
        private System.Windows.Forms.CheckBox altTextureCheck;
        private System.Windows.Forms.Label unused1Label;
        private System.Windows.Forms.NumericUpDown unused1Box;
        private System.Windows.Forms.Label unused2Label;
        private System.Windows.Forms.NumericUpDown unused2Box;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
