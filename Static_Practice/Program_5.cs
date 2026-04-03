using System;

namespace Static_Practice
{
    class Test
    {
        public int x = 10;
        public static int y = 20;

        public static void Showw()
        {
            // Console.WriteLine(x); ❌ ERROR
            Console.WriteLine(y); // ✅ OK
        }
    }

    internal class Program_5
    {
        static void Main(string[] args)
        {
            Test.Showw();
        }
    }
}