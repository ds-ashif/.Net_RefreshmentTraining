using System;

public class Program
{
    // --------------------------------------------------
    // Method to check whether a character is a vowel
    // --------------------------------------------------
    static bool IsVowel(char ch)
    {
        // Convert the character to lowercase
        ch = char.ToLower(ch);

        // Check whether the character is a, e, i, o, or u
        return ch == 'a' ||
               ch == 'e' ||
               ch == 'i' ||
               ch == 'o' ||
               ch == 'u';
    }


    // --------------------------------------------------
    // Main method
    // --------------------------------------------------
    static void Main(string[] args)
    {
        // Read two words from the user
        string word1 = Console.ReadLine();
        string word2 = Console.ReadLine();


        // --------------------------------------------------
        // TASK 1: Remove common consonants
        // --------------------------------------------------
        //
        // We go through every character in word1.
        //
        // If the character:
        // 1. Is NOT a vowel
        // 2. Exists in word2
        //
        // then we remove it.
        //
        // Vowels are not removed even if they exist in word2.

        string temp = "";

        foreach (char ch in word1)
        {
            // Check whether the character is a consonant
            // and whether it exists in word2.
            if (!IsVowel(ch) &&
                word2.ToLower().Contains(char.ToLower(ch)))
            {
                // Skip this character
                continue;
            }

            // Keep the character
            temp += ch;
        }


        // --------------------------------------------------
        // TASK 2: Remove consecutive duplicate characters
        // --------------------------------------------------
        //
        // Example:
        //
        // "aaabbcdd"
        //
        // becomes:
        //
        // "abcd"
        //
        // Only consecutive duplicates are removed.

        string result = "";

        foreach (char ch in temp)
        {
            // If result is empty OR the current character
            // is different from the previous character,
            // add it to result.
            if (result.Length == 0 ||
                result[result.Length - 1] != ch)
            {
                result += ch;
            }
        }


        // --------------------------------------------------
        // Display the final result
        // --------------------------------------------------
        Console.WriteLine(result);
    }
}