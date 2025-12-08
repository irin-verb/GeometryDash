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

        public IReadOnlyList<Point> Corners => _corners;
        public Point Position
        {
            get => _position;
            protected set
            {
                if (!GeometryUtils.IsPointInCoords(value, _minCoord, _maxCoord))
                    throw new ArgumentOutOfRangeException(value.ToString());
                _position = value;
            }
        }

        public GeometryObject(Point parPosition, Point parMinCoord, Point parMaxCoord)
        {
            if (parMinCoord.X == parMaxCoord.X || parMinCoord.Y == parMaxCoord.Y)
                throw new ArgumentException(parMinCoord.ToString() + parMaxCoord.ToString());
            _minCoord = new Point(Math.Min(parMinCoord.X, parMaxCoord.X), Math.Min(parMinCoord.Y, parMaxCoord.Y));
            _maxCoord = new Point(Math.Max(parMinCoord.X, parMaxCoord.X), Math.Max(parMinCoord.Y, parMaxCoord.Y));
            Position = parPosition;
        }

        protected abstract void DefinePoints();
        protected abstract bool IsInside(Point parPoint);

        protected void AddCorner(Point parPoint)
        {
            if (!GeometryUtils.IsPointInCoords(parPoint, _minCoord, _maxCoord))
                throw new ArgumentOutOfRangeException(parPoint.ToString());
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
        private IntersectionType GetCollision(Point parStartP, Point parEndP)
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

        public IntersectionType GetCollision(GeometryObject parObj)
        {
            IntersectionType res = IntersectionType.None;
            IntersectionType intersection;
            var prevP = parObj.Corners[parObj.Corners.Count - 1];
            foreach (Point currP in parObj.Corners)
            {
                intersection = GetCollision(prevP, currP);
                if (intersection > res)
                    res = intersection;
                prevP = currP;
            }
            if (res == IntersectionType.None && (AreCornersInside(parObj) || parObj.AreCornersInside(this)))
                res = IntersectionType.Inside;
            return res;
        }

    }

}
