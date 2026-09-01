using System;
using System.Collections.Generic;
using System.Linq;

// Student class represents a student
public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int Marks { get; set; }
}

public class Program
{
    public static void Main(string[] args)
    {
        // Create a list of students
        List<Student> students = new List<Student>
        {
            new Student { StudentId = 101, Name = "Ananya", Marks = 78 },
            new Student { StudentId = 102, Name = "Ravi", Marks = 45 },
            new Student { StudentId = 103, Name = "Neha", Marks = 88 },
            new Student { StudentId = 104, Name = "Arjun", Marks = 67 }
        };

        // --------------------------------------------------
        // 1. WHERE - Get students who passed
        // --------------------------------------------------
        // Where() filters the collection based on a condition.
        // Here, students with marks >= 50 are considered passed.
        var passedStudents = students.Where(s => s.Marks >= 50);

        // --------------------------------------------------
        // 2. ORDERBYDESCENDING + FIRST - Find the topper
        // --------------------------------------------------
        // OrderByDescending() sorts students from highest
        // marks to lowest marks.
        //
        // First() gets the first student from the sorted list,
        // which is the student with the highest marks.
        var topper = students
            .OrderByDescending(s => s.Marks)
            .First();

        // --------------------------------------------------
        // 3. ORDERBYDESCENDING - Sort all students by marks
        // --------------------------------------------------
        // This sorts students from highest marks to lowest marks.
        var sortedStudents = students.OrderByDescending(s => s.Marks);

        // --------------------------------------------------
        // 4. AVERAGE - Calculate average marks
        // --------------------------------------------------
        // Average() calculates the average of all students' marks.
        double average = students.Average(s => s.Marks);

        // --------------------------------------------------
        // 5. SELECT - Get only student names
        // --------------------------------------------------
        // Select() projects/transforms each Student object
        // into just its Name.
        var names = students.Select(s => s.Name).ToList();

        // --------------------------------------------------
        // Display Passed Students
        // --------------------------------------------------
        Console.WriteLine("Passed Students:");

        foreach (var s in passedStudents)
        {
            Console.WriteLine(s.Name);
        }

        Console.WriteLine();

        // --------------------------------------------------
        // Display Topper
        // --------------------------------------------------
        Console.WriteLine("Topper:");
        Console.WriteLine(topper.Name + " - " + topper.Marks);

        Console.WriteLine();

        // --------------------------------------------------
        // Display Students Sorted by Marks
        // --------------------------------------------------
        Console.WriteLine("Students Sorted by Marks:");

        foreach (var s in sortedStudents)
        {
            Console.WriteLine(s.Name + " - " + s.Marks);
        }

        Console.WriteLine();

        // --------------------------------------------------
        // Display Average Marks
        // --------------------------------------------------
        Console.WriteLine("Average Marks:");
        Console.WriteLine(average);

        Console.WriteLine();

        // --------------------------------------------------
        // Display Student Names using SELECT
        // --------------------------------------------------
        Console.WriteLine("Student Names:");

        foreach (var name in names)
        {
            Console.WriteLine(name);
        }
    }
}