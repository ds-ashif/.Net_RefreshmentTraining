using System;
using System.Collections.Generic;

class Electronics
{
    public int ProductId { get; set; }
    public string Name { get; set; }
    public string Brand { get; set; }
    public double Price { get; set; }
}

class Grocery
{
    public int ProductId { get; set; }
    public string Name { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
}

class Inventory<T>
{
    private List<T> items = new List<T>();

    // Add product
    public void AddItem(T item)
    {
        items.Add(item);
    }

    // Get all products
    public List<T> GetAllItems()
    {
        return items;
    }

    // Find product
    public T FindItem(Predicate<T> match)
    {
        return items.Find(match);
    }

    // Remove product
    public bool RemoveItem(Predicate<T> match)
    {
        T item = items.Find(match);

        if (item != null)
        {
            items.Remove(item);
            return true;
        }

        return false;
    }
}

class Program
{
    static void Main()
    {
        // Electronics Inventory
        Inventory<Electronics> electronicsInventory = new Inventory<Electronics>();

        electronicsInventory.AddItem(new Electronics
        {
            ProductId = 1,
            Name = "Laptop",
            Brand = "Dell",
            Price = 65000
        });

        electronicsInventory.AddItem(new Electronics
        {
            ProductId = 2,
            Name = "Mobile",
            Brand = "Samsung",
            Price = 30000
        });

        // Grocery Inventory
        Inventory<Grocery> groceryInventory = new Inventory<Grocery>();

        groceryInventory.AddItem(new Grocery
        {
            ProductId = 101,
            Name = "Rice",
            Quantity = 10,
            Price = 500
        });

        groceryInventory.AddItem(new Grocery
        {
            ProductId = 102,
            Name = "Sugar",
            Quantity = 5,
            Price = 200
        });

        // Display Electronics
        Console.WriteLine("---- Electronics Inventory ----");
        foreach (Electronics e in electronicsInventory.GetAllItems())
        {
            Console.WriteLine($"ID: {e.ProductId}, Name: {e.Name}, Brand: {e.Brand}, Price: {e.Price}");
        }

        Console.WriteLine();

        // Display Grocery
        Console.WriteLine("---- Grocery Inventory ----");
        foreach (Grocery g in groceryInventory.GetAllItems())
        {
            Console.WriteLine($"ID: {g.ProductId}, Name: {g.Name}, Qty: {g.Quantity}, Price: {g.Price}");
        }

        Console.WriteLine();

        // Find Electronics Product
        Console.WriteLine("---- Find Electronics Product (ID = 1) ----");

        Electronics found = electronicsInventory.FindItem(e => e.ProductId == 1);

        if (found != null)
        {
            Console.WriteLine($"Found: {found.Name} - {found.Brand}");
        }

        Console.WriteLine();

        // Remove Grocery Product
        Console.WriteLine("---- Remove Grocery Product (ID = 102) ----");

        if (groceryInventory.RemoveItem(g => g.ProductId == 102))
        {
            Console.WriteLine("Product Removed Successfully");
        }

        Console.WriteLine();

        // Updated Grocery Inventory
        Console.WriteLine("---- Updated Grocery Inventory ----");

        foreach (Grocery g in groceryInventory.GetAllItems())
        {
            Console.WriteLine($"ID: {g.ProductId}, Name: {g.Name}, Qty: {g.Quantity}, Price: {g.Price}");
        }

        Console.WriteLine();
        Console.WriteLine("Generic Inventory System Executed Successfully");
    }
}