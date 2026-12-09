using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2
{
    internal class Multiplication_Table
    {
        public void table()
        {
            Console.WriteLine("Enter the number : ");
            int r = Convert.ToInt32(Console.ReadLine());
            for(int i =1; i <= 10; i++)
            {
                Console.WriteLine("Table: " + i + " * " + r + " = " + i * r);
            }
        }
    }
}
