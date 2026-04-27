using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.GameObjects.Color;
using Model.Game.Geometry;

namespace Model.Game.GameObjects.Other
{
    public class GameMode
    {
        public double SpeedX { get; private set; }
        public double SpeedJump { get; private set; }
        public double Gravity { get; private set; }
        public MoveMode MoveMode { get; private set; }
        public ColorScheme ColorScheme { get; private set; }

        public GameMode(double parSpeedX, double parSpeedJump, double parGravity, MoveMode parMoveMode, ColorScheme parColorScheme)
        {
            if (parSpeedX == 0 || parSpeedJump == 0 || parGravity == 0)
                throw new ArgumentException();

            MoveMode = parMoveMode;
            ColorScheme = parColorScheme;

            SpeedX = parSpeedX > 0 ? parSpeedX : -parSpeedX;
            Gravity = parGravity;
            SpeedJump = -Gravity;
        }
        public GameMode(GameMode parMode)
        {
            MoveMode = parMode.MoveMode;
            ColorScheme = parMode.ColorScheme.Copy();

            SpeedX = parMode.SpeedX;
            Gravity = parMode.Gravity;
            SpeedJump = parMode.SpeedJump;
        }

        public GameMode Copy() => new GameMode(this);

    }
}
