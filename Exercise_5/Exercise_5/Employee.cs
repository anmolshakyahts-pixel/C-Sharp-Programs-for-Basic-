using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_5
{
    internal class Employee
    {
        private string frist_name;
        private string last_name;
        private double salary;
        public Employee(string frist_name, string last_name, double salary)
        {
            this.frist_name = frist_name;
            this.last_name = last_name;
            if (salary > 0)
            {
                this.salary = salary;
            }
            else
            {
                this.salary = 0.0;
            }

        }

        public string Frist_name
        {
            set
            { this.frist_name = value; }
            get
            {
                return frist_name;
            }

            }
        public string Last_name
        {
            set
            {
                this.last_name = value;
            }
            get
            {
                return last_name;
            }
        }
        public double Salary
        {
            set
            {
                if (value > 0.0)
                {
                    this.salary = value;
                }
                else
                {
                    this.salary = 0.0;
                }

            }
            get
            {
                return salary;
            }
        }

    }
}
