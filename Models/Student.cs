using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_4._2_learning_management.Models
{
    public class Student
    {
        public string StudentId { get; set; }
        public string Name { get; set; }
        public double GPA { get; set; }

        public override string ToString()
        {
            return $"{StudentId} - {Name} (GPA: {GPA:F2})";
        }
    }
}
