using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class EvenOrOdd
    {
   
        public string Check()
        {
            Console.WriteLine("Enter the number: ");
            int a = Convert.ToInt32(Console.ReadLine());
            if (a % 2 == 0)
            {
                return "Number is Even";
            }
            else
            {
                return " Number is odd";
            }
        }
    }
}
