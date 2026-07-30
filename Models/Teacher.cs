using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_4._2_learning_management.Models
{
    public class Teacher
    {
        public string UserId { get; set; } = "Teacher";
        public string Password { get; set; } = "Admin";

        public bool Validate(string userId, string password)
        {
            return userId == UserId && password == Password;
        }
    }
}
