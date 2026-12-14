using System;
using System.Collections.Generic;
using System.Text;

namespace ASSS3
{
    internal class _2DA
    {
        public void Display2DA()
        {
            Console.WriteLine("Enter the number of rows for array:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number of columns for array:");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Enter the value for element:");
            int[,] arr = new int[a, b];
            for (int i = 0; i < a; i++)
            {
                for (int j = 0; j < b; j++)
                {
              
                    arr[i, j] = Convert.ToInt32(Console.ReadLine());
                }


            }
            Console.WriteLine($"The value you enter for the array is:");
            for (int i = 0; i < a; i++)
            {
                for (int j = 0; j < b; j++)
                {
                    
                    Console.Write(arr[i, j]+"   ");
                }
                Console.WriteLine();

            }
        }
    }
}