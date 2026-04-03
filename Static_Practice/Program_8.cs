using System;

namespace Static_Practice
{
    class Student
    {
        public static int totalStudents;

        public Student()
        {
            totalStudents++;
        }
    }

    internal class Program_8
    {
        static void Main(string[] args)
        {
            new Student();
            new Student();
            new Student();

            Console.WriteLine(Student.totalStudents); // Output: 3
        }
    }
}