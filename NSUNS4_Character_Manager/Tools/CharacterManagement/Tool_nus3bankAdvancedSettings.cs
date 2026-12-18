using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager.Misc
{
    /// <summary>Shows every value of one NUS3BANK sound entry and edits it in place.</summary>
    public partial class Tool_nus3bankAdvancedSettings : Form
    {
        private readonly byte[] record;
        private readonly List<Nus3ToneField> fields;

        /// <summary>The edited sound entry; same size as the one passed in.</summary>
        public byte[] Record { get { return record; } }

        public Tool_nus3bankAdvancedSettings(string soundName, byte[] soundRecord, int linkedOffset, string linkedNote)
        {
            InitializeComponent();
            record = (byte[])soundRecord.Clone();
            fields = Nus3ToneRecord.Parse(record);
            headerLabel.Text = "Sound: " + soundName;

            foreach (Nus3ToneField field in fields)
            {
                if (field.Offset == linkedOffset)
                {
                    field.ReadOnly = true;
                    field.Description = linkedNote;
                }

                int row = settingsGrid.Rows.Add(field.Group, field.Name, field.Format(record));
                DataGridViewRow gridRow = settingsGrid.Rows[row];
                gridRow.Tag = field;
                gridRow.Cells[2].ToolTipText = field.Description;
                if (field.ReadOnly)
                {
                    gridRow.Cells[2].ReadOnly = true;
                    gridRow.DefaultCellStyle.BackColor = SystemColors.Control;
                }
                else if (!field.Known)
                {
                    gridRow.DefaultCellStyle.ForeColor = Color.DimGray;
                }
            }
        }

        private Nus3ToneField FieldAt(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= settingsGrid.Rows.Count)
                return null;
            return settingsGrid.Rows[rowIndex].Tag as Nus3ToneField;
        }

        private void settingsGrid_CurrentCellChanged(object sender, EventArgs e)
        {
            Nus3ToneField field = settingsGrid.CurrentCell != null ? FieldAt(settingsGrid.CurrentCell.RowIndex) : null;
            descriptionLabel.Text = field == null ? "Select a setting to see what it does." : field.Name + ": " + field.Description;
        }

        private void settingsGrid_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            Nus3ToneField field = FieldAt(e.RowIndex);
            if (field == null || e.ColumnIndex != 2 || field.ReadOnly)
                return;

            byte[] probe = (byte[])record.Clone();
            if (!field.TryWrite(probe, Convert.ToString(e.FormattedValue)))
            {
                settingsGrid.Rows[e.RowIndex].ErrorText = field.Kind == Nus3FieldKind.Float
                    ? "Enter a number, for example -6 or 0.5."
                    : "Enter a whole number.";
                e.Cancel = true;
            }
        }

        private void settingsGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            Nus3ToneField field = FieldAt(e.RowIndex);
            if (field == null || e.ColumnIndex != 2)
                return;

            settingsGrid.Rows[e.RowIndex].ErrorText = "";
            field.TryWrite(record, Convert.ToString(settingsGrid.Rows[e.RowIndex].Cells[2].Value));
            settingsGrid.Rows[e.RowIndex].Cells[2].Value = field.Format(record);
        }

        private void applyButton_Click(object sender, EventArgs e)
        {
            if (settingsGrid.IsCurrentCellInEditMode && !settingsGrid.EndEdit())
                return;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
