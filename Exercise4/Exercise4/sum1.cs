using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise4
{
    internal class sum1
    {
        public int nt(int n) {
            if (n <= 1)
            {
                return n;
            }

            return n + nt(n - 1);
        }
    }
}
