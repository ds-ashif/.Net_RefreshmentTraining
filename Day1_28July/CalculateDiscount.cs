using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_28July
{
    public class CalculateDiscount
    {
        public static void Run()
        {

            double price;
            int quantity;
            double discount;

            #region validated inputs

            //price input with validations
            Console.Write("Enter Price: ");
            while (!double.TryParse(Console.ReadLine(), out price) || price < 0)
            {
                Console.WriteLine("Invalid input! Price must be a positive number.");
                Console.Write("Enter Price: ");
            }

            //quantity input with validations
            Console.Write("Enter Quantity: ");
            while (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 0)
            {
                Console.WriteLine("Invalid input! Quantity must be a positive whole number.");
                Console.Write("Enter Quantity: ");
            }

            //Discount input with validations
            Console.Write("Enter Discount percentage: ");
            while (!double.TryParse(Console.ReadLine(), out discount) || discount < 0 || discount > 100)
            {
                Console.WriteLine("Invalid input! Discount must be between 0 and 100.");
                Console.Write("Enter Discount Percentage: ");
            }
            #endregion

            #region Calculations
            double subtotal = price * quantity;
            double discountAmount = subtotal * (discount / 100);
            double payableAmount = subtotal - discountAmount;

            #endregion

            // Displaying the results with rounding of
            subtotal = Math.Round(subtotal, 2);
            discountAmount = Math.Round(discountAmount, 2);
            payableAmount = Math.Round(payableAmount, 2);


            #region outputs
            Console.WriteLine("\n ----------------------- Invoice -----------------------");
            Console.WriteLine($"Subtotal: {subtotal:F2}");
            Console.WriteLine($"Discount Amount: {discountAmount:F2}");
            Console.WriteLine($"Payable Amount: {payableAmount:F2}");
            #endregion





        }
    }
}
