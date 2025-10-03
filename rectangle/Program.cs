using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rectangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите ширину");
            int width = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите длину");
            int height = int.Parse(Console.ReadLine());

            Rectangle rectangle = new Rectangle();
            Rectangle rectangle1 = new Rectangle(width, height);

            rectangle.Print("r0");
            rectangle1.Print("r1");
        }
    }
}
