namespace DBapplication
{
    partial class CHANGE_JOURNAL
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
            this.comboBoxPTitle = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxPID = new System.Windows.Forms.TextBox();
            this.comboBoxJournalID = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonChange = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // comboBoxPTitle
            // 
            this.comboBoxPTitle.FormattingEnabled = true;
            this.comboBoxPTitle.Location = new System.Drawing.Point(101, 43);
            this.comboBoxPTitle.Name = "comboBoxPTitle";
            this.comboBoxPTitle.Size = new System.Drawing.Size(121, 33);
            this.comboBoxPTitle.TabIndex = 0;
            this.comboBoxPTitle.SelectedIndexChanged += new System.EventHandler(this.comboBoxPTitle_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "PTITLE";
            // 
            // textBoxPID
            // 
            this.textBoxPID.Enabled = false;
            this.textBoxPID.Location = new System.Drawing.Point(17, 95);
            this.textBoxPID.Name = "textBoxPID";
            this.textBoxPID.Size = new System.Drawing.Size(205, 31);
            this.textBoxPID.TabIndex = 3;
            // 
            // comboBoxJournalID
            // 
            this.comboBoxJournalID.FormattingEnabled = true;
            this.comboBoxJournalID.Location = new System.Drawing.Point(376, 46);
            this.comboBoxJournalID.Name = "comboBoxJournalID";
            this.comboBoxJournalID.Size = new System.Drawing.Size(121, 33);
            this.comboBoxJournalID.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(252, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "JournalID";
            // 
            // buttonChange
            // 
            this.buttonChange.Location = new System.Drawing.Point(266, 103);
            this.buttonChange.Name = "buttonChange";
            this.buttonChange.Size = new System.Drawing.Size(231, 38);
            this.buttonChange.TabIndex = 4;
            this.buttonChange.Text = "Change";
            this.buttonChange.UseVisualStyleBackColor = true;
            this.buttonChange.Click += new System.EventHandler(this.buttonChange_Click);
            // 
            // CHANGE_JOURNAL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 187);
            this.Controls.Add(this.buttonChange);
            this.Controls.Add(this.textBoxPID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxJournalID);
            this.Controls.Add(this.comboBoxPTitle);
            this.Name = "CHANGE_JOURNAL";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxPTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxPID;
        private System.Windows.Forms.ComboBox comboBoxJournalID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonChange;
    }
}