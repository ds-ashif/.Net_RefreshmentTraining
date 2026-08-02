namespace FinancialCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double annual = FinancialCalculate.CalculateCompoundInterest(10000, 0.05, 10);

            Console.WriteLine($"Future Value = ${annual:F2}");

            double monthly =
            FinancialCalculate.CalculateCompoundInterest(principal: 10000,rate: 0.05,time: 10,compoundingFrequency: 12);

            Console.WriteLine($"Future Value = ${monthly:F2}");
        }
    }
}
