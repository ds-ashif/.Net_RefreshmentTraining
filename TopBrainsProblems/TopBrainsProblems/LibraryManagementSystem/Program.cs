using System;
using System.Collections.Generic;

public class Program
{
    static void Main(string[] args)
    {
        // --------------------------------------------------
        // Create a list to store books
        // --------------------------------------------------
        // dynamic allows us to store anonymous objects
        // with properties like BookId, Name, Author, etc.
        List<dynamic> books = new List<dynamic>();


        // --------------------------------------------------
        // 1. ADD BOOKS
        // --------------------------------------------------

        // Add first book
        books.Add(new
        {
            BookId = 1,
            Name = "C# Programming",
            Author = "John",
            Publisher = "Tech Press",
            Price = 500.0
        });

        // Add second book
        books.Add(new
        {
            BookId = 2,
            Name = "ASP.NET Core",
            Author = "David",
            Publisher = "Microsoft",
            Price = 700.0
        });

        // Add third book
        books.Add(new
        {
            BookId = 3,
            Name = "Data Structures",
            Author = "James",
            Publisher = "Pearson",
            Price = 450.0
        });


        // --------------------------------------------------
        // 2. VIEW ALL BOOKS
        // --------------------------------------------------

        Console.WriteLine("----- All Books -----");

        // Loop through all books and display their details
        foreach (var book in books)
        {
            Console.WriteLine(
                $"ID: {book.BookId}, " +
                $"Name: {book.Name}, " +
                $"Publisher: {book.Publisher}, " +
                $"Price: {book.Price}"
            );
        }


        // --------------------------------------------------
        // 3. UPDATE BOOK
        // --------------------------------------------------
        // Update the book whose BookId is 2

        for (int i = 0; i < books.Count; i++)
        {
            // Check whether the current book has ID 2
            if (books[i].BookId == 2)
            {
                // Anonymous objects cannot be modified directly,
                // so we replace the old object with a new object.
                books[i] = new
                {
                    BookId = 2,
                    Name = "ASP.NET Core MVC",
                    Author = "David",
                    Publisher = "Microsoft",
                    Price = 750.0
                };
            }
        }


        // --------------------------------------------------
        // 4. DELETE BOOK
        // --------------------------------------------------
        // Remove the book whose BookId is 1

        books.RemoveAll(b => b.BookId == 1);


        // --------------------------------------------------
        // 5. SEARCH BOOK BY NAME
        // --------------------------------------------------

        Console.WriteLine();
        Console.WriteLine("----- Search By Name -----");

        foreach (var book in books)
        {
            // Contains() checks whether the book name
            // contains the word "Data"
            if (book.Name.Contains("Data"))
            {
                Console.WriteLine($"{book.Name} - {book.Price}");
            }
        }


        // --------------------------------------------------
        // 6. SEARCH BOOK BY PUBLISHER
        // --------------------------------------------------

        Console.WriteLine();
        Console.WriteLine("----- Search By Publisher -----");

        foreach (var book in books)
        {
            // Check whether the publisher is Microsoft
            if (book.Publisher == "Microsoft")
            {
                Console.WriteLine($"{book.Name} - {book.Price}");
            }
        }


        // --------------------------------------------------
        // 7. FIND HIGHEST PRICE BOOK
        // --------------------------------------------------

        // Initially assume the first book has the highest price
        dynamic highest = books[0];

        // Compare every book with the current highest-priced book
        foreach (var book in books)
        {
            if (book.Price > highest.Price)
            {
                highest = book;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Highest Price Book:");
        Console.WriteLine($"{highest.Name} - {highest.Price}");


        // --------------------------------------------------
        // 8. FIND LOWEST PRICE BOOK
        // --------------------------------------------------

        // Initially assume the first book has the lowest price
        dynamic lowest = books[0];

        // Compare every book with the current lowest-priced book
        foreach (var book in books)
        {
            if (book.Price < lowest.Price)
            {
                lowest = book;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Lowest Price Book:");
        Console.WriteLine($"{lowest.Name} - {lowest.Price}");
    }
}