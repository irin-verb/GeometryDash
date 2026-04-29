using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;

namespace Model.Game.Geometry.Polygons
{
    /// <summary>
    /// Отрезок
    /// </summary>
    public class Line : GeometryObject
    {
        /// <summary>
        /// Координаты конца отрезка
        /// </summary>
        public Point EndPosition { get; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parStartPosition">Координаты начала отрезка</param>
        /// <param name="parEndPosition">Координаты конца отрезка</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Маскимальная точка координатной плоскости</param>
        public Line(Point parStartPosition, Point parEndPosition, Point parMinCoord, Point parMaxCoord) 
            : base(parStartPosition, parMinCoord, parMaxCoord, new[] { parStartPosition, parEndPosition })
        {
            EndPosition = parEndPosition;
        }

        /// <summary>
        /// Конструктор копирвоания
        /// </summary>
        /// <param name="parLine">Отрезок</param>
        public Line(Line parLine) : base(parLine)
        {
            EndPosition = parLine.EndPosition;
        }

        /// <summary>
        /// Попадает ли точка в отрезок
        /// </summary>
        /// <param name="parPoint">Точка</param>
        /// <returns>Попадание точки</returns>
        protected override bool IsInside(Point parPoint)
            => GeometryUtils.IsPointCrossLine(parPoint, Position, EndPosition);

        /// <summary>
        /// Копировать отрезок
        /// </summary>
        /// <returns>Скопированный отрезок</returns>
        public override GeometryObject Copy() => new Line(this);

    }
}
