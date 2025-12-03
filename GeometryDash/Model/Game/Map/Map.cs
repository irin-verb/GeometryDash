using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map
{
    public class Map
    {
        public Point MinPoint { get; private set; } = new Point(0, 0);
        public Point MaxPoint { get; private set; }

        public double Width { get; private set; }
        public double Height { get; private set; }

        public Map(double parWidth, double parHeight)
        {
            Width = parWidth;
            Height = parHeight;
            MaxPoint = new Point(Width, Height);
        }
    }
}
