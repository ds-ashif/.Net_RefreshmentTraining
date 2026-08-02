using System;
using System.Collections.Generic;
using System.Text.Json;

namespace StringFormat
{
    public record Student(string Name, int Score);

    internal class Program
    {
        static void Main(string[] args)
        {
            string[] items =
            {
                "Aarav:95",
                "Vivaan:88",
                "Aditya:95",
                "Ananya:91",
                "Diya:84",
                "Rohan:76",
                "Priya:88",
                "Kavya:95"
            };

            //string[] items = new string[4];
            //for(int i = 0; i < 4; i++)
            //{
            //    items[i]=Console.ReadLine();
            //}


            int minScore = 85;
            List<Student> students = new List<Student>();

            foreach(string item in items)
            {
                string[] parts = item.Split(':');
                students.Add(new Student(parts[0], int.Parse(parts[1])));
            }


            //sort by LINQ

            //students = students
            //    .Where(s => s.Score >= minScore)
            //    .OrderByDescending(s => s.Score)
            //    .ThenBy(s => s.Name)
            //    .ToList();

            List<Student> filteredStudents = new List<Student>();

            foreach(Student student in students)
            {
                if (student.Score >= minScore)
                {
                    filteredStudents.Add(student);
                }
            }

            filteredStudents.Sort((a, b) =>
            {
                if (a.Score != b.Score)
                {
                    return b.Score.CompareTo(a.Score);
                }
                return a.Name.CompareTo(b.Name);
            });


            string json = JsonSerializer.Serialize(filteredStudents);
            Console.WriteLine(json);


        }
    }
}
