using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2
{
    internal class ASCII
    {
        public void AS()
        {
            for (int i = 65; i <= 90; i++)
            {
                Console.WriteLine(i + " = " + (char)i);
            }

        }
        public void AS2()
        {
            for (int i = 48; i <= 57; i++)
            {
                Console.WriteLine(i + " = " + (char)i);
            }

        }
        public void AS3()
        {
            for (int i = 97; i <= 122; i++)
            {
                Console.WriteLine(i + " = " + (char)i);
            }
        }
   
    }
}
