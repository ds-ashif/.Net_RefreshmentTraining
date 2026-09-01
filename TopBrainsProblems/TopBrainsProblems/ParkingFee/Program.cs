using System;

public class Program
{
    // --------------------------------------------------
    // Method to calculate parking fee
    // --------------------------------------------------
    static double CalculateParkingFee(
        double hours,
        double hourlyRate,
        double dailyMax)
    {
        // --------------------------------------------------
        // First 30 minutes are free
        // --------------------------------------------------
        if (hours <= 0.5)
        {
            return 0;
        }

        // --------------------------------------------------
        // Remove the first 30 free minutes
        // --------------------------------------------------
        hours -= 0.5;

        // --------------------------------------------------
        // Calculate the basic parking fee
        // --------------------------------------------------
        double fee = hours * hourlyRate;

        // --------------------------------------------------
        // Apply the daily maximum
        // --------------------------------------------------
        // If the calculated fee is greater than the
        // maximum daily fee, use the daily maximum.
        if (fee > dailyMax)
        {
            fee = dailyMax;
        }

        // --------------------------------------------------
        // Apply 10% discount for parking over 8 hours
        // --------------------------------------------------
        // hours + 0.5 gives us the original parking duration
        // because we removed 0.5 hours earlier.
        if (hours + 0.5 > 8)
        {
            fee *= 0.90;
        }

        // Return the final parking fee
        return fee;
    }


    // --------------------------------------------------
    // Main method
    // --------------------------------------------------
    static void Main(string[] args)
    {
        // Ask the user for parking duration
        Console.Write("Enter parking hours: ");
        double hours = double.Parse(Console.ReadLine());

        // Ask for hourly parking rate
        Console.Write("Enter hourly rate: ");
        double hourlyRate = double.Parse(Console.ReadLine());

        // Ask for maximum daily parking fee
        Console.Write("Enter daily maximum: ");
        double dailyMax = double.Parse(Console.ReadLine());

        // Call CalculateParkingFee() method
        double fee = CalculateParkingFee(
            hours,
            hourlyRate,
            dailyMax);

        // Display the final parking fee
        Console.WriteLine();
        Console.WriteLine("Parking Fee: " + fee);
    }
}