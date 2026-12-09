using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Employee
    {
        public void input()
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Age: ");
            string age = Console.ReadLine();
            Console.WriteLine("Phone: ");
            string phone = Console.ReadLine();
            Console.Write("Email Id: ");
            string email_id = Console.ReadLine();
            Console.Write("Address: ");
            string address = Console.ReadLine();
            Console.WriteLine("Without + oprator: ");
            Console.WriteLine(" Name: {0}  \n Age: {1} \n Phone: {2}  \n Email: {3} \n Address: {4}" , name, age, phone, email_id, address);
            Console.WriteLine("With + oprator: ");
            Console.WriteLine(" Name:  "+name+" \n Age: "+ age+ " \n Phone: "+phone+ " \n Email: " +email_id+" \n Address: " +address);
        }
    }
}
