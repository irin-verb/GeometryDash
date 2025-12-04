using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;
using Model.Game.Physics;

namespace Model.Game.PhysicalObjects
{
    public class Player : PhysicalObject
    {
        // СОСТОЯНИЯ ИГРОКА
        public double Width { get; private set; }
        public double CurrSpeedY { get; private set; } = 0;
        public GameMode? GameMode { get; private set; } = null;

        public Player(Point parPosition, double parWidth, Point parMinCoord, Point parMaxCoord) : base(parPosition, parMinCoord, parMaxCoord)
        {
            Width = parWidth;
            DefinePoints();
        }

        public Player(Point parPosition, double parWidth, GameMode parMode, Point parMinCoord, Point parMaxCoord) : base(parPosition, parMinCoord, parMaxCoord)
        {
            Width = parWidth;
            GameMode = parMode;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();
            AddCorner(Position + new Point(Width, 0));
            AddCorner(Position + new Point(0, Width));
            AddCorner(Position + new Point(Width, Width));
        }

        public void SetPosition(Point parPosition)
        {
            Position = parPosition;
            DefinePoints();
        }

        public void Jump()
        {
            if (GameMode != null) 
                CurrSpeedY = GameMode.SpeedJump;
        }
    }
}
