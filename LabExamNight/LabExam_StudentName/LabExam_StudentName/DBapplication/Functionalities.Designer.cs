namespace DBapplication
{
    partial class Functionalities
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
            this.buttonCHANGE_JOURNAL = new System.Windows.Forms.Button();
            this.buttonAUTHOR_PAPERS = new System.Windows.Forms.Button();
            this.buttonAddPaper = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonCHANGE_JOURNAL
            // 
            this.buttonCHANGE_JOURNAL.Location = new System.Drawing.Point(400, 321);
            this.buttonCHANGE_JOURNAL.Name = "buttonCHANGE_JOURNAL";
            this.buttonCHANGE_JOURNAL.Size = new System.Drawing.Size(245, 80);
            this.buttonCHANGE_JOURNAL.TabIndex = 1;
            this.buttonCHANGE_JOURNAL.Text = "CHANGE_JOURNAL";
            this.buttonCHANGE_JOURNAL.UseVisualStyleBackColor = true;
            this.buttonCHANGE_JOURNAL.Click += new System.EventHandler(this.buttonCHANGE_JOURNAL_Click);
            // 
            // buttonAUTHOR_PAPERS
            // 
            this.buttonAUTHOR_PAPERS.Location = new System.Drawing.Point(424, 206);
            this.buttonAUTHOR_PAPERS.Name = "buttonAUTHOR_PAPERS";
            this.buttonAUTHOR_PAPERS.Size = new System.Drawing.Size(195, 80);
            this.buttonAUTHOR_PAPERS.TabIndex = 1;
            this.buttonAUTHOR_PAPERS.Text = " AUTHOR_PAPERS";
            this.buttonAUTHOR_PAPERS.UseVisualStyleBackColor = true;
            this.buttonAUTHOR_PAPERS.Click += new System.EventHandler(this.buttonAUTHOR_PAPERS_Click);
            // 
            // buttonAddPaper
            // 
            this.buttonAddPaper.Location = new System.Drawing.Point(440, 88);
            this.buttonAddPaper.Name = "buttonAddPaper";
            this.buttonAddPaper.Size = new System.Drawing.Size(156, 80);
            this.buttonAddPaper.TabIndex = 1;
            this.buttonAddPaper.Text = "Add Paper";
            this.buttonAddPaper.UseVisualStyleBackColor = true;
            this.buttonAddPaper.Click += new System.EventHandler(this.buttonAddPaper_Click);
            // 
            // Functionalities
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 597);
            this.Controls.Add(this.buttonAddPaper);
            this.Controls.Add(this.buttonAUTHOR_PAPERS);
            this.Controls.Add(this.buttonCHANGE_JOURNAL);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "Functionalities";
            this.Text = "Welcome";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonCHANGE_JOURNAL;
        private System.Windows.Forms.Button buttonAUTHOR_PAPERS;
        private System.Windows.Forms.Button buttonAddPaper;
    }
}