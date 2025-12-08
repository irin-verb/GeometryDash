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
    public class Player : Quadrangle
    {
        // СОСТОЯНИЯ ИГРОКА
        public double CurrSpeedY { get; private set; } = 0;
        public GameMode GameMode { get; private set; }

        public Player(Point parPosition, double parWidth, GameMode parMode, Point parMinCoord, Point parMaxCoord) : base(parPosition, parMinCoord, parMaxCoord, parWidth, parWidth)
        {
            GameMode = parMode;
            DefinePoints();
        }

        public void SetPosition(Point parPosition)
        {
            Position = parPosition;
            // СТЕРЕТЬ ТОЧКИ
            DefinePoints();
        }

        public void Jump()
        {
            CurrSpeedY = GameMode.SpeedJump;
        }


    }
}
