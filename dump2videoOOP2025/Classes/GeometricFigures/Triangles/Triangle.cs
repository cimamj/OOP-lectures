using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.GeometricFigures.Triangles
{
    internal class Triangle : GeometricFigure
    {
        public Coordinate P1 { get; }
        public Coordinate P2 { get; }
        public Coordinate P3 { get; }
        public double side1 { get; }
        public double side2 { get; }
        public double side3 { get; }

        public Triangle(Coordinate p1, Coordinate p2, Coordinate p3)
        {
            P1 = p1;
            P2 = p2;
            P3 = p3;
            side1 = SideHelper.calculateSide(P1, P2);
            side2 = SideHelper.calculateSide(P2, P3);
            side3 = SideHelper.calculateSide(P3, P1);
        }

        public override double CalculatePerimeter()
        {
            return side1 + side2 + side3;
        }
    }
}
