/* Assignment 4.2

Design a mini learning management for Teacher Role. 

Allow the Teacher to login. If the User id is “Teacher” and password “Admin” allow the user to get into the system and open another form. 
Write class for Student and include necessary properties in them.
Use any suitable generic collection to create a mock of student data.


Allow teacher to add student with following fields:
Student Id
Student name
GPA

Allow teacher to delete the student.

//Save the details of the student with highest GPA in a text file.
*/

namespace Assignment_4._2
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Login());
        }
    }
}