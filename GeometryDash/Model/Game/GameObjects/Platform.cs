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
        public Platform(Platform parPlatf) : base(parPlatf) { }

        public override PlayerIntersectionResult OnPlayerIntersection(Player parPlayer)
        {
            var res = PlayerIntersectionResult.Kill;
            if ((!Collides(parPlayer)) 
                && parPlayer.GameMode.MoveMode == MoveMode.Normal 
                && OnPlatformTop(parPlayer.GameMode.IsGravityReverced))  
            {
                res = PlayerIntersectionResult.Stand;
            }
            return res;
        }

        private bool OnPlatformTop(bool parGravityReverced)
        {
            var quadr = (Quadrangle)Shape;
            var (aQ, bQ) = parGravityReverced ? quadr.GetBottomSide() : quadr.GetTopSide();
            var (minQ, maxQ) = (quadr.MinCoord, quadr.MaxCoord);
            var line = new Line(aQ, bQ, minQ, maxQ);
            return GetIntersection(line) == IntersectionType.Touch;
        }
    }
}
