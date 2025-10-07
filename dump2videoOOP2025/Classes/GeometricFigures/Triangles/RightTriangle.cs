using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.GeometricFigures.Triangles
{
    internal class RightTriangle : Triangle
    {
   
        public override double GetSurface()
        {
            Console.WriteLine("Right triangle forumla");//ocito je ono iznad zanemareno
            return (SideA * SideB) / 2;

        }
    }
}
