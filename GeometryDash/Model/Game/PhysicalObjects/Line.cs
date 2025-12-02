using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;

namespace Model.Game.PhysicalObjects
{
    public abstract class Line : PhysicalObject
    {
        public Point EndPosition { get; private set; }

        public Line(Point parStartPosition, Point parEndPosition, Point parMinCoord, Point parMaxCoord) : base(parStartPosition, parMinCoord, parMaxCoord)
        {
            EndPosition = parEndPosition;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();
            Сorners.Add(EndPosition);
        }

    }
}
