using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;

namespace Model.Game.PhysicalObjects
{
    public class Platform : PhysicalObject
    {
        private double _width;
        private double _height;

        public Platform(Point parPosition, Point parMinCoord, Point parMaxCoord, double parWidth, double parHeight) : base(parPosition, parMinCoord, parMaxCoord)
        {
            _width = parWidth;
            _height = parHeight;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();
            Сorners.Add(Position + new Point(_width, 0));
            Сorners.Add(Position + new Point(0, _height));
            Сorners.Add(Position + new Point(_width, _height));
        }

    }
}
