using System;

public class Program
{
    public string CleanseAndInvert(string input)
    {
        if (string.IsNullOrEmpty(input) || input.Length < 6)
            return "Invalid Input";

        foreach (char ch in input)
        {
            if (!char.IsLetter(ch))
                return "Invalid Input";
        }

        input = input.ToLowerInvariant();

        string filtered = "";

        foreach (char ch in input)
        {
            if (ch % 2 != 0)
            {
                filtered += ch;
            }
        }

        char[] chars = filtered.ToCharArray();
        Array.Reverse(chars);

        for (int i = 0; i < chars.Length; i++)
        {
            if (i % 2 == 0)
            {
                chars[i] = char.ToUpperInvariant(chars[i]);
            }
        }

        return new string(chars);
    }

    static void Main(string[] args)
    {
        Console.Write("Enter the input string: ");
        string input = Console.ReadLine();

        Program obj = new Program();
        string result = obj.CleanseAndInvert(input);

        if (result == "Invalid Input")
        {
            Console.WriteLine("Invalid Input");
        }
        else
        {
            Console.WriteLine("The generated key is - " + result);
        }
    }
}