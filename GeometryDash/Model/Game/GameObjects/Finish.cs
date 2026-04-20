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
    public class Finish : GameObject
    {
        public Finish(Point parPosition, Point parMinCoord, Point parMaxCoord)
            : base(
                  new Line(
                      new Point(parPosition.X, Math.Min(parMinCoord.Y, parMaxCoord.Y)),
                      new Point(parPosition.X, Math.Max(parMinCoord.Y, parMaxCoord.Y)),
                      parMinCoord,
                      parMaxCoord
                      )
                  )
        { }
        public Finish(Finish parFinish) : base(parFinish) { }

        public override PlayerIntersectionResult OnPlayerIntersection(Player player)
            => PlayerIntersectionResult.Win;

    }
}
