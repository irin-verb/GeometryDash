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
    public class Player : GameObject
    {
        // СОСТОЯНИЯ ИГРОКА
        public double CurrSpeedY { get; private set; } = 0;
        public GameMode GameMode { get; private set; }

        public Player(Point parPosition, double parWidth, GameMode parMode, Point parMinCoord, Point parMaxCoord) 
            : base(new Quadrangle(parPosition, parMinCoord, parMaxCoord, parWidth, parWidth))
        {
            GameMode = parMode;
        }
        public Player(Player parPl) : base(parPl)
        {
            CurrSpeedY = parPl.CurrSpeedY;
            GameMode = parPl.GameMode.Copy();
        }

        public void Jump()
        {
            CurrSpeedY = GameMode.SpeedJump;
        }

        public override PlayerIntersectionResult OnPlayerIntersection(Player player)
            => PlayerIntersectionResult.None;

    }
}
