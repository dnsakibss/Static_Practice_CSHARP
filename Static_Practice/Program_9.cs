using System;

namespace Static_Practice
{
    class Demo0
    {
        public static int x = 5;
        public int y = 10;
    }

    internal class Program_9
    {
        static void Main(string[] args)
        {
            Demo0 d1 = new Demo0();
            Demo0 d2 = new Demo0();

            Demo0.x = 20;   // ✅ Correct way
            d1.y = 30;

            Console.WriteLine(Demo0.x); // Output: 20
            Console.WriteLine(d2.y);   // Output: 10
        }
    }
}