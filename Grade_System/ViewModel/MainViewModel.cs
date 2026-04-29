using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using StudentGradeSystem.Commands;
using StudentGradeSystem.Data;
using StudentGradeSystem.Models;

namespace StudentGradeSystem.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private AppDbContext _context;
        private Student _selectedStudent;
        private string _newStudentName;
        private string _newStudentFacultyNumber;
        private string _newCourseName;
        private int _newCourseCredits;
        private double _newGradeValue;
        private double _averageGrade;
        private Grade _selectedGrade;
        private string _errorMessage;

        public ObservableCollection<Student> Students { get; set; }
        public ObservableCollection<Grade> SelectedStudentGrades { get; set; }

        public Student SelectedStudent
        {
            get { return _selectedStudent; }
            set
            {
                _selectedStudent = value;
                OnPropertyChanged();
                LoadGrades();
                CalculateAverage();
            }
        }

        public string NewStudentName
        {
            get { return _newStudentName; }
            set { _newStudentName = value; OnPropertyChanged(); }
        }

        public string NewStudentFacultyNumber
        {
            get { return _newStudentFacultyNumber; }
            set { _newStudentFacultyNumber = value; OnPropertyChanged(); }
        }

        public string NewCourseName
        {
            get { return _newCourseName; }
            set { _newCourseName = value; OnPropertyChanged(); }
        }

        public int NewCourseCredits
        {
            get { return _newCourseCredits; }
            set { _newCourseCredits = value; OnPropertyChanged(); }
        }

        public double NewGradeValue
        {
            get { return _newGradeValue; }
            set { _newGradeValue = value; OnPropertyChanged(); }
        }

        public double AverageGrade
        {
            get { return _averageGrade; }
            set { _averageGrade = value; OnPropertyChanged(); }
        }

        public Grade SelectedGrade
        {
            get { return _selectedGrade; }
            set { _selectedGrade = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get { return _errorMessage; }
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand AddStudentCommand { get; set; }
        public ICommand AddGradeCommand { get; set; }
        public ICommand DeleteStudentCommand { get; set; }

        public ICommand DeleteGradeCommand { get; set; }

        public MainViewModel()
        {
            _context = new AppDbContext();
            _context.Database.EnsureCreated();

            Students = new ObservableCollection<Student>();
            SelectedStudentGrades = new ObservableCollection<Grade>();

            AddStudentCommand = new RelayCommand(AddStudent);
            AddGradeCommand = new RelayCommand(AddGrade);
            DeleteStudentCommand = new RelayCommand(DeleteStudent);
            DeleteGradeCommand = new RelayCommand(DeleteGrade);

            LoadStudents();
        }

        private void LoadStudents()
        {
            Students.Clear();
            var students = _context.Students.ToList();
            foreach (var student in students)
            {
                Students.Add(student);
            }
        }

        private void LoadGrades()
        {
            SelectedStudentGrades.Clear();
            if (_selectedStudent == null) return;

            var grades = _context.Grades
                .Where(g => g.StudentId == _selectedStudent.Id)
                .ToList();

            foreach (var grade in grades)
            {
                grade.Course = _context.Courses.FirstOrDefault(c => c.Id == grade.CourseId);
                SelectedStudentGrades.Add(grade);
            }
        }

        private void CalculateAverage()
        {
            if (SelectedStudentGrades == null || !SelectedStudentGrades.Any())
            {
                AverageGrade = 0;
                return;
            }
            AverageGrade = Math.Round(SelectedStudentGrades.Average(g => g.Value), 2);
        }

        private void AddStudent()
        {
            if (string.IsNullOrWhiteSpace(NewStudentName))
            {
                ErrorMessage = "Името не може да е празно.";
                return;
            }

            if (!NewStudentName.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                ErrorMessage = "Името може да съдържа само букви.";
                return;
            }

            if (string.IsNullOrWhiteSpace(NewStudentFacultyNumber))
            {
                ErrorMessage = "Факултетният номер не може да е празен.";
                return;
            }

            if (!NewStudentFacultyNumber.All(char.IsDigit))
            {
                ErrorMessage = "Факултетният номер може да съдържа само цифри.";
                return;
            }

            if (_context.Students.Any(s => s.FacultyNumber == NewStudentFacultyNumber))
            {
                ErrorMessage = "Студент с този факултетен номер вече съществува.";
                return;
            }

            ErrorMessage = string.Empty;

            var student = new Student
            {
                Name = NewStudentName,
                FacultyNumber = NewStudentFacultyNumber
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            NewStudentName = string.Empty;
            NewStudentFacultyNumber = string.Empty;

            LoadStudents();
        }

        private void AddGrade()
        {
            if (_selectedStudent == null)
            {
                ErrorMessage = "Моля изберете студент.";
                return;
            }

            if (string.IsNullOrWhiteSpace(NewCourseName))
            {
                ErrorMessage = "Името на дисциплината не може да е празно.";
                return;
            }

            if (!NewCourseName.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                ErrorMessage = "Името на дисциплината може да съдържа само букви.";
                return;
            }

            if (NewCourseCredits <= 0)
            {
                ErrorMessage = "Кредитите трябва да са положително число.";
                return;
            }

            if (NewGradeValue < 2 || NewGradeValue > 6)
            {
                ErrorMessage = "Оценката трябва да е между 2 и 6.";
                return;
            }

            ErrorMessage = string.Empty;

            var course = _context.Courses.FirstOrDefault(c => c.Name == NewCourseName);
            if (course == null)
            {
                course = new Course
                {
                    Name = NewCourseName,
                    Credits = NewCourseCredits
                };
                _context.Courses.Add(course);
                _context.SaveChanges();
            }

            var grade = new Grade
            {
                Value = NewGradeValue,
                Date = DateTime.Now,
                StudentId = _selectedStudent.Id,
                CourseId = course.Id
            };

            _context.Grades.Add(grade);
            _context.SaveChanges();

            NewCourseName = string.Empty;
            NewGradeValue = 0;
            NewCourseCredits = 0;

            LoadGrades();
            CalculateAverage();
        }

        private void DeleteStudent()
        {
            if (_selectedStudent == null) return;

            var grades = _context.Grades.Where(g => g.StudentId == _selectedStudent.Id).ToList();
            _context.Grades.RemoveRange(grades);

            _context.Students.Remove(_selectedStudent);
            _context.SaveChanges();

            LoadStudents();
            SelectedStudentGrades.Clear();
            AverageGrade = 0;
        }

        private void DeleteGrade()
        {
            if (_selectedGrade == null) return;

            _context.Grades.Remove(_selectedGrade);
            _context.SaveChanges();

            LoadGrades();
            CalculateAverage();
        }
    }
}