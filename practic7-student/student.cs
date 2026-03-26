using System;
using System.Collections.Generic;
using System.Linq;
namespace Praktika_Students
{
    class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public List<int> Grades { get; set; }

        public Student(string name, string group, List<int> grades)
        {
            Name = name;
            Group = group;
            Grades = grades;
        }

        public double AverageGrade()
        {
            return Grades.Average();
        }

        public void PrintInfo()
        {
            string[] parts = Name.Split(' ');
            string surname = parts[1].ToUpper();

            Console.WriteLine($"Имя: {parts[0]}");
            Console.WriteLine($"Фамилия: {surname}");
            Console.WriteLine($"Группа: {Group}");
            Console.WriteLine($"Средний балл: {AverageGrade()}");
            Console.WriteLine($"Длина имени: {Name.Length}");
            Console.WriteLine();
        }
    }
}