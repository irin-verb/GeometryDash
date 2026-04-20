using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;

namespace Model.Game.Geometry.Polygons
{
    public class Line : GeometryObject
    {
        public Point EndPosition { get; }

        public Line(Point parStartPosition, Point parEndPosition, Point parMinCoord, Point parMaxCoord) : base(parStartPosition, parMinCoord, parMaxCoord)
        {
            EndPosition = parEndPosition;
            Initialize();
        }
        public Line(Line parLine) : base(parLine)
        {
            EndPosition = parLine.EndPosition;
        }

        protected override void Initialize()
        {
            ClearCorners();
            AddCorner(Position);
            AddCorner(EndPosition);
            FastBounds = Bounds.FromPoints(Position, EndPosition);
        }

        protected override bool IsInside(Point parPoint)
            => GeometryUtils.IsPointCrossLine(parPoint, Position, EndPosition);

        public override GeometryObject Copy() => new Line(this); 
    }
}
