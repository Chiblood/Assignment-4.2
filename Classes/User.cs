using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4._2.Classes
{
    internal class User(string password)
    {
        public string Password { get; set; } = password;
        public string Role { get; set; } = "User";
    }
    internal class Teacher : User
    {
        public int TeacherId { get; set; }
        public Teacher(int id, string password) : base(password)
        {
            TeacherId = id;
            Password = password;
            Role = "Teacher";
        }
    }
}