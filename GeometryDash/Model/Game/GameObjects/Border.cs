using Model.Game.GameObjects.Other;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects
{
    public class Border : GameObject
    {
        public Border(Point parPosition, Point parMinCoord, Point parMaxCoord)
            : base(
                  new Line(
                      new Point(Math.Min(parMinCoord.X, parMaxCoord.X), parPosition.Y),
                      new Point(Math.Max(parMinCoord.X, parMaxCoord.X), parPosition.Y),
                      parMinCoord,
                      parMaxCoord
                      )
                  )
        { }
        public Border(Border parBord) : base(parBord) { }

        public override PlayerIntersectionResult OnPlayerIntersection(Player player)
            => PlayerIntersectionResult.Kill;
    }
}
