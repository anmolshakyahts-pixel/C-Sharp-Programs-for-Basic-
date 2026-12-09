using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Rectangle
    {
        int length, width;
         public void area()
        {
            Console.WriteLine("Enter the Lenght and width of Reactangle: ");
            length = Convert.ToInt32(Console.ReadLine());
            width = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Rectangle Area: "+ (length * width));
        }
    }
}
