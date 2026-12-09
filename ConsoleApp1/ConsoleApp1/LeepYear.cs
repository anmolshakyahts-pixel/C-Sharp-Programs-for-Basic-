using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class LeepYear
    {
        int year;
         bool isLeapYear()
        {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
               
        }
        public void year1()
        {
            year = Convert.ToInt32(Console.ReadLine());
            if (year >= 1)
            {
                if (isLeapYear())
                {
                    Console.WriteLine("This is a leap year.");
                }
                else
                {
                    Console.WriteLine("This is not a leap year.");
                }
            }
            else
            {
                Console.WriteLine("Year can not be 0 or negative");
            }
        }

    }
}
