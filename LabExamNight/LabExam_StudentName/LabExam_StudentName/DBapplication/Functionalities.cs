using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
        }

        private void buttonAddPaper_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
        }

        private void buttonAUTHOR_PAPERS_Click(object sender, EventArgs e)
        {
            AUTHOR_PAPERS f = new AUTHOR_PAPERS();
            f.Show();
        }

        private void buttonCHANGE_JOURNAL_Click(object sender, EventArgs e)
        {
            CHANGE_JOURNAL f = new CHANGE_JOURNAL();
            f.Show();
        }
    }
}
