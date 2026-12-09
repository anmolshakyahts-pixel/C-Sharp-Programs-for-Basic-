using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Calculater
    {
        int x = 0, y=0;
         int add()
        {
            return x + y;
        }
         int sub()
        {
            return x - y;
        }
         int multiplication()
        {
            return x*y;
        }
         int division()
        { 
            return x / y;
        }
        public void menu(int c)
        {
            switch (c)
            {
                case 1:
                    Console.WriteLine("Enter the number x and y: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    y = Convert.ToInt32(Console.ReadLine());
                    int r = add();
                    Console.WriteLine("Total Sum:{0} ",r);
                    break;
                case 2:
                    Console.WriteLine("Enter the number x and y: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    y = Convert.ToInt32(Console.ReadLine());
                    int s = sub();
                    Console.WriteLine("Subtraction:{0} ", s);
                    break;
                case 3:
                    Console.WriteLine("Enter the number x and y: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    y = Convert.ToInt32(Console.ReadLine());
                    int m = multiplication();
                    Console.WriteLine("Multiplication:{0} ", m);
                    break;
                case 4:
                    Console.WriteLine("Enter the number x and y: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    y = Convert.ToInt32(Console.ReadLine());
                    int d = division();
                    Console.WriteLine("Division:{0} ", d);
                    break;
                case 5:
                    Console.WriteLine("_______Exit________");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("You Enter the Worng number");
                    break;

            }
        }
    }
}
