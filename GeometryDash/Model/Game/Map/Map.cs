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
        public Point MinPoint { get; } = new Point(0, 0);
        public Point MaxPoint { get; }

        public double Width { get; }
        public double Height { get; }

        public Map(double parWidth, double parHeight)
        {
            Width = parWidth;
            Height = parHeight;
            MaxPoint = new Point(Width, Height);
        }
    }
}
