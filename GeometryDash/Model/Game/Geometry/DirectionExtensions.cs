using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry
{
    /// <summary>
    /// Расширение перечесления направлений
    /// </summary>
    public static class DirectionExtensions
    {
        /// <summary>
        /// Конвертировать строку в направление
        /// </summary>
        /// <param name="parStr">Строковое представлние направления</param>
        /// <returns>Направление</returns>
        /// <exception cref="ArgumentException">Невалидная строка</exception>
        public static Direction ToDirection(string parStr)
        {
            if (string.IsNullOrWhiteSpace(parStr))
                throw new ArgumentException();

            return parStr.Trim().ToLower() switch
            {
                "up" => Direction.Up,
                "down" => Direction.Down,
                "left" => Direction.Left,
                "right" => Direction.Right,
                _ => throw new ArgumentException()
            };
        }
    }

    /// <summary>
    /// Расширение перечесления направлений
    /// </summary>
    public static class CopyOfDirectionExtensions
    {
        /// <summary>
        /// Конвертировать строку в направление
        /// </summary>
        /// <param name="parStr">Строковое представлние направления</param>
        /// <returns>Направление</returns>
        /// <exception cref="ArgumentException">Невалидная строка</exception>
        public static Direction ToDirection(string parStr)
        {
            if (string.IsNullOrWhiteSpace(parStr))
                throw new ArgumentException();

            return parStr.Trim().ToLower() switch
            {
                "up" => Direction.Up,
                "down" => Direction.Down,
                "left" => Direction.Left,
                "right" => Direction.Right,
                _ => throw new ArgumentException()
            };
        }
    }
}
