using Microsoft.EntityFrameworkCore;
using StudentGradeBookMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeBookMS.Data
{
    internal class Context :DbContext
    {
        public Context() { }

        public Context(DbContextOptions options) :base(options) { }

        public DbSet<User> User { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<Enrollment> Enrollment { get; set; }
        public DbSet<Grade> Grade { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=COM184-LAB3\\SQLEXPRESS;Initial Catalog=studentGradeBook_MSDB;Integrated Security=True;Trust Server Certificate=True"); 
        } 
    }
}
