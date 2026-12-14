using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentGradeCalculator
{
    internal class Program
    {
        private static void Main()
        {
            Console.WriteLine("==================================");
            Console.WriteLine("       STUDENT GRADE CALCULATOR");
            Console.WriteLine("==================================");

            Console.Write("Enter student name: ");
            string name = Console.ReadLine()?.Trim() ?? "";

            while (string.IsNullOrWhiteSpace(name))
            {
                Console.Write("Name cannot be empty. Enter student name: ");
                name = Console.ReadLine()?.Trim() ?? "";
            }

            string[] subjects = { "Mathematics", "Physics", "Chemistry", "English", "Computer Science" };
            var marks = new List<double>();

            foreach (string subject in subjects)
            {
                marks.Add(ReadMark(subject));
            }

            double total = marks.Sum();
            double average = total / subjects.Length;
            string grade = GetGrade(average);

            Console.WriteLine("\n------------- RESULT -------------");
            Console.WriteLine($"Student Name : {name}");
            for (int i = 0; i < subjects.Length; i++)
            {
                Console.WriteLine($"{subjects[i],-20}: {marks[i]:F2}");
            }

            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Total Marks  : {total:F2} / {subjects.Length * 100}");
            Console.WriteLine($"Average      : {average:F2}%");
            Console.WriteLine($"Grade        : {grade}");
            Console.WriteLine($"Result       : {(marks.Any(mark => mark < 35) ? "Needs Improvement" : "Pass")}");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Thank you for using the calculator!");
        }

        private static double ReadMark(string subject)
        {
            while (true)
            {
                Console.Write($"Enter marks for {subject} (0-100): ");
                string input = Console.ReadLine() ?? "";

                if (double.TryParse(input, out double mark) && mark >= 0 && mark <= 100)
                {
                    return mark;
                }

                Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
            }
        }

        private static string GetGrade(double average)
        {
            if (average >= 90) return "A+";
            if (average >= 80) return "A";
            if (average >= 70) return "B";
            if (average >= 60) return "C";
            if (average >= 50) return "D";
            if (average >= 35) return "E";
            return "F";
        }
    }
}