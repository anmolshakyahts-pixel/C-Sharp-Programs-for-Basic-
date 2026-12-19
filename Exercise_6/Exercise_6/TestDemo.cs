using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_6
{
    internal class TestDemo
    {
        public  void testdemo() 
        {
            Rectangle r1 = new Rectangle();
            Console.WriteLine("Default Rectangle:");
            r1.show();
            r1.displayArea();
            Rectangle r2 = new Rectangle(5);
            Console.WriteLine("One Argument:");
            r2.show();
            r2.displayArea();
            Rectangle r3 = new Rectangle(5, 10);
            Console.WriteLine("Two Arguments:");
            r3.show();
            r3.displayArea();
        }
    }
}
