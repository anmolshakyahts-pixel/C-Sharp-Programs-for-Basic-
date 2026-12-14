using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace ASSS3
{
    internal class ArrayReverse
    {
        public void ar()
        {
            Console.WriteLine("Enter the size of Array: ");
            int size = Convert.ToInt32(Console.ReadLine());
            int[] a = new int[size];
            Console.WriteLine("Enter the Value in the array: ");
            for (int i = 0; i < size; i++)
            {
                a[i]= Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Array in Reverse Order");
            for(int j = size-1; j >= 0; j--)
            {
                Console.Write(a[j]+"  ");
            }
        }

    }
}
