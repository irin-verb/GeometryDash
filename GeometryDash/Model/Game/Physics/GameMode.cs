using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Color;
using Model.Game.Geometry;

namespace Model.Game.Physics
{
    public class GameMode
    {        
        public double SpeedX { get; private set; }
        public double SpeedJump { get; private set; }
        public double Gravity { get; private set; }
        public bool IsGravityReverced { get; private set; }

        public MoveMode MoveMode { get; private set; }
        public ColorScheme ColorScheme { get; private set; }

        public GameMode(double parSpeedX, double parSpeedJump, double parGravity, bool parIsGravityReverced, MoveMode parMoveMode, ColorScheme parColorScheme)
        {
            if (parSpeedX == 0 || parSpeedJump == 0 || parGravity == 0)
                throw new ArgumentException();

            SpeedX = parSpeedX;
            IsGravityReverced = parIsGravityReverced;
            MoveMode = parMoveMode;
            ColorScheme = parColorScheme;

            Func<double, double> positive = x => x > 0 ? x : -x;
            Func<double, double> negative = x => x < 0 ? x : -x;
            if (parIsGravityReverced)
            {
                SpeedJump = negative(parSpeedJump);
                Gravity = positive(parGravity);
            }
            else
            {
                SpeedJump = positive(parSpeedJump);
                Gravity = negative(parGravity);
            }            
        }

    }
}
