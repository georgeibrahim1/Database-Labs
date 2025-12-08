namespace DBapplication
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxPID = new System.Windows.Forms.TextBox();
            this.buttonAdd_Paper = new System.Windows.Forms.Button();
            this.comboBoxJournalID = new System.Windows.Forms.ComboBox();
            this.textBoxPTitle = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBoxPID
            // 
            this.textBoxPID.Location = new System.Drawing.Point(109, 45);
            this.textBoxPID.Name = "textBoxPID";
            this.textBoxPID.Size = new System.Drawing.Size(100, 31);
            this.textBoxPID.TabIndex = 0;
            // 
            // buttonAdd_Paper
            // 
            this.buttonAdd_Paper.Location = new System.Drawing.Point(33, 259);
            this.buttonAdd_Paper.Name = "buttonAdd_Paper";
            this.buttonAdd_Paper.Size = new System.Drawing.Size(156, 37);
            this.buttonAdd_Paper.TabIndex = 1;
            this.buttonAdd_Paper.Text = "Add Paper";
            this.buttonAdd_Paper.UseVisualStyleBackColor = true;
            this.buttonAdd_Paper.Click += new System.EventHandler(this.buttonAdd_Paper_Click);
            // 
            // comboBoxJournalID
            // 
            this.comboBoxJournalID.FormattingEnabled = true;
            this.comboBoxJournalID.Location = new System.Drawing.Point(132, 186);
            this.comboBoxJournalID.Name = "comboBoxJournalID";
            this.comboBoxJournalID.Size = new System.Drawing.Size(121, 33);
            this.comboBoxJournalID.TabIndex = 2;
            // 
            // textBoxPTitle
            // 
            this.textBoxPTitle.Location = new System.Drawing.Point(109, 113);
            this.textBoxPTitle.Name = "textBoxPTitle";
            this.textBoxPTitle.Size = new System.Drawing.Size(100, 31);
            this.textBoxPTitle.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "PID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "PTitle";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 189);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "JournalID";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxJournalID);
            this.Controls.Add(this.buttonAdd_Paper);
            this.Controls.Add(this.textBoxPTitle);
            this.Controls.Add(this.textBoxPID);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxPID;
        private System.Windows.Forms.Button buttonAdd_Paper;
        private System.Windows.Forms.ComboBox comboBoxJournalID;
        private System.Windows.Forms.TextBox textBoxPTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}