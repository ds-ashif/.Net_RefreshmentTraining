using System;

public class Program
{
    // --------------------------------------------------
    // Method to calculate the sum of digits of a number
    // --------------------------------------------------
    static int SumOfDigits(int num)
    {
        int sum = 0;

        // Continue until all digits have been processed
        while (num > 0)
        {
            // Get the last digit and add it to sum
            sum += num % 10;

            // Remove the last digit
            num /= 10;
        }

        return sum;
    }

    // --------------------------------------------------
    // Method to check whether a number is prime
    // --------------------------------------------------
    static bool IsPrime(int num)
    {
        // Numbers less than 2 are not prime
        if (num < 2)
            return false;

        // Check divisibility from 2 up to square root of num
        for (int i = 2; i * i <= num; i++)
        {
            // If num is divisible by i, it is not prime
            if (num % i == 0)
                return false;
        }

        // No divisor was found, so the number is prime
        return true;
    }

    // --------------------------------------------------
    // Main method
    // --------------------------------------------------
    static void Main(string[] args)
    {
        // Read two numbers from the user
        // Example input: 1 100
        string[] input = Console.ReadLine().Split();

        // Convert input strings to integers
        int m = int.Parse(input[0]);
        int n = int.Parse(input[1]);

        // Stores the number of valid numbers found
        int count = 0;

        // Check every number from m to n
        for (int x = m; x <= n; x++)
        {
            // We only consider non-prime numbers
            if (!IsPrime(x))
            {
                // Find the sum of digits of x
                int s = SumOfDigits(x);

                // Find the sum of digits of x squared
                int squareSum = SumOfDigits(x * x);

                // Check the required condition:
                // sum of digits of x² == (sum of digits of x)²
                if (squareSum == s * s)
                {
                    count++;
                }
            }
        }

        // Display the final count
        Console.WriteLine(count);
    }
}