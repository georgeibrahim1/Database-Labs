namespace WinFormsApp1
{
    partial class Form2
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
            Tasklabel = new Label();
            statuslabel = new Label();
            Assignedlabel = new Label();
            TasktextBox = new TextBox();
            StatuScomboBox = new ComboBox();
            TaskIdlabel = new Label();
            taskIDTextBox = new TextBox();
            AssignedTotextBox = new TextBox();
            AddTaskbutton = new Button();
            EditTaskbutton = new Button();
            dataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // Tasklabel
            // 
            Tasklabel.AutoSize = true;
            Tasklabel.Location = new Point(50, 65);
            Tasklabel.Name = "Tasklabel";
            Tasklabel.Size = new Size(58, 32);
            Tasklabel.TabIndex = 0;
            Tasklabel.Text = "Task";
            // 
            // statuslabel
            // 
            statuslabel.AutoSize = true;
            statuslabel.Location = new Point(48, 128);
            statuslabel.Name = "statuslabel";
            statuslabel.Size = new Size(78, 32);
            statuslabel.TabIndex = 1;
            statuslabel.Text = "Status";
            // 
            // Assignedlabel
            // 
            Assignedlabel.AutoSize = true;
            Assignedlabel.Location = new Point(42, 187);
            Assignedlabel.Name = "Assignedlabel";
            Assignedlabel.Size = new Size(142, 32);
            Assignedlabel.TabIndex = 2;
            Assignedlabel.Text = "Assigned To";
            // 
            // TasktextBox
            // 
            TasktextBox.Location = new Point(201, 65);
            TasktextBox.Name = "TasktextBox";
            TasktextBox.Size = new Size(200, 39);
            TasktextBox.TabIndex = 3;
            // 
            // StatuScomboBox
            // 
            StatuScomboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            StatuScomboBox.FormattingEnabled = true;
            StatuScomboBox.Location = new Point(159, 128);
            StatuScomboBox.Name = "StatuScomboBox";
            StatuScomboBox.Size = new Size(242, 40);
            StatuScomboBox.TabIndex = 4;
            // 
            // TaskIdlabel
            // 
            TaskIdlabel.AutoSize = true;
            TaskIdlabel.Location = new Point(455, 76);
            TaskIdlabel.Name = "TaskIdlabel";
            TaskIdlabel.Size = new Size(81, 32);
            TaskIdlabel.TabIndex = 5;
            TaskIdlabel.Text = "TaskID";
            // 
            // taskIDTextBox
            // 
            taskIDTextBox.Location = new Point(552, 76);
            taskIDTextBox.Name = "taskIDTextBox";
            taskIDTextBox.ReadOnly = true;
            taskIDTextBox.Size = new Size(200, 39);
            taskIDTextBox.TabIndex = 6;
            // 
            // AssignedTotextBox
            // 
            AssignedTotextBox.Location = new Point(201, 187);
            AssignedTotextBox.Name = "AssignedTotextBox";
            AssignedTotextBox.Size = new Size(200, 39);
            AssignedTotextBox.TabIndex = 7;
            // 
            // AddTaskbutton
            // 
            AddTaskbutton.Location = new Point(50, 241);
            AddTaskbutton.Name = "AddTaskbutton";
            AddTaskbutton.Size = new Size(150, 46);
            AddTaskbutton.TabIndex = 8;
            AddTaskbutton.Text = "Add Task";
            AddTaskbutton.UseVisualStyleBackColor = true;
            AddTaskbutton.Click += AddTaskbutton_Click;
            // 
            // EditTaskbutton
            // 
            EditTaskbutton.Location = new Point(251, 241);
            EditTaskbutton.Name = "EditTaskbutton";
            EditTaskbutton.Size = new Size(150, 46);
            EditTaskbutton.TabIndex = 9;
            EditTaskbutton.Text = "Edit Task";
            EditTaskbutton.UseVisualStyleBackColor = true;
            EditTaskbutton.Click += EditTaskbutton_Click;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(31, 360);
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 82;
            dataGridView.Size = new Size(1074, 509);
            dataGridView.TabIndex = 10;
            dataGridView.CellClick += dataGridView_CellClick;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1117, 881);
            Controls.Add(dataGridView);
            Controls.Add(EditTaskbutton);
            Controls.Add(AddTaskbutton);
            Controls.Add(AssignedTotextBox);
            Controls.Add(taskIDTextBox);
            Controls.Add(TaskIdlabel);
            Controls.Add(StatuScomboBox);
            Controls.Add(TasktextBox);
            Controls.Add(Assignedlabel);
            Controls.Add(statuslabel);
            Controls.Add(Tasklabel);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Tasklabel;
        private Label statuslabel;
        private Label Assignedlabel;
        private TextBox TasktextBox;
        private ComboBox StatuScomboBox;
        private Label TaskIdlabel;
        private TextBox taskIDTextBox;
        private TextBox AssignedTotextBox;
        private Button AddTaskbutton;
        private Button EditTaskbutton;
        private DataGridView dataGridView;
    }
}