using System;

namespace Static_Practice
{
    class Testt
    {
        public int x = 10;

        public static void Showww()
        {
            Testt obj = new Testt();
            Console.WriteLine(obj.x); // ✅ Access via object
        }
    }

    internal class Program_6
    {
        static void Main(string[] args)
        {
            Testt.Showww();
        }
    }
}