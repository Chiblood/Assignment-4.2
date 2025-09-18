/* Assignment 4.2

Design a mini learning management for Teacher Role. 

Allow the Teacher to login. If the User id is “Teacher” and password “Admin” allow the user to get into the system and open another form. 

Allow teacher to add student with following fields:
Student Id
Student name
GPA

Use any suitable generic list to save students in it.
Save the details of the student with highest GPA in a text file.
Allow teacher to delete the student.

* Write class for Student and include necessary properties in them.
**If you want more properties in Student add them as needed.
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