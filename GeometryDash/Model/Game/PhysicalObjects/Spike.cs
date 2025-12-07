using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;

namespace Model.Game.PhysicalObjects
{
    public class Spike : PhysicalObject
    {
        public double Hight { get; }
        public Direction Direction { get; }

        public Spike(Point parPosition, Point parMinCoord, Point parMaxCoord, double parHight, Direction parDirection) : base(parPosition, parMinCoord, parMaxCoord)
        {
            Hight = parHight;
            Direction = parDirection;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();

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
        }

        public override PointInPoligon GetIntersection(Point parPoint)
        {
            var prevP = Corners[Corners.Count - 1];
            foreach (Point currP in Corners)
            {
                if (GeometryUtils.IsPointTouchesLine(parPoint, prevP, currP))
                    return PointInPoligon.Touch;
                prevP = currP;
            }
            return GeometryUtils.IsPointInTriangle(parPoint, Corners[0], Corners[1], Corners[2]) ?
                PointInPoligon.Inside : PointInPoligon.Outside;
        }


    }
}
