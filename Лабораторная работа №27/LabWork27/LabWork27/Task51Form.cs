using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LabWork27
{
    public partial class Task51Form : Form
    {
        public Task51Form()
        {
            InitializeComponent();
        }
        private void Task51Form_Load(object sender, EventArgs e)
        {
            task51DataGridView.ColumnCount = 9;
            for (int i = 0; i < 9; i++)
            {
                task51DataGridView.Columns[i].HeaderText = (i + 1).ToString();
            }
            for (int j = 1; j <= 9; j++)
            {
                int rowIndex = task51DataGridView.Rows.Add();
                task51DataGridView.Rows[rowIndex].HeaderCell.Value = j.ToString();
                for (int c = 1; c <= 9; c++)
                {
                    string numberString = j.ToString() + c.ToString();
                    int num = int.Parse(numberString);
                    task51DataGridView.Rows[rowIndex].Cells[c - 1].Value = (num * num).ToString();
                }
            }
        }
        private void task51DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                int row = e.RowIndex + 1;
                int column = e.ColumnIndex + 1;
                string numString = row.ToString() + column.ToString();
                int num = int.Parse(numString);
                MessageBox.Show($"{num}x{num} = {num * num}");
            }
        }
    }
}
