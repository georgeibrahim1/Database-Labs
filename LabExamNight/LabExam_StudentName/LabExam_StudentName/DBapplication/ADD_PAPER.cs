using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBapplication
{
    public partial class Form1 : Form
    {
        Controller cm;
        public Form1()
        {
            InitializeComponent();
            cm = new Controller();

            DataTable d = cm.GetJournals();
            comboBoxJournalID.DataSource = d;
            comboBoxJournalID.DisplayMember = "JTitle";
            comboBoxJournalID.ValueMember = "JID";
            comboBoxJournalID.Refresh();
            comboBoxJournalID.SelectedIndex = -1;
        }

        private void buttonAdd_Paper_Click(object sender, EventArgs e)
        {
            int PID = 0;
            if(int.TryParse(textBoxPID.Text , out PID))
            {

            } else
            {
                MessageBox.Show("PID Can't be string or null");
                return;
            }

            string PTitle = string.IsNullOrWhiteSpace(textBoxPTitle.Text) ? "Null" : "'" + textBoxPTitle.Text + "'";
            if(PTitle is "Null")
            {
                MessageBox.Show("PTitle Can't be empty");
                return;
            }

            int? jounralId = null;
            if(comboBoxJournalID.SelectedValue != null)
            {
                int temp = -1;
                if (int.TryParse(comboBoxJournalID.SelectedValue.ToString(), out temp))
                {
                    jounralId = temp;

                }
            }

            int n = cm.insertPaper(PID, PTitle, jounralId);

            MessageBox.Show(n > 0 ? "Done Successfully" : "Failure");
            return;



        }
    }
}
