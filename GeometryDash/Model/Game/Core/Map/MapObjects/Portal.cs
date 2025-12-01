using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Core.Geometry;
using Model.Game.Core.Map.MapObjects.Abstract;

namespace Model.Game.Core.Map.MapObjects
{
    public class Portal : Line
    {
        public GameMode GameMode { get; private set; }

        public Portal(Point parPosition, Point parMinMapPoint, Point parMaxMapPoint)
            : base(
                  new Point(parPosition.X, Math.Min(parMinMapPoint.Y, parMaxMapPoint.Y)),
                  new Point(parPosition.X, Math.Max(parMinMapPoint.Y, parMaxMapPoint.Y)),
                  parMinMapPoint,
                  parMaxMapPoint
            )
        {
            DefinePoints();
        }

    }
}
