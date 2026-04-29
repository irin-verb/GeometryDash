using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Other
{
    /// <summary>
    /// Расширение перечисления режимов перемещения
    /// </summary>
    public static class MoveModeExtencions
    {
        /// <summary>
        /// Конвертировать строку в режим перемещения
        /// </summary>
        /// <param name="parStr">Строковое представление режима перемещения</param>
        /// <returns>Режим перемещения</returns>
        /// <exception cref="ArgumentException">Невалидная входная строка</exception>
        public static MoveMode ToMode(string parStr)
        {
            if (string.IsNullOrWhiteSpace(parStr))
                throw new ArgumentException();

            return parStr.Trim().ToLower() switch
            {
                "normal" => MoveMode.Normal,
                "flight" => MoveMode.Flight,
                _ => throw new ArgumentException()
            };
        }
    }
}
