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
    public partial class Functionalities : Form
    {
        Controller cm;
        public Functionalities()
        {
            InitializeComponent();
            cm = new Controller();
        }

        private void buttonADD_ACTOR_Click(object sender, EventArgs e)
        {
            ADD_ACTOR f = new ADD_ACTOR();
            f.Show();
        }

        private void buttonADD_MOVIE_ACTOR_Click(object sender, EventArgs e)
        {
            ADD_MOVIE_ACTOR f = new ADD_MOVIE_ACTOR();
            f.Show();
        }

        private void buttonMOVIES_ACTORS_Click(object sender, EventArgs e)
        {
            MOVIE_ACTORS f = new MOVIE_ACTORS();
            f.Show();
        }
    }
}
