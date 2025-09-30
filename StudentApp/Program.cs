using System;

namespace StudentApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new StudentContext())
            {
                var student = new Student
                {
                    FirstName = "Olabisi",
                    LastName = "Habeeb",
                    Email = "Habeebolabisi1@yahoo.com"
                };

                db.Students.Add(student);
                db.SaveChanges();

                Console.WriteLine("Student added successfully!");
            }

            Console.ReadLine();
        }
    }
}

