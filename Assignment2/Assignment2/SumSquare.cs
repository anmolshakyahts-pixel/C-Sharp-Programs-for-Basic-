using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2
{
    internal class SumSquare
    {
        int r;
        void sq()
        {
            Console.WriteLine("Enter the number: ");
            int n = Convert.ToInt32(Console.ReadLine());
            r = (2 * n * (n + 1) * (2 * n + 1)) / 3;
           
        }
        public void print1()
        {
            sq();
            Console.WriteLine("The sum of Square: " + r);

        }
       
    }
}
