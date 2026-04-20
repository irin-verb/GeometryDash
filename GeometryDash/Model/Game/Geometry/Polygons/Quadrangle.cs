using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry.Polygons
{
    public class Quadrangle : GeometryObject
    {
        public double Width { get; }
        public double Height { get; }

        public Quadrangle(Point parPosition, Point parMinCoord, Point parMaxCoord, double parWidth, double parHeight) 
            : base(parPosition, parMinCoord, parMaxCoord, BuildCorners(parPosition, parWidth, parHeight))
        {
            Width = parWidth;
            Height = parHeight;
        }
        public Quadrangle(Quadrangle parQuadr) : base(parQuadr)
        {
            Width = parQuadr.Width;
            Height = parQuadr.Height;
        }
        public override GeometryObject Copy() => new Quadrangle(this);
        public (Point A, Point B) GetTopSide() => (Position + new Point(0, Height), Position + new Point(Width, Height));
        public (Point A, Point B) GetBottomSide() => (Position, Position + new Point(Width, 0));

        protected override bool IsInside(Point parPoint)
            => GeometryUtils.IsPointInCoords(parPoint, Position, Position + new Point(Width, Height));
        private static IEnumerable<Point> BuildCorners(Point parPosition, double parWidth, double parHight)
        {
            yield return parPosition;
            yield return parPosition + new Point(parWidth, 0);
            yield return parPosition + new Point(0, parHight);
            yield return parPosition + new Point(parWidth, parHight);
        }

    }
}
