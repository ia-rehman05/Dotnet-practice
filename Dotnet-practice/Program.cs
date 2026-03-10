using System;
using System.Linq;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        IList<Student> studentList = new List<Student>()
        {
            new Student(){ StudentId = 1, Name = "John", Age = 18  },
            new Student(){ StudentId = 2, Name = "Steve", Age = 21  },
            new Student(){ StudentId = 3, Name = "Bill", Age = 18  },
        };

        var students = from s in studentList
                        select new { Id = s.StudentId, Name = s.Name };

        foreach (var stud in students)
        {
            Console.WriteLine(stud.Id + "-" + stud.Name);
        }
    }
}


public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
}