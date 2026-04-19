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
        private Bounds _bounds;

        public IReadOnlyList<Point> Corners => _corners;

        public Bounds FastBounds { 
            get => _bounds;
            protected set
            {
                var (min, max) = value.ToPoints();
                if (!GeometryUtils.IsPointInCoords(min, _minCoord, _maxCoord))
                    throw new GeometryException($"{GeometryException.PointOutOfCoords}{min} ({_minCoord} - {_maxCoord})");
                if (!GeometryUtils.IsPointInCoords(max, _minCoord, _maxCoord))
                    throw new GeometryException($"{GeometryException.PointOutOfCoords}{max} ({_minCoord} - {_maxCoord})");
                _bounds = value;
            }
        }
        public Point Position
        {
            get => _position;
            protected set
            {
                if (!GeometryUtils.IsPointInCoords(value, _minCoord, _maxCoord))
                    throw new GeometryException($"{GeometryException.PointOutOfCoords}{value} ({_minCoord} - {_maxCoord})");
                _position = value;
            }
        }

        public GeometryObject(Point parPosition, Point parMinCoord, Point parMaxCoord)
        {
            if (parMinCoord.X == parMaxCoord.X || parMinCoord.Y == parMaxCoord.Y)
                throw new GeometryException($"{GeometryException.InvalidCoords}{parMinCoord} - {parMaxCoord}");
            _minCoord = new Point(Math.Min(parMinCoord.X, parMaxCoord.X), Math.Min(parMinCoord.Y, parMaxCoord.Y));
            _maxCoord = new Point(Math.Max(parMinCoord.X, parMaxCoord.X), Math.Max(parMinCoord.Y, parMaxCoord.Y));
            Position = parPosition;
        }

        protected abstract void Initialize();
        protected abstract bool IsInside(Point parPoint);

        protected void AddCorner(Point parPoint)
        {
            if (!GeometryUtils.IsPointInCoords(parPoint, _minCoord, _maxCoord))
                throw new GeometryException(
                    $"{GeometryException.PointOutOfCoords}{parPoint} ({_minCoord} - {_maxCoord})");
            _corners.Add(parPoint);
        }
        protected void ClearCorners() { _corners.Clear(); }

        private bool AreCornersInside(GeometryObject parObj)
        {
            foreach (Point currP in parObj.Corners)
                if (!IsInside(currP))
                    return false;
            return true;
        }
        private IntersectionType GetIntersection(Point parStartP, Point parEndP)
        {
            IntersectionType res = IntersectionType.None;
            IntersectionType intersection;
            var prevP = Corners[Corners.Count - 1];
            foreach (Point currP in Corners)
            {
                intersection = GeometryUtils.GetLineIntersection(parStartP, parEndP, prevP, currP);
                if (intersection > res) 
                    res = intersection;
                prevP = currP;
            }
            return res;
        }

        public IntersectionType GetIntersection(GeometryObject parObj)
        {
            IntersectionType res = IntersectionType.None;
            IntersectionType intersection;
            var prevP = parObj.Corners[parObj.Corners.Count - 1];
            foreach (Point currP in parObj.Corners)
            {
                intersection = GetIntersection(prevP, currP);
                if (intersection > res)
                    res = intersection;
                prevP = currP;
            }
            if (res == IntersectionType.None && (AreCornersInside(parObj) || parObj.AreCornersInside(this)))
                res = IntersectionType.Inside;
            return res;
        }

        public void SetPosition(Point parPosition)
        {
            var oldPosition = _position;
            _position = parPosition;
            try
            {
                Initialize();
            }
            catch
            {
                _position = oldPosition;
                throw;
            }
            //Position = parPosition;
            //Define();
        }

    }

}
