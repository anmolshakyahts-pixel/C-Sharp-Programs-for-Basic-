using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class EligbleVote
    {
        public void eligle()
        {
            Console.WriteLine("Enter The Age: ");
            int a = Convert.ToInt32(Console.ReadLine());
            if (a >= 18)
            {
                Console.WriteLine("Eligible");
            }
            else
            {
                Console.WriteLine("Not Eligible");

            }
        }
    }
}
