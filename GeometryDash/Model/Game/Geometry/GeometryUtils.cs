using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry
{
    public static class GeometryUtils
    {
        public static bool IsPointTouchesLine(Point parPoint, Point parLineStart, Point parLineEnd) 
        {
            var dx1 = parLineEnd.X - parLineStart.X;
            var dy1 = parLineEnd.Y - parLineStart.Y;
            var dx = parPoint.X - parLineStart.X;
            var dy = parPoint.Y - parLineStart.Y;
            var s = dx1 * dy - dx * dy1;
            return s < Point.EPS;
        }

        public static bool IsPointInTriangle(Point parPoint, Point parA, Point parB, Point parC)
        {
            // Векторы
            double v0x = parC.X - parA.X;
            double v0y = parC.Y - parA.Y;
            double v1x = parB.X - parA.X;
            double v1y = parB.Y - parA.Y;
            double v2x = parPoint.X - parA.X;
            double v2y = parPoint.Y - parA.Y;

            // Скаляры
            double dot00 = v0x * v0x + v0y * v0y;
            double dot01 = v0x * v1x + v0y * v1y;
            double dot02 = v0x * v2x + v0y * v2y;
            double dot11 = v1x * v1x + v1y * v1y;
            double dot12 = v1x * v2x + v1y * v2y;

            double denom = (dot00 * dot11 - dot01 * dot01);

            if (Math.Abs(denom) < 1e-12)
                return false; // треугольник вырожден

            double invDenom = 1.0 / denom;
            double u = (dot11 * dot02 - dot01 * dot12) * invDenom;
            double v = (dot00 * dot12 - dot01 * dot02) * invDenom;
            return (u >= 0) && (v >= 0) && (u + v <= 1);
        }

    }
}
