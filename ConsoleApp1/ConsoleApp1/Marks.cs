using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Marks
    {
        double r,a,b,c,d,e;
        void input()
        {
            Console.WriteLine("1-Subject");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("2-Subject");
            b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("3-Subject");
            c = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("4-Subject");
            d = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("5-Subject");
            e = Convert.ToInt32(Console.ReadLine());
        }
        void percentage()
        {
            double x = (a + b + c + d + e)/500;
            r = x * 100;
        }
        public void mark()
        {
            input();
            percentage();
            if (r >= 60)
            {
                Console.WriteLine("First Division");
            }
            else if(r>= 50)
            {
                Console.WriteLine("Second Division");
            }
            else if (r >= 40)
            {
                Console.WriteLine("Third Division");
            }
            else
            {
                Console.WriteLine("Fail");
            }
        }
    }
}
