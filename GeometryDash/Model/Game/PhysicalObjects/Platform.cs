using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;

namespace Model.Game.PhysicalObjects
{
    public class Platform : Quadrangle
    {
        public Platform(Point parPosition, Point parMinCoord, Point parMaxCoord, double parWidth, double parHeight) : base(parPosition, parMinCoord, parMaxCoord, parWidth, parHeight) { }

    }
}
