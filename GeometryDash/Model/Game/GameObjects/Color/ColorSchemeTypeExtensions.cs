using Model.Game.GameObjects.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Color
{
    /// <summary>
    /// Расширение перечисления видов цветовых схем
    /// </summary>
    public static class ColorSchemeTypeExtensions
    {
        /// <summary>
        /// Конвертировать тип цветовой схемы из строки-названия
        /// </summary>
        /// <param name="parStr">Строковое представление названия</param>
        /// <returns>Тип цветовой схемы</returns>
        /// <exception cref="ArgumentException">Невалидная входная строка</exception>
        public static ColorSchemeType ToColorSchemeType(string parStr)
        {
            if (string.IsNullOrWhiteSpace(parStr))
                throw new ArgumentException();

            return parStr.Trim().ToLower() switch
            {
                "dark" => ColorSchemeType.Dark,
                "light" => ColorSchemeType.Light,
                _ => throw new ArgumentException($"Unknown color scheme: {parStr}")
            };
        }

    }
}
