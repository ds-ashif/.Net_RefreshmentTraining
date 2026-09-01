using System;
using System.Collections.Generic;
using System.Linq;


// ==================================================
// STUDENT CLASS
// ==================================================
// Stores student information.
public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string City { get; set; }
}


// ==================================================
// INSTRUCTOR CLASS
// ==================================================
// Stores instructor information.
public class Instructor
{
    public int InstructorId { get; set; }
    public string Name { get; set; }
    public int ExperienceYears { get; set; }
}


// ==================================================
// COURSE CLASS
// ==================================================
// Stores course information.
public class Course
{
    public int CourseId { get; set; }
    public string Title { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public int InstructorId { get; set; }
}


// ==================================================
// ENROLLMENT CLASS
// ==================================================
// Stores information about which student enrolled
// in which course.
public class Enrollment
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrolledDate { get; set; }
    public bool IsCompleted { get; set; }
}


// ==================================================
// LESSON PROGRESS CLASS
// ==================================================
// Stores lesson completion information.
public class LessonProgress
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int LessonId { get; set; }
    public bool IsCompleted { get; set; }
}


// ==================================================
// COURSE RATING CLASS
// ==================================================
// Stores ratings given by students for courses.
public class CourseRating
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int Rating { get; set; }
}


// ==================================================
// PAYMENT CLASS
// ==================================================
// Stores payment information.
public class Payment
{
    public int PaymentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public double Amount { get; set; }
    public DateTime PaymentDate { get; set; }
}


