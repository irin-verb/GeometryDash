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
    /// <summary>
    /// Геометрический объект
    /// </summary>
    public abstract class GeometryObject
    {
        /// <summary>
        /// Минимальная точка координатной плоскости
        /// </summary>
        public Point MinCoord { get; }

        /// <summary>
        /// Максимальная точка координатной плоскости
        /// </summary>
        public Point MaxCoord { get; }

        /// <summary>
        /// Координаты
        /// </summary>
        public Point Position { get; }

        /// <summary>
        /// Вершины
        /// </summary>
        public ImmutableArray<Point> Corners { get; }

        /// <summary>
        /// Прямоугольные границы
        /// </summary>
        public Bounds FastBounds { get; }


        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Максимальная точка координатной плоскости</param>
        /// <param name="parCorners">Список вершин</param>
        /// <exception cref="GeometryException">Ошибка геометрии</exception>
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

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parObj">Геометрический объект</param>
        public GeometryObject(GeometryObject parObj)
        {
            Position = parObj.Position;
            MinCoord = parObj.MinCoord;
            MaxCoord = parObj.MaxCoord;
            FastBounds = parObj.FastBounds;
            Corners = parObj.Corners.ToImmutableArray();
        }

        /// <summary>
        /// Копировать объект
        /// </summary>
        /// <returns>Скопированный объект</returns>
        public abstract GeometryObject Copy();

        /// <summary>
        /// Попадает ли точка в геометрический объект
        /// </summary>
        /// <param name="parPoint">Точка</param>
        /// <returns>Попадание точки</returns>
        protected abstract bool IsInside(Point parPoint);

        /// <summary>
        /// Получить тип пересечения с геометрическим объектом
        /// </summary>
        /// <param name="parObj">Геометрический объект</param>
        /// <returns>Тип пересечения</returns>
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

        /// <summary>
        /// Попадают ли все вершины геометрического объекта в данный объект
        /// </summary>
        /// <param name="parObj">Геометрический объект</param>
        /// <returns>Пападание всех вершин</returns>
        private bool AreCornersInside(GeometryObject parObj)
        {
            foreach (Point currP in parObj.Corners)
                if (!IsInside(currP))
                    return false;
            return true;
        }

        /// <summary>
        /// Получить тип пересечения с отрезком
        /// </summary>
        /// <param name="parStartP">Начало отрезка</param>
        /// <param name="parEndP">Конец отрезка</param>
        /// <returns>Тип пересечения</returns>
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

        /// <summary>
        /// Строковое представление
        /// </summary>
        /// <returns>Строка</returns>
        public override string ToString()
        {
            var res = "(" + FastBounds.ToString() + "): ";
            foreach (Point p in Corners)
            {
                res += p.ToString() + " ";
            }
            return res;
        }

    }

}
