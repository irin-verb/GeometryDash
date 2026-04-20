using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry.Polygons
{
    public class Triangle : GeometryObject
    {
        public double Hight { get; }
        public Direction Direction { get; }
        public Triangle(Point parPosition, Point parMinCoord, Point parMaxCoord, double parHight, Direction parDirection) 
            : base(parPosition, parMinCoord, parMaxCoord, BuildCorners(parPosition, parHight, parDirection))
        {
            Hight = parHight;
            Direction = parDirection;
        }

        public Triangle(Triangle parTr) : base(parTr) 
        {
            Hight = parTr.Hight;
            Direction = parTr.Direction;
        }
        public override GeometryObject Copy() => new Triangle(this);

        protected override bool IsInside(Point parPoint)
            => GeometryUtils.IsPointInTriangle(parPoint, Corners[0], Corners[1], Corners[2]);

        private static IEnumerable<Point> BuildCorners(Point parPosition, double parHight, Direction parDirection)
        {
            double hight = parHight;
            double cotangent = hight / Math.Sqrt(3);
            double hypotenuse = 2 * cotangent;

            switch (parDirection)
            {
                case Direction.Up:
                    return new[]
                    {
                        parPosition,
                        parPosition + new Point(cotangent, hight),
                        parPosition + new Point(hypotenuse, 0)

                    };
                case Direction.Down:
                    return new[]
                    {
                        parPosition,
                        parPosition + new Point(cotangent, -hight),
                        parPosition + new Point(hypotenuse, 0)
                    };
                case Direction.Right:
                    return new[]
                    {   
                        parPosition,
                        parPosition + new Point(0, hypotenuse),
                        parPosition + new Point(hight, cotangent)
                    };
                case Direction.Left:
                    return new[]
                    {
                        parPosition,
                        parPosition + new Point(0, hypotenuse),
                        parPosition + new Point(-hight, cotangent)
                    };
                default:
                    return new[] { parPosition };
            }
        }

    }
}