// ==================================================
// MAIN PROGRAM CLASS
// ==================================================
public class Program
{
    static void Main(string[] args)
    {
        // ==================================================
        // STUDENT DATA
        // ==================================================

        List<Student> students = new List<Student>
        {
            new Student
            {
                StudentId = 1,
                Name = "Arun",
                Email = "arun@gmail.com",
                City = "Chennai"
            },

            new Student
            {
                StudentId = 2,
                Name = "Bala",
                Email = "bala@gmail.com",
                City = "Madurai"
            },

            new Student
            {
                StudentId = 3,
                Name = "Charan",
                Email = "charan@gmail.com",
                City = "Chennai"
            }
        };


        // ==================================================
        // INSTRUCTOR DATA
        // ==================================================

        List<Instructor> instructors = new List<Instructor>
        {
            new Instructor
            {
                InstructorId = 1,
                Name = "Ramesh",
                ExperienceYears = 10
            }
        };


        // ==================================================
        // COURSE DATA
        // ==================================================

        List<Course> courses = new List<Course>
        {
            new Course
            {
                CourseId = 1,
                Title = "Java Backend",
                Category = "Programming",
                Price = 6000,
                InstructorId = 1
            },

            new Course
            {
                CourseId = 2,
                Title = "Spring Boot",
                Category = "Programming",
                Price = 8000,
                InstructorId = 1
            },

            new Course
            {
                CourseId = 3,
                Title = "React Frontend",
                Category = "Web",
                Price = 5000,
                InstructorId = 1
            }
        };


        // ==================================================
        // ENROLLMENT DATA
        // ==================================================

        List<Enrollment> enrollments = new List<Enrollment>
        {
            new Enrollment
            {
                EnrollmentId = 1,
                StudentId = 1,
                CourseId = 1,
                EnrolledDate = new DateTime(2025, 12, 10),
                IsCompleted = true
            },

            new Enrollment
            {
                EnrollmentId = 2,
                StudentId = 1,
                CourseId = 2,
                EnrolledDate = new DateTime(2026, 1, 5),
                IsCompleted = false
            },

            new Enrollment
            {
                EnrollmentId = 3,
                StudentId = 2,
                CourseId = 1,
                EnrolledDate = new DateTime(2026, 1, 10),
                IsCompleted = true
            },

            new Enrollment
            {
                EnrollmentId = 4,
                StudentId = 3,
                CourseId = 3,
                EnrolledDate = new DateTime(2026, 1, 15),
                IsCompleted = false
            }
        };


        // ==================================================
        // PAYMENT DATA
        // ==================================================

        List<Payment> payments = new List<Payment>
        {
            new Payment
            {
                PaymentId = 1,
                StudentId = 1,
                CourseId = 1,
                Amount = 6000,
                PaymentDate = new DateTime(2025, 12, 10)
            },

            new Payment
            {
                PaymentId = 2,
                StudentId = 1,
                CourseId = 2,
                Amount = 8000,
                PaymentDate = new DateTime(2026, 1, 5)
            },

            new Payment
            {
                PaymentId = 3,
                StudentId = 2,
                CourseId = 1,
                Amount = 6000,
                PaymentDate = new DateTime(2026, 1, 10)
            }
        };


        // ==================================================
        // LESSON PROGRESS DATA
        // ==================================================

        List<LessonProgress> lessonProgress =
            new List<LessonProgress>
        {
            new LessonProgress
            {
                StudentId = 1,
                CourseId = 1,
                LessonId = 1,
                IsCompleted = true
            }
        };


        // ==================================================
        // COURSE RATING DATA
        // ==================================================

        List<CourseRating> ratings =
            new List<CourseRating>
        {
            new CourseRating
            {
                StudentId = 1,
                CourseId = 1,
                Rating = 5
            },

            new CourseRating
            {
                StudentId = 2,
                CourseId = 1,
                Rating = 4
            }
        };


        // ==================================================
        // 1. STUDENTS FROM CHENNAI
        // ==================================================
        // Where() filters students based on the condition.
        //
        // Here we select students whose City is Chennai.

        Console.WriteLine("---- Students from Chennai ----");

        students
            .Where(s => s.City == "Chennai")
            .ToList()
            .ForEach(s => Console.WriteLine(s.Name));


        // ==================================================
        // 2. REVENUE PER COURSE
        // ==================================================
        // Group payments by CourseId.
        //
        // Then join the grouped payments with courses
        // using CourseId.
        //
        // Finally, calculate the total revenue for
        // each course using Sum().

        Console.WriteLine("\n---- Revenue Per Course ----");

        var revenuePerCourse =
            payments
                .GroupBy(p => p.CourseId)
                .Join(
                    courses,
                    p => p.Key,
                    c => c.CourseId,
                    (p, c) => new
                    {
                        Course = c.Title,
                        Revenue = p.Sum(x => x.Amount)
                    }
                );

        revenuePerCourse
            .ToList()
            .ForEach(x =>
                Console.WriteLine(
                    $"{x.Course} -> {x.Revenue}"
                )
            );


        // ==================================================
        // 3. COURSES WITH NO REVENUE
        // ==================================================
        // Find courses for which there is no payment.
        //
        // Any() checks whether at least one payment
        // exists for the course.
        //
        // !Any() means no payment exists.

        Console.WriteLine("\n---- Courses With No Revenue ----");

        courses
            .Where(c =>
                !payments.Any(
                    p => p.CourseId == c.CourseId
                )
            )
            .ToList()
            .ForEach(c =>
                Console.WriteLine(c.Title)
            );


        // ==================================================
        // 4. STUDENTS WHO NEVER PAID
        // ==================================================
        // Find students who do not have any payment record.

        Console.WriteLine("\n---- Students Who Never Paid ----");

        students
            .Where(s =>
                !payments.Any(
                    p => p.StudentId == s.StudentId
                )
            )
            .ToList()
            .ForEach(s =>
                Console.WriteLine(s.Name)
            );


        // ==================================================
        // 5. INSTRUCTOR REVENUE
        // ==================================================
        // For every instructor:
        //
        // 1. Join courses with payments.
        // 2. Select courses belonging to that instructor.
        // 3. Add all payment amounts using Sum().

        Console.WriteLine("\n---- Instructor Revenue ----");

        var instructorRevenue =
            instructors.Select(i => new
            {
                Name = i.Name,

                Revenue =
                    (
                        from c in courses
                        join p in payments
                            on c.CourseId equals p.CourseId
                        where c.InstructorId == i.InstructorId
                        select p.Amount
                    ).Sum()
            });

        instructorRevenue
            .ToList()
            .ForEach(i =>
                Console.WriteLine(
                    $"{i.Name} -> {i.Revenue}"
                )
            );


        // ==================================================
        // 6. STUDENTS WHO PAID FOR ALL ENROLLED COURSES
        // ==================================================
        // For each student:
        //
        // Get all courses they are enrolled in.
        //
        // All() checks whether every enrolled course
        // has a corresponding payment.
        //
        // Any() checks whether a payment exists
        // for that particular course.

        Console.WriteLine(
            "\n---- Students Who Paid for All Enrolled Courses ----"
        );

        students
            .Where(s =>
                enrollments
                    .Where(e =>
                        e.StudentId == s.StudentId
                    )
                    .All(e =>
                        payments.Any(p =>
                            p.StudentId == s.StudentId &&
                            p.CourseId == e.CourseId
                        )
                    )
            )
            .ToList()
            .ForEach(s =>
                Console.WriteLine(s.Name)
            );


        // ==================================================
        // 7. MONTHLY REVENUE
        // ==================================================
        // Group payments by:
        // Year + Month
        //
        // Then calculate the total revenue for each month.

        Console.WriteLine("\n---- Monthly Revenue ----");

        payments
            .GroupBy(p => new
            {
                p.PaymentDate.Year,
                p.PaymentDate.Month
            })
            .Select(g => new
            {
                g.Key.Month,
                g.Key.Year,

                // Calculate total revenue for the month
                Revenue = g.Sum(x => x.Amount)
            })
            .ToList()
            .ForEach(x =>
                Console.WriteLine(
                    $"{x.Month}/{x.Year} -> {x.Revenue}"
                )
            );


        // ==================================================
        // COMPLETION MESSAGE
        // ==================================================

        Console.WriteLine(
            "\nLINQ Execution Completed Successfully"
        );
    }
}