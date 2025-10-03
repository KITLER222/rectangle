using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace rectangle
{
    internal class Rectangle
    {
        public int width;
        public int height;

        public Rectangle()
        {
            width = 1;
            height = 1;
        }

        public Rectangle(int w, int h)
        {
            width = w;
            height = h;
        }

        public void Print(string label)
        {
            Console.WriteLine($"{label}: {width} x {height}");
        }
    }
}
