using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise4
{
    internal class Fib
    {
        public void f()
        {
            Console.WriteLine("Enter the number: ");
            int x = Convert.ToInt32(Console.ReadLine());
            int a=0,b=1; 
            for (int i = 0; i < x; i++)
            {
               
                Console.Write(a+ " ");
                int next = a + b;
                a = b;
                b = next;
            }
        }
        public void g(int n,int a =0,int b =1) {
            if (n <= 0)
            {
                Console.WriteLine();
                return;
            }
            Console.Write(a);
            if (n > 1)
                Console.Write(", ");

            g(n - 1, b, a + b);

        }
    }
}
