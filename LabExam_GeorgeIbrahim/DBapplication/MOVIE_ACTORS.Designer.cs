namespace DBapplication
{
    partial class MOVIE_ACTORS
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
            this.dataGridViewMOVIE_ACTORS = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMOVIE_ACTORS)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewMOVIE_ACTORS
            // 
            this.dataGridViewMOVIE_ACTORS.AllowUserToAddRows = false;
            this.dataGridViewMOVIE_ACTORS.AllowUserToDeleteRows = false;
            this.dataGridViewMOVIE_ACTORS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMOVIE_ACTORS.Location = new System.Drawing.Point(44, 63);
            this.dataGridViewMOVIE_ACTORS.Name = "dataGridViewMOVIE_ACTORS";
            this.dataGridViewMOVIE_ACTORS.ReadOnly = true;
            this.dataGridViewMOVIE_ACTORS.RowHeadersWidth = 82;
            this.dataGridViewMOVIE_ACTORS.RowTemplate.Height = 33;
            this.dataGridViewMOVIE_ACTORS.Size = new System.Drawing.Size(1033, 444);
            this.dataGridViewMOVIE_ACTORS.TabIndex = 0;
            // 
            // MOVIE_ACTORS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 639);
            this.Controls.Add(this.dataGridViewMOVIE_ACTORS);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "MOVIE_ACTORS";
            this.Text = "Welcome";
            this.Load += new System.EventHandler(this.MOVIE_ACTORS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMOVIE_ACTORS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewMOVIE_ACTORS;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}