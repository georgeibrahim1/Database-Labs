using System.Data;

namespace Lab4
{
    public partial class Form1 : Form
    {

        Controller cm;
        public Form1()
        {
            cm = new Controller();

            InitializeComponent();
        }

        private void InsertBtn_Click(object sender, EventArgs e)
        {
            string? Fname = String.IsNullOrWhiteSpace(FNAMEINSERT.Text) ? "NULL" : "'" + FNAMEINSERT.Text + "'";
            string? Lname = String.IsNullOrWhiteSpace(LNAMEINSERT.Text) ? "NULL" : "'" + LNAMEINSERT.Text + "'";
            string? Address = String.IsNullOrWhiteSpace(addinsert.Text) ? "NULL" : "'" + addinsert.Text + "'";

            string? Minit = String.IsNullOrEmpty(textBoxMinit.Text) ? "NULL" : "'" + textBoxMinit.Text + "'";
            if (Minit is "NULL")
            {
                MessageBox.Show("Minit can't be empty or null");
                return;
            }

            int SSNValue = 0;
            if (int.TryParse(SSNInsert.Text, out SSNValue))
            {

                // needs to check here if the SSN is taken or not, logically we can't insert SSN
            }
            else
            {
                MessageBox.Show("SSN can't be empty or null ot string");
                return;
            }

            int DnoValue = 0;
            if (int.TryParse(DNoInsert.Text, out DnoValue))
            {
                // DnoValue = DnoValue + 1
                // textBox.Text = DnoValue.ToString();
            }
            else
            {
                MessageBox.Show("Dno can't be empty or null ot string");
                return;
            }

            cm.insertEmployee(SSNValue, Fname, Minit, Lname, Address, DnoValue);

        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            int SSNValue = 0;
            if (int.TryParse(SSNDel.Text, out SSNValue))
            {

                // needs to check here if the SSN is taken or not, logically we can't insert SSN
            }
            else
            {
                MessageBox.Show("SSN can't be empty or null ot string");
                return;
            }

            cm.deleteEmployee(SSNValue);
        }

        private void EmployeeNumBtn_Click(object sender, EventArgs e)
        {
            int DnoValue = 0;
            if (int.TryParse(DnoNum.Text, out DnoValue))
            {
                int ok = cm.getCountEmployeeDueToDno(DnoValue);
                Count.Text = ok.ToString();

            }
            else
            {
                MessageBox.Show("Dno can't be empty or null ot string");
                return;
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {

            string Pname = String.IsNullOrWhiteSpace(PnameUp.Text) ? "NULL" : "'" + PnameUp.Text + "'";

            if (Pname is "NULL")
            {
                MessageBox.Show("Pname can't be empty or null");
                return;
            }

            int DValue = 0;
            if (int.TryParse(DnumUp.Text, out DValue))
            {

            }
            else
            {
                MessageBox.Show("Dnum can't be empty or null ot string");
                return;
            }

            int Pvalue = 0;
            if (int.TryParse(PnumUp.Text, out Pvalue))
            {
                int ok = cm.updateProject(Pname, Pvalue, DValue);
            }
            else
            {
                MessageBox.Show("Pnumber can't be empty or null ot string");
                return;
            }


        }

        private void GetBtn_Click(object sender, EventArgs e)
        {
            int Pvalue = 0;
            if (int.TryParse(PnumGet.Text, out Pvalue))
            {
                DataTable ok = cm.getAllInfo(Pvalue);
                dataGridView1.DataSource = ok;
                dataGridView1.Refresh();


            }
            else
            {
                MessageBox.Show("Pnumber can't be empty or null ot string");
                return;
            }


            sumHours.Text = cm.sumHours(Pvalue).ToString();
        }
    }
}
