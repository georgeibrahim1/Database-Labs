namespace DBapplication
{
    partial class ADD_ACTOR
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxAID = new System.Windows.Forms.TextBox();
            this.textBoxAName = new System.Windows.Forms.TextBox();
            this.textBoxAge = new System.Windows.Forms.TextBox();
            this.buttonAddActor = new System.Windows.Forms.Button();
            this.dataGridViewActors = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewActors)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(52, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "AID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(52, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "AName";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(52, 179);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "Age";
            // 
            // textBoxAID
            // 
            this.textBoxAID.Location = new System.Drawing.Point(146, 59);
            this.textBoxAID.Name = "textBoxAID";
            this.textBoxAID.Size = new System.Drawing.Size(100, 31);
            this.textBoxAID.TabIndex = 2;
            // 
            // textBoxAName
            // 
            this.textBoxAName.Location = new System.Drawing.Point(164, 114);
            this.textBoxAName.Name = "textBoxAName";
            this.textBoxAName.Size = new System.Drawing.Size(100, 31);
            this.textBoxAName.TabIndex = 2;
            // 
            // textBoxAge
            // 
            this.textBoxAge.Location = new System.Drawing.Point(164, 188);
            this.textBoxAge.Name = "textBoxAge";
            this.textBoxAge.Size = new System.Drawing.Size(100, 31);
            this.textBoxAge.TabIndex = 2;
            // 
            // buttonAddActor
            // 
            this.buttonAddActor.Location = new System.Drawing.Point(26, 261);
            this.buttonAddActor.Name = "buttonAddActor";
            this.buttonAddActor.Size = new System.Drawing.Size(259, 41);
            this.buttonAddActor.TabIndex = 3;
            this.buttonAddActor.Text = "ADD ACTOR";
            this.buttonAddActor.UseVisualStyleBackColor = true;
            this.buttonAddActor.Click += new System.EventHandler(this.buttonAddActor_Click);
            // 
            // dataGridViewActors
            // 
            this.dataGridViewActors.AllowUserToAddRows = false;
            this.dataGridViewActors.AllowUserToDeleteRows = false;
            this.dataGridViewActors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewActors.Location = new System.Drawing.Point(414, 78);
            this.dataGridViewActors.Name = "dataGridViewActors";
            this.dataGridViewActors.ReadOnly = true;
            this.dataGridViewActors.RowHeadersWidth = 82;
            this.dataGridViewActors.RowTemplate.Height = 33;
            this.dataGridViewActors.Size = new System.Drawing.Size(733, 451);
            this.dataGridViewActors.TabIndex = 4;
            // 
            // ADD_ACTOR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1206, 658);
            this.Controls.Add(this.dataGridViewActors);
            this.Controls.Add(this.buttonAddActor);
            this.Controls.Add(this.textBoxAge);
            this.Controls.Add(this.textBoxAName);
            this.Controls.Add(this.textBoxAID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Name = "ADD_ACTOR";
            this.Text = "ADD_ACTOR";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewActors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxAID;
        private System.Windows.Forms.TextBox textBoxAName;
        private System.Windows.Forms.TextBox textBoxAge;
        private System.Windows.Forms.Button buttonAddActor;
        private System.Windows.Forms.DataGridView dataGridViewActors;
    }
}