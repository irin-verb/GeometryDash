using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Core.Geometry;
using Model.Game.Core.Map.MapObjects.Abstract;

namespace Model.Game.Core.Map.MapObjects
{
    public class Player : MapObject
    {
        public Player(Point parPosition, Point parMinMapPoint, Point parMaxMapPoint) : base(parPosition, parMinMapPoint, parMaxMapPoint)
        {
            DefinePoints();
        }
    }
}
