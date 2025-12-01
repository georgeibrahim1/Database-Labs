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
            this.textBoxAID = new System.Windows.Forms.TextBox();
            this.textBoxAName = new System.Windows.Forms.TextBox();
            this.AID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonInsertAuther = new System.Windows.Forms.Button();
            this.dataGridViewAuthor = new System.Windows.Forms.DataGridView();
            this.comboBoxAuthors = new System.Windows.Forms.ComboBox();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.dataGridViewAllPapers = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAuthor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAllPapers)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxAID
            // 
            this.textBoxAID.Location = new System.Drawing.Point(100, 48);
            this.textBoxAID.Name = "textBoxAID";
            this.textBoxAID.Size = new System.Drawing.Size(100, 31);
            this.textBoxAID.TabIndex = 0;
            // 
            // textBoxAName
            // 
            this.textBoxAName.Location = new System.Drawing.Point(100, 104);
            this.textBoxAName.Name = "textBoxAName";
            this.textBoxAName.Size = new System.Drawing.Size(100, 31);
            this.textBoxAName.TabIndex = 0;
            // 
            // AID
            // 
            this.AID.AutoSize = true;
            this.AID.Location = new System.Drawing.Point(12, 48);
            this.AID.Name = "AID";
            this.AID.Size = new System.Drawing.Size(46, 25);
            this.AID.TabIndex = 1;
            this.AID.Text = "AID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "AName";
            // 
            // buttonInsertAuther
            // 
            this.buttonInsertAuther.Location = new System.Drawing.Point(17, 154);
            this.buttonInsertAuther.Name = "buttonInsertAuther";
            this.buttonInsertAuther.Size = new System.Drawing.Size(181, 54);
            this.buttonInsertAuther.TabIndex = 2;
            this.buttonInsertAuther.Text = "Insert Auther";
            this.buttonInsertAuther.UseVisualStyleBackColor = true;
            this.buttonInsertAuther.Click += new System.EventHandler(this.buttonInsertAuther_Click);
            // 
            // dataGridViewAuthor
            // 
            this.dataGridViewAuthor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAuthor.Location = new System.Drawing.Point(425, 32);
            this.dataGridViewAuthor.Name = "dataGridViewAuthor";
            this.dataGridViewAuthor.RowHeadersWidth = 82;
            this.dataGridViewAuthor.RowTemplate.Height = 33;
            this.dataGridViewAuthor.Size = new System.Drawing.Size(695, 300);
            this.dataGridViewAuthor.TabIndex = 3;
            // 
            // comboBoxAuthors
            // 
            this.comboBoxAuthors.FormattingEnabled = true;
            this.comboBoxAuthors.Location = new System.Drawing.Point(269, 32);
            this.comboBoxAuthors.Name = "comboBoxAuthors";
            this.comboBoxAuthors.Size = new System.Drawing.Size(121, 33);
            this.comboBoxAuthors.TabIndex = 4;
            this.comboBoxAuthors.SelectedIndexChanged += new System.EventHandler(this.comboBoxAuthors_SelectedIndexChanged);
            // 
            // buttonDelete
            // 
            this.buttonDelete.Location = new System.Drawing.Point(269, 85);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(121, 60);
            this.buttonDelete.TabIndex = 5;
            this.buttonDelete.Text = "Confirm Delete";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // dataGridViewAllPapers
            // 
            this.dataGridViewAllPapers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAllPapers.Location = new System.Drawing.Point(17, 365);
            this.dataGridViewAllPapers.Name = "dataGridViewAllPapers";
            this.dataGridViewAllPapers.RowHeadersWidth = 82;
            this.dataGridViewAllPapers.RowTemplate.Height = 33;
            this.dataGridViewAllPapers.Size = new System.Drawing.Size(1103, 380);
            this.dataGridViewAllPapers.TabIndex = 3;
            // 
            // Functionalities
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1157, 853);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.comboBoxAuthors);
            this.Controls.Add(this.dataGridViewAllPapers);
            this.Controls.Add(this.dataGridViewAuthor);
            this.Controls.Add(this.buttonInsertAuther);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AID);
            this.Controls.Add(this.textBoxAName);
            this.Controls.Add(this.textBoxAID);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Functionalities";
            this.Text = "Welcome";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAuthor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAllPapers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxAID;
        private System.Windows.Forms.TextBox textBoxAName;
        private System.Windows.Forms.Label AID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonInsertAuther;
        private System.Windows.Forms.DataGridView dataGridViewAuthor;
        private System.Windows.Forms.ComboBox comboBoxAuthors;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.DataGridView dataGridViewAllPapers;
    }
}