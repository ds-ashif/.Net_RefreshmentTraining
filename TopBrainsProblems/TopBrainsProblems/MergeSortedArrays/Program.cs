using System;


// ==================================================
// MAIN PROGRAM CLASS
// ==================================================
public class Program
{
    // --------------------------------------------------
    // MergeSortedArrays()
    // --------------------------------------------------
    // Merges two already-sorted arrays into one sorted array.
    //
    // T is a generic type, so this method can work with
    // int, double, string, etc.
    //
    // IComparable<T> allows us to compare two values of T.
    public static T[] MergeSortedArrays<T>(T[] a,T[] b) where T : IComparable<T>

    {
        // Create an array large enough to contain
        // all elements from both arrays.
        T[] merged =
            new T[a.Length + b.Length];


        // i = index for array a
        // j = index for array b
        // k = index for merged array
        int i = 0;
        int j = 0;
        int k = 0;


        // --------------------------------------------------
        // STEP 1: Compare elements from both arrays
        // --------------------------------------------------
        // Continue until we reach the end of either array.
        while (i < a.Length && j < b.Length)
        {
            // Compare current elements of both arrays.
            //
            // CompareTo() returns:
            // Negative -> a[i] is smaller
            // Zero     -> both are equal
            // Positive -> a[i] is greater
            if (a[i].CompareTo(b[j]) <= 0)
            {
                // a[i] is smaller or equal,
                // so add it to merged array.
                merged[k++] = a[i++];
            }
            else
            {
                // b[j] is smaller,
                // so add it to merged array.
                merged[k++] = b[j++];
            }
        }


        // --------------------------------------------------
        // STEP 2: Add remaining elements from array a
        // --------------------------------------------------
        // If array b has finished first, there may still
        // be elements remaining in array a.
        while (i < a.Length)
        {
            merged[k++] = a[i++];
        }


        // --------------------------------------------------
        // STEP 3: Add remaining elements from array b
        // --------------------------------------------------
        // If array a has finished first, there may still
        // be elements remaining in array b.
        while (j < b.Length)
        {
            merged[k++] = b[j++];
        }


        // Return the final merged sorted array.
        return merged;
    }


    // --------------------------------------------------
    // MAIN METHOD
    // --------------------------------------------------
    public static void Main(string[] args)
    {
        // First sorted array
        int[] a = { 1,3,5,7};
       


        // Second sorted array
        int[] b = { 2,4,6,8};
       


        // Call the generic MergeSortedArrays() method.
        //
        // Since a and b are int arrays, T becomes int.
        int[] result =
            MergeSortedArrays(a, b);


        // --------------------------------------------------
        // DISPLAY RESULT
        // --------------------------------------------------
        Console.WriteLine("Merged Sorted Array:");

        foreach (int num in result)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine();
    }
}