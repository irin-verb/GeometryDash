using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.PhysicalObjects
{
    public class Border : Line
    {
        public Border(Point parPosition, Point parMinCoord, Point parMaxCoord)
            : base(
                  new Point(Math.Min(parMinCoord.X, parMaxCoord.X), parPosition.Y),
                  new Point(Math.Max(parMinCoord.X, parMaxCoord.X), parPosition.Y),
                  parMinCoord,
                  parMaxCoord
            )
        {
            DefinePoints();
        }
    }
}
