using Model.Game.GameObjects.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Color
{
    public static class ColorSchemeTypeExtensions
    {
        public static ColorSchemeType ToColorSchemeType(string parStr)
        {
            if (string.IsNullOrWhiteSpace(parStr))
                throw new ArgumentException();

            return parStr.Trim().ToLower() switch
            {
                "dark" => ColorSchemeType.Dark,
                "pastel" => ColorSchemeType.Pastel,
                "rainbow" => ColorSchemeType.Rainbow,
                "cianic" => ColorSchemeType.Cianic,
                _ => throw new ArgumentException($"Unknown color scheme: {parStr}")
            };
        }

    }
}
