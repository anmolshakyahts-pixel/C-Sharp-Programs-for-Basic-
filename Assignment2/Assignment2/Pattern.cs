using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2
{
    internal class Pattern
    {
        public void pattern1()
        {
            for (int i = 1; i <= 4; i++)
            {
                int z = i;
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(" " + z + " ");
                    --z;
                }
                Console.WriteLine();
            }
        }

        public void pattern2()
        {
            for (int i = 1; i <= 3; i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    Console.Write(" " + j + " ");
                }
                Console.WriteLine();
            }
        }
        public void pattern3()
        {
            for (int i = 1; i <= 4; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(" * ");
                }
                Console.WriteLine();
            }
        }
        public void pattern4()
        {
            int a = 65;
            for (int i = 1; i <= 3; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(" " + (char)a + " ");
                    a++;

                }
                Console.WriteLine();
            }
        }

        public void pattern5()
        {
            int a = 5;
            for (int i = 5; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(" " + a + " ");
                    --a;
                }
                a = 5;
                Console.WriteLine();
            }
        }

        public void pattern6()
        {
            for (int i = 1; i <= 7; i++)
            {
                if (i <= 4)
                {
                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write("*");
                        if (j < i)
                        {
                            Console.Write(new string(' ', j * 2));
                        }
                    }
                }
                else if (i > 4)
                {
                    int stars = 8 - i;
                    for (int z = 1; z <= stars; z++)
                    {
                        Console.Write("*");
                        if (z < stars)
                        {
                            Console.Write(new string(' ', z * 2));
                        }
                    }
                }

                Console.WriteLine();
            }
        }


    }

    }
