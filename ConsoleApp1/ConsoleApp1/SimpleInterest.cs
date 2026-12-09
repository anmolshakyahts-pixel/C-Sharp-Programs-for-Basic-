using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class SimpleInterest
    {
        double p, i, r;
        public void si()
        {
            Console.WriteLine("Enter the Principal Value: ");
            p = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter the nterest rate (in percentage): ");
            i = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("time duration (in years: ");
            r = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Simple Interst: : " +(p*i*r)/100);

        }
    }
}
