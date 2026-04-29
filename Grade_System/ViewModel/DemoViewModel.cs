using StudentGradeSystem.Models;
using StudentGradeSystem.ValueTypes;
using System;
using System.Windows.Input;
using StudentGradeSystem.Commands;
using System.Diagnostics;

namespace StudentGradeSystem.ViewModels
{
    public class DemoViewModel : BaseViewModel
    {
        private string _demo1Result;
        private string _demo2Result;
        private string _demo3Result;
        private string _demo1Time;
        private string _demo2Time;
        private string _demo3Time;
        private double _inputValue;
        private string _inputCourseName;

        public string Demo1Result
        {
            get { return _demo1Result; }
            set { _demo1Result = value; OnPropertyChanged(); }
        }

        public string Demo2Result
        {
            get { return _demo2Result; }
            set { _demo2Result = value; OnPropertyChanged(); }
        }

        public string Demo3Result
        {
            get { return _demo3Result; }
            set { _demo3Result = value; OnPropertyChanged(); }
        }
        public string Demo1Time
        {
            get { return _demo1Time; }
            set { _demo1Time = value; OnPropertyChanged(); }
        }

        public string Demo2Time
        {
            get { return _demo2Time; }
            set { _demo2Time = value; OnPropertyChanged(); }
        }

        public string Demo3Time
        {
            get { return _demo3Time; }
            set { _demo3Time = value; OnPropertyChanged(); }
        }

        public double InputValue
        {
            get { return _inputValue; }
            set { _inputValue = value; OnPropertyChanged(); }
        }

        public string InputCourseName
        {
            get { return _inputCourseName; }
            set { _inputCourseName = value; OnPropertyChanged(); }
        }

        public ICommand RunDemoCommand { get; set; }

        public DemoViewModel()
        {
            RunDemoCommand = new RelayCommand(RunDemo);
        }

        private void RunDemo()
        {
            RunDemo1();
            RunDemo2();
            RunDemo3();
        }

        private void RunDemo1()
        {
            double value = InputValue == 0 ? 5.50 : InputValue;
            string course = string.IsNullOrWhiteSpace(InputCourseName) ? "Математика" : InputCourseName;

            Stopwatch sw = Stopwatch.StartNew();

            GradeStruct original = new GradeStruct(value, DateTime.Now, course);
            GradeStruct copy = original;
            copy.Value = 2.00;

            long structTime = sw.ElapsedTicks;
            sw.Restart();

            Grade originalRef = new Grade { Value = value, Date = DateTime.Now };
            Grade copyRef = originalRef;
            copyRef.Value = 2.00;

            long classTime = sw.ElapsedTicks;
            sw.Stop();

            Demo1Result =
                $"STRUCT:\n" +
                $"Оригинал: {original.Value}\n" +
                $"Копие след промяна: {copy.Value}\n\n" +
                $"CLASS:\n" +
                $"Оригинал: {originalRef.Value}\n" +
                $"Копие след промяна: {copyRef.Value}";

            Demo1Time = $"Struct: {structTime} ticks | Class: {classTime} ticks";
        }

        private void RunDemo2()
        {
            double value = InputValue == 0 ? 5.50 : InputValue;
            string course = string.IsNullOrWhiteSpace(InputCourseName) ? "Физика" : InputCourseName;

            Stopwatch sw = Stopwatch.StartNew();

            GradeStruct[] structArray = new GradeStruct[3];
            structArray[0] = new GradeStruct(value, DateTime.Now, course);
            structArray[1] = new GradeStruct(value - 1, DateTime.Now, course + " 2");
            structArray[2] = new GradeStruct(value - 2, DateTime.Now, course + " 3");

            GradeStruct taken = structArray[0];
            taken.Value = 2.00;

            long structTime = sw.ElapsedTicks;
            sw.Restart();

            Grade[] classArray = new Grade[3];
            classArray[0] = new Grade { Value = value };
            classArray[1] = new Grade { Value = value - 1 };
            classArray[2] = new Grade { Value = value - 2 };

            Grade takenRef = classArray[0];
            takenRef.Value = 2.00;

            long classTime = sw.ElapsedTicks;
            sw.Stop();

            Demo2Result =
                $"STRUCT масив:\n" +
                $"Елемент[0] след промяна на копието: {structArray[0].Value}\n\n" +
                $"CLASS масив:\n" +
                $"Елемент[0] след промяна на копието: {classArray[0].Value}";

            Demo2Time = $"Struct: {structTime} ticks | Class: {classTime} ticks";
        }

        private void RunDemo3()
        {
            double value = InputValue == 0 ? 5.50 : InputValue;
            string course = string.IsNullOrWhiteSpace(InputCourseName) ? "Биология" : InputCourseName;

            Stopwatch sw = Stopwatch.StartNew();

            GradeStruct gradeStruct = new GradeStruct(value, DateTime.Now, course);
            object boxed = gradeStruct;
            GradeStruct unboxed = (GradeStruct)boxed;
            unboxed.Value = 2.00;

            long structTime = sw.ElapsedTicks;
            sw.Restart();

            Grade gradeClass = new Grade { Value = value, Date = DateTime.Now };
            object boxedClass = gradeClass;
            Grade unboxedClass = (Grade)boxedClass;
            unboxedClass.Value = 2.00;

            long classTime = sw.ElapsedTicks;
            sw.Stop();

            Demo3Result =
                $"BOXING STRUCT:\n" +
                $"Оригинален struct: {gradeStruct.Value}\n" +
                $"След unboxing и промяна: {unboxed.Value}\n" +
                $"Boxed обектът: {((GradeStruct)boxed).Value}\n\n" +
                $"BOXING CLASS:\n" +
                $"Оригинален class: {gradeClass.Value}\n" +
                $"След cast и промяна: {unboxedClass.Value}";

            Demo3Time = $"Struct: {structTime} ticks | Class: {classTime} ticks";
        }
    }
}