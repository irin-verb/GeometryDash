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

        public Quadrangle(Point parPosition, Point parMinCoord, Point parMaxCoord, double parWidth, double parHeight) : base(parPosition, parMinCoord, parMaxCoord)
        {
            Width = parWidth;
            Height = parHeight;
            Initialize();
        }

        protected override void Initialize()
        {
            ClearCorners();
            AddCorner(Position);
            AddCorner(Position + new Point(Width, 0));
            AddCorner(Position + new Point(0, Height));
            AddCorner(Position + new Point(Width, Height));
            FastBounds = Bounds.FromPoints(Corners);
        }

        protected override bool IsInside(Point parPoint)
            => GeometryUtils.IsPointInCoords(parPoint, Position, Position + new Point(Width, Height));

    }
}
