using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class LargestNumber
    {
        public void largest()
        {
            Console.WriteLine("Enter the 2 number: ");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            if (a > b)
            {
                Console.WriteLine("Largest: " + a);
            }
            else
            {
                Console.WriteLine("Largest: " + b);
            }
        }
    }
}
