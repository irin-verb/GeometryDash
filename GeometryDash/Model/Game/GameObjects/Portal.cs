using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.GameObjects.Other;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;

namespace Model.Game.GameObjects
{
    public class Portal : GameObject
    {
        public GameMode GameMode { get; }

        public Portal(Point parPosition, GameMode parMode, Point parMinCoord, Point parMaxCoord)
            : base(
                  new Line (
                      new Point(parPosition.X, Math.Min(parMinCoord.Y, parMaxCoord.Y)),
                      new Point(parPosition.X, Math.Max(parMinCoord.Y, parMaxCoord.Y)),
                      parMinCoord,
                      parMaxCoord
                      )
                  )
        {
            GameMode = parMode;
        }
        public Portal(Portal parPortal) : base(parPortal) 
        {
            GameMode = parPortal.GameMode.Copy();
        }

        public override PlayerIntersectionResult OnPlayerIntersection(Player player)
            => PlayerIntersectionResult.Change;

    }
}
