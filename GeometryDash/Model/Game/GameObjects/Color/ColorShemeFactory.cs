using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Color
{
    /// <summary>
    /// Фабрика цветовых схем по их типу
    /// </summary>
    public static class ColorSchemeFactory
    {
        /// <summary>
        /// Получить цветовую схему
        /// </summary>
        /// <param name="parType">Тип цветовой схемы</param>
        /// <returns>Цветовая схема</returns>
        /// <exception cref="ArgumentException">Не определенный тип цветовой схемы</exception>
        public static ColorScheme Create(ColorSchemeType parType)
        {
            return parType switch
            {
                ColorSchemeType.Dark => new ColorScheme(
                    "dark",
                    "#FF00FF", //PlayerAndFinishColor
                    "#FF0000", //SpikeAndBorderColor
                    "#00FFFF", //PlatformColor
                    "#FFFFFF", //PortalColor
                    "#808080" //BackgroundColor
                ),

                ColorSchemeType.Light => new ColorScheme(
                    "light",
                    "#8B008B",
                    "#8B0000",
                    "#008B8B",
                    "#000000",
                    "#A9A9A9"
                ),

                _ => throw new ArgumentException()
            };
        }
       
    }
}
/*
Black: #000000
DarkBlue: #00008B
DarkGreen: #006400
DarkCyan: #008B8B
DarkRed: #8B0000
DarkMagenta: #8B008B
DarkYellow: #8B8B00
Gray: #808080
DarkGray: #A9A9A9
Blue: #0000FF
Green: #00FF00
Cyan: #00FFFF
Red: #FF0000
Magenta: #FF00FF
Yellow: #FFFF00
White: #FFFFFF
 */
