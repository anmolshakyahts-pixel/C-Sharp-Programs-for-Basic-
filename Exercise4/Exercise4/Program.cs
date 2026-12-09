using System;

namespace Exercise4
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            //Console.WriteLine("Enter 2 numbers : ");
            //int x = Convert.ToInt32(Console.ReadLine());
            //int y = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine(sum.add(x, y));
            //Pattern n = new Pattern();
            //n.p();
            //Fib f = new Fib();
            ////f.f();
            //f.g(5);
            //sum1 s = new sum1();
            //int x = s.nt(10);
            //Console.WriteLine(x);

            //DecimalToBinary.db(6798);
            //Parameter p = new Parameter();
            //p.peri(10, (int)Parameter.shapes.Square);
            //date1 d = new date1();
            //d.d();
            //date2 d = new date2();
            //d.d();

            Employee e = new Employee();
            Employee.Emp[] n = new Employee.Emp[2];
            n[0].name = "H.Rana";
            n[0].d = 05;
            n[0].m = 02;
            n[0].age = 58;
            n[1].name = "S.Mathur";
            n[1].d = 04;
            n[1].m = 09;
            n[1].age = 59;
            for (int i = 0; i <= 1; i++)
            {
                Console.WriteLine("Name of the employee: " + n[i].name);
                Console.WriteLine("Input day of the birth: " + n[i].d);
                Console.WriteLine("Input month of the birth: " + n[i].m);
                Console.WriteLine("Input year for the birth: " + n[i].age);
                Console.WriteLine();
            }



        }
    }
}
