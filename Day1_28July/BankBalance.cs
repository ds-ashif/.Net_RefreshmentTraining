using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_28July
{
    public class BankBalance
    {
        public static void Run()
        {
            double openingBalance;
            double deposits;
            double withdrawals;

            // Opening Balance
            Console.Write("Enter Opening Balance: ");

            while (!double.TryParse(Console.ReadLine(), out openingBalance) || openingBalance <= 0)
            {
                Console.WriteLine("Invalid Opening Balance! Enter a positive number.");
                Console.Write("Enter Opening Balance: ");
            }

            // Deposits
            Console.Write("Enter Total Deposits: ");

            while (!double.TryParse(Console.ReadLine(), out deposits) || deposits < 0)
            {
                Console.WriteLine("Invalid Deposit Amount! Enter zero or a positive number.");
                Console.Write("Enter Total Deposits: ");
            }

            // Withdrawals
            Console.Write("Enter Total Withdrawals: ");

            while (!double.TryParse(Console.ReadLine(), out withdrawals) || withdrawals < 0)
            {
                Console.WriteLine("Invalid Withdrawal Amount! Enter zero or a positive number.");
                Console.Write("Enter Total Withdrawals: ");
            }

            // Available Balance
            double availableBalance = openingBalance + deposits;

            // Business Rule
            if (withdrawals > availableBalance)
            {
                Console.WriteLine();
                Console.WriteLine("Error: Insufficient Funds!");
                Console.WriteLine($"Available Balance : {availableBalance:F2}");
            }
            else
            {
                double finalBalance = availableBalance - withdrawals;

                Console.WriteLine();
                Console.WriteLine("===== ACCOUNT SUMMARY =====");
                Console.WriteLine($"Opening Balance : {openingBalance:F2}");
                Console.WriteLine($"Deposits        : {deposits:F2}");
                Console.WriteLine($"Withdrawals     : {withdrawals:F2}");
                Console.WriteLine($"Final Balance   : {finalBalance:F2}");
            }
        }
    }
}
