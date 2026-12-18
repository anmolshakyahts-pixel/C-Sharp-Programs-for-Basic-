using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_5
{
    internal class Date
    {
       private int day;
       private int month;
        private int year;
      
        public Date(int day, int month, int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;
        }
        public int Day
        {
            get
            {
                return day;
            }
            set 
            { 
                day = value; 
            }
        }
        public int Month
        {
            get
            {
                return month;
            }
            set
            {
                month = value;
            }
        }
        public int Year
        {
            get
            {
                return year;
            }
            set
            {
                year = value;
            }
        }

        public void DisplayDate()
        {
            Console.WriteLine($"{Day}/{Month}/{Year}");
        }
    }
}
