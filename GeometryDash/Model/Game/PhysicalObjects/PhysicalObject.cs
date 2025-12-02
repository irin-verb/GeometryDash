using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;
using Model.Game.Map;

namespace Model.Game.PhysicalObjects
{
    public abstract class PhysicalObject
    {
        private Point _position;
        private Point _minCoord;
        private Point _maxCoord;

        public Point Position
        {
            get => _position;
            protected set
            {
                if (!IsInside(value))
                    throw new ArgumentOutOfRangeException();
                _position = value;
            }
        }
        public List<Point> Сorners { get; protected set; } = new List<Point>();

        public PhysicalObject(Point parPosition, Point parMinCoord, Point parMaxCoord)
        {
            if (parMinCoord.X == parMaxCoord.X || parMinCoord.Y == parMaxCoord.Y)
                throw new ArgumentOutOfRangeException();
            _minCoord = new Point(Math.Min(parMinCoord.X, parMaxCoord.X), Math.Min(parMinCoord.Y, parMaxCoord.Y));
            _maxCoord = new Point(Math.Max(parMinCoord.X, parMaxCoord.X), Math.Max(parMinCoord.Y, parMaxCoord.Y));
            Position = parPosition;
        }

        public virtual void DefinePoints() => Сorners.Add(Position);

        public bool IsInside(Point parPoint)
            => parPoint.X >= _minCoord.X && parPoint.X <= _maxCoord.X
            && parPoint.Y >= _minCoord.Y && parPoint.Y <= _minCoord.Y;
    }

}
