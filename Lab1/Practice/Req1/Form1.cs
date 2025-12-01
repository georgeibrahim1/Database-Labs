namespace Req1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void GenereMatchChecked_CheckedChanged(object sender, EventArgs e)
        {
            if (GenereMatchChecked.Checked)
            {
                GenreGroupBox.Enabled = true;
            }
            else
            {
                OtherTextBox.Text = "";
                GenreGroupBox.Enabled = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GenreGroupBox.Enabled = false;
            OtherTextBox.Enabled = false;
        }

        private void AddActorsBtn_Click(object sender, EventArgs e)
        {
            if (MovieTitleTxtBox.Text == "")
            {
                MessageBox.Show("Please Add a Movie Title");
                return;
            }

            if (!publicButton.Checked && !privateButton.Checked)
            {
                MessageBox.Show("Please Add an Accessibility Status");
                return;
            }

            bool isGenred = false;
            bool isOther = false;
            string genreSelected = "";

            if (GenereMatchChecked.Checked)
            {
                isGenred = true;
            }

            if (isGenred)
            {
                if (!HorrorButton.Checked && !ComedyButton.Checked && !OtherButton.Checked)
                {
                    MessageBox.Show("Please Add a Genre");
                    return;
                }

                if (OtherButton.Checked)
                {
                    isOther = true;
                }

                if (isOther)
                {
                    if (OtherTextBox.Text == "")
                    {
                        MessageBox.Show("Please Add a Genre");
                        return;
                    }
                    genreSelected = OtherTextBox.Text;
                }
                else
                {
                    genreSelected = HorrorButton.Checked ? "Horror" : "Comedy";
                }

            } else
            {
                genreSelected = "None";
            }

            string accessStatus = publicButton.Checked ? "Public" : "Private";
            string MovieTitle = MovieTitleTxtBox.Text;

            Form2 f2 = new Form2(MovieTitle, genreSelected, accessStatus);
            f2.Show();


        }

        private void OtherButton_CheckedChanged(object sender, EventArgs e)
        {
            if(OtherButton.Checked)
            {
                OtherTextBox.Enabled = true;
            } else
            {
                OtherTextBox.Text = "";
                OtherTextBox.Enabled = false;
            }
        }
    }
}
