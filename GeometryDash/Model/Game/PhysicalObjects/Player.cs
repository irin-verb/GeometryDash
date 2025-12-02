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
        private double _width;
        public double CurrSpeedY { get; private set; }
        public GameMode GameMode { get; private set; } // !

        public Player(Point parPosition, double parWidth, GameMode parMode, Point parMinCoord, Point parMaxCoord) : base(parPosition, parMinCoord, parMaxCoord)
        {
            _width = parWidth;
            GameMode = parMode;
            CurrSpeedY = 0;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();
            Сorners.Add(Position + new Point(_width, 0));
            Сorners.Add(Position + new Point(0, _width));
            Сorners.Add(Position + new Point(_width, _width));
        }

        // setPosition

    }
}
