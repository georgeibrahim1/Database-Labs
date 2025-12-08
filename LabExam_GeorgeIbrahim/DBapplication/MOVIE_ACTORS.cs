using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DBapplication
{
     
    public partial class MOVIE_ACTORS : Form
    {
        Controller cm;
        public MOVIE_ACTORS()
        {
            InitializeComponent();
            cm = new Controller();
        }

        private void MOVIE_ACTORS_Load(object sender, EventArgs e)
        {
            DataTable d = cm.getMovieActors();
            dataGridViewMOVIE_ACTORS.DataSource = d;
            dataGridViewMOVIE_ACTORS.Refresh();
        }
    }
}
