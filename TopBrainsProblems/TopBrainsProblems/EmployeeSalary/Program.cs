using System;
using System.Collections.Generic;
using System.Linq;


// ==================================================
// MODEL CLASS
// ==================================================
// This class represents an employee.
public class Employee
{
    // Employee ID
    public int EmployeeId { get; set; }

    // Employee name
    public string Name { get; set; }

    // Employee salary
    public double Salary { get; set; }
}


// ==================================================
// ANALYTICS ENGINE
// ==================================================
// This class contains methods to analyze employee data.
public class AnalyticsEngine
{
    // List that stores employees
    private List<Employee> employees;


    // --------------------------------------------------
    // Constructor
    // --------------------------------------------------
    // Receives the employee list when an AnalyticsEngine
    // object is created.
    public AnalyticsEngine(List<Employee> employees)
    {
        this.employees = employees;
    }


    // --------------------------------------------------
    // DisplayHighSalaryEmployees()
    // --------------------------------------------------
    // Displays employees whose salary is 50,000 or more.
    public void DisplayHighSalaryEmployees()
    {
        Console.WriteLine("High Salary Employees:");

        // Where() filters employees based on salary.
        //
        // Salary >= 50000 means the employee is considered
        // a high-salary employee.
        employees
            .Where(e => e.Salary >= 50000)
            .ToList()
            .ForEach(e => Console.WriteLine(e.Name));
    }


    // --------------------------------------------------
    // DisplayEmployeesSortedBySalary()
    // --------------------------------------------------
    // Displays employees from highest salary to lowest.
    public void DisplayEmployeesSortedBySalary()
    {
        Console.WriteLine("\nEmployees Sorted by Salary:");

        // OrderByDescending() sorts employees from
        // highest salary to lowest salary.
        employees
            .OrderByDescending(e => e.Salary)
            .ToList()
            .ForEach(e =>
                Console.WriteLine(
                    $"{e.Name} - {e.Salary}"
                )
            );
    }


    // --------------------------------------------------
    // DisplayAverageSalary()
    // --------------------------------------------------
    // Calculates and displays the average salary.
    public void DisplayAverageSalary()
    {
        Console.WriteLine("\nAverage Salary:");

        // Average() calculates the average of all
        // employee salaries.
        double avg = employees.Average(e => e.Salary);

        Console.WriteLine($"Rs {avg}");
    }
}


// ==================================================
// MAIN PROGRAM
// ==================================================
public class Program
{
    static void Main(string[] args)
    {
        // --------------------------------------------------
        // CREATE EMPLOYEE LIST
        // --------------------------------------------------
        List<Employee> employees = new List<Employee>
        {
            new Employee
            {
                EmployeeId = 301,
                Name = "Ramesh",
                Salary = 45000
            },

            new Employee
            {
                EmployeeId = 302,
                Name = "Suresh",
                Salary = 52000
            },

            new Employee
            {
                EmployeeId = 303,
                Name = "Kavya",
                Salary = 68000
            },

            new Employee
            {
                EmployeeId = 304,
                Name = "Anita",
                Salary = 39000
            }
        };


        // --------------------------------------------------
        // CREATE ANALYTICS ENGINE
        // --------------------------------------------------
        // Pass the employee list to the constructor.
        AnalyticsEngine engine =
            new AnalyticsEngine(employees);


        // --------------------------------------------------
        // DISPLAY HIGH-SALARY EMPLOYEES
        // --------------------------------------------------
        engine.DisplayHighSalaryEmployees();


        // --------------------------------------------------
        // DISPLAY EMPLOYEES SORTED BY SALARY
        // --------------------------------------------------
        engine.DisplayEmployeesSortedBySalary();


        // --------------------------------------------------
        // DISPLAY AVERAGE SALARY
        // --------------------------------------------------
        engine.DisplayAverageSalary();
    }
}