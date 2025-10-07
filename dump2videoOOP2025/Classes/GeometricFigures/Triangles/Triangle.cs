using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.GeometricFigures.Triangles
{
    public abstract class Triangle : GeometricFigure //doda sam abstract jer nisam dodao implementaciju za getSurface
    {
   
   
        protected double SideA => SideHelper.calculateSide(P1, P2);

        protected double SideB => SideHelper.calculateSide(P2, P3);

        protected double SideC => SideHelper.calculateSide(P3, P1);

        public double CalculatePerimeter()
        {
            return SideA + SideB + SideC;
        }

        public virtual double GetSurface()
        {
            var halfPerimeter = CalculatePerimeter() / 2;
            var surface =  Math.Sqrt(halfPerimeter*(halfPerimeter-SideA)* (halfPerimeter - SideB)* (halfPerimeter - SideC)); 
            return surface;
        }
    }
}
