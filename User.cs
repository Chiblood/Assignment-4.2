using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4._2
{
    internal class User
    {
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public User(string password)
        {
            Password = password;
        }
    }
    internal class  Teacher
    {
        public int TeacherId { get; set; }
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Teacher";
        public Teacher(int id, string password)
        {
            TeacherId = id;
            Password = password;
        }
    }
    internal class  Student
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public double GPA { get; set; }
        public Student(int id, string studentName, double gpa)
        {
            StudentID = id;
            StudentName = studentName;
            GPA = gpa;
        }
    }
}
