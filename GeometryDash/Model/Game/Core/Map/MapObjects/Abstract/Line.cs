using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Core.Geometry;

namespace Model.Game.Core.Map.MapObjects.Abstract
{
    public abstract class Line : MapObject
    {
        public Point EndPosition { get; private set; }

        public Line(Point parStartPosition, Point parEndPosition, Point parMinMapPoint, Point parMaxMapPoint) : base(parStartPosition, parMinMapPoint, parMaxMapPoint)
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
