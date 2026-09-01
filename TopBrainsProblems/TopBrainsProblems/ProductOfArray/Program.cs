using System;

public class Program
{
    public static int[] ProductExceptSelf(int[] nums)
    {
        int n = nums.Length;
        int[] answer = new int[n];

        answer[0] = 1;

        // Prefix products
        for (int i = 1; i < n; i++)
        {
            answer[i] = answer[i - 1] * nums[i - 1];
        }

        // Suffix products
        int suffix = 1;

        for (int i = n - 1; i >= 0; i--)
        {
            answer[i] *= suffix;
            suffix *= nums[i];
        }

        return answer;
    }

    static void Main(string[] args)
    {
        Console.Write("Enter numbers separated by spaces: ");

        string input = Console.ReadLine();

        string[] values = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int[] nums = new int[values.Length];

        for (int i = 0; i < values.Length; i++)
        {
            nums[i] = int.Parse(values[i]);
        }

        int[] result = ProductExceptSelf(nums);

        Console.WriteLine("Product except self:");

        for (int i = 0; i < result.Length; i++)
        {
            Console.Write(result[i]);

            if (i < result.Length - 1)
                Console.Write(" ");
        }

        Console.WriteLine();
    }
}