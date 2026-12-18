using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_5
{
    internal class EmployeeTest
    {
        public void TestEmployee()
        {
            Employee e = new Employee("Anmol", "Shakya", 888888);
            Console.WriteLine("Name: "+e.Frist_name+"\nLast: "+ e.Last_name+"\nSalary: "+ e.Salary);
            e.Salary = -9999;
            Console.WriteLine($"{e.Salary}");
            e.Salary = 9999;
            Employee e1 = new Employee("Aman", "Shakya", 888);
            Console.WriteLine("Name: " + e1.Frist_name + "\nLast: " + e1.Last_name + "\nSalary: " + e1.Salary );
            Console.WriteLine("Name: " + e.Frist_name + "\nLast: " + e.Last_name + "\nSalary: " + e.Salary*12 );
            Console.WriteLine("Employee Salary After Raise(10%): ");
            Console.WriteLine("Name: " + e1.Frist_name + "\nLast: " + e1.Last_name + "\nSalary: " +( e1.Salary+(e1.Salary*0.1))*12);
            Console.WriteLine("Name: " + e.Frist_name + "\nLast: " + e.Last_name + "\nSalary: " + (e.Salary + (e.Salary * 0.1))*12);
        }

    }
}
