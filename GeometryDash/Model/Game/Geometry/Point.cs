using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry
{
    /// <summary>
    /// Точка
    /// </summary>
    public readonly struct Point
    {
        /// <summary>
        /// Координата по оси абсцисс
        /// </summary>
        public double X { get; }

        /// <summary>
        /// Координата по оси ординат
        /// </summary>
        public double Y { get; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parX">Координата по оси абсцисс</param>
        /// <param name="parY">Координата по оси ординат</param>
        public Point(double parX, double parY)
        {
            X = parX;
            Y = parY;
        }

        /// <summary>
        /// Сложение двух точек
        /// </summary>
        /// <param name="parPointA">Точка А</param>
        /// <param name="parPointB">Точка Б</param>
        /// <returns>Точка - результат сложения</returns>
        public static Point operator +(Point parPointA, Point parPointB)
        => new Point(parPointA.X + parPointB.X, parPointA.Y + parPointB.Y);

        /// <summary>
        /// Представление в строку
        /// </summary>
        /// <returns>Строка</returns>
        public override string ToString()
        {
            return "[" + X.ToString() + "; " + Y.ToString() + "]";
        }

    }
}
