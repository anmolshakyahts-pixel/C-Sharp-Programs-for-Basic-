using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Exercise_6
{
    internal class Rectangle:Shape 
    {
        private int length;
        private int width;
       public Rectangle()
        {
            length = 1;
            width = 1;
        }
        public Rectangle(int Length)
        {
            this.length = Length;
            width = 1;
        }
        public Rectangle(int Length, int Width)
        {
            this.length = Length;
            this.width = Width;
        }
        public void show()
        {
            setColor("Red");
            Console.WriteLine("Color: " + getColor());
            Console.WriteLine("Length: " + length);
            Console.WriteLine("Width: " + width);
        }
       public override double Area()
        {
            return length * width;

        }
        public void displayArea()
        {
            Console.WriteLine("Area of Rectangle: " + Area());
        }
    }
}
