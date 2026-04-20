using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry
{
    public struct Bounds
    {
        public double Left { get; }
        public double Top { get; }
        public double Right { get; }
        public double Bottom { get; }

        public Bounds(double parLeft, double parRight, double parBottom, double parTop)
        {
            Left = parLeft;
            Top = parTop;
            Right = parRight;
            Bottom = parBottom;
        }

        public bool Intersects(Bounds bounds) 
            => Left <= bounds.Right && Right >= bounds.Left && Bottom <= bounds.Top && Top >= bounds.Bottom;

        public (Point Min, Point Max) ToPoints()
            => (new Point(Left, Bottom), new Point(Right, Top));

        public (double Width, double Height) ToSizes()
            => (Math.Abs(Right - Left), Math.Abs(Top - Bottom));

        public static Bounds FromPoints(Point parA, Point parB)
           => new Bounds(Math.Min(parA.X, parB.X), Math.Max(parA.X, parB.X),
               Math.Min(parA.Y, parB.Y), Math.Max(parA.Y, parB.Y));

        public static Bounds FromPoints(IEnumerable<Point> points)
        {
            if (points == null)
                throw new ArgumentNullException(nameof(points));

            using var enumerator = points.GetEnumerator();
            if (!enumerator.MoveNext())
                throw new ArgumentNullException(nameof(points));

            double minX = enumerator.Current.X;
            double maxX = enumerator.Current.X;
            double minY = enumerator.Current.Y;
            double maxY = enumerator.Current.Y;

            while (enumerator.MoveNext())
            {
                var point = enumerator.Current;
                if (point.X < minX) minX = point.X;
                if (point.X > maxX) maxX = point.X;
                if (point.Y < minY) minY = point.Y;
                if (point.Y > maxY) maxY = point.Y;
            }

            return new Bounds(minX, maxX, minY, maxY);
        }

    }
}
