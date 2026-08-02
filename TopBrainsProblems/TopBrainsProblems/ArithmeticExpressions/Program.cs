using System;

namespace ArithmeticExpressions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter expression string");
            string input = Console.ReadLine();

            string[] parts = input.Split(" ");
            if (parts.Length != 3)
            {
                Console.WriteLine("Error:InvalidExpression");
                return;
            }

            int num1;
            int num2;

            if(!(int.TryParse(parts[0], out num1))){
                Console.WriteLine("Error:InvalidNumber");
                return;
            }
            if(!(int.TryParse(parts[2], out num2))){
                Console.WriteLine("Error:InvalidNumber");
                return;
            }

            string op = parts[1];

            if(op=="/" && num2 == 0)
            {
                Console.WriteLine("Error:DivisionByZero");
                return; 
            }

            if(!(op=="+" || op== "-" || op == "*" || op == "/"))
            {
                Console.WriteLine("Error:UnknownOperator");
                return;
            }

            int result = 0;

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;

                case "*":
                    result = num1 * num2;
                    break;

                case "/":
                    result = num1 / num2;
                    break;

            }

            Console.WriteLine(result.ToString());


        }
    }
}
