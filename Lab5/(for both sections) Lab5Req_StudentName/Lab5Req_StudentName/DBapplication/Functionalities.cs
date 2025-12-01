using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DBapplication
{
    public partial class Functionalities : Form
    {

        Controller cm;
        public Functionalities()
        {
            InitializeComponent();

            cm = new Controller();


            DataTable dt = cm.getAuthorPapers();

            comboBoxAuthors.DataSource = dt;
            comboBoxAuthors.DisplayMember = "AName";
            comboBoxAuthors.ValueMember = "AID";


            DataTable dtt = cm.getAllPapersss();
            dataGridViewAllPapers.DataSource = dtt;
            dataGridViewAllPapers.Refresh();
        }

        private void buttonInsertAuther_Click(object sender, EventArgs e)
        {
            string Aname = String.IsNullOrWhiteSpace(textBoxAName.Text) ? "NULL" : ("'" + textBoxAName.Text + "'");
            if(Aname is "NULL")
            {
                MessageBox.Show("Aname can't be empty or null");
                return;
            }

            int AID = 0;
            if(int.TryParse(textBoxAID.Text,out AID))
            {
            
            } else
            {
                MessageBox.Show("AID can't be empty or null or string");
                return;
            }

            int n = cm.insertAuther(AID,Aname);

            if(n > 0)
            {
                MessageBox.Show("Added Author Done");
                return;
            } else
            {
                MessageBox.Show("Fail in adding author");
                return;
            }



        }

        private void comboBoxAuthors_SelectedIndexChanged(object sender, EventArgs e)
        {

            int n = Convert.ToInt16(comboBoxAuthors.SelectedValue);
            DataTable dt = cm.getAuthorPapersbyAID(n);
            dataGridViewAuthor.DataSource = dt;
            dataGridViewAuthor.Refresh();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int n = Convert.ToInt16(comboBoxAuthors.SelectedValue);
            int m = cm.deletePapers(n);

            if (m > 0)
                MessageBox.Show("Deleted Done");
            else
                MessageBox.Show("Failure in delete");

            DataTable dt = cm.getAuthorPapersbyAID(n);
            dataGridViewAuthor.DataSource = dt;
            dataGridViewAuthor.Refresh();
            return;
        }
    }
}
