namespace Assignment_4._2.Classes
{

    internal class Student : User
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public double GPA { get; set; }
        public Student() : base(string.Empty)
        {
            Password = string.Empty;
            Role = "Student";
        }
        public Student(int id, string studentName, double gpa) : base(string.Empty)
        {
            StudentID = id;
            StudentName = studentName;
            GPA = gpa;
            Password = string.Empty;
            Role = "Student";
        }
    }
}