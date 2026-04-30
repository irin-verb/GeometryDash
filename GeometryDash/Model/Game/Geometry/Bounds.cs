using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry
{
    /// <summary>
    /// Прямоугольные границы объекта
    /// </summary>
    public struct Bounds
    {
        /// <summary>
        /// Левая граница
        /// </summary>
        public double Left { get; }

        /// <summary>
        /// Верхняя граница
        /// </summary>
        public double Top { get; }

        /// <summary>
        /// Правая граница
        /// </summary>
        public double Right { get; }

        /// <summary>
        /// Нижняя граница
        /// </summary>
        public double Bottom { get; }


        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parLeft">Левая граница</param>
        /// <param name="parRight">Правая граница</param>
        /// <param name="parBottom">НИжняя граница</param>
        /// <param name="parTop">Верзняя граница</param>
        public Bounds(double parLeft, double parRight, double parBottom, double parTop)
        {
            Left = parLeft;
            Top = parTop;
            Right = parRight;
            Bottom = parBottom;
        }

        /// <summary>
        /// Пересекаются ли с границами
        /// </summary>
        /// <param name="bounds">Границы</param>
        /// <returns>Пересечение</returns>
        public bool Intersects(Bounds bounds) 
            => Left <= bounds.Right && Right >= bounds.Left && Bottom <= bounds.Top && Top >= bounds.Bottom;

        /// <summary>
        /// Представление границ в виде минимальной точки координатной плоскости и максимальной точки координатной плоскости
        /// </summary>
        /// <returns>Точки координатной плоскости</returns>
        public (Point Min, Point Max) ToPoints()
            => (new Point(Left, Bottom), new Point(Right, Top));

        /// <summary>
        /// Представление границ в виде ширины и высоты
        /// </summary>
        /// <returns>Размеры границ</returns>
        public (double Width, double Height) ToSizes()
            => (Math.Abs(Right - Left), Math.Abs(Top - Bottom));

        /// <summary>
        /// Получение границ области заданной двумя точками
        /// </summary>
        /// <param name="parA">Первая точка</param>
        /// <param name="parB">Вторая точка</param>
        /// <returns>Границы</returns>
        public static Bounds FromPoints(Point parA, Point parB)
           => new Bounds(Math.Min(parA.X, parB.X), Math.Max(parA.X, parB.X),
               Math.Min(parA.Y, parB.Y), Math.Max(parA.Y, parB.Y));

        /// <summary>
        /// Получение границ области заданной последовательности вершин
        /// </summary>
        /// <param name="points">Последовательность вершин</param>
        /// <returns>Границы</returns>
        /// <exception cref="ArgumentNullException">Пустая последовательность</exception>
        public static Bounds FromPoints(IEnumerable<Point> points)
        {
            if (points == null)
                throw new ArgumentNullException(nameof(points));

            using var enumerator = points.GetEnumerator();
            if (!enumerator.MoveNext())
                throw new ArgumentNullException(nameof(points));

            double minX = enumerator.Current.X;
            double maxX = enumerator.Current.X;
            double minY = enumerator.Current.Y;
            double maxY = enumerator.Current.Y;

            while (enumerator.MoveNext())
            {
                var point = enumerator.Current;
                if (point.X < minX) minX = point.X;
                if (point.X > maxX) maxX = point.X;
                if (point.Y < minY) minY = point.Y;
                if (point.Y > maxY) maxY = point.Y;
            }

            return new Bounds(minX, maxX, minY, maxY);
        }

        /// <summary>
        /// Строковое представление
        /// </summary>
        /// <returns>Строка</returns>
        public override string ToString()
        {
            return "x[" + Left.ToString() + "-" +  Right.ToString() + "] y[" + Bottom.ToString() + "-" + Top.ToString() + "]";
        }

    }
}
