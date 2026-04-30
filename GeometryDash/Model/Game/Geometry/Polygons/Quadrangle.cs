using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry.Polygons
{
    /// <summary>
    /// Прямоугольник
    /// </summary>
    public class Quadrangle : GeometryObject
    {
        /// <summary>
        /// Ширина
        /// </summary>
        public double Width { get; }

        /// <summary>
        /// ВЫсота
        /// </summary>
        public double Height { get; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Маскимальная точка координатной плоскости</param>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parHeight">ЫВсота</param>
        public Quadrangle(Point parPosition, Point parMinCoord, Point parMaxCoord, double parWidth, double parHeight) 
            : base(parPosition, parMinCoord, parMaxCoord, BuildCorners(parPosition, parWidth, parHeight))
        {
            Width = parWidth;
            Height = parHeight;
        }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parQuadr">Прямоугольник</param>
        public Quadrangle(Quadrangle parQuadr) : base(parQuadr)
        {
            Width = parQuadr.Width;
            Height = parQuadr.Height;
        }

        /// <summary>
        /// Копировать прямоугольник
        /// </summary>
        /// <returns>Скопированный прямоугольник</returns>
        public override GeometryObject Copy() => new Quadrangle(this);

        /// <summary>
        /// Получить верхнюю сторону прямоугольника
        /// </summary>
        /// <returns>Отрезок</returns>
        public (Point A, Point B) GetTopSide() => (Position + new Point(0, Height), Position + new Point(Width, Height));

        /// <summary>
        /// Получить нижнюю сторону прямоугольника
        /// </summary>
        /// <returns>Отрезок</returns>
        public (Point A, Point B) GetBottomSide() => (Position, Position + new Point(Width, 0));

        /// <summary>
        /// Попадает ли точка в прямоугольник
        /// </summary>
        /// <param name="parPoint">Точка</param>
        /// <returns>Попадание точки</returns>
        protected override bool IsInside(Point parPoint)
            => GeometryUtils.IsPointInCoords(parPoint, Position, Position + new Point(Width, Height));

        /// <summary>
        /// Сформировать список вершин прямоугольника
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parHight">ВЫсота</param>
        /// <returns>Список вершин</returns>
        private static IEnumerable<Point> BuildCorners(Point parPosition, double parWidth, double parHight)
        {
            yield return parPosition;
            yield return parPosition + new Point(parWidth, 0);
            yield return parPosition + new Point(parWidth, parHight);
            yield return parPosition + new Point(0, parHight);
        }

    }
}
