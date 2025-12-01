namespace Req1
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
            MovieTitleLBl = new Label();
            MovieTitleTxtBox = new TextBox();
            GenereMatchChecked = new CheckBox();
            GenreGroupBox = new GroupBox();
            OtherTextBox = new TextBox();
            OtherButton = new RadioButton();
            HorrorButton = new RadioButton();
            ComedyButton = new RadioButton();
            AccGroupBox = new GroupBox();
            publicButton = new RadioButton();
            privateButton = new RadioButton();
            AddActorsBtn = new Button();
            GenreGroupBox.SuspendLayout();
            AccGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // MovieTitleLBl
            // 
            MovieTitleLBl.AutoSize = true;
            MovieTitleLBl.Location = new Point(47, 66);
            MovieTitleLBl.Name = "MovieTitleLBl";
            MovieTitleLBl.Size = new Size(134, 32);
            MovieTitleLBl.TabIndex = 0;
            MovieTitleLBl.Text = "Movie Title";
            // 
            // MovieTitleTxtBox
            // 
            MovieTitleTxtBox.Location = new Point(187, 59);
            MovieTitleTxtBox.Name = "MovieTitleTxtBox";
            MovieTitleTxtBox.Size = new Size(203, 39);
            MovieTitleTxtBox.TabIndex = 1;
            // 
            // GenereMatchChecked
            // 
            GenereMatchChecked.AutoSize = true;
            GenereMatchChecked.Location = new Point(47, 118);
            GenereMatchChecked.Name = "GenereMatchChecked";
            GenereMatchChecked.Size = new Size(404, 36);
            GenereMatchChecked.TabIndex = 3;
            GenereMatchChecked.Text = "Choose the most matching genre";
            GenereMatchChecked.UseVisualStyleBackColor = true;
            GenereMatchChecked.CheckedChanged += GenereMatchChecked_CheckedChanged;
            // 
            // GenreGroupBox
            // 
            GenreGroupBox.Controls.Add(OtherTextBox);
            GenreGroupBox.Controls.Add(OtherButton);
            GenreGroupBox.Controls.Add(HorrorButton);
            GenreGroupBox.Controls.Add(ComedyButton);
            GenreGroupBox.Location = new Point(47, 170);
            GenreGroupBox.Name = "GenreGroupBox";
            GenreGroupBox.Size = new Size(403, 221);
            GenreGroupBox.TabIndex = 4;
            GenreGroupBox.TabStop = false;
            GenreGroupBox.Text = "Genre";
            // 
            // OtherTextBox
            // 
            OtherTextBox.Location = new Point(147, 164);
            OtherTextBox.Name = "OtherTextBox";
            OtherTextBox.Size = new Size(200, 39);
            OtherTextBox.TabIndex = 3;
            // 
            // OtherButton
            // 
            OtherButton.AutoSize = true;
            OtherButton.Location = new Point(22, 161);
            OtherButton.Name = "OtherButton";
            OtherButton.Size = new Size(106, 36);
            OtherButton.TabIndex = 2;
            OtherButton.TabStop = true;
            OtherButton.Text = "Other";
            OtherButton.UseVisualStyleBackColor = true;
            OtherButton.CheckedChanged += OtherButton_CheckedChanged;
            // 
            // HorrorButton
            // 
            HorrorButton.AutoSize = true;
            HorrorButton.Location = new Point(22, 107);
            HorrorButton.Name = "HorrorButton";
            HorrorButton.Size = new Size(114, 36);
            HorrorButton.TabIndex = 1;
            HorrorButton.TabStop = true;
            HorrorButton.Text = "Horror";
            HorrorButton.UseVisualStyleBackColor = true;
            // 
            // ComedyButton
            // 
            ComedyButton.AutoSize = true;
            ComedyButton.Location = new Point(22, 56);
            ComedyButton.Name = "ComedyButton";
            ComedyButton.Size = new Size(134, 36);
            ComedyButton.TabIndex = 0;
            ComedyButton.TabStop = true;
            ComedyButton.Text = "Comedy";
            ComedyButton.UseVisualStyleBackColor = true;
            // 
            // AccGroupBox
            // 
            AccGroupBox.Controls.Add(publicButton);
            AccGroupBox.Controls.Add(privateButton);
            AccGroupBox.Location = new Point(495, 186);
            AccGroupBox.Name = "AccGroupBox";
            AccGroupBox.Size = new Size(418, 205);
            AccGroupBox.TabIndex = 5;
            AccGroupBox.TabStop = false;
            AccGroupBox.Text = "Accessibility";
            // 
            // publicButton
            // 
            publicButton.AutoSize = true;
            publicButton.Location = new Point(21, 107);
            publicButton.Name = "publicButton";
            publicButton.Size = new Size(109, 36);
            publicButton.TabIndex = 1;
            publicButton.TabStop = true;
            publicButton.Text = "Public";
            publicButton.UseVisualStyleBackColor = true;
            // 
            // privateButton
            // 
            privateButton.AutoSize = true;
            privateButton.Location = new Point(21, 56);
            privateButton.Name = "privateButton";
            privateButton.Size = new Size(117, 36);
            privateButton.TabIndex = 0;
            privateButton.TabStop = true;
            privateButton.Text = "Private";
            privateButton.UseVisualStyleBackColor = true;
            // 
            // AddActorsBtn
            // 
            AddActorsBtn.Location = new Point(187, 408);
            AddActorsBtn.Name = "AddActorsBtn";
            AddActorsBtn.Size = new Size(623, 59);
            AddActorsBtn.TabIndex = 6;
            AddActorsBtn.Text = "Add Actors";
            AddActorsBtn.UseVisualStyleBackColor = true;
            AddActorsBtn.Click += AddActorsBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(970, 494);
            Controls.Add(AddActorsBtn);
            Controls.Add(AccGroupBox);
            Controls.Add(GenreGroupBox);
            Controls.Add(GenereMatchChecked);
            Controls.Add(MovieTitleTxtBox);
            Controls.Add(MovieTitleLBl);
            Name = "Form1";
            Text = "Enter Movie Data";
            Load += Form1_Load;
            GenreGroupBox.ResumeLayout(false);
            GenreGroupBox.PerformLayout();
            AccGroupBox.ResumeLayout(false);
            AccGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label MovieTitleLBl;
        private TextBox MovieTitleTxtBox;
        private CheckBox GenereMatchChecked;
        private GroupBox GenreGroupBox;
        private GroupBox AccGroupBox;
        private Button AddActorsBtn;
        private RadioButton OtherButton;
        private RadioButton HorrorButton;
        private RadioButton ComedyButton;
        private RadioButton publicButton;
        private RadioButton privateButton;
        private TextBox OtherTextBox;
    }
}
