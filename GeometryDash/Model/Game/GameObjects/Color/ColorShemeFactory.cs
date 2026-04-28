using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Color
{
    public static class ColorSchemeFactory
    {
        public static ColorScheme Create(ColorSchemeType type)
        {
            return type switch
            {
                ColorSchemeType.Dark => new ColorScheme(
                    "dark",
                    "#FFFFFF",
                    "#777777",
                    "#777777",
                    "#00FFFF",
                    "#000000"
                ),

                ColorSchemeType.Pastel => new ColorScheme(
                    "pastel",
                    "#FFD1DC",
                    "#C1E1C1",
                    "#C1E1C1",
                    "#AEC6CF",
                    "#FFFACD"
                ),

                ColorSchemeType.Rainbow => new ColorScheme(
                    "rainbow",
                    "#FF0000",
                    "#00FF00",
                    "#00FF00",
                    "#0000FF",
                    "#FFFF00"
                ),

                ColorSchemeType.Cianic => new ColorScheme(
                    "cianic",
                    "#E0FFFF",
                    "#5F9EA0",
                    "#5F9EA0",
                    "#00CED1",
                    "#002B36"
                ),

                _ => throw new ArgumentException()
            };
        }
    }
}
