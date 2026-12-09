using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Exercise4
{
    internal class date1
    {
        public void d()
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            DateTime dateTime = new DateTime(2016, 6, 8,11,49,0);
            DateTime dateonlyvalue = dateTime.Date;
            Console.WriteLine($"Complete date:{dateTime.ToString("M/d/yyyy hh:mm:ss tt", culture)}");
            Console.WriteLine($"Short date:{dateTime.ToString("M/d/yyyy", culture)}");
            Console.WriteLine("Display date using 24-hour clock format:");
            Console.WriteLine(dateonlyvalue.ToString("M/d/yyyy hh:mm tt", culture));
            Console.WriteLine(dateonlyvalue.ToString("MM/dd/yyyy HH:mm", culture));
                


        }
    }
}
