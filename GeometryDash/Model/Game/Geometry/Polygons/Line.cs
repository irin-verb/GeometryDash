using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;

namespace Model.Game.Geometry.Polygons
{
    public abstract class Line : GeometryObject
    {
        public Point EndPosition { get; }

        public Line(Point parStartPosition, Point parEndPosition, Point parMinCoord, Point parMaxCoord) : base(parStartPosition, parMinCoord, parMaxCoord)
        {
            EndPosition = parEndPosition;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();
            AddCorner(EndPosition);
        }

        public override bool IsInside(Point parPoint)
            => GeometryUtils.IsPointCrossLine(parPoint, Position, EndPosition);

    }
}
