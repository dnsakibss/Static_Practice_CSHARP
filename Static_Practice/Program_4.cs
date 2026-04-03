using System;

namespace Static_Practice
{
    static class Utility
    {
        public static void Show()
        {
            Console.WriteLine("Static Class Method");
        }
    }

    internal class Program_4
    {
        static void Main(string[] args)
        {
            Utility.Show();
        }
    }
}