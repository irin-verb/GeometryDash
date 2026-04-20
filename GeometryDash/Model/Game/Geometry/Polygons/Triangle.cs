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
        public Triangle(Point parPosition, Point parMinCoord, Point parMaxCoord, double parHight, Direction parDirection) : base(parPosition, parMinCoord, parMaxCoord)
        {
            Hight = parHight;
            Direction = parDirection;
            Initialize();
        }
        public Triangle(Triangle parTr) : base(parTr) 
        {
            Hight = parTr.Hight;
            Direction = parTr.Direction;
        }

        protected override void Initialize()
        {
            ClearCorners();
            AddCorner(Position);

            double hight = Hight;
            double cotangent = hight / Math.Sqrt(3);
            double hypotenuse = 2 * cotangent;

            switch (Direction)
            {
                case Direction.Up:
                    {
                        AddCorner(Position + new Point(cotangent, hight));
                        AddCorner(Position + new Point(hypotenuse, 0));
                        break;
                    }
                case Direction.Down:
                    {
                        AddCorner(Position + new Point(cotangent, -hight));
                        AddCorner(Position + new Point(hypotenuse, 0));
                        break;
                    }
                case Direction.Right:
                    {
                        AddCorner(Position + new Point(0, hypotenuse));
                        AddCorner(Position + new Point(hight, cotangent));
                        break;
                    }
                case Direction.Left:
                    {
                        AddCorner(Position + new Point(0, hypotenuse));
                        AddCorner(Position + new Point(-hight, cotangent));
                        break;
                    }
            }
            FastBounds = Bounds.FromPoints(Corners);
        }

        protected override bool IsInside(Point parPoint)
            => GeometryUtils.IsPointInTriangle(parPoint, Corners[0], Corners[1], Corners[2]);

        public override GeometryObject Copy() => new Triangle(this);
    }
}
