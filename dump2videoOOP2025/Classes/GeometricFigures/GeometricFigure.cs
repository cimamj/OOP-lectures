using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.GeometricFigures //ode bitno promjeniti ime foldera, nesmi biti isto kao klasa mozda i ne mora jer dolje mi se za vehicle ne zali
{
    public abstract class GeometricFigure
    {
        public Coordinate P1 { get; set; }
        public Coordinate P2 { get; set; }
        public Coordinate P3 { get; set; }
        //public abstract double CalculateSurface();
        //public abstract double CalculatePerimeter();


    }
}
