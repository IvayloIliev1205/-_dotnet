using System;

namespace StudentGradeSystem.ValueTypes
{
    public struct GradeStruct
    {
        public double Value { get; set; }
        public DateTime Date { get; set; }
        public string CourseName { get; set; }

        public GradeStruct(double value, DateTime date, string courseName)
        {
            Value = value;
            Date = date;
            CourseName = courseName;
        }

        public override string ToString()
        {
            return $"{CourseName} - {Value} - {Date.ToShortDateString()}";
        }
    }
}