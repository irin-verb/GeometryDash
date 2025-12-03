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
        public double CurrSpeedY { get; private set; } = 0;
        public GameMode GameMode { get; private set; } // !

        public Player(Point parPosition, double parWidth, GameMode parMode, Point parMinCoord, Point parMaxCoord) : base(parPosition, parMinCoord, parMaxCoord)
        {
            _width = parWidth;
            GameMode = parMode;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();
            AddCorner(Position + new Point(_width, 0));
            AddCorner(Position + new Point(0, _width));
            AddCorner(Position + new Point(_width, _width));
        }

        // setPosition

    }
}
