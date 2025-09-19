using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4._2.Classes
{
    internal class StudentsContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=StudentsDB.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentID = 1, StudentName = "John Doe", GPA = 3.5 },
                new Student { StudentID = 2, StudentName = "Jane Smith", GPA = 3.8 }
            );
            base.OnModelCreating(modelBuilder);
        }
    }
}
