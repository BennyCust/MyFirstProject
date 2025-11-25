using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x = 3;

            //double a = Math.Pow(x, 2);
            //double b = Math.Sqrt(x);
            //double c = Math.Abs(x);
            double d = Math.Round(x);

            Console.WriteLine(d);

            Console.Beep();
            Console.ReadKey();
        }
    }
}
