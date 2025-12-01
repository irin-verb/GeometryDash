using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Core.Geometry;

namespace Model.Game.Core.Map.MapObjects.Abstract
{
    public abstract class MapObject
    {
        private Point _position;

        public Point MinMapPoint { get; private set; }
        public Point MaxMapPoint { get; private set; }
        public Point Position
        {
            get => _position;
            protected set
            {
                if (!IsInside(value))
                    throw new MapInizialisationException();
                _position = value;
            }
        }
        public List<Point> Сorners { get; protected set; } = new List<Point>();

        public MapObject(Point parPosition, Point parMinMapPoint, Point parMaxMapPoint)
        {
            if (parMinMapPoint.X == parMaxMapPoint.X || parMinMapPoint.Y == parMaxMapPoint.Y)
                throw new MapInizialisationException();
            MinMapPoint = new Point(Math.Min(parMinMapPoint.X, parMaxMapPoint.X), Math.Min(parMinMapPoint.Y, parMaxMapPoint.Y));
            MaxMapPoint = new Point(Math.Max(parMinMapPoint.X, parMaxMapPoint.X), Math.Max(parMinMapPoint.Y, parMaxMapPoint.Y));
            Position = parPosition;
        }

        public virtual void DefinePoints() => Сorners.Add(Position);

        public bool IsInside(Point parPoint)
            => parPoint.X >= MinMapPoint.X && parPoint.X <= MaxMapPoint.X
            && parPoint.Y >= MinMapPoint.Y && parPoint.Y <= MinMapPoint.Y;
    }

}
