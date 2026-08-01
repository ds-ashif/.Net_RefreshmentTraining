namespace Swap
{
    internal class Program
    {
        //swap by reference
        static void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        //swap by out keyword
        static void SwapOut(int x, int y, out int a, out int b)
        {
            a = y;
            b = x;
        }
        static void Main(string[] args)
        {
          
            //ref example
            int x = 10;
            int y = 20;


            Console.WriteLine($"Before: x = {x}, y = {y}");

            Swap(ref x, ref y);
            

            Console.WriteLine($"After : x = {x}, y = {y}");

            //out example

            int a;
            int b;

            int m = 30;
            int n = 40;

            Console.WriteLine($"Before out Swap : m = {m}, n = {n}");

            SwapOut(m, n, out a, out b);

            Console.WriteLine($"After out Swap  : a = {a}, b = {b}");

        }
    }
}
