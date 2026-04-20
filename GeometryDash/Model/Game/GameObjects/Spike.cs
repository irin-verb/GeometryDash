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
    public class Spike : GameObject
    {
        public Spike(Point parPosition, Point parMinCoord, Point parMaxCoord, double parHight, Direction parDirection) 
            : base(new Triangle(parPosition, parMinCoord, parMaxCoord, parHight, parDirection))
        { }
        public Spike(Spike parSpike): base(parSpike) { }

        public override PlayerIntersectionResult OnPlayerIntersection(Player player)
            => PlayerIntersectionResult.Kill;

    }
}
