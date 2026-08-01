using System;
using System.Collections.Generic;

namespace MultiplicationTable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            int n;

            Console.Write("Which number's multiplication table do you want to see? ");

            while (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.Write("Invalid input. Please enter a valid integer: ");
            }

            Console.Write("Enter nth number for multiplication table: ");

            while (!int.TryParse(Console.ReadLine(), out n))
            {
                Console.Write("Invalid input. Please enter a valid integer: ");
            }

            List<int> multiplication = new List<int>();

            for (int i = 1; i <= n; i++)
            {
                multiplication.Add(num * i);
            }

            Console.WriteLine("\nMultiplication Table:");

            foreach (int value in multiplication)
            {
                Console.Write(value + " ");
            }
        }
    }
}


