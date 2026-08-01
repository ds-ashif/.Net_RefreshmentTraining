using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_28July
{
    public class Volume
    {
        public static void Run()
        {
            double length;
            double width;
            double height;

            // Length
            Console.Write("Enter Length: ");

            while (!double.TryParse(Console.ReadLine(), out length) || length <= 0)
            {
                Console.WriteLine("Invalid Length! Please enter a positive number.");
                Console.Write("Enter Length: ");
            }

            // Width
            Console.Write("Enter Width: ");

            while (!double.TryParse(Console.ReadLine(), out width) || width <= 0)
            {
                Console.WriteLine("Invalid Width! Please enter a positive number.");
                Console.Write("Enter Width: ");
            }

            // Height
            Console.Write("Enter Height: ");

            while (!double.TryParse(Console.ReadLine(), out height) || height <= 0)
            {
                Console.WriteLine("Invalid Height! Please enter a positive number.");
                Console.Write("Enter Height: ");
            }

            // Calculate Volume
            double volume = length * width * height;

            // Round to 2 decimal places
            volume = Math.Round(volume, 2);

            // Display Result
            Console.WriteLine();
            Console.WriteLine("===== PACKAGE DETAILS =====");
            Console.WriteLine($"Length : {length}");
            Console.WriteLine($"Width  : {width}");
            Console.WriteLine($"Height : {height}");
            Console.WriteLine($"Volume : {volume}");
        }
    }
}
