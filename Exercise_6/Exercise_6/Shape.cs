using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_6
{
    internal abstract class Shape
    {
        private string color;
        public void setColor(string color)
        {
            this.color = color;   
        }
        public string getColor()
        {
            return color;
        }
        public abstract double Area();
    }
}
