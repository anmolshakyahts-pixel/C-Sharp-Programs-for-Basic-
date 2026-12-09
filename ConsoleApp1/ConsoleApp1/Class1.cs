namespace ConsoleApp1
{
    internal class Class1
    {
        public Class1()
        {
            int x;// declaration
            x = 123;//initialization
            int y = 321;//declaration + initialization
            int z = x + y;
            int a = 67;
            double b = 77.9;
            bool alive = true;
            char symbol = '@';
            String name = "Anmol Shakya";
            String n = symbol + name;

            // type casting
            int i = 78;
            double j = Convert.ToDouble(i) + 0.67;
            double zi = 855.9;
            int gi = Convert.ToInt32(zi);
            int e = 456;
            String f = Convert.ToString(e);
            String yi = "$";
            char io = Convert.ToChar(yi);
            String tt = "true";
            bool bb = Convert.ToBoolean(tt);

            const double pi = 3.14150;// Imutable , Can not Change for the life of the Program.
            Console.WriteLine(x);
            Console.WriteLine(y);
            Console.WriteLine(z);
            Console.WriteLine("Age :"+ a);
            Console.WriteLine("Height : "+b+"cm" );
            Console.WriteLine("IsAlive :" + alive);
            Console.WriteLine("Your symbol is :" + symbol);
            Console.WriteLine("Your name is: " + n);
            Console.WriteLine(pi);
            Console.WriteLine(j);
            Console.WriteLine(j.GetType());
            Console.WriteLine(gi);
            Console.WriteLine(gi.GetType());
            Console.WriteLine(f);
            Console.WriteLine(f.GetType() );
            Console.WriteLine(io);
            Console.WriteLine(io.GetType() );
            Console.WriteLine(bb);
            Console.WriteLine(bb.GetType() );











        }
    }
}