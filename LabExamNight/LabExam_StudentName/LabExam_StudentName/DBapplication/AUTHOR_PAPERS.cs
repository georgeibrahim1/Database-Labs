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
    public partial class AUTHOR_PAPERS : Form
    {

        Controller cm;
        public AUTHOR_PAPERS()
        {
            InitializeComponent();
            cm = new Controller();

            DataTable d = cm.getAuthors();
            dataGridViewAuthors.DataSource = d;
            dataGridViewAuthors.Refresh();
        }
    }
}
