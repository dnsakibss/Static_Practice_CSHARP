using System;

namespace Static_Practice
{
    class Counter
    {
        public static int count = 0;

        public Counter()
        {
            count++;
        }
    }

    internal class Program_1
    {
        static void Main(string[] args)
        {
            Counter c1 = new Counter();
            Counter c2 = new Counter();

            Console.WriteLine(Counter.count); // Output: 2
        }
    }
}