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
    public partial class ADD_MOVIE_ACTOR : Form
    {
        Controller cm;
        public ADD_MOVIE_ACTOR()
        {
            InitializeComponent();
            cm = new Controller();

            DataTable d = cm.getMovie();
            dataGridViewMovies.DataSource = d;
            dataGridViewMovies.Refresh();

            DataTable dd = cm.getActs();
            dataGridViewActs_On.DataSource = dd;
            dataGridViewActs_On.Refresh();

            DataTable aaa = cm.getActros();
            comboBoxActors.DataSource = aaa;
            comboBoxActors.DisplayMember = "AName";
            comboBoxActors.ValueMember = "AID";
            comboBoxActors.Refresh();

            comboBoxMovie.DataSource = d;
            comboBoxMovie.DisplayMember = "MTitle";
            comboBoxMovie.ValueMember = "MID";
            comboBoxMovie.Refresh();
        }

        private void buttonUpdateMovie_Click(object sender, EventArgs e)
        {
            int AID = 0;
            if (int.TryParse(comboBoxActors.SelectedValue.ToString(), out AID))
            {

            }
            else
            {
                MessageBox.Show("AID Can't be string or null");
                return;
            }

            int MID = 0;
            if (int.TryParse(comboBoxMovie.SelectedValue.ToString(), out MID))
            {

            }
            else
            {
                MessageBox.Show("AID Can't be string or null");
                return;
            }

            if (checkBoxLeadActor.Checked)
            {
                int n = cm.updateLead(AID,MID);
                if (n > 0)
                {
                    MessageBox.Show("Success");
                }
                else
                {
                    MessageBox.Show("Fail");
                    return;
                }
            } else
            {
                int n = cm.updateNonLead(AID,MID);
                if (n > 0)
                {
                    MessageBox.Show("Success");
                }
                else
                {
                    MessageBox.Show("Fail");
                    return;
                }
            }

            DataTable d = cm.getMovie();
            dataGridViewMovies.DataSource = d;
            dataGridViewMovies.Refresh();

            DataTable dd = cm.getActs();
            dataGridViewActs_On.DataSource = dd;
            dataGridViewActs_On.Refresh();
        }
    }
}
