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
    public partial class ADD_ACTOR : Form
    {
        Controller cm;
        public ADD_ACTOR()
        {
            InitializeComponent();
            cm = new Controller();

            DataTable d = cm.getActros();
            dataGridViewActors.DataSource = d;
            dataGridViewActors.Refresh();
        }

        private void buttonAddActor_Click(object sender, EventArgs e)
        {
            int AID = 0;
            if (int.TryParse(textBoxAID.Text, out AID))
            {

            } else
            {
                MessageBox.Show("AID Can't be string or null");
                return;
            }

            string AName = string.IsNullOrWhiteSpace(textBoxAName.Text) ? "Null" : "'" + textBoxAName.Text + "'";
            if (AName is "Null")
            {
                MessageBox.Show("PTitle Can't be empty");
                return;
            }


            int Age = -1;
            if(textBoxAge.Text != "")
            {
                if (int.TryParse(textBoxAge.Text, out Age))
                {

                }
                else
                {
                    MessageBox.Show("Age Can't be string or null");
                    return;
               
                }
            }

            int n = cm.add_actor(AID, AName, Age);
            if(n > 0)
            {
                MessageBox.Show("Success");
            } else
            {
                MessageBox.Show("Fail");
                return;
            }

            DataTable d = cm.getActros();
            dataGridViewActors.DataSource = d;
            dataGridViewActors.Refresh();



        }
    }
}
