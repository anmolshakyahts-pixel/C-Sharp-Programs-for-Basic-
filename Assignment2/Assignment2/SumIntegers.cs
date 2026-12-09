using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2
{
    internal class SumIntegers
    {
        int r;
        public void sum()
        {
            for(int i = 101; i < 200; i++) {
                r += i;
            }

            Console.WriteLine("Sum of all integers greater than 100 and less than 200: " + r);
        }
    }
}
