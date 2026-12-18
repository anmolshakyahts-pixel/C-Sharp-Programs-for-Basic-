using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_5
{
    internal class DateTest
    {
        public void TestDate()
        {
            Date d = new Date(10, 12, 2002);
            d.DisplayDate();
            d.Day = 20;
            d.Month = 10;
            d.Year = 2020;
            d.DisplayDate();


        }
    }
}
