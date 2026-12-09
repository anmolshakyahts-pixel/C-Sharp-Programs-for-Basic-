using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class interchangeVariables
    {
        int a, b;
        public void interchange()
        {
            Console.WriteLine("Enter the value of a and b ");
            a = Convert.ToInt32(Console.ReadLine());
            b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("a: " + a + " b: " + b);
            int c = a;
            a = b;
            b = c;
            Console.WriteLine("After Swiping: ");
            Console.WriteLine("a: " + a + " b: " + b);


        }
    }
}
