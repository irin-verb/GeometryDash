using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry.Polygons
{
    /// <summary>
    /// Равносторонний треугольник
    /// </summary>
    public class Triangle : GeometryObject
    {
        /// <summary>
        /// Высота (проведенная к любой из сторон равностороннего треугольника)
        /// </summary>
        public double Hight { get; }

        /// <summary>
        /// Направление
        /// </summary>
        public Direction Direction { get; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Маскимальная точка координатной плоскости</param>
        /// <param name="parHight">Высота, проведенная к стороне</param>
        /// <param name="parDirection">Направление</param>
        public Triangle(Point parPosition, Point parMinCoord, Point parMaxCoord, double parHight, Direction parDirection) 
            : base(parPosition, parMinCoord, parMaxCoord, BuildCorners(parPosition, parHight, parDirection))
        {
            Hight = parHight;
            Direction = parDirection;
        }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parTr">Треугольник</param>
        public Triangle(Triangle parTr) : base(parTr) 
        {
            Hight = parTr.Hight;
            Direction = parTr.Direction;
        }

        /// <summary>
        /// Копировать треугольник
        /// </summary>
        /// <returns>Скопированный треугольник</returns>
        public override GeometryObject Copy() => new Triangle(this);

        /// <summary>
        /// Попадает ли точка в треугольник
        /// </summary>
        /// <param name="parPoint">Точка</param>
        /// <returns>Попадание точки</returns>
        protected override bool IsInside(Point parPoint)
            => GeometryUtils.IsPointInTriangle(parPoint, Corners[0], Corners[1], Corners[2]);


        /// <summary>
        /// Сформировать список вершин треугольника
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parHight">Высота</param>
        /// <param name="parDirection">Направление</param>
        /// <returns>Список вершин</returns>
        private static IEnumerable<Point> BuildCorners(Point parPosition, double parHight, Direction parDirection)
        {
            double hight = parHight;
            double cotangent = hight / Math.Sqrt(3);
            double hypotenuse = 2 * cotangent;

            switch (parDirection)
            {
                case Direction.Up:
                    return new[]
                    {
                        parPosition,
                        parPosition + new Point(cotangent, hight),
                        parPosition + new Point(hypotenuse, 0)

                    };
                case Direction.Down:
                    return new[]
                    {
                        parPosition,
                        parPosition + new Point(cotangent, -hight),
                        parPosition + new Point(hypotenuse, 0)
                    };
                case Direction.Right:
                    return new[]
                    {   
                        parPosition,
                        parPosition + new Point(0, hypotenuse),
                        parPosition + new Point(hight, cotangent)
                    };
                case Direction.Left:
                    return new[]
                    {
                        parPosition,
                        parPosition + new Point(0, hypotenuse),
                        parPosition + new Point(-hight, cotangent)
                    };
                default:
                    return new[] { parPosition };
            }
        }

    }
}
