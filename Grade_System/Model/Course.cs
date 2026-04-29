using System.Collections.Generic;

namespace StudentGradeSystem.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Credits { get; set; }
        public List<Grade> Grades { get; set; } = new List<Grade>();
    }
}