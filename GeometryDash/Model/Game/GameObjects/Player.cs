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
        public bool IsAlive { get; private set; } = true;
        public double CurrSpeedY { get; private set; } = 0;
        public GameMode GameMode { get; private set; }

        public Player(Point parPosition, double parWidth, GameMode parMode, Point parMinCoord, Point parMaxCoord) 
            : base(new Quadrangle(parPosition, parMinCoord, parMaxCoord, parWidth, parWidth))
        {
            GameMode = parMode;
        }
        public Player(Player parPl) : base(parPl)
        {
            IsAlive = parPl.IsAlive;
            CurrSpeedY = parPl.CurrSpeedY;
            GameMode = parPl.GameMode.Copy();
        }

        public void ChangeMode(GameMode parMode) 
        { 
            GameMode = parMode;
        }

        public void Kill()
        {
            IsAlive = false;
        }

        public Point Move(double parTime)
        {
            // равномерное по X
            var x = Shape.Position.X + GameMode.SpeedX;
            // равноускоренное по Y
            CurrSpeedY += GameMode.Gravity * parTime;
            var y = Shape.Position.Y + CurrSpeedY * parTime;

            return new Point(x, y);
        } 

        public void Jump()
        {
            CurrSpeedY = GameMode.SpeedJump;
        }

        public override PlayerIntersectionResult OnPlayerIntersection(Player player)
            => PlayerIntersectionResult.None;

    }
}
