using System;

namespace Static_Practice
{
    class Helper
    {
        public static void A()
        {
            Console.WriteLine("Method A");
            B();
        }

        public static void B()
        {
            Console.WriteLine("Method B");
        }
    }

    internal class Program_10
    {
        static void Main(string[] args)
        {
            Helper.A();
        }
    }
}