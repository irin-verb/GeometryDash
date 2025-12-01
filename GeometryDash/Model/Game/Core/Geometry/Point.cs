using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Core.Geometry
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
    }
}
