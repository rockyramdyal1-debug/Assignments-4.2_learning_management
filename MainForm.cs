using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

using Assignments_4._2_learning_management.Models;
using Assignments_4._2_learning_management.Services;
using Assignments_4._2_learning_management.Data;

namespace Assignments_4._2_learning_management
{
    public partial class MainForm : Form
    {
        private readonly StudentService _studentService = new StudentService();
        public MainForm()
        {
            InitializeComponent();
            foreach (var student in MockData.GetMockStudents())
            {
                _studentService.AddStudent(student);
            }
            RefreshStudentList();
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            string id = txtStudentId.Text.Trim();
            string name = txtStudentName.Text.Trim();
            string gpaText = txtGPA.Text.Trim();

            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(gpaText))
            {
                MessageBox.Show("Please fill all fields.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(gpaText, NumberStyles.Float, CultureInfo.InvariantCulture, out double gpa))
            {
                MessageBox.Show("Invalid GPA value.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var student = new Student
            {
                StudentId = id,
                Name = name,
                GPA = gpa
            };

            _studentService.AddStudent(student);
            RefreshStudentList();
            ClearInputFields();
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            var selected = lstStudents.SelectedItem as Student;
            if(selected == null)
            {
                MessageBox.Show("Please select a student to delete.", "Delete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _studentService.DeleteStudent(selected);
            RefreshStudentList();
        }

        private void btnSaveHighGPA_Click(object sender, EventArgs e)
        {
            if (_studentService.Students.Count == 0)
            {
                MessageBox.Show("No students available.", "Save",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string filePath = "highest_gpa_student.txt";
            _studentService.SaveHighestGpaToFile(filePath);

            MessageBox.Show($"Highest GPA student saved to {filePath}.", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void RefreshStudentList()
        {
            lstStudents.DataSource = null;
            lstStudents.DataSource = new BindingSource(_studentService.Students, null);
        }
        private void ClearInputFields()
        {
            txtStudentId.Clear();
            txtStudentName.Clear();
            txtGPA.Clear();
            txtStudentId.Focus();
        }
    }
}
