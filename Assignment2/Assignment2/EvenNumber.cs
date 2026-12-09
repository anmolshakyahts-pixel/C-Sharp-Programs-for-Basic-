using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2
{
    internal class EvenNumber
    {
        int r;
        int EvenAdd()
        {
            for (int i = 0; i <= 20; i++)
            {
                if (i % 2 == 0)
                {
                    r += i;

                }
            }
            return r;
        }
        public void print1()
        {
            Console.WriteLine("Sum of Even Number 0 to 20: " + EvenAdd());
        }
    }
}
