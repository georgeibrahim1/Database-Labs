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
            this.buttonADD_ACTOR = new System.Windows.Forms.Button();
            this.buttonADD_MOVIE_ACTOR = new System.Windows.Forms.Button();
            this.buttonMOVIES_ACTORS = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonADD_ACTOR
            // 
            this.buttonADD_ACTOR.Location = new System.Drawing.Point(226, 84);
            this.buttonADD_ACTOR.Name = "buttonADD_ACTOR";
            this.buttonADD_ACTOR.Size = new System.Drawing.Size(274, 51);
            this.buttonADD_ACTOR.TabIndex = 0;
            this.buttonADD_ACTOR.Text = "ADD ACTOR";
            this.buttonADD_ACTOR.UseVisualStyleBackColor = true;
            this.buttonADD_ACTOR.Click += new System.EventHandler(this.buttonADD_ACTOR_Click);
            // 
            // buttonADD_MOVIE_ACTOR
            // 
            this.buttonADD_MOVIE_ACTOR.Location = new System.Drawing.Point(226, 167);
            this.buttonADD_MOVIE_ACTOR.Name = "buttonADD_MOVIE_ACTOR";
            this.buttonADD_MOVIE_ACTOR.Size = new System.Drawing.Size(274, 51);
            this.buttonADD_MOVIE_ACTOR.TabIndex = 0;
            this.buttonADD_MOVIE_ACTOR.Text = "ADD MOVIE ACTOR";
            this.buttonADD_MOVIE_ACTOR.UseVisualStyleBackColor = true;
            this.buttonADD_MOVIE_ACTOR.Click += new System.EventHandler(this.buttonADD_MOVIE_ACTOR_Click);
            // 
            // buttonMOVIES_ACTORS
            // 
            this.buttonMOVIES_ACTORS.Location = new System.Drawing.Point(226, 259);
            this.buttonMOVIES_ACTORS.Name = "buttonMOVIES_ACTORS";
            this.buttonMOVIES_ACTORS.Size = new System.Drawing.Size(274, 51);
            this.buttonMOVIES_ACTORS.TabIndex = 0;
            this.buttonMOVIES_ACTORS.Text = "MOVIES ACTORS";
            this.buttonMOVIES_ACTORS.UseVisualStyleBackColor = true;
            this.buttonMOVIES_ACTORS.Click += new System.EventHandler(this.buttonMOVIES_ACTORS_Click);
            // 
            // Functionalitiess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonMOVIES_ACTORS);
            this.Controls.Add(this.buttonADD_MOVIE_ACTOR);
            this.Controls.Add(this.buttonADD_ACTOR);
            this.Name = "Functionalitiess";
            this.Text = "movie_actors";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonADD_ACTOR;
        private System.Windows.Forms.Button buttonADD_MOVIE_ACTOR;
        private System.Windows.Forms.Button buttonMOVIES_ACTORS;
    }
}