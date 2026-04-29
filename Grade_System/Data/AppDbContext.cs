using Microsoft.EntityFrameworkCore;
using StudentGradeSystem.Models;

namespace StudentGradeSystem.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=studentgrades.db");
        }
    }
}