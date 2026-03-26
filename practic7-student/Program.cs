using System;
using System.Collections.Generic;

namespace Praktika_Students
{
    class Program
    {
        static void Main()
        {
            List<Student> students = new List<Student>();

            students.Add(new Student("Лера Морда", "ИС-23", new List<int> { 5, 4, 5 }));
            students.Add(new Student("Вика Пикми", "ИС-23", new List<int> { 4, 3, 5 }));

            foreach (var student in students)
            {
                student.PrintInfo();
            }

            Console.ReadKey();
        }
    }
}