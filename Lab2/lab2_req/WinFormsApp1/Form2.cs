using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2(string textForm)
        {
            InitializeComponent();

            Text = textForm;

            StatuScomboBox.DataSource = new string[] { "ToDo", "In Progress", "Done" };

            EditTaskbutton.Enabled = false;

            dataGridView.Columns.Add("Task", "Task");
            dataGridView.Columns.Add("Status", "Status");
            dataGridView.Columns.Add("Assigned To", "Assigned To");

        }

        private void AddTaskbutton_Click(object sender, EventArgs e)
        {
            string TaskName = TasktextBox.Text;
            string Status = StatuScomboBox.Text;
            string who = AssignedTotextBox.Text;

            string[] newRow = { TaskName, Status, who };
            dataGridView.Rows.Add(newRow);
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            taskIDTextBox.Text = Convert.ToString(e.RowIndex);
            EditTaskbutton.Enabled = true;

            string TaskName = dataGridView.Rows[e.RowIndex].Cells["Task"].Value.ToString();
            string Status = dataGridView.Rows[e.RowIndex].Cells["Status"].Value.ToString();
            string who = dataGridView.Rows[e.RowIndex].Cells["Assigned To"].Value.ToString();

            TasktextBox.Text = TaskName;
            StatuScomboBox.Text = Status;
            AssignedTotextBox.Text = who;
        }

        private void EditTaskbutton_Click(object sender, EventArgs e)
        {
            if(taskIDTextBox.Text != "")
            {
                int ok = Convert.ToInt16(taskIDTextBox.Text);
                dataGridView.Rows[ok].Cells["Task"].Value = TasktextBox.Text;
                dataGridView.Rows[ok].Cells["Status"].Value = StatuScomboBox.Text;
                dataGridView.Rows[ok].Cells["Assigned To"].Value = AssignedTotextBox.Text;

            }

            EditTaskbutton.Enabled = false;
            taskIDTextBox.Text = "";
        }
    }
}
