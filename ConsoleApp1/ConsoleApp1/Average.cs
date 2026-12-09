using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Average
    {
        double x=0, y=0, z=0;
        double avg()
        {
            return  (x + y + z)/3;

        }
        public void input()
        {
            Console.WriteLine("Enter 3 Numbers: ");
            x = Convert.ToInt32(Console.ReadLine());
            y = Convert.ToInt32(Console.ReadLine());
            z = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Average: "+avg());

        }
    }
}
