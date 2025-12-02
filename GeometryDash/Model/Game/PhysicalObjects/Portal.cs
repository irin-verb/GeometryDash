using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;
using Model.Game.Physics;

namespace Model.Game.PhysicalObjects
{
    public class Portal : Line
    {
        public GameMode GameMode { get; private set; }

        public Portal(Point parPosition, GameMode parMode, Point parMinCoord, Point parMaxCoord)
            : base(
                  new Point(parPosition.X, Math.Min(parMinCoord.Y, parMaxCoord.Y)),
                  new Point(parPosition.X, Math.Max(parMinCoord.Y, parMaxCoord.Y)),
                  parMinCoord,
                  parMaxCoord
            )
        {
            GameMode = parMode;
            DefinePoints();
        }

    }
}
