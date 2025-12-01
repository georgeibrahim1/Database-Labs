using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Question2_lab1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dataGridView1.Columns.Add("col1", "Name");
            dataGridView1.Columns.Add("col2", "Age");
            dataGridView1.Columns.Add("col3", "Major");
            dataGridView1.Columns.Add("col4", "Gender");
            dataGridView1.Rows.Add("Robin", 23, "Cmp", "Male");
            dataGridView1.Rows.Add("Mariane", 20, "Elc", "Female");
            dataGridView1.Rows.Add("Alex", 21, "Com", "Male");
        }

        //this is triggered when we click anywhere in the cell
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            //{
            //    int cell_row = e.RowIndex;
            //string column_name = dataGridView1.Columns[e.ColumnIndex].HeaderText;
            //dataGridView1.Rows.Remove(dataGridView1.Rows[cell_row]);
            //MessageBox.Show("you have pressed the cell in column " + column_name + " and row number  " + cell_row + " so this row is deleted");
            //}
        }

        //this is triggered when we click the content of the cel like the writing in there not in the blank area
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                int cell_row = e.RowIndex;
                string column_name = dataGridView1.Columns[e.ColumnIndex].HeaderText;
                dataGridView1.Rows.Remove(dataGridView1.Rows[cell_row]);
                MessageBox.Show("you have pressed the cell in column " + column_name + " and row number  " + cell_row + " so this row is deleted");
            }
        }
        //both with same code just different events (pick the wanted one from the event list)
    }
}
