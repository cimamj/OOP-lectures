using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes
{
    internal class RightTriangle
    {
        //public int x1; public int y1;
        //public int x2; public int y2;
        //public int x3; public int y3;
        public Coordinate P1 { get; }
        public Coordinate P2 { get; }
        public Coordinate P3 { get; }

        public RightTriangle(Coordinate p1, Coordinate p2, Coordinate p3)
        {
            P1 = p1;
            P2 = p2;
            P3 = p3;
        }


        public double[] calculateSides()
        {
            double side1 = SideHelper.calculateSide(P1, P2);
            double side2 = SideHelper.calculateSide(P2, P3);
            double side3 = SideHelper.calculateSide(P3, P1);
            return new double[] { side1, side2, side3 };
        }//ZAPRAVO OVO MOZE BITI ISTA METODA KO U SQUARE ALI JE POZOVES VISE PUTA ZA 3 STRAANICE , ORIGINALNO VRACA JEDNU


        public double calculatePerimeter()
        {
            
            double[] sides = calculateSides();
            return sides[0] + sides[1] + sides[2];
        }

        //pp da je donja i liva kateta
        public double calculateSurface()
        {
            double[] sides = calculateSides();

            return (sides[0] * sides[2] /2);

        }
    }
}
