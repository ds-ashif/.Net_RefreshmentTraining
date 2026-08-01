using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_28July
{
    public class BMICalculator
    {
        public static void Run()
        {
            double weight, height;

            Console.Write("Enter Weight (in kg): ");
            while(!double.TryParse(Console.ReadLine(), out weight) || weight <= 0)
            {
                Console.WriteLine("Enter valid weight...ie. greater than 0");
                Console.Write("Enter Weight (in kg): ");
            }

            Console.Write("Enter Height (in metres): ");
            while(!double.TryParse(Console.ReadLine(),out height) || height <= 0)
            {
                Console.WriteLine("Enter valid height...ie. gretaer than 0");
                Console.Write("Enter Height (in metres): ");
            }

            double bmi = weight / (height * height);
            bmi = Math.Round(bmi,2);

            string category = String.Empty;

            if (bmi < 18.5)
            {
                category = "Underweight";
            }
            else if (bmi < 25)
            {
                category = "Normal Weight";
            }
            else if (bmi < 30)
            {
                category = "Overweight";
            }
            else
            {
                category = "Obese";
            }

            Console.WriteLine();
            Console.WriteLine("===== BMI RESULT =====");
            Console.WriteLine($"Weight   : {weight} kg");
            Console.WriteLine($"Height   : {height} m");
            Console.WriteLine($"BMI      : {bmi:F2}");
            Console.WriteLine($"Category : {category}");
        }
    }
}
