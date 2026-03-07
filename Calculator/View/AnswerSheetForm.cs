using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Calculator
{
    public class AnswerSheetForm : Form
    {
        private DataGridView grid;

        public AnswerSheetForm(List<Tuple<string, string>> results)
        {
            this.Text = "PDF Scan - Answer Sheet";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ColorTranslator.FromHtml("#F0F4F8");

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowTemplate.Height = 35;
            grid.Font = new Font("Segoe UI", 11F);

            // Add Columns
            grid.Columns.Add("Expression", "Found Expression");
            grid.Columns.Add("Answer", "Calculated Answer");

            // Populate Rows with AI Data
            foreach (var item in results)
            {
                grid.Rows.Add(item.Item1, item.Item2);
            }

            this.Controls.Add(grid);
        }
    }
}