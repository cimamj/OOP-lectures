using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes
{
    public class Coordinate //trebao public dodati 
    {
        public int X { get; private set; }
        public int Y { get; private set; }

        public Coordinate(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void AddX(int value)
        {
            X += value;
        }

        public void AddY(int value)
        {
            Y += value;
        }

        public void SubtractX(int value)
        {
            X -= value;
        }

        public void SubtractY(int value)
        {
            Y -= value;
        }

    }
}
