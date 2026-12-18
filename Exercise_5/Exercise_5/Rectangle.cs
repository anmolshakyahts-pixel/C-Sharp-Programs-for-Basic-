using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_5
{
    internal class Rectangle
    {
        double Length;
        double Width;
        public Rectangle()
        {
            Length = 1.0;
            Width = 1.0;
        }
        public Rectangle(double length)
        {
            Length = length;
            Width = 1.0;
        }
        public Rectangle(double length, double width)
        {
             Length = length;
             Width = width;
        }
        public void show()
        {
           
            Console.WriteLine("Length: " + Length);
            Console.WriteLine("Width: " + Width);
            
        }

    }
}
