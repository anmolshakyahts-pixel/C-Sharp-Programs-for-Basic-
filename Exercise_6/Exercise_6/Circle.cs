using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_6
{
    internal class Circle:IShape
    {
        private int radius = 10;
        public double Area()
        {
            return Math.PI * radius * radius;
        }

        public double volume()
        {
            return 0; 
        }
    }
}
