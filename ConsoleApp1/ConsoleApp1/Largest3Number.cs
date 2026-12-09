using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Largest3Number
    {
        public void largest()
        {
            Console.WriteLine("Enter the 3 number: ");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            int c = Convert.ToInt32(Console.ReadLine());
            if (a > b&&b>c||a>c&&a>b)
            {
                Console.WriteLine("Largest: " + a);
            }
            else if(b> c&&b>a||b>a&&a>c)
            {
                Console.WriteLine("Largest: " + b);
            }
            else
            {
                Console.WriteLine("Largest: " + c);
            }
        }
    }
}
