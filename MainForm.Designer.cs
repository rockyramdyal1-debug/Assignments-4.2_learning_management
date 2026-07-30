namespace Assignments_4._2_learning_management
{
    partial class MainForm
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
            lblStudentId = new Label();
            txtStudentId = new TextBox();
            lblStudentName = new Label();
            lblGPA = new Label();
            txtStudentName = new TextBox();
            txtGPA = new TextBox();
            btnAddStudent = new Button();
            btnDeleteStudent = new Button();
            btnSaveHighGPA = new Button();
            lstStudents = new ListBox();
            SuspendLayout();
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStudentId.Location = new Point(149, 98);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(63, 15);
            lblStudentId.TabIndex = 0;
            lblStudentId.Text = "StudentId";
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(265, 90);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(141, 23);
            txtStudentId.TabIndex = 1;
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStudentName.Location = new Point(149, 152);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(85, 15);
            lblStudentName.TabIndex = 2;
            lblStudentName.Text = "StudentName";
            // 
            // lblGPA
            // 
            lblGPA.AutoSize = true;
            lblGPA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGPA.Location = new Point(149, 203);
            lblGPA.Name = "lblGPA";
            lblGPA.Size = new Size(30, 15);
            lblGPA.TabIndex = 3;
            lblGPA.Text = "GPA";
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(265, 144);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(141, 23);
            txtStudentName.TabIndex = 4;
            // 
            // txtGPA
            // 
            txtGPA.Location = new Point(265, 199);
            txtGPA.Name = "txtGPA";
            txtGPA.Size = new Size(141, 23);
            txtGPA.TabIndex = 5;
            // 
            // btnAddStudent
            // 
            btnAddStudent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddStudent.Location = new Point(529, 90);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(91, 23);
            btnAddStudent.TabIndex = 6;
            btnAddStudent.Text = "Add";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // btnDeleteStudent
            // 
            btnDeleteStudent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteStudent.Location = new Point(529, 144);
            btnDeleteStudent.Name = "btnDeleteStudent";
            btnDeleteStudent.Size = new Size(91, 23);
            btnDeleteStudent.TabIndex = 7;
            btnDeleteStudent.Text = "Delete Student";
            btnDeleteStudent.UseVisualStyleBackColor = true;
            btnDeleteStudent.Click += btnDeleteStudent_Click;
            // 
            // btnSaveHighGPA
            // 
            btnSaveHighGPA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveHighGPA.Location = new Point(529, 199);
            btnSaveHighGPA.Name = "btnSaveHighGPA";
            btnSaveHighGPA.Size = new Size(91, 23);
            btnSaveHighGPA.TabIndex = 8;
            btnSaveHighGPA.Text = "Save";
            btnSaveHighGPA.UseVisualStyleBackColor = true;
            btnSaveHighGPA.Click += btnSaveHighGPA_Click;
            // 
            // lstStudents
            // 
            lstStudents.FormattingEnabled = true;
            lstStudents.Location = new Point(149, 266);
            lstStudents.Name = "lstStudents";
            lstStudents.Size = new Size(471, 94);
            lstStudents.TabIndex = 9;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstStudents);
            Controls.Add(btnSaveHighGPA);
            Controls.Add(btnDeleteStudent);
            Controls.Add(btnAddStudent);
            Controls.Add(txtGPA);
            Controls.Add(txtStudentName);
            Controls.Add(lblGPA);
            Controls.Add(lblStudentName);
            Controls.Add(txtStudentId);
            Controls.Add(lblStudentId);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentId;
        private TextBox txtStudentId;
        private Label lblStudentName;
        private Label lblGPA;
        private TextBox txtStudentName;
        private TextBox txtGPA;
        private Button btnAddStudent;
        private Button btnDeleteStudent;
        private Button btnSaveHighGPA;
        private ListBox lstStudents;
    }
}