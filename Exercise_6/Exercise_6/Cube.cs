using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_6
{
    internal class Cube:IShape
    {
        private int x = 10;

        public double Area()
        {
            return 6 * x * x;
        }
        
        public double volume()
        {
            return x * x * x;
        }
         
        
    }
}
