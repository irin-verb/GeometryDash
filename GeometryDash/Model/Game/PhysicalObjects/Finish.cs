using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;

namespace Model.Game.PhysicalObjects
{
    public class Finish : Line
    {
        public Finish(Point parPosition, Point parMinCoord, Point parMaxCoord)
            : base(
                  new Point(parPosition.X, Math.Min(parMinCoord.Y, parMaxCoord.Y)),
                  new Point(parPosition.X, Math.Max(parMinCoord.Y, parMaxCoord.Y)),
                  parMinCoord,
                  parMaxCoord
            )
        {
            DefinePoints();
        }
    }
}
