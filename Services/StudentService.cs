using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using Assignments_4._2_learning_management.Models;

namespace Assignments_4._2_learning_management.Services
{
    public class StudentService
    {
        private readonly List<Student> _students = new List<Student>();

        public IReadOnlyList<Student> Students => _students;

        public void AddStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));
            _students.Add(student);
        }

        public void DeleteStudent(Student student)
        {
            if (student == null) return;
            _students.Remove(student);
        }

        public Student GetHighestGpaStudent()
        {
            if (_students.Count == 0) return null;
            return _students.OrderByDescending(s => s.GPA).FirstOrDefault();
        }

        public void SaveHighestGpaToFile(string filePath)
        {
            var topStudent = GetHighestGpaStudent();
            if (topStudent == null) return;

            var content = $"StudentId: {topStudent.StudentId}\n" +
                          $"Name: {topStudent.Name}\n" +
                          $"GPA: {topStudent.GPA:F2}";

            File.WriteAllText(filePath, content);
        }
    }
}
