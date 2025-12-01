namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBoxLogin.DataSource = new string[] { "Guest", "Admin" };

            AdminPassErrorlabel.Visible = false;
            GenderErrorLabel.Visible = false;
            VisitorNameErrorlabel.Visible = false;
            LoginErrorlabel.Visible = false;
            WorkModeErrorLabel.Visible = false;
        }

        private void comboBoxLogin_SelectedIndexChanged(object sender, EventArgs e)
        {
            AdminPassErrorlabel.Visible = false;
            GenderErrorLabel.Visible = false;
            VisitorNameErrorlabel.Visible = false;
            LoginErrorlabel.Visible = false;
            WorkModeErrorLabel.Visible = false;

            AdminPassTextBox.Text = "";


            if (comboBoxLogin.Text == "Guest")
            {
                GendergroupBox.Enabled = true;
                WorkModegroupBox.Enabled = true;
                VisitorNametextBox.Enabled = true;
                VisitorNamelabel.Enabled = true;
                AdminPassTextBox.Enabled = false;
                AdminPassLabel.Enabled = false;
            }
            else if (comboBoxLogin.Text == "Admin")
            {
                GendergroupBox.Enabled = false;
                WorkModegroupBox.Enabled = false;
                VisitorNametextBox.Enabled = false;
                VisitorNamelabel.Enabled = false;
                AdminPassTextBox.Enabled = true;
                AdminPassLabel.Enabled = true;
            }
        }

        private void AdminPassTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (comboBoxLogin.Text == "Admin")
                {
                    if (AdminPassTextBox.Text == "123")
                    {
                        AdminPassErrorlabel.Visible = false;
                        GenderErrorLabel.Visible = false;
                        VisitorNameErrorlabel.Visible = false;
                        LoginErrorlabel.Visible = false;
                        WorkModeErrorLabel.Visible = false;

                        string formText = "Admin";

                        Form f = new Form2(formText);
                        f.Show();

                    }
                    else
                    {
                        AdminPassErrorlabel.Visible = true;
                    }

                }
                else
                {
                    LoginErrorlabel.Visible = false;
                }
            }
        }

        private void VisitorNametextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                if (comboBoxLogin.Text == "Guest")
                {
                    if (!MaleradioButton.Checked && !FemaleradioButton.Checked)
                    {
                        GenderErrorLabel.Visible = true;
                        return;
                    }
                    else
                    {
                        GenderErrorLabel.Visible = false;
                    }

                    if (!TeamWorkradioButton.Checked && !IndividualradioButton.Checked)
                    {
                        WorkModeErrorLabel.Visible = true;
                        return;
                    }
                    else
                    {
                        WorkModeErrorLabel.Visible = false;
                    }

                    if (VisitorNametextBox.Text == "")
                    {
                        VisitorNameErrorlabel.Visible = true;
                        return;
                    }
                    else
                    {
                        VisitorNameErrorlabel.Visible = false;
                    }


                    AdminPassErrorlabel.Visible = false;
                    GenderErrorLabel.Visible = false;
                    VisitorNameErrorlabel.Visible = false;
                    LoginErrorlabel.Visible = false;
                    WorkModeErrorLabel.Visible = false;

                    string formText = "Guest";

                    Form s = new Form2(formText);
                    s.Show();

                }
                else
                {
                    LoginErrorlabel.Visible = false;
                }
            }
        }
    }
}
