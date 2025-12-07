using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry
{
    public readonly struct Point
    {
        public double X { get; }
        public double Y { get; }

        public Point(double parX, double parY)
        {
            X = parX;
            Y = parY;
        }

        public static Point operator +(Point parPointA, Point parPointB)
        => new Point(parPointA.X + parPointB.X, parPointA.Y + parPointB.Y);

        public override string ToString()
        {
            return "[" + X.ToString() + "; " + Y.ToString() + "]";
        }

    }
}
