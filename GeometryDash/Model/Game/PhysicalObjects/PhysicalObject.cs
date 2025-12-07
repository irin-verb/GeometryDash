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
        private readonly List<Point> _corners = new List<Point>();

        public Point Position
        {
            get => _position;
            protected set
            {
                if (!IsInsideCoords(value))
                    throw new ArgumentOutOfRangeException();
                _position = value;
            }
        }
        public IReadOnlyList<Point> Corners => _corners;

        public PhysicalObject(Point parPosition, Point parMinCoord, Point parMaxCoord)
        {
            if (parMinCoord.X == parMaxCoord.X || parMinCoord.Y == parMaxCoord.Y)
                throw new ArgumentOutOfRangeException();
            _minCoord = new Point(Math.Min(parMinCoord.X, parMaxCoord.X), Math.Min(parMinCoord.Y, parMaxCoord.Y));
            _maxCoord = new Point(Math.Max(parMinCoord.X, parMaxCoord.X), Math.Max(parMinCoord.Y, parMaxCoord.Y));
            Position = parPosition;
        }

        public virtual void DefinePoints() => AddCorner(Position);

        protected bool IsInsideCoords(Point parPoint)
            => parPoint.X >= _minCoord.X && parPoint.X <= _maxCoord.X
            && parPoint.Y >= _minCoord.Y && parPoint.Y <= _minCoord.Y;

        public abstract PointInPoligon GetIntersection(Point parPoint);

        protected void AddCorner(Point parPoint)
        {
            if (!IsInsideCoords(parPoint))
                throw new ArgumentOutOfRangeException();
            _corners.Add(parPoint);
        }

    }

}
