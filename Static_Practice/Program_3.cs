using System;

namespace Static_Practice
{
    class Demo
    {
        static Demo()
        {
            Console.WriteLine("Static Constructor Called");
        }

        public Demo()
        {
            Console.WriteLine("Instance Constructor Called");
        }
        public static void Show()
        {
            Console.WriteLine("Static Method Called");
        }
    }

    internal class Program_3
    {
        static void Main(string[] args)
        {
            Demo.Show();
            

           Demo d1 = new Demo();
           Demo d2 = new Demo();
        }
    }
}