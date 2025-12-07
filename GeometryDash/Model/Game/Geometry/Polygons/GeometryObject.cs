using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;
using Model.Game.Map;

namespace Model.Game.Geometry.Polygons
{
    public abstract class GeometryObject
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
                    throw new ArgumentOutOfRangeException(value.ToString());
                _position = value;
            }
        }
        public IReadOnlyList<Point> Corners => _corners;

        public GeometryObject(Point parPosition, Point parMinCoord, Point parMaxCoord)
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
            && parPoint.Y >= _minCoord.Y && parPoint.Y <= _maxCoord.Y;

        public abstract bool IsInside(Point parPoint);

        public bool AreCornersInside(GeometryObject parObj)
        {
            foreach (Point currP in parObj.Corners)
                if (IsInside(currP))
                    return true;
            return false;
        }

        public bool IsCrossed(GeometryObject parObj)
        {
            var prevP = parObj.Corners[parObj.Corners.Count - 1];
            foreach (Point currP in parObj.Corners)
            {
                if (IsCrossed(prevP, currP))
                    return true;
                prevP = currP;
            }
            return AreCornersInside(parObj) || parObj.AreCornersInside(this);
        }

        private bool IsCrossed(Point parStartP, Point parEndP)
        {
            var prevP = Corners[Corners.Count - 1];
            foreach (Point currP in Corners)
            {
                if (GeometryUtils.IsLineCrossLine(parStartP, parEndP, prevP, currP))
                    return true;
                prevP = currP;
            }
            return false;
        }

        protected void AddCorner(Point parPoint)
        {
            if (!IsInsideCoords(parPoint))
                throw new ArgumentOutOfRangeException(parPoint.ToString());
            _corners.Add(parPoint);
        }

    }

}
