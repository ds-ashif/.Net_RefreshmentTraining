using System;

public class Program
{
    // --------------------------------------------------
    // Method to calculate the final bank balance
    // --------------------------------------------------
    static int GetFinalBalance(int initialBalance, int[] transactions)
    {
        // Start with the initial balance
        int balance = initialBalance;

        // Process each transaction one by one
        foreach (int transaction in transactions)
        {
            // --------------------------------------------------
            // Deposit
            // --------------------------------------------------
            // A positive transaction means money is being deposited.
            if (transaction >= 0)
            {
                balance += transaction;
            }
            else
            {
                // --------------------------------------------------
                // Withdrawal
                // --------------------------------------------------
                // A negative transaction means money is being withdrawn.
                //
                // Example:
                // transaction = -200
                // -transaction = 200
                //
                // We check whether the account has enough money.
                if (balance >= -transaction)
                {
                    balance += transaction;
                }
                // If there is not enough balance,
                // the withdrawal is ignored.
            }
        }

        // Return the final balance
        return balance;
    }


    // --------------------------------------------------
    // Main method
    // --------------------------------------------------
    static void Main(string[] args)
    {
        // Initial bank balance
        int initialBalance = 1000;

        // Array of transactions
        // Positive value = Deposit
        // Negative value = Withdrawal
        int[] transactions =
        {
            500,
            -200,
            -1500,
            300,
            -400
        };

        // Calculate final balance
        int finalBalance = GetFinalBalance(
            initialBalance,
            transactions);

        // Display the final balance
        Console.WriteLine("Final Balance: " + finalBalance);
    }
}