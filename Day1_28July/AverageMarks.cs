using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_28July
{
    public class AverageMarks
    {
        public static void Run()
        {
            double mark1, mark2, mark3, mark4, mark5;

            // Subject 1
            Console.Write("Enter Subject 1 Marks: ");
            while (!double.TryParse(Console.ReadLine(), out mark1) || mark1 < 0 || mark1 > 100)
            {
                Console.WriteLine("Invalid Marks! Enter marks between 0 and 100.");
                Console.Write("Enter Subject 1 Marks: ");
            }

            // Subject 2
            Console.Write("Enter Subject 2 Marks: ");
            while (!double.TryParse(Console.ReadLine(), out mark2) || mark2 < 0 || mark2 > 100)
            {
                Console.WriteLine("Invalid Marks! Enter marks between 0 and 100.");
                Console.Write("Enter Subject 2 Marks: ");
            }

            // Subject 3
            Console.Write("Enter Subject 3 Marks: ");
            while (!double.TryParse(Console.ReadLine(), out mark3) || mark3 < 0 || mark3 > 100)
            {
                Console.WriteLine("Invalid Marks! Enter marks between 0 and 100.");
                Console.Write("Enter Subject 3 Marks: ");
            }

            // Subject 4
            Console.Write("Enter Subject 4 Marks: ");
            while (!double.TryParse(Console.ReadLine(), out mark4) || mark4 < 0 || mark4 > 100)
            {
                Console.WriteLine("Invalid Marks! Enter marks between 0 and 100.");
                Console.Write("Enter Subject 4 Marks: ");
            }

            // Subject 5
            Console.Write("Enter Subject 5 Marks: ");
            while (!double.TryParse(Console.ReadLine(), out mark5) || mark5 < 0 || mark5 > 100)
            {
                Console.WriteLine("Invalid Marks! Enter marks between 0 and 100.");
                Console.Write("Enter Subject 5 Marks: ");
            }

            // Calculations
            double total = mark1 + mark2 + mark3 + mark4 + mark5;
            double average = total / 5;
            double percentage = (total / 500) * 100;

            // Round to 2 decimal places
            average = Math.Round(average, 2);
            percentage = Math.Round(percentage, 2);

            // Display Result
            Console.WriteLine();
            Console.WriteLine("===== STUDENT RESULT =====");
            Console.WriteLine($"Total Marks : {total}");
            Console.WriteLine($"Average     : {average}");
            Console.WriteLine($"Percentage  : {percentage}%");
        }
    }
}
