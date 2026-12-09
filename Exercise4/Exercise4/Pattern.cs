using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise4
{
    internal class Pattern
    {
        public void p()
        {
            for (int i = 0; i <=3; i++)
            {
                if (i > 0)
                {
                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write(" ");
                    }
                }
                for(int z = 1; z <= 10; z++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
