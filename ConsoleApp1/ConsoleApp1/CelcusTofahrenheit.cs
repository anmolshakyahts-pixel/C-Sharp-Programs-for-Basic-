using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class CelcusTofahrenheit
    { 
        double c;
        public void cov()
        {
            Console.WriteLine("Enter the Celcius: ");
            c = Convert.ToDouble(Console.ReadLine());
            double r = ( c* 9 / 5) + 32;
            Console.WriteLine("Celcius to Fahrenheit:"+ r +"F");
        }

    }
}
