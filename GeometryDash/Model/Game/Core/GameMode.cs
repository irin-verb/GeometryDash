using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Core.Geometry;

namespace Model.Game.Core
{
    public class GameMode
    {
        public double VelocityX { get; private set; }
        public double VelocityJump { get; private set; }
        public double Gravity { get; private set; }

        public Direction GravityDirection { get; private set; }


    }
}
