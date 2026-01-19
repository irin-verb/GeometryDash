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
    public class Platform : GameObject
    {
        public Platform(Point parPosition, Point parMinCoord, Point parMaxCoord, double parWidth, double parHeight) 
            : base(new Quadrangle(parPosition, parMinCoord, parMaxCoord, parWidth, parHeight))
        { }

        public override PlayerIntersectionResult OnPlayerIntersection(Player player)
            // Stand ИЛИ Kill
    }
}
