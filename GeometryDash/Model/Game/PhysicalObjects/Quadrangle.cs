using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.PhysicalObjects
{
    public class Quadrangle : PhysicalObject
    {
        public double Width { get; }
        public double Height { get; }

        public Quadrangle(Point parPosition, Point parMinCoord, Point parMaxCoord, double parWidth, double parHeight) : base(parPosition, parMinCoord, parMaxCoord)
        {
            Width = parWidth;
            Height = parHeight;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();
            AddCorner(Position + new Point(Width, 0));
            AddCorner(Position + new Point(0, Height));
            AddCorner(Position + new Point(Width, Height));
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
            return
                parPoint.X >= Position.X && parPoint.X <= Position.X + Width &&
                parPoint.Y >= Position.Y && parPoint.Y <= Position.Y + Height ?
                PointInPoligon.Inside : PointInPoligon.Outside;
        }
    }
}
