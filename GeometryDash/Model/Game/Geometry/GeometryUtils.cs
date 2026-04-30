using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry
{
    /// <summary>
    /// Геометрические утилиты
    /// </summary>
    public static class GeometryUtils
    {
        /// <summary>
        /// Погрешность для сравнения равенства
        /// </summary>
        private static readonly double EPS = 1e-9;

        /// <summary>
        /// Попадает ли точка в координатную плоскость
        /// </summary>
        /// <param name="parPoint">Точка</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Максимальная точка координатной плоскости</param>
        /// <returns>Попадание точки</returns>
        public static bool IsPointInCoords(Point parPoint, Point parMinCoord, Point parMaxCoord)
            => parPoint.X >= parMinCoord.X && parPoint.X <= parMaxCoord.X
            && parPoint.Y >= parMinCoord.Y && parPoint.Y <= parMaxCoord.Y;

        /// <summary>
        /// Попадает ли точка в отрезок
        /// </summary>
        /// <param name="parPoint">Точка</param>
        /// <param name="parLineStart">Начало отрезка</param>
        /// <param name="parLineEnd">Конец отрезка</param>
        /// <returns>Попадание точки</returns>
        public static bool IsPointCrossLine(Point parPoint, Point parLineStart, Point parLineEnd)
        {
            var dx1 = parLineEnd.X - parLineStart.X; 
            var dy1 = parLineEnd.Y - parLineStart.Y; 
            var dx = parPoint.X - parLineStart.X; 
            var dy = parPoint.Y - parLineStart.Y; 
            var s = dx1 * dy - dx * dy1; 
            return Math.Abs(s) < EPS;
        }

        /// <summary>
        /// Попадание точки в треугольник
        /// </summary>
        /// <param name="parPoint">Точка</param>
        /// <param name="parA">Вершина треугольника</param>
        /// <param name="parB">Вершина треугольника</param>
        /// <param name="parC">Вершина треугольника</param>
        /// <returns>Попадание точки</returns>
        public static bool IsPointInTriangle(Point parPoint, Point parA, Point parB, Point parC)
        {
            // метод барицентрических координат
            // Векторы
            double v0x = parC.X - parA.X;
            double v0y = parC.Y - parA.Y;
            double v1x = parB.X - parA.X;
            double v1y = parB.Y - parA.Y;
            double v2x = parPoint.X - parA.X;
            double v2y = parPoint.Y - parA.Y;

            // Скаляры
            double dot00 = v0x * v0x + v0y * v0y;
            double dot01 = v0x * v1x + v0y * v1y;
            double dot02 = v0x * v2x + v0y * v2y;
            double dot11 = v1x * v1x + v1y * v1y;
            double dot12 = v1x * v2x + v1y * v2y;

            double denom = (dot00 * dot11 - dot01 * dot01);
            if (Math.Abs(denom) < EPS)
                return false; // треугольник вырожден

            double invDenom = 1.0 / denom;
            double u = (dot11 * dot02 - dot01 * dot12) * invDenom;
            double v = (dot00 * dot12 - dot01 * dot02) * invDenom;
            return (u >= 0) && (v >= 0) && (u + v <= 1);
        }


        /// <summary>
        /// Пересекаются ли отрезки
        /// </summary>
        /// <param name="parA">Начало первого отрезка</param>
        /// <param name="parB">Конец первого отрезка</param>
        /// <param name="parC">Начало второго отрезка</param>
        /// <param name="parD">Конец второго отрезка</param>
        /// <returns>Пересечение отрезков</returns>
        public static IntersectionType GetLineIntersection(Point parA, Point parB, Point parC, Point parD)
        {
            // Быстрая проверка через ориентации (ориентированные площади)
            double o1 = Orientation(parA, parB, parC);
            double o2 = Orientation(parA, parB, parD);
            double o3 = Orientation(parC, parD, parA);
            double o4 = Orientation(parC, parD, parB);
            // Обычное пересечение
            if (o1 * o2 < 0 && o3 * o4 < 0)
                return IntersectionType.Cross;
            // Особые случаи – точка лежит на отрезке
            if (Math.Abs(o1) < EPS && OnSegment(parA, parB, parC)) return IntersectionType.Touch; // C на AB
            if (Math.Abs(o2) < EPS && OnSegment(parA, parB, parD)) return IntersectionType.Touch; // D на AB
            if (Math.Abs(o3) < EPS && OnSegment(parC, parD, parA)) return IntersectionType.Touch; // A на CD
            if (Math.Abs(o4) < EPS && OnSegment(parC, parD, parB)) return IntersectionType.Touch; // B на CD 
            return IntersectionType.None;
        }

        /// <summary>
        /// Ориентация тройки точек 
        /// </summary>
        /// <param name="parA">Точка</param>
        /// <param name="parB">Точка</param>
        /// <param name="parC">Точка</param>
        /// <returns>Ориентация (>0 – поворот влево, <0 – вправо, =0 — коллинеарны)</returns>
        private static double Orientation(Point parA, Point parB, Point parC)
            => (parB.X - parA.X) * (parC.Y - parA.Y) - (parB.Y - parA.Y) * (parC.X - parA.X);
        // Проверка, что точка p лежит на отрезке AB (при условии коллинеарности)


        /// <summary>
        /// Попадает ли точка в границы отрезка (без проверки коллинеарности!)
        /// </summary>
        /// <param name="parA">Точка отрезка</param>
        /// <param name="parB">Точка отрезка</param>
        /// <param name="parPoint">Проверяемая точка</param>
        /// <returns>Попадание точки в границы отрезка</returns>
        private static bool OnSegment(Point parA, Point parB, Point parPoint)
            => Math.Min(parA.X, parB.X) - EPS <= parPoint.X
            && parPoint.X <= Math.Max(parA.X, parB.X) + EPS
            && Math.Min(parA.Y, parB.Y) - EPS <= parPoint.Y
            && parPoint.Y <= Math.Max(parA.Y, parB.Y) + EPS;
    }

}
