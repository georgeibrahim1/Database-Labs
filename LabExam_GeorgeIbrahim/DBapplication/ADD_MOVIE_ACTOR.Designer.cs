namespace DBapplication
{
    partial class ADD_MOVIE_ACTOR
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
            this.dataGridViewMovies = new System.Windows.Forms.DataGridView();
            this.dataGridViewActs_On = new System.Windows.Forms.DataGridView();
            this.comboBoxMovie = new System.Windows.Forms.ComboBox();
            this.comboBoxActors = new System.Windows.Forms.ComboBox();
            this.buttonUpdateMovie = new System.Windows.Forms.Button();
            this.checkBoxLeadActor = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMovies)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewActs_On)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewMovies
            // 
            this.dataGridViewMovies.AllowUserToAddRows = false;
            this.dataGridViewMovies.AllowUserToDeleteRows = false;
            this.dataGridViewMovies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMovies.Location = new System.Drawing.Point(55, 31);
            this.dataGridViewMovies.Name = "dataGridViewMovies";
            this.dataGridViewMovies.ReadOnly = true;
            this.dataGridViewMovies.RowHeadersWidth = 82;
            this.dataGridViewMovies.RowTemplate.Height = 33;
            this.dataGridViewMovies.Size = new System.Drawing.Size(765, 386);
            this.dataGridViewMovies.TabIndex = 0;
            // 
            // dataGridViewActs_On
            // 
            this.dataGridViewActs_On.AllowUserToAddRows = false;
            this.dataGridViewActs_On.AllowUserToDeleteRows = false;
            this.dataGridViewActs_On.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewActs_On.Location = new System.Drawing.Point(55, 438);
            this.dataGridViewActs_On.Name = "dataGridViewActs_On";
            this.dataGridViewActs_On.ReadOnly = true;
            this.dataGridViewActs_On.RowHeadersWidth = 82;
            this.dataGridViewActs_On.RowTemplate.Height = 33;
            this.dataGridViewActs_On.Size = new System.Drawing.Size(765, 377);
            this.dataGridViewActs_On.TabIndex = 1;
            // 
            // comboBoxMovie
            // 
            this.comboBoxMovie.FormattingEnabled = true;
            this.comboBoxMovie.Location = new System.Drawing.Point(865, 42);
            this.comboBoxMovie.Name = "comboBoxMovie";
            this.comboBoxMovie.Size = new System.Drawing.Size(121, 33);
            this.comboBoxMovie.TabIndex = 2;
            // 
            // comboBoxActors
            // 
            this.comboBoxActors.FormattingEnabled = true;
            this.comboBoxActors.Location = new System.Drawing.Point(1013, 42);
            this.comboBoxActors.Name = "comboBoxActors";
            this.comboBoxActors.Size = new System.Drawing.Size(121, 33);
            this.comboBoxActors.TabIndex = 3;
            // 
            // buttonUpdateMovie
            // 
            this.buttonUpdateMovie.Location = new System.Drawing.Point(929, 400);
            this.buttonUpdateMovie.Name = "buttonUpdateMovie";
            this.buttonUpdateMovie.Size = new System.Drawing.Size(147, 56);
            this.buttonUpdateMovie.TabIndex = 4;
            this.buttonUpdateMovie.Text = "Update";
            this.buttonUpdateMovie.UseVisualStyleBackColor = true;
            this.buttonUpdateMovie.Click += new System.EventHandler(this.buttonUpdateMovie_Click);
            // 
            // checkBoxLeadActor
            // 
            this.checkBoxLeadActor.AutoSize = true;
            this.checkBoxLeadActor.Location = new System.Drawing.Point(1013, 101);
            this.checkBoxLeadActor.Name = "checkBoxLeadActor";
            this.checkBoxLeadActor.Size = new System.Drawing.Size(158, 29);
            this.checkBoxLeadActor.TabIndex = 5;
            this.checkBoxLeadActor.Text = "IsLeadActor";
            this.checkBoxLeadActor.UseVisualStyleBackColor = true;
            // 
            // ADD_MOVIE_ACTOR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1307, 844);
            this.Controls.Add(this.checkBoxLeadActor);
            this.Controls.Add(this.buttonUpdateMovie);
            this.Controls.Add(this.comboBoxActors);
            this.Controls.Add(this.comboBoxMovie);
            this.Controls.Add(this.dataGridViewActs_On);
            this.Controls.Add(this.dataGridViewMovies);
            this.Name = "ADD_MOVIE_ACTOR";
            this.Text = "ADD_MOVIE_ACTOR";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMovies)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewActs_On)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewMovies;
        private System.Windows.Forms.DataGridView dataGridViewActs_On;
        private System.Windows.Forms.ComboBox comboBoxMovie;
        private System.Windows.Forms.ComboBox comboBoxActors;
        private System.Windows.Forms.Button buttonUpdateMovie;
        private System.Windows.Forms.CheckBox checkBoxLeadActor;
    }
}