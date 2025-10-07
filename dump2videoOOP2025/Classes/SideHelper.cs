using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes
{
    public static class SideHelper
    {
        public static double calculateSide(Coordinate P1, Coordinate P2)
        {
            double side = Math.Sqrt(Math.Pow(P1.X - P2.X, 2) + Math.Pow(P1.Y - P2.Y, 2));
            return side;
        }
    }
}
