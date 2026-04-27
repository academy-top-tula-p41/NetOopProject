using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetOopProject
{
    abstract class Shape
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Shape(int x, int y)
        {
            X = x;
            Y = y;
        }
        public Shape() : this(0, 0) { }

        public abstract double Area();
        public abstract double Perimetr();
    }

    class Circle : Shape
    {
        public double Radius { get; set; }
        public Circle(int x, int y, double radius)
            : base(x, y)
        {
            Radius = radius;
        }

        public Circle(double radius) : this(0, 0, radius) { }

        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }

        public override double Perimetr()
        {
            return 2 * Math.PI * Radius;
        }
    }
}
