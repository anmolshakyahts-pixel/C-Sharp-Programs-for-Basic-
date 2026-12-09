using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2
{
    internal class SumCube
    {
        int r;
        public void cub()
        {
            Console.WriteLine("Enter the number: ");
            int n = Convert.ToInt32(Console.ReadLine());
            r = (2 * n * n * (n + 1) * (n + 1));
            Console.WriteLine("Sum os Cube: " + r);
        }
    }
}
