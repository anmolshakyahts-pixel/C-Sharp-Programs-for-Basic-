using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_5
{
    internal class Calculator
    {
        private double num1;
        private double num2;
         void sum()
        {
            Console.WriteLine("Enter the number:");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number:");
            num2 =Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Addition of {num1} and {num2} is: {num1 + num2}");
        }
         void sub()
        {
            Console.WriteLine("Enter the number:");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number:");
            num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Subtraction of {num1} and {num2} is: {num1 - num2}");
        }
         void Multiplication()
        {
            Console.WriteLine("Enter the number:");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number:");
            num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Multiplication of {num1} and {num2} is: {num1 * num2}");
        }
         void Division()
        {
            Console.WriteLine("Enter the number:");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number:");
            num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Division of {num1} and {num2} is: {num1 / num2}");
        }
         void Modulus()
        {
            Console.WriteLine("Enter the number:");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number:");
            num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Modulus of {num1} and {num2} is: {num1 % num2}");
        }
        public void TestCalculator()
        {
            Calculator c = new Calculator();
            int ch;
           
            do
            {
                Console.WriteLine("1. Addition");
                Console.WriteLine("2. Subtraction");
                Console.WriteLine("3. Multiplication");
                Console.WriteLine("4. Division");
                Console.WriteLine("5. Modulus");
                Console.WriteLine("6. Exit");
                Console.WriteLine("Enter your choice:");
                ch = Convert.ToInt32(Console.ReadLine());
                switch (ch)
                {
                    case 1:
                        c.sum();
                        break;
                    case 2:
                        c.sub();
                        break;
                    case 3:
                        c.Multiplication();
                        break;
                    case 4:
                        c.Division();
                        break;
                    case 5:
                        c.Modulus();
                        break;
                    default:
                        Console.WriteLine("----Exit----");
                        break;
                }
            } while (ch<=5);

        }
    }
}
