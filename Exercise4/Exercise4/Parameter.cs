using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Exercise4
{
    internal class Parameter
    {
        public enum shapes
        {
            Circle = 0,
            Square = 1

        }
        public void peri(double r , int shape)
        {
            if (shape == (int)shapes.Circle)
            {
                double c = 2 * r * 3.14;
                Console.WriteLine("Parameter of Circle: "+ c);
            }
            else if(shape == (int)shapes.Square)
            {
                double c = 4 * r;
                Console.WriteLine("Parameter of Square: " + c);

            }
            else
            {
                Console.WriteLine("Enter corrent input 0/1");
            }
        }
    }
}
