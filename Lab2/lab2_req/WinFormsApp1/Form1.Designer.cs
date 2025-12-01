namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            AdminPassLabel = new Label();
            AdminPassTextBox = new TextBox();
            comboBoxLogin = new ComboBox();
            GendergroupBox = new GroupBox();
            FemaleradioButton = new RadioButton();
            MaleradioButton = new RadioButton();
            WorkModegroupBox = new GroupBox();
            TeamWorkradioButton = new RadioButton();
            IndividualradioButton = new RadioButton();
            VisitorNamelabel = new Label();
            VisitorNametextBox = new TextBox();
            LoginErrorlabel = new Label();
            AdminPassErrorlabel = new Label();
            GenderErrorLabel = new Label();
            WorkModeErrorLabel = new Label();
            VisitorNameErrorlabel = new Label();
            GendergroupBox.SuspendLayout();
            WorkModegroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 92);
            label1.Name = "label1";
            label1.Size = new Size(102, 32);
            label1.TabIndex = 0;
            label1.Text = "Login as";
            // 
            // AdminPassLabel
            // 
            AdminPassLabel.AutoSize = true;
            AdminPassLabel.Location = new Point(33, 157);
            AdminPassLabel.Name = "AdminPassLabel";
            AdminPassLabel.Size = new Size(188, 32);
            AdminPassLabel.TabIndex = 1;
            AdminPassLabel.Text = "Admin Password";
            // 
            // AdminPassTextBox
            // 
            AdminPassTextBox.Location = new Point(227, 157);
            AdminPassTextBox.Name = "AdminPassTextBox";
            AdminPassTextBox.PasswordChar = '*';
            AdminPassTextBox.Size = new Size(200, 39);
            AdminPassTextBox.TabIndex = 2;
            AdminPassTextBox.KeyDown += AdminPassTextBox_KeyDown;
            // 
            // comboBoxLogin
            // 
            comboBoxLogin.FormattingEnabled = true;
            comboBoxLogin.Location = new Point(227, 92);
            comboBoxLogin.Name = "comboBoxLogin";
            comboBoxLogin.Size = new Size(242, 40);
            comboBoxLogin.TabIndex = 3;
            comboBoxLogin.SelectedIndexChanged += comboBoxLogin_SelectedIndexChanged;
            // 
            // GendergroupBox
            // 
            GendergroupBox.Controls.Add(FemaleradioButton);
            GendergroupBox.Controls.Add(MaleradioButton);
            GendergroupBox.Location = new Point(33, 256);
            GendergroupBox.Name = "GendergroupBox";
            GendergroupBox.Size = new Size(400, 200);
            GendergroupBox.TabIndex = 4;
            GendergroupBox.TabStop = false;
            GendergroupBox.Text = "Gender";
            // 
            // FemaleradioButton
            // 
            FemaleradioButton.AutoSize = true;
            FemaleradioButton.Location = new Point(40, 96);
            FemaleradioButton.Name = "FemaleradioButton";
            FemaleradioButton.Size = new Size(122, 36);
            FemaleradioButton.TabIndex = 1;
            FemaleradioButton.TabStop = true;
            FemaleradioButton.Text = "Female";
            FemaleradioButton.UseVisualStyleBackColor = true;
            // 
            // MaleradioButton
            // 
            MaleradioButton.AutoSize = true;
            MaleradioButton.Location = new Point(40, 54);
            MaleradioButton.Name = "MaleradioButton";
            MaleradioButton.Size = new Size(98, 36);
            MaleradioButton.TabIndex = 0;
            MaleradioButton.TabStop = true;
            MaleradioButton.Text = "Male";
            MaleradioButton.UseVisualStyleBackColor = true;
            // 
            // WorkModegroupBox
            // 
            WorkModegroupBox.Controls.Add(TeamWorkradioButton);
            WorkModegroupBox.Controls.Add(IndividualradioButton);
            WorkModegroupBox.Location = new Point(33, 508);
            WorkModegroupBox.Name = "WorkModegroupBox";
            WorkModegroupBox.Size = new Size(400, 200);
            WorkModegroupBox.TabIndex = 5;
            WorkModegroupBox.TabStop = false;
            WorkModegroupBox.Text = "Work Mode";
            // 
            // TeamWorkradioButton
            // 
            TeamWorkradioButton.AutoSize = true;
            TeamWorkradioButton.Location = new Point(51, 107);
            TeamWorkradioButton.Name = "TeamWorkradioButton";
            TeamWorkradioButton.Size = new Size(164, 36);
            TeamWorkradioButton.TabIndex = 1;
            TeamWorkradioButton.TabStop = true;
            TeamWorkradioButton.Text = "Team Work";
            TeamWorkradioButton.UseVisualStyleBackColor = true;
            // 
            // IndividualradioButton
            // 
            IndividualradioButton.AutoSize = true;
            IndividualradioButton.Location = new Point(51, 51);
            IndividualradioButton.Name = "IndividualradioButton";
            IndividualradioButton.Size = new Size(149, 36);
            IndividualradioButton.TabIndex = 0;
            IndividualradioButton.TabStop = true;
            IndividualradioButton.Text = "Individual";
            IndividualradioButton.UseVisualStyleBackColor = true;
            // 
            // VisitorNamelabel
            // 
            VisitorNamelabel.AutoSize = true;
            VisitorNamelabel.Location = new Point(33, 766);
            VisitorNamelabel.Name = "VisitorNamelabel";
            VisitorNamelabel.Size = new Size(152, 32);
            VisitorNamelabel.TabIndex = 6;
            VisitorNamelabel.Text = "Visitor Name";
            // 
            // VisitorNametextBox
            // 
            VisitorNametextBox.Location = new Point(201, 766);
            VisitorNametextBox.Name = "VisitorNametextBox";
            VisitorNametextBox.Size = new Size(200, 39);
            VisitorNametextBox.TabIndex = 7;
            VisitorNametextBox.KeyDown += VisitorNametextBox_KeyDown;
            // 
            // LoginErrorlabel
            // 
            LoginErrorlabel.AutoSize = true;
            LoginErrorlabel.ForeColor = Color.Red;
            LoginErrorlabel.Location = new Point(487, 101);
            LoginErrorlabel.Name = "LoginErrorlabel";
            LoginErrorlabel.Size = new Size(167, 32);
            LoginErrorlabel.TabIndex = 8;
            LoginErrorlabel.Text = "Choose One !!";
            // 
            // AdminPassErrorlabel
            // 
            AdminPassErrorlabel.AutoSize = true;
            AdminPassErrorlabel.ForeColor = Color.Red;
            AdminPassErrorlabel.Location = new Point(453, 166);
            AdminPassErrorlabel.Name = "AdminPassErrorlabel";
            AdminPassErrorlabel.Size = new Size(188, 32);
            AdminPassErrorlabel.TabIndex = 9;
            AdminPassErrorlabel.Text = "Invalid Password";
            // 
            // GenderErrorLabel
            // 
            GenderErrorLabel.AutoSize = true;
            GenderErrorLabel.ForeColor = Color.Red;
            GenderErrorLabel.Location = new Point(443, 278);
            GenderErrorLabel.Name = "GenderErrorLabel";
            GenderErrorLabel.Size = new Size(167, 32);
            GenderErrorLabel.TabIndex = 10;
            GenderErrorLabel.Text = "Choose One !!";
            // 
            // WorkModeErrorLabel
            // 
            WorkModeErrorLabel.AutoSize = true;
            WorkModeErrorLabel.ForeColor = Color.Red;
            WorkModeErrorLabel.Location = new Point(442, 527);
            WorkModeErrorLabel.Name = "WorkModeErrorLabel";
            WorkModeErrorLabel.Size = new Size(167, 32);
            WorkModeErrorLabel.TabIndex = 11;
            WorkModeErrorLabel.Text = "Choose One !!";
            // 
            // VisitorNameErrorlabel
            // 
            VisitorNameErrorlabel.AutoSize = true;
            VisitorNameErrorlabel.ForeColor = Color.Red;
            VisitorNameErrorlabel.Location = new Point(413, 771);
            VisitorNameErrorlabel.Name = "VisitorNameErrorlabel";
            VisitorNameErrorlabel.Size = new Size(162, 32);
            VisitorNameErrorlabel.TabIndex = 12;
            VisitorNameErrorlabel.Text = "Invalid Name ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 865);
            Controls.Add(VisitorNameErrorlabel);
            Controls.Add(WorkModeErrorLabel);
            Controls.Add(GenderErrorLabel);
            Controls.Add(AdminPassErrorlabel);
            Controls.Add(LoginErrorlabel);
            Controls.Add(VisitorNametextBox);
            Controls.Add(VisitorNamelabel);
            Controls.Add(WorkModegroupBox);
            Controls.Add(GendergroupBox);
            Controls.Add(comboBoxLogin);
            Controls.Add(AdminPassTextBox);
            Controls.Add(AdminPassLabel);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            GendergroupBox.ResumeLayout(false);
            GendergroupBox.PerformLayout();
            WorkModegroupBox.ResumeLayout(false);
            WorkModegroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label AdminPassLabel;
        private TextBox AdminPassTextBox;
        private ComboBox comboBoxLogin;
        private GroupBox GendergroupBox;
        private RadioButton FemaleradioButton;
        private RadioButton MaleradioButton;
        private GroupBox WorkModegroupBox;
        private RadioButton TeamWorkradioButton;
        private RadioButton IndividualradioButton;
        private Label VisitorNamelabel;
        private TextBox VisitorNametextBox;
        private Label LoginErrorlabel;
        private Label AdminPassErrorlabel;
        private Label GenderErrorLabel;
        private Label WorkModeErrorLabel;
        private Label VisitorNameErrorlabel;
    }
}
