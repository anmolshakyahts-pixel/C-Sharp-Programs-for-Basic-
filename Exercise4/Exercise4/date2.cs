using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Exercise4
{
    internal class date2
    {
        public void d()
        {
            CultureInfo c = CultureInfo.CurrentCulture;
            DateTime dt = new DateTime(2016, 7, 11);
            DayOfWeek dw = dt.DayOfWeek;
            Console.WriteLine($"The day of the week for {dt.ToString("M/d/yyyy", c)} is {dw}.");
        }
    }
}
