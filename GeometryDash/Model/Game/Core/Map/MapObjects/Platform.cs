using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Core.Geometry;
using Model.Game.Core.Map.MapObjects.Abstract;

namespace Model.Game.Core.Map.MapObjects
{
    public class Platform : MapObject
    {
        public double Width { get; private set; }
        public double Height { get; private set; }

        public Platform(Point parPosition, Point parMinMapPoint, Point parMaxMapPoint, double parWidth, double parHeight) : base(parPosition, parMinMapPoint, parMaxMapPoint)
        {
            Width = parWidth;
            Height = parHeight;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();
            Сorners.Add(Position + new Point(Width, 0));
            Сorners.Add(Position + new Point(0, Height));
            Сorners.Add(Position + new Point(Width, Height));
        }

    }
}
