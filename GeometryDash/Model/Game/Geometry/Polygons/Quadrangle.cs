using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry.Polygons
{
    public abstract class Quadrangle : GeometryObject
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

        public override bool IsInside(Point parPoint)
            => parPoint.X >= Position.X && parPoint.X <= Position.X + Width &&
               parPoint.Y >= Position.Y && parPoint.Y <= Position.Y + Height;

    }
}
