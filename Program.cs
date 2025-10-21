using System;
namespace morkovka
{
    class Program
    {
        static void Main(string[] args)
        {
            int a;
            int x;
            int t;
            double b;
            double c;
            Console.WriteLine("input a");
            a = int.Parse(Console.ReadLine());
            if (a < 0)
            {
                Console.WriteLine("please input normal a and retry");
            }
            while (a < 0)
            {
                a = int.Parse(Console.ReadLine());

                if (a < 0)
                {
                    Console.WriteLine("try again please");
                }
            }
            Console.WriteLine("thank you! go next!");
            Console.WriteLine("input x");
            x = int.Parse(Console.ReadLine());
            if (x < 0)
            {
                Console.WriteLine("please input normal a and retry");
            }
            while (x < 0)
            {
                x = int.Parse(Console.ReadLine());

                if (x < 0)
                {
                    Console.WriteLine("try again please");
                }
            }
            Console.WriteLine("thank you! go next!");
            Console.WriteLine("input t");
            t = int.Parse(Console.ReadLine());
            if (t < 0)
            {
                Console.WriteLine("please input normal a and retry");
            }
            while (t < 0)
            {
                t = int.Parse(Console.ReadLine());

                if (t < 0)
                {
                    Console.WriteLine("try again please");
                }
            }
            Console.WriteLine("excellent!");
            int result = a * x * t + a + (a + x * t);
            Console.WriteLine("a * x * t + a + (a + x * t) = " + result);
            Console.ReadLine();
            Console.WriteLine("task2");
            Console.WriteLine();
            Console.WriteLine("input b");
            b = double.Parse(Console.ReadLine());
            Console.WriteLine("thank you! now input c!");
            c = double.Parse(Console.ReadLine());
            double resultt = a + x / t + b - c;
            double resulttt = a * a + x + c * a - b / x;
            Console.WriteLine(" a + x / t + b - c = " + resultt);
            Console.WriteLine("a*a+x+c*a-b/x = " + resulttt);
            Console.ReadLine();
            Console.WriteLine("thats all!");

        }
    }
}


