namespace NSUNS4_Character_Manager.Tools
{
    partial class Tool_AppearanceAnmEditor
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
            this.components = new System.ComponentModel.Container();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sortToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.MeshName_tb = new System.Windows.Forms.TextBox();
            this.Slot_1_cb = new System.Windows.Forms.CheckBox();
            this.Slot_2_cb = new System.Windows.Forms.CheckBox();
            this.Slot_3_cb = new System.Windows.Forms.CheckBox();
            this.Slot_4_cb = new System.Windows.Forms.CheckBox();
            this.Slot_5_cb = new System.Windows.Forms.CheckBox();
            this.Slot_6_cb = new System.Windows.Forms.CheckBox();
            this.Slot_9_cb = new System.Windows.Forms.CheckBox();
            this.Slot_7_cb = new System.Windows.Forms.CheckBox();
            this.Slot_8_cb = new System.Windows.Forms.CheckBox();
            this.Slot_14_cb = new System.Windows.Forms.CheckBox();
            this.Slot_18_cb = new System.Windows.Forms.CheckBox();
            this.Slot_19_cb = new System.Windows.Forms.CheckBox();
            this.Slot_17_cb = new System.Windows.Forms.CheckBox();
            this.Slot_15_cb = new System.Windows.Forms.CheckBox();
            this.Slot_16_cb = new System.Windows.Forms.CheckBox();
            this.Slot_12_cb = new System.Windows.Forms.CheckBox();
            this.Slot_13_cb = new System.Windows.Forms.CheckBox();
            this.Slot_11_cb = new System.Windows.Forms.CheckBox();
            this.Slot_10_cb = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.checkBox21 = new System.Windows.Forms.CheckBox();
            this.checkBox22 = new System.Windows.Forms.CheckBox();
            this.checkBox23 = new System.Windows.Forms.CheckBox();
            this.checkBox25 = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.CutNC_v = new System.Windows.Forms.CheckBox();
            this.ArmorBreak_v = new System.Windows.Forms.CheckBox();
            this.Ult_v = new System.Windows.Forms.CheckBox();
            this.Win_v = new System.Windows.Forms.CheckBox();
            this.Characode_v1 = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.Reverse_v = new System.Windows.Forms.CheckBox();
            this.Slot_20_cb = new System.Windows.Forms.CheckBox();
            this.Transparence_v = new System.Windows.Forms.TextBox();
            this.Type_cb = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.Timing_v = new System.Windows.Forms.NumericUpDown();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.Characode1_cb = new System.Windows.Forms.NumericUpDown();
            this.SpSkillIndex_v = new System.Windows.Forms.NumericUpDown();
            this.SpSkillIndex_label = new System.Windows.Forms.Label();
            this.PairSpSkillIndex_v = new System.Windows.Forms.NumericUpDown();
            this.PairSpSkillIndex_label = new System.Windows.Forms.Label();
            this.DisableEyeLight_v = new System.Windows.Forms.CheckBox();
            this.ApplyWhenNormal_v = new System.Windows.Forms.CheckBox();
            this.OverrideBoneOpacity_v = new System.Windows.Forms.CheckBox();
            this.BoneOpacity_v = new System.Windows.Forms.TextBox();
            this.BoneOpacity_label = new System.Windows.Forms.Label();
            this.fieldToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Characode_v1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Timing_v)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Characode1_cb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SpSkillIndex_v)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PairSpSkillIndex_v)).BeginInit();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.Location = new System.Drawing.Point(10, 48);
            this.listBox1.Name = "listBox1";
            this.listBox1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.listBox1.Size = new System.Drawing.Size(361, 615);
            this.listBox1.TabIndex = 0;
            this.fieldToolTip.SetToolTip(this.listBox1, "Entries apply in file order. Later entries can override earlier entries; sorting " +
        "may change the result.");
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.sortToolStripButton});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(748, 26);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.closeToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 22);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.saveAsToolStripMenuItem.Text = "Save as";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.closeToolStripMenuItem.Text = "Close";
            this.closeToolStripMenuItem.Click += new System.EventHandler(this.closeToolStripMenuItem_Click);
            // 
            // sortToolStripButton
            // 
            this.sortToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.sortToolStripButton.Name = "sortToolStripButton";
            this.sortToolStripButton.Size = new System.Drawing.Size(32, 19);
            this.sortToolStripButton.Text = "Sort";
            this.sortToolStripButton.Click += new System.EventHandler(this.sortToolStripButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Location = new System.Drawing.Point(7, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Characode IDs";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label2.ForeColor = System.Drawing.Color.Maroon;
            this.label2.Location = new System.Drawing.Point(375, 117);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(185, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Model / material / bone name";
            // 
            // MeshName_tb
            // 
            this.MeshName_tb.Location = new System.Drawing.Point(381, 137);
            this.MeshName_tb.MaxLength = 80;
            this.MeshName_tb.Name = "MeshName_tb";
            this.MeshName_tb.Size = new System.Drawing.Size(355, 23);
            this.MeshName_tb.TabIndex = 4;
            this.fieldToolTip.SetToolTip(this.MeshName_tb, "Target name (+0x08): model, material, or bone. Literal %s is replaced with the mo" +
        "del characode.");
            // 
            // Slot_1_cb
            // 
            this.Slot_1_cb.AutoSize = true;
            this.Slot_1_cb.Location = new System.Drawing.Point(381, 194);
            this.Slot_1_cb.Name = "Slot_1_cb";
            this.Slot_1_cb.Size = new System.Drawing.Size(55, 19);
            this.Slot_1_cb.TabIndex = 6;
            this.Slot_1_cb.Text = "Slot 0";
            this.fieldToolTip.SetToolTip(this.Slot_1_cb, "Enable this entry for costume slot 0 (+0x50).");
            this.Slot_1_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_2_cb
            // 
            this.Slot_2_cb.AutoSize = true;
            this.Slot_2_cb.Location = new System.Drawing.Point(381, 217);
            this.Slot_2_cb.Name = "Slot_2_cb";
            this.Slot_2_cb.Size = new System.Drawing.Size(55, 19);
            this.Slot_2_cb.TabIndex = 8;
            this.Slot_2_cb.Text = "Slot 1";
            this.fieldToolTip.SetToolTip(this.Slot_2_cb, "Enable this entry for costume slot 1 (+0x54).");
            this.Slot_2_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_3_cb
            // 
            this.Slot_3_cb.AutoSize = true;
            this.Slot_3_cb.Location = new System.Drawing.Point(381, 240);
            this.Slot_3_cb.Name = "Slot_3_cb";
            this.Slot_3_cb.Size = new System.Drawing.Size(55, 19);
            this.Slot_3_cb.TabIndex = 7;
            this.Slot_3_cb.Text = "Slot 2";
            this.fieldToolTip.SetToolTip(this.Slot_3_cb, "Enable this entry for costume slot 2 (+0x58).");
            this.Slot_3_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_4_cb
            // 
            this.Slot_4_cb.AutoSize = true;
            this.Slot_4_cb.Location = new System.Drawing.Point(381, 263);
            this.Slot_4_cb.Name = "Slot_4_cb";
            this.Slot_4_cb.Size = new System.Drawing.Size(55, 19);
            this.Slot_4_cb.TabIndex = 10;
            this.Slot_4_cb.Text = "Slot 3";
            this.fieldToolTip.SetToolTip(this.Slot_4_cb, "Enable this entry for costume slot 3 (+0x5C).");
            this.Slot_4_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_5_cb
            // 
            this.Slot_5_cb.AutoSize = true;
            this.Slot_5_cb.Location = new System.Drawing.Point(381, 286);
            this.Slot_5_cb.Name = "Slot_5_cb";
            this.Slot_5_cb.Size = new System.Drawing.Size(55, 19);
            this.Slot_5_cb.TabIndex = 9;
            this.Slot_5_cb.Text = "Slot 4";
            this.fieldToolTip.SetToolTip(this.Slot_5_cb, "Enable this entry for costume slot 4 (+0x60).");
            this.Slot_5_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_6_cb
            // 
            this.Slot_6_cb.AutoSize = true;
            this.Slot_6_cb.Location = new System.Drawing.Point(457, 194);
            this.Slot_6_cb.Name = "Slot_6_cb";
            this.Slot_6_cb.Size = new System.Drawing.Size(55, 19);
            this.Slot_6_cb.TabIndex = 11;
            this.Slot_6_cb.Text = "Slot 5";
            this.fieldToolTip.SetToolTip(this.Slot_6_cb, "Enable this entry for costume slot 5 (+0x64).");
            this.Slot_6_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_9_cb
            // 
            this.Slot_9_cb.AutoSize = true;
            this.Slot_9_cb.Location = new System.Drawing.Point(457, 263);
            this.Slot_9_cb.Name = "Slot_9_cb";
            this.Slot_9_cb.Size = new System.Drawing.Size(55, 19);
            this.Slot_9_cb.TabIndex = 14;
            this.Slot_9_cb.Text = "Slot 8";
            this.fieldToolTip.SetToolTip(this.Slot_9_cb, "Enable this entry for costume slot 8 (+0x70).");
            this.Slot_9_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_7_cb
            // 
            this.Slot_7_cb.AutoSize = true;
            this.Slot_7_cb.Location = new System.Drawing.Point(457, 217);
            this.Slot_7_cb.Name = "Slot_7_cb";
            this.Slot_7_cb.Size = new System.Drawing.Size(55, 19);
            this.Slot_7_cb.TabIndex = 13;
            this.Slot_7_cb.Text = "Slot 6";
            this.fieldToolTip.SetToolTip(this.Slot_7_cb, "Enable this entry for costume slot 6 (+0x68).");
            this.Slot_7_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_8_cb
            // 
            this.Slot_8_cb.AutoSize = true;
            this.Slot_8_cb.Location = new System.Drawing.Point(457, 240);
            this.Slot_8_cb.Name = "Slot_8_cb";
            this.Slot_8_cb.Size = new System.Drawing.Size(55, 19);
            this.Slot_8_cb.TabIndex = 12;
            this.Slot_8_cb.Text = "Slot 7";
            this.fieldToolTip.SetToolTip(this.Slot_8_cb, "Enable this entry for costume slot 7 (+0x6C).");
            this.Slot_8_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_14_cb
            // 
            this.Slot_14_cb.AutoSize = true;
            this.Slot_14_cb.Location = new System.Drawing.Point(536, 263);
            this.Slot_14_cb.Name = "Slot_14_cb";
            this.Slot_14_cb.Size = new System.Drawing.Size(61, 19);
            this.Slot_14_cb.TabIndex = 24;
            this.Slot_14_cb.Text = "Slot 13";
            this.fieldToolTip.SetToolTip(this.Slot_14_cb, "Enable this entry for costume slot 13 (+0x84).");
            this.Slot_14_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_18_cb
            // 
            this.Slot_18_cb.AutoSize = true;
            this.Slot_18_cb.Location = new System.Drawing.Point(611, 240);
            this.Slot_18_cb.Name = "Slot_18_cb";
            this.Slot_18_cb.Size = new System.Drawing.Size(61, 19);
            this.Slot_18_cb.TabIndex = 23;
            this.Slot_18_cb.Text = "Slot 17";
            this.fieldToolTip.SetToolTip(this.Slot_18_cb, "Enable this entry for costume slot 17 (+0x94).");
            this.Slot_18_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_19_cb
            // 
            this.Slot_19_cb.AutoSize = true;
            this.Slot_19_cb.Location = new System.Drawing.Point(611, 263);
            this.Slot_19_cb.Name = "Slot_19_cb";
            this.Slot_19_cb.Size = new System.Drawing.Size(61, 19);
            this.Slot_19_cb.TabIndex = 22;
            this.Slot_19_cb.Text = "Slot 18";
            this.fieldToolTip.SetToolTip(this.Slot_19_cb, "Enable this entry for costume slot 18 (+0x98).");
            this.Slot_19_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_17_cb
            // 
            this.Slot_17_cb.AutoSize = true;
            this.Slot_17_cb.Location = new System.Drawing.Point(611, 217);
            this.Slot_17_cb.Name = "Slot_17_cb";
            this.Slot_17_cb.Size = new System.Drawing.Size(61, 19);
            this.Slot_17_cb.TabIndex = 21;
            this.Slot_17_cb.Text = "Slot 16";
            this.fieldToolTip.SetToolTip(this.Slot_17_cb, "Enable this entry for costume slot 16 (+0x90).");
            this.Slot_17_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_15_cb
            // 
            this.Slot_15_cb.AutoSize = true;
            this.Slot_15_cb.Location = new System.Drawing.Point(536, 286);
            this.Slot_15_cb.Name = "Slot_15_cb";
            this.Slot_15_cb.Size = new System.Drawing.Size(61, 19);
            this.Slot_15_cb.TabIndex = 20;
            this.Slot_15_cb.Text = "Slot 14";
            this.fieldToolTip.SetToolTip(this.Slot_15_cb, "Enable this entry for costume slot 14 (+0x88).");
            this.Slot_15_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_16_cb
            // 
            this.Slot_16_cb.AutoSize = true;
            this.Slot_16_cb.Location = new System.Drawing.Point(611, 194);
            this.Slot_16_cb.Name = "Slot_16_cb";
            this.Slot_16_cb.Size = new System.Drawing.Size(61, 19);
            this.Slot_16_cb.TabIndex = 19;
            this.Slot_16_cb.Text = "Slot 15";
            this.fieldToolTip.SetToolTip(this.Slot_16_cb, "Enable this entry for costume slot 15 (+0x8C).");
            this.Slot_16_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_12_cb
            // 
            this.Slot_12_cb.AutoSize = true;
            this.Slot_12_cb.Location = new System.Drawing.Point(536, 217);
            this.Slot_12_cb.Name = "Slot_12_cb";
            this.Slot_12_cb.Size = new System.Drawing.Size(61, 19);
            this.Slot_12_cb.TabIndex = 18;
            this.Slot_12_cb.Text = "Slot 11";
            this.fieldToolTip.SetToolTip(this.Slot_12_cb, "Enable this entry for costume slot 11 (+0x7C).");
            this.Slot_12_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_13_cb
            // 
            this.Slot_13_cb.AutoSize = true;
            this.Slot_13_cb.Location = new System.Drawing.Point(536, 240);
            this.Slot_13_cb.Name = "Slot_13_cb";
            this.Slot_13_cb.Size = new System.Drawing.Size(61, 19);
            this.Slot_13_cb.TabIndex = 17;
            this.Slot_13_cb.Text = "Slot 12";
            this.fieldToolTip.SetToolTip(this.Slot_13_cb, "Enable this entry for costume slot 12 (+0x80).");
            this.Slot_13_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_11_cb
            // 
            this.Slot_11_cb.AutoSize = true;
            this.Slot_11_cb.Location = new System.Drawing.Point(536, 194);
            this.Slot_11_cb.Name = "Slot_11_cb";
            this.Slot_11_cb.Size = new System.Drawing.Size(61, 19);
            this.Slot_11_cb.TabIndex = 16;
            this.Slot_11_cb.Text = "Slot 10";
            this.fieldToolTip.SetToolTip(this.Slot_11_cb, "Enable this entry for costume slot 10 (+0x78).");
            this.Slot_11_cb.UseVisualStyleBackColor = true;
            // 
            // Slot_10_cb
            // 
            this.Slot_10_cb.AutoSize = true;
            this.Slot_10_cb.Location = new System.Drawing.Point(457, 286);
            this.Slot_10_cb.Name = "Slot_10_cb";
            this.Slot_10_cb.Size = new System.Drawing.Size(55, 19);
            this.Slot_10_cb.TabIndex = 15;
            this.Slot_10_cb.Text = "Slot 9";
            this.fieldToolTip.SetToolTip(this.Slot_10_cb, "Enable this entry for costume slot 9 (+0x74).");
            this.Slot_10_cb.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label3.ForeColor = System.Drawing.Color.Maroon;
            this.label3.Location = new System.Drawing.Point(375, 171);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 17);
            this.label3.TabIndex = 25;
            this.label3.Text = "Costumes";
            this.fieldToolTip.SetToolTip(this.label3, "Enabled costumes (+0x50..+0x9F): independent switches for zero-based costume slot" +
        "s 0 through 19.");
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label4.ForeColor = System.Drawing.Color.Maroon;
            this.label4.Location = new System.Drawing.Point(375, 314);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 17);
            this.label4.TabIndex = 26;
            this.label4.Text = "Settings";
            // 
            // checkBox21
            // 
            this.checkBox21.Location = new System.Drawing.Point(381, 334);
            this.checkBox21.Name = "checkBox21";
            this.checkBox21.Size = new System.Drawing.Size(120, 19);
            this.checkBox21.TabIndex = 27;
            this.checkBox21.Text = "Base";
            this.fieldToolTip.SetToolTip(this.checkBox21, "Custom AwakeningStateFlags (+0x1C): Base bit. This game version uses its own flag" +
        "s.");
            this.checkBox21.UseVisualStyleBackColor = true;
            // 
            // checkBox22
            // 
            this.checkBox22.Location = new System.Drawing.Point(457, 334);
            this.checkBox22.Name = "checkBox22";
            this.checkBox22.Size = new System.Drawing.Size(120, 19);
            this.checkBox22.TabIndex = 25;
            this.checkBox22.Text = "Awakening";
            this.fieldToolTip.SetToolTip(this.checkBox22, "Custom AwakeningStateFlags (+0x1C): Awakening bit. This game version uses its own" +
        " flags.");
            this.checkBox22.UseVisualStyleBackColor = true;
            // 
            // checkBox23
            // 
            this.checkBox23.AutoSize = true;
            this.checkBox23.Location = new System.Drawing.Point(638, 118);
            this.checkBox23.Name = "checkBox23";
            this.checkBox23.Size = new System.Drawing.Size(113, 19);
            this.checkBox23.TabIndex = 31;
            this.checkBox23.Text = "Enable/disabled ";
            this.fieldToolTip.SetToolTip(this.checkBox23, "Draw state (+0x10): checked shows the named object; unchecked hides it when this " +
        "entry passes its conditions.");
            this.checkBox23.UseVisualStyleBackColor = true;
            // 
            // checkBox25
            // 
            this.checkBox25.Location = new System.Drawing.Point(552, 334);
            this.checkBox25.Name = "checkBox25";
            this.checkBox25.Size = new System.Drawing.Size(131, 19);
            this.checkBox25.TabIndex = 30;
            this.checkBox25.Text = "Instant Awakening";
            this.fieldToolTip.SetToolTip(this.checkBox25, "Custom AwakeningStateFlags (+0x1C): Instant Awakening bit. This game version uses" +
        " its own flags.");
            this.checkBox25.UseVisualStyleBackColor = true;
            this.checkBox25.CheckedChanged += new System.EventHandler(this.checkBox25_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(377, 353);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(249, 15);
            this.label5.TabIndex = 31;
            this.label5.Text = "Awakening scene frame (-1: keep actual state)";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // CutNC_v
            // 
            this.CutNC_v.AutoSize = true;
            this.CutNC_v.Location = new System.Drawing.Point(380, 421);
            this.CutNC_v.Name = "CutNC_v";
            this.CutNC_v.Size = new System.Drawing.Size(181, 19);
            this.CutNC_v.TabIndex = 36;
            this.CutNC_v.Text = "Allow during ultimate startup";
            this.fieldToolTip.SetToolTip(this.CutNC_v, "Allow during ultimate startup (+0x24). Unchecked suppresses this entry during the" +
        " acting side\'s ultimate pre-cut-in.");
            this.CutNC_v.UseVisualStyleBackColor = true;
            // 
            // ArmorBreak_v
            // 
            this.ArmorBreak_v.AutoSize = true;
            this.ArmorBreak_v.Location = new System.Drawing.Point(380, 490);
            this.ArmorBreak_v.Name = "ArmorBreak_v";
            this.ArmorBreak_v.Size = new System.Drawing.Size(198, 19);
            this.ArmorBreak_v.TabIndex = 37;
            this.ArmorBreak_v.Text = "Require broken costume / armor";
            this.fieldToolTip.SetToolTip(this.ArmorBreak_v, "Require costume/armor break (+0x4C). Unchecked imposes no armor-break condition.");
            this.ArmorBreak_v.UseVisualStyleBackColor = true;
            // 
            // Ult_v
            // 
            this.Ult_v.AutoSize = true;
            this.Ult_v.Location = new System.Drawing.Point(380, 444);
            this.Ult_v.Name = "Ult_v";
            this.Ult_v.Size = new System.Drawing.Size(198, 19);
            this.Ult_v.TabIndex = 39;
            this.Ult_v.Text = "Allow during ultimate animation";
            this.fieldToolTip.SetToolTip(this.Ult_v, "Allow during ultimate animation (+0x28). Unchecked suppresses this entry during t" +
        "he acting side\'s ultimate main/demo. Pre-hitstop bypasses this gate and both ult" +
        "imate filters.");
            this.Ult_v.UseVisualStyleBackColor = true;
            // 
            // Win_v
            // 
            this.Win_v.AutoSize = true;
            this.Win_v.Location = new System.Drawing.Point(380, 467);
            this.Win_v.Name = "Win_v";
            this.Win_v.Size = new System.Drawing.Size(166, 19);
            this.Win_v.TabIndex = 41;
            this.Win_v.Text = "Allow during victory scene";
            this.fieldToolTip.SetToolTip(this.Win_v, "Allow during victory scene (+0x3C). Unchecked suppresses this entry during the vi" +
        "ctory direction.");
            this.Win_v.UseVisualStyleBackColor = true;
            // 
            // Characode_v1
            // 
            this.Characode_v1.Hexadecimal = true;
            this.Characode_v1.Location = new System.Drawing.Point(473, 38);
            this.Characode_v1.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.Characode_v1.Minimum = new decimal(new int[] {
            -2147483648,
            0,
            0,
            -2147483648});
            this.Characode_v1.Name = "Characode_v1";
            this.Characode_v1.Size = new System.Drawing.Size(263, 23);
            this.Characode_v1.TabIndex = 43;
            this.fieldToolTip.SetToolTip(this.Characode_v1, "Character ID (+0x00): signed 32-bit player ID, displayed in hexadecimal.");
            this.Characode_v1.ValueChanged += new System.EventHandler(this.numericUpDown6_ValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label8.ForeColor = System.Drawing.Color.Maroon;
            this.label8.Location = new System.Drawing.Point(377, 38);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 17);
            this.label8.TabIndex = 44;
            this.label8.Text = "Characode ID";
            // 
            // Reverse_v
            // 
            this.Reverse_v.AutoSize = true;
            this.Reverse_v.Location = new System.Drawing.Point(380, 398);
            this.Reverse_v.Name = "Reverse_v";
            this.Reverse_v.Size = new System.Drawing.Size(199, 19);
            this.Reverse_v.TabIndex = 46;
            this.Reverse_v.Text = "Reverse visibility after awakening";
            this.fieldToolTip.SetToolTip(this.Reverse_v, "Reverse draw visibility (+0x20) after awakening when Apply in normal form is enab" +
        "led. Material and bone values are not inverted.");
            this.Reverse_v.UseVisualStyleBackColor = true;
            // 
            // Slot_20_cb
            // 
            this.Slot_20_cb.AutoSize = true;
            this.Slot_20_cb.Location = new System.Drawing.Point(611, 286);
            this.Slot_20_cb.Name = "Slot_20_cb";
            this.Slot_20_cb.Size = new System.Drawing.Size(61, 19);
            this.Slot_20_cb.TabIndex = 48;
            this.Slot_20_cb.Text = "Slot 19";
            this.fieldToolTip.SetToolTip(this.Slot_20_cb, "Enable this entry for costume slot 19 (+0x9C).");
            this.Slot_20_cb.UseVisualStyleBackColor = true;
            // 
            // Transparence_v
            // 
            this.Transparence_v.Enabled = false;
            this.Transparence_v.Location = new System.Drawing.Point(524, 93);
            this.Transparence_v.Name = "Transparence_v";
            this.Transparence_v.Size = new System.Drawing.Size(212, 23);
            this.Transparence_v.TabIndex = 49;
            this.Transparence_v.Text = "0";
            this.fieldToolTip.SetToolTip(this.Transparence_v, "Material blend amount (+0x38): writes both g_blendRate channels. This is not a UV" +
        " offset. Signed floating-point value; no 0..1 clamp.");
            // 
            // Type_cb
            // 
            this.Type_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Type_cb.FormattingEnabled = true;
            this.Type_cb.Items.AddRange(new object[] {
            "Off",
            "On"});
            this.Type_cb.Location = new System.Drawing.Point(525, 66);
            this.Type_cb.Name = "Type_cb";
            this.Type_cb.Size = new System.Drawing.Size(210, 21);
            this.Type_cb.TabIndex = 50;
            this.fieldToolTip.SetToolTip(this.Type_cb, "Material blend override (+0x34). On writes the blend amount to the exactly named " +
        "material. Independent of the bone-opacity override.");
            this.Type_cb.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(378, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(144, 15);
            this.label6.TabIndex = 51;
            this.label6.Text = "Change material blending";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(378, 96);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(128, 15);
            this.label7.TabIndex = 52;
            this.label7.Text = "Material blend amount";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(380, 674);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(356, 23);
            this.button1.TabIndex = 53;
            this.button1.Text = "Save section";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(10, 674);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(179, 23);
            this.button2.TabIndex = 54;
            this.button2.Text = "Duplicate";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(195, 674);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(176, 23);
            this.button3.TabIndex = 55;
            this.button3.Text = "Delete";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Timing_v
            // 
            this.Timing_v.Location = new System.Drawing.Point(378, 369);
            this.Timing_v.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.Timing_v.Minimum = new decimal(new int[] {
            -2147483648,
            0,
            0,
            -2147483648});
            this.Timing_v.Name = "Timing_v";
            this.Timing_v.Size = new System.Drawing.Size(357, 23);
            this.Timing_v.TabIndex = 56;
            this.fieldToolTip.SetToolTip(this.Timing_v, "Awakening scene frame (+0x18), authored at 30 fps. Negative values keep actual aw" +
        "akening state. 9999 is the awakening-scene sentinel.");
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(444, 167);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(135, 24);
            this.button4.TabIndex = 57;
            this.button4.Text = "Enable everywhere";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(584, 167);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(135, 24);
            this.button5.TabIndex = 58;
            this.button5.Text = "Disable everywhere";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(106, 27);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(45, 15);
            this.label11.TabIndex = 61;
            this.label11.Text = "Search:";
            // 
            // Characode1_cb
            // 
            this.Characode1_cb.Hexadecimal = true;
            this.Characode1_cb.Location = new System.Drawing.Point(153, 24);
            this.Characode1_cb.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.Characode1_cb.Minimum = new decimal(new int[] {
            -2147483648,
            0,
            0,
            -2147483648});
            this.Characode1_cb.Name = "Characode1_cb";
            this.Characode1_cb.Size = new System.Drawing.Size(106, 23);
            this.Characode1_cb.TabIndex = 60;
            this.fieldToolTip.SetToolTip(this.Characode1_cb, "Filter by character ID in hexadecimal. Clear the field to show every entry.");
            this.Characode1_cb.TextChanged += new System.EventHandler(this.Characode1_cb_TextChanged);
            // 
            // SpSkillIndex_v
            // 
            this.SpSkillIndex_v.Location = new System.Drawing.Point(525, 515);
            this.SpSkillIndex_v.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.SpSkillIndex_v.Minimum = new decimal(new int[] {
            -2147483648,
            0,
            0,
            -2147483648});
            this.SpSkillIndex_v.Name = "SpSkillIndex_v";
            this.SpSkillIndex_v.Size = new System.Drawing.Size(210, 23);
            this.SpSkillIndex_v.TabIndex = 61;
            this.fieldToolTip.SetToolTip(this.SpSkillIndex_v, "spSkillIndex (+0x2C): excluded ultimate attack number. -1 disables the filter; ma" +
        "tching attacks skip this entry during the ultimate main/demo gate.");
            this.SpSkillIndex_v.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            // 
            // SpSkillIndex_label
            // 
            this.SpSkillIndex_label.AutoSize = true;
            this.SpSkillIndex_label.Location = new System.Drawing.Point(380, 518);
            this.SpSkillIndex_label.Name = "SpSkillIndex_label";
            this.SpSkillIndex_label.Size = new System.Drawing.Size(122, 15);
            this.SpSkillIndex_label.TabIndex = 62;
            this.SpSkillIndex_label.Text = "Excluded ultimate no.";
            // 
            // PairSpSkillIndex_v
            // 
            this.PairSpSkillIndex_v.Location = new System.Drawing.Point(525, 544);
            this.PairSpSkillIndex_v.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.PairSpSkillIndex_v.Minimum = new decimal(new int[] {
            -2147483648,
            0,
            0,
            -2147483648});
            this.PairSpSkillIndex_v.Name = "PairSpSkillIndex_v";
            this.PairSpSkillIndex_v.Size = new System.Drawing.Size(210, 23);
            this.PairSpSkillIndex_v.TabIndex = 62;
            this.fieldToolTip.SetToolTip(this.PairSpSkillIndex_v, "pairSpSkillIndex (+0x30): required pair/team ultimate ID. -1 disables the filter;" +
        " otherwise the active team ultimate must match. This is an ID, not a team member" +
        " number.");
            this.PairSpSkillIndex_v.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            // 
            // PairSpSkillIndex_label
            // 
            this.PairSpSkillIndex_label.AutoSize = true;
            this.PairSpSkillIndex_label.Location = new System.Drawing.Point(380, 547);
            this.PairSpSkillIndex_label.Name = "PairSpSkillIndex_label";
            this.PairSpSkillIndex_label.Size = new System.Drawing.Size(118, 15);
            this.PairSpSkillIndex_label.TabIndex = 63;
            this.PairSpSkillIndex_label.Text = "Required team ult. ID";
            // 
            // DisableEyeLight_v
            // 
            this.DisableEyeLight_v.AutoSize = true;
            this.DisableEyeLight_v.Location = new System.Drawing.Point(380, 573);
            this.DisableEyeLight_v.Name = "DisableEyeLight_v";
            this.DisableEyeLight_v.Size = new System.Drawing.Size(128, 19);
            this.DisableEyeLight_v.TabIndex = 63;
            this.DisableEyeLight_v.Text = "Hide eye highlights";
            this.fieldToolTip.SetToolTip(this.DisableEyeLight_v, "DisableEyeLight (+0x48): hides eyelight_l and eyelight_r models using those fixed" +
        " names, regardless of the target name.");
            this.DisableEyeLight_v.UseVisualStyleBackColor = true;
            // 
            // ApplyWhenNormal_v
            // 
            this.ApplyWhenNormal_v.AutoSize = true;
            this.ApplyWhenNormal_v.Location = new System.Drawing.Point(380, 597);
            this.ApplyWhenNormal_v.Name = "ApplyWhenNormal_v";
            this.ApplyWhenNormal_v.Size = new System.Drawing.Size(140, 19);
            this.ApplyWhenNormal_v.TabIndex = 64;
            this.ApplyWhenNormal_v.Text = "Apply in normal form";
            this.fieldToolTip.SetToolTip(this.ApplyWhenNormal_v, "Normal-form switch (+0x14). Separate from the custom Base / Awakening / Instant A" +
        "wakening flags at +0x1C.");
            this.ApplyWhenNormal_v.UseVisualStyleBackColor = true;
            // 
            // OverrideBoneOpacity_v
            // 
            this.OverrideBoneOpacity_v.AutoSize = true;
            this.OverrideBoneOpacity_v.Location = new System.Drawing.Point(380, 621);
            this.OverrideBoneOpacity_v.Name = "OverrideBoneOpacity_v";
            this.OverrideBoneOpacity_v.Size = new System.Drawing.Size(139, 19);
            this.OverrideBoneOpacity_v.TabIndex = 65;
            this.OverrideBoneOpacity_v.Text = "Change bone opacity";
            this.fieldToolTip.SetToolTip(this.OverrideBoneOpacity_v, "Bone-opacity override (+0x40): writes Bone opacity to bones matching the target n" +
        "ame. Independent of material blending.");
            this.OverrideBoneOpacity_v.UseVisualStyleBackColor = true;
            // 
            // BoneOpacity_v
            // 
            this.BoneOpacity_v.Location = new System.Drawing.Point(525, 645);
            this.BoneOpacity_v.Name = "BoneOpacity_v";
            this.BoneOpacity_v.Size = new System.Drawing.Size(210, 23);
            this.BoneOpacity_v.TabIndex = 67;
            this.BoneOpacity_v.Text = "0";
            this.fieldToolTip.SetToolTip(this.BoneOpacity_v, "Bone opacity (+0x44): local coordinate opacity. Parent opacity also affects visib" +
        "ility. Signed floating-point value; no 0..1 clamp.");
            // 
            // BoneOpacity_label
            // 
            this.BoneOpacity_label.AutoSize = true;
            this.BoneOpacity_label.Location = new System.Drawing.Point(380, 648);
            this.BoneOpacity_label.Name = "BoneOpacity_label";
            this.BoneOpacity_label.Size = new System.Drawing.Size(76, 15);
            this.BoneOpacity_label.TabIndex = 66;
            this.BoneOpacity_label.Text = "Bone opacity";
            // 
            // fieldToolTip
            // 
            this.fieldToolTip.AutoPopDelay = 15000;
            this.fieldToolTip.InitialDelay = 350;
            this.fieldToolTip.ReshowDelay = 100;
            // 
            // Tool_AppearanceAnmEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(748, 707);
            this.Controls.Add(this.ApplyWhenNormal_v);
            this.Controls.Add(this.OverrideBoneOpacity_v);
            this.Controls.Add(this.BoneOpacity_label);
            this.Controls.Add(this.BoneOpacity_v);
            this.Controls.Add(this.SpSkillIndex_v);
            this.Controls.Add(this.SpSkillIndex_label);
            this.Controls.Add(this.PairSpSkillIndex_v);
            this.Controls.Add(this.PairSpSkillIndex_label);
            this.Controls.Add(this.DisableEyeLight_v);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.Characode1_cb);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.Timing_v);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Type_cb);
            this.Controls.Add(this.Transparence_v);
            this.Controls.Add(this.Slot_20_cb);
            this.Controls.Add(this.Reverse_v);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.Characode_v1);
            this.Controls.Add(this.Win_v);
            this.Controls.Add(this.Ult_v);
            this.Controls.Add(this.ArmorBreak_v);
            this.Controls.Add(this.CutNC_v);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.checkBox25);
            this.Controls.Add(this.checkBox23);
            this.Controls.Add(this.checkBox22);
            this.Controls.Add(this.checkBox21);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Slot_14_cb);
            this.Controls.Add(this.Slot_18_cb);
            this.Controls.Add(this.Slot_19_cb);
            this.Controls.Add(this.Slot_17_cb);
            this.Controls.Add(this.Slot_15_cb);
            this.Controls.Add(this.Slot_16_cb);
            this.Controls.Add(this.Slot_12_cb);
            this.Controls.Add(this.Slot_13_cb);
            this.Controls.Add(this.Slot_11_cb);
            this.Controls.Add(this.Slot_10_cb);
            this.Controls.Add(this.Slot_9_cb);
            this.Controls.Add(this.Slot_7_cb);
            this.Controls.Add(this.Slot_8_cb);
            this.Controls.Add(this.Slot_6_cb);
            this.Controls.Add(this.Slot_4_cb);
            this.Controls.Add(this.Slot_5_cb);
            this.Controls.Add(this.Slot_2_cb);
            this.Controls.Add(this.Slot_3_cb);
            this.Controls.Add(this.Slot_1_cb);
            this.Controls.Add(this.MeshName_tb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "Tool_AppearanceAnmEditor";
            this.Text = "appearanceAnm Editor";
            this.Load += new System.EventHandler(this.Tool_appearenceAnmEditor_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Characode_v1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Timing_v)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Characode1_cb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SpSkillIndex_v)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PairSpSkillIndex_v)).EndInit();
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
        private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton sortToolStripButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox MeshName_tb;
        private System.Windows.Forms.CheckBox Slot_1_cb;
        private System.Windows.Forms.CheckBox Slot_2_cb;
        private System.Windows.Forms.CheckBox Slot_3_cb;
        private System.Windows.Forms.CheckBox Slot_4_cb;
        private System.Windows.Forms.CheckBox Slot_5_cb;
        private System.Windows.Forms.CheckBox Slot_6_cb;
        private System.Windows.Forms.CheckBox Slot_9_cb;
        private System.Windows.Forms.CheckBox Slot_7_cb;
        private System.Windows.Forms.CheckBox Slot_8_cb;
        private System.Windows.Forms.CheckBox Slot_14_cb;
        private System.Windows.Forms.CheckBox Slot_18_cb;
        private System.Windows.Forms.CheckBox Slot_19_cb;
        private System.Windows.Forms.CheckBox Slot_17_cb;
        private System.Windows.Forms.CheckBox Slot_15_cb;
        private System.Windows.Forms.CheckBox Slot_16_cb;
        private System.Windows.Forms.CheckBox Slot_12_cb;
        private System.Windows.Forms.CheckBox Slot_13_cb;
        private System.Windows.Forms.CheckBox Slot_11_cb;
        private System.Windows.Forms.CheckBox Slot_10_cb;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox21;
        private System.Windows.Forms.CheckBox checkBox22;
        private System.Windows.Forms.CheckBox checkBox23;
        private System.Windows.Forms.CheckBox checkBox25;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox CutNC_v;
        private System.Windows.Forms.CheckBox ArmorBreak_v;
        private System.Windows.Forms.CheckBox Ult_v;
        private System.Windows.Forms.CheckBox Win_v;
        private System.Windows.Forms.NumericUpDown Characode_v1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.CheckBox Reverse_v;
        private System.Windows.Forms.CheckBox Slot_20_cb;
        private System.Windows.Forms.TextBox Transparence_v;
        private System.Windows.Forms.ComboBox Type_cb;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.NumericUpDown SpSkillIndex_v;
        private System.Windows.Forms.Label SpSkillIndex_label;
        private System.Windows.Forms.NumericUpDown PairSpSkillIndex_v;
        private System.Windows.Forms.Label PairSpSkillIndex_label;
        private System.Windows.Forms.CheckBox DisableEyeLight_v;
        private System.Windows.Forms.CheckBox ApplyWhenNormal_v;
        private System.Windows.Forms.CheckBox OverrideBoneOpacity_v;
        private System.Windows.Forms.TextBox BoneOpacity_v;
        private System.Windows.Forms.Label BoneOpacity_label;
        private System.Windows.Forms.ToolTip fieldToolTip;
        private System.Windows.Forms.NumericUpDown Timing_v;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown Characode1_cb;
    }
}


