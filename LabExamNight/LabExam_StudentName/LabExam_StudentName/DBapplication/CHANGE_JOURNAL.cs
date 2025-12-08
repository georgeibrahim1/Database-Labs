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
    public partial class CHANGE_JOURNAL : Form
    {
        Controller cm;
        public CHANGE_JOURNAL()
        {
            InitializeComponent();
            cm = new Controller();
            DataTable d = cm.getPapers();
            comboBoxPTitle.DataSource = d;
            comboBoxPTitle.DisplayMember = "PTitle";
            comboBoxPTitle.ValueMember = "PID";

            comboBoxPTitle.SelectedIndex = -1;
            textBoxPID.Text = "";

            DataTable dd = cm.GetJournals();
            comboBoxJournalID.DataSource = dd;
            comboBoxJournalID.DisplayMember = "JTitle";
            comboBoxJournalID.ValueMember = "JID";

            comboBoxJournalID.SelectedIndex = -1;
        }

        private void comboBoxPTitle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBoxPTitle.SelectedIndex == -1 || comboBoxPTitle.SelectedValue == null )
            {
                return;
            }


            textBoxPID.Text = comboBoxPTitle.SelectedValue.ToString();


            int PID = 0;
            if(int.TryParse(comboBoxPTitle.SelectedValue.ToString(),out PID))
            {
                comboBoxJournalID.SelectedValue = cm.getJID(PID);
            } else
            {
                return;
            }

        }

        private void buttonChange_Click(object sender, EventArgs e)
        {
            if(comboBoxPTitle.SelectedIndex == -1 || comboBoxPTitle.SelectedValue == null 
                    || comboBoxJournalID.SelectedIndex == -1 || comboBoxJournalID.SelectedValue == null)
            {
                MessageBox.Show("Huh?");
                return;
            }

            int PID = -1;
            if (int.TryParse(comboBoxPTitle.SelectedValue.ToString(), out PID))
            {
                
            }
            else
            {
                return;
            }

            int JID = -1;
            if (int.TryParse(comboBoxJournalID.SelectedValue.ToString(), out JID))
            {

            }
            else
            {
                return;
            }

            int n = cm.updatetheJID(PID,JID);
            if(n>0)
            {
                MessageBox.Show("Ok");
            } else
            {
                MessageBox.Show("Not Ok");
            }
        }
    }
}
