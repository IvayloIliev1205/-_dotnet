using System.Collections.Generic;

namespace StudentGradeSystem.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string FacultyNumber { get; set; }
        public List<Grade> Grades { get; set; } = new List<Grade>();
    }
}