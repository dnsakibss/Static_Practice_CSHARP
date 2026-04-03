using System;

namespace Static_Practice
{
    class Product
    {
        private static int count;

        public static int Count
        {
            get { return count; }
            set { count = value; }
        }
    }

    internal class Program_7
    {
        static void Main(string[] args)
        {
            Product.Count = 5;
            Console.WriteLine(Product.Count);
        }
    }
}