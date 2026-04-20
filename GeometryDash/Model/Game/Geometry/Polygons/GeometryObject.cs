using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;
using Model.Game.Map;

namespace Model.Game.Geometry.Polygons
{
    public abstract class GeometryObject
    {
        public Point MinCoord { get; }
        public Point MaxCoord { get; }
        public Point Position { get; }
        public ImmutableArray<Point> Corners { get; }
        public Bounds FastBounds { get; }

   
        public GeometryObject(Point parPosition, Point parMinCoord, Point parMaxCoord, IEnumerable<Point> parCorners)
        {
            // коорд плоскость
            if (parMinCoord.X == parMaxCoord.X || parMinCoord.Y == parMaxCoord.Y)
                throw new GeometryException($"{GeometryException.InvalidCoords}{parMinCoord} - {parMaxCoord}");
            MinCoord = new Point(Math.Min(parMinCoord.X, parMaxCoord.X), Math.Min(parMinCoord.Y, parMaxCoord.Y));
            MaxCoord = new Point(Math.Max(parMinCoord.X, parMaxCoord.X), Math.Max(parMinCoord.Y, parMaxCoord.Y));
            
            // позиция
            if (!GeometryUtils.IsPointInCoords(parPosition, MinCoord, MaxCoord))
                throw new GeometryException($"{GeometryException.PointOutOfCoords}{parPosition} ({MinCoord} - {MaxCoord})");
            Position = parPosition;
            
            // вершины
            var cornerArray = parCorners.ToImmutableArray();
            if (cornerArray.Length == 0)
                throw new GeometryException(GeometryException.NoCorners);
            foreach (var p in cornerArray)
            {
                if (!GeometryUtils.IsPointInCoords(p, MinCoord, MaxCoord))
                    throw new GeometryException($"{GeometryException.PointOutOfCoords}{p} ({MinCoord} - {MaxCoord})");
            }
            Corners = cornerArray;

            // прямоугольные границы
            FastBounds = Bounds.FromPoints(Corners);
        }

        public GeometryObject(GeometryObject parObj)
        {
            Position = parObj.Position;
            MinCoord = parObj.MinCoord;
            MaxCoord = parObj.MaxCoord;
            FastBounds = parObj.FastBounds;
            Corners = parObj.Corners.ToImmutableArray();
        }
        public abstract GeometryObject Copy();
        protected abstract bool IsInside(Point parPoint);

        public IntersectionType GetIntersection(GeometryObject parObj)
        {
            // грубая проверка
            if (!FastBounds.Intersects(parObj.FastBounds))
                return IntersectionType.None;

            // основная проверка
            IntersectionType res = IntersectionType.None;
            IntersectionType intersection;
            var prevP = parObj.Corners[parObj.Corners.Length - 1];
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
            var prevP = Corners[Corners.Length - 1];
            foreach (Point currP in Corners)
            {
                intersection = GeometryUtils.GetLineIntersection(parStartP, parEndP, prevP, currP);
                if (intersection > res) 
                    res = intersection;
                prevP = currP;
            }
            return res;
        }

    }

}
