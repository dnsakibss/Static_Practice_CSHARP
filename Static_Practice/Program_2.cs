using System;

namespace Static_Practice
{
    class MathUtil
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }
    }

    internal class Program_2 
    {
        static void Main(string[] args)
        {
            int result = MathUtil.Add(5, 3);
            Console.WriteLine(result); // Output: 8
        }
    }
}