using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            // new Class1();
            //Lab1 o = new Lab1();
            //o.frist();

            //display o = new display();
            //o.display1();
            Calculater o = new Calculater();
            int c;
            do
            {
                Console.WriteLine("1. Addition ");
                Console.WriteLine("2. Subtraction ");
                Console.WriteLine("3.Multiplication ");
                Console.WriteLine("4.Division ");
                Console.WriteLine("5.Exit ");
                Console.WriteLine("Enter the choise: ");
                c = Convert.ToInt32(Console.ReadLine());
                o.menu(c);
                Console.WriteLine();
            } while (c != 5);
            //Average o = new Average();
            //o.input();
            //Rectangle o = new Rectangle();
            //o.area();
            //CelcusTofahrenheit o = new CelcusTofahrenheit();
            //o.cov();
            //SimpleInterest o = new SimpleInterest();
            //o.si();
            //square1 o = new square1();
            //o.input();
            //interchangeVariables o = new interchangeVariables();
            //o.interchange();
            //Employee o = new Employee();
            //o.input();
            //EvenOrOdd o = new EvenOrOdd();
            //Console.WriteLine(o.Check());
            //LargestNumber o = new LargestNumber();
            //o.largest();
            //Largest3Number o = new Largest3Number();
            //o.largest();
            //EligbleVote o = new EligbleVote();
            //o.eligle();
            //LeepYear o = new LeepYear();
            //o.year1();
            //Marks o = new Marks();
            //o.mark();
            //Console.WriteLine("Hello, World!");
            //Console.WriteLine("\t Anmol Shakya");
        }
    }
}

