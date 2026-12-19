using System;
namespace Exercise_6
{
    class Program
    {
        public static void Main(string[] args)
        {
            //Rectangle r1 = new Rectangle();
            //Console.WriteLine("Default Rectangle:");
            //r1.show();
            //Rectangle r2 = new Rectangle(5);
            //Console.WriteLine("One Argument:");
            //r2.show();
            //Rectangle r3 = new Rectangle(5, 10);
            //Console.WriteLine("Two Arguments:");
            //r3.show();
            //TestDemo t1 = new TestDemo();
            //t1.testdemo();
            IShape[] s =
            {
                new Cube(),
                new Circle()
            };
            foreach(IShape i in s)
            {
                
                Console.WriteLine($"Volume: {i.volume()}, Area: {i.Area()}");
            }

        }
    }
}