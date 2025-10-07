using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.GeometricFigures.Rectagnles
{
    public class Rectangle : GeometricFigure
    {
       
        public Coordinate P4 { get; set; }
        public double CalculateSurface()

        {
            double width = SideHelper.calculateSide(P1, P2);
            double height = SideHelper.calculateSide(P2, P3);
            return width * height;
        }

        public double CalculatePerimeter()
        {
            double width = SideHelper.calculateSide(P1, P2);
            double height = SideHelper.calculateSide(P2, P3);
            return 2*width + 2*height;
        }
    }
}
