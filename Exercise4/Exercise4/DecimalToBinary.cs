using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise4
{
    internal class DecimalToBinary
    {
        public static void db(int n)
        {
            
                if (n > 1)
                {
                    db(n / 2);
                }

                Console.Write(n % 2);
            
        }
    }
}
