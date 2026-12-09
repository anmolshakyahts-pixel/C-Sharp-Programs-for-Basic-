using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class square1
    {
        int a;
        int sq()
        {
            return a * a;
        }
        public void input()
        {
            Console.WriteLine("Enter the number: ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Square of a number: " + sq());

        }

    }
}
