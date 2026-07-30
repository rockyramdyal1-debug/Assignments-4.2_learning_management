using System;
using System.Collections.Generic;
using System.Text;

using Assignments_4._2_learning_management.Models;

namespace Assignments_4._2_learning_management.Data
{
    public static class MockData
    {
        public static List<Student> GetMockStudents()
        {
            return new List<Student>
        {
            new Student
            {
                StudentId = "S001",
                Name = "Alice Johnson",
                GPA = 3.8
            },
            new Student
            {
                StudentId = "S002",
                Name = "Brian Smith",
                GPA = 3.2
            },
            new Student
            {
                StudentId = "S003",
                Name = "Carla Martinez",
                GPA = 3.9
            },
            new Student
            {
                StudentId = "S004",
                Name = "David Lee",
                GPA = 2.7
            }
        };
        }
    }
}
