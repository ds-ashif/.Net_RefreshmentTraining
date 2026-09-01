using System;

// Product class represents the product information
public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; }
    public double BasePrice { get; set; }
    public int Quantity { get; set; }
    public bool IsPremiumCustomer { get; set; }
}

// PricingEngine handles the price calculation
public class PricingEngine
{
    // Calculate() accepts:
    // 1. Product
    // 2. Pricing strategy name
    // 3. Func delegate that contains the pricing calculation
    public void Calculate(
        Product product,
        string strategy,
        Func<Product, double> calculator)
    {
        // Execute the pricing rule passed through the Func delegate
        double price = calculator(product);

        // Display the calculated price
        Console.WriteLine("========= PRICE CALCULATION =========");
        Console.WriteLine("Product  : " + product.Name);
        Console.WriteLine("Strategy : " + strategy);
        Console.WriteLine("Price    : " + price);
        Console.WriteLine("-------------------------------------");
        Console.WriteLine();
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        // Create a Product object
        Product product = new Product
        {
            ProductId = 901,
            Name = "Laptop",
            BasePrice = 60000,
            Quantity = 12,
            IsPremiumCustomer = true
        };

        // --------------------------------------------------
        // FUNC DELEGATES
        // --------------------------------------------------
        // Func<Product, double> means:
        // Input  : Product
        // Output : double
        //
        // The lambda expression defines the pricing rule.

        // Festival pricing:
        // Give a 20% discount
        Func<Product, double> FestivalPricingRule =
            p => p.BasePrice * 0.80;

        // Premium customer pricing:
        // Give a 15% discount
        Func<Product, double> PremiumPricingRule =
            p => p.BasePrice * 0.85;

        // Bulk pricing:
        // Give a 25% discount
        Func<Product, double> BulkPricingRule =
            p => p.BasePrice * 0.75;

        // Create PricingEngine object
        PricingEngine engine = new PricingEngine();

        // --------------------------------------------------
        // CALCULATE PRICES USING DIFFERENT STRATEGIES
        // --------------------------------------------------

        // Festival pricing
        engine.Calculate(
            product,
            "Festival",
            FestivalPricingRule);

        // Premium customer pricing
        engine.Calculate(
            product,
            "Premium",
            PremiumPricingRule);

        // Bulk pricing
        engine.Calculate(
            product,
            "Bulk",
            BulkPricingRule);
    }
}