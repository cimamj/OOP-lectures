using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes
{
    internal class Square
    {
        //coordinates
        //public int x1; public int y1;
        //public int x2; public int y2;
        //public int x3; public int y3;
        //public int x4; public int y4;
        public Coordinate P1 { get; set; }
        public Coordinate P2 { get; set; }
        public Coordinate P3 { get; set; }
        public Coordinate P4 { get; set; }


        public Square(Coordinate p1, Coordinate p2, Coordinate p3, Coordinate p4)
        {
            P1 = p1;
            P2 = p2;
            P3 = p3;
            P4 = p4;
        }

        //public double calculateSide()
        //{
        //    double side = Math.Sqrt(Math.Pow(P1.X - P2.X, 2) + Math.Pow(P1.Y - P2.Y, 2));
        //    return side;
        //}
        public double calculateSurface()
        {
            double side = SideHelper.calculateSide(P1, P2);
            return side*side;
        }
        
        public double calculatePerimeter()
        {
            double side = SideHelper.calculateSide(P1, P2);
            return side*4;
        }
    }
}
