using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map
{
    /// <summary>
    /// Карта
    /// </summary>
    public class Map
    {
        /// <summary>
        /// Минимальная точка координатной плоскости
        /// </summary>
        public Point MinPoint { get; } = new Point(0, 0);

        /// <summary>
        /// Максимальная точка координатной плоскости
        /// </summary>
        public Point MaxPoint { get; }

        /// <summary>
        /// Ширина
        /// </summary>
        public double Width { get; }

        /// <summary>
        /// Высота
        /// </summary>
        public double Height { get; }


        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parHeight">Высота</param>
        public Map(double parWidth, double parHeight)
        {
            Width = parWidth;
            Height = parHeight;
            MaxPoint = new Point(Width, Height);
        }
    }
}
