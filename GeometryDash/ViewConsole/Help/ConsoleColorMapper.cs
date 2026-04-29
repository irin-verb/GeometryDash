using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewConsole.Help
{
    /// <summary>
    /// Конвертер hex-цвета в ближайший подходящий консольный цвет
    /// </summary>
    public static class ConsoleColorMapper
    {
        /// <summary>
        /// Кэш цветов
        /// </summary>
        private static readonly Dictionary<string, ConsoleColor> _cache = new();

        /// <summary>
        /// Словарь соответствия консольных цветов эталонным цветам rgb
        /// </summary>
        private static readonly Dictionary<ConsoleColor, (int R, int G, int B)> _consoleColors =
            new()
            {
                [ConsoleColor.Black] = (0, 0, 0),
                [ConsoleColor.DarkBlue] = (0, 0, 139),
                [ConsoleColor.DarkGreen] = (0, 100, 0),
                [ConsoleColor.DarkCyan] = (0, 139, 139),
                [ConsoleColor.DarkRed] = (139, 0, 0),
                [ConsoleColor.DarkMagenta] = (139, 0, 139),
                [ConsoleColor.DarkYellow] = (169, 169, 0),
                [ConsoleColor.Gray] = (192, 192, 192),
                [ConsoleColor.DarkGray] = (128, 128, 128),
                [ConsoleColor.Blue] = (0, 0, 255),
                [ConsoleColor.Green] = (0, 255, 0),
                [ConsoleColor.Cyan] = (0, 255, 255),
                [ConsoleColor.Red] = (255, 0, 0),
                [ConsoleColor.Magenta] = (255, 0, 255),
                [ConsoleColor.Yellow] = (255, 255, 0),
                [ConsoleColor.White] = (255, 255, 255)
            };

        /// <summary>
        /// Конвертация hex-цвета в rgb-представление
        /// </summary>
        /// <param name="parHex">Hex-представлние цвета</param>
        /// <returns>Rgb-представление цвета</returns>
        /// <exception cref="ArgumentException">Невалидное hex-представление</exception>
        private static (int R, int G, int B) ParseHex(string parHex)
        {
            if (parHex.StartsWith("#"))
                parHex = parHex.Substring(1);
            if (parHex.Length != 6)
                throw new ArgumentException($"Invalid hex color: {parHex}");
            int r = Convert.ToInt32(parHex.Substring(0, 2), 16);
            int g = Convert.ToInt32(parHex.Substring(2, 2), 16);
            int b = Convert.ToInt32(parHex.Substring(4, 2), 16);
            return (r, g, b);
        }

        /// <summary>
        /// Евклидово расстояние между двумя цветами
        /// </summary>
        /// <param name="parColorA">Первый rgb-цвет</param>
        /// <param name="parColorB">Второй rgb-цвет</param>
        /// <returns>Расстояние</returns>
        private static double Distance((int R, int G, int B) parColorA, (int R, int G, int B) parColorB)
        {
            int dr = parColorA.R - parColorB.R;
            int dg = parColorA.G - parColorB.G;
            int db = parColorA.B - parColorB.B;
            return dr * dr + dg * dg + db * db; 
        }

        /// <summary>
        /// Определить ближайший подходящий консольный цвет
        /// </summary>
        /// <param name="parHex">Hex-цвет</param>
        /// <returns>Консольный цвет</returns>
        public static ConsoleColor GetClosestConsoleColor(string parHex)
        {
            if (_cache.TryGetValue(parHex, out var cached))
                return cached;

            var target = ParseHex(parHex);
            ConsoleColor bestColor = ConsoleColor.White;
            double bestDistance = double.MaxValue;
            foreach (var kv in _consoleColors)
            {
                var dist = Distance(target, kv.Value);
                if (dist < bestDistance)
                {
                    bestDistance = dist;
                    bestColor = kv.Key;
                }
            }
            _cache[parHex] = bestColor;
            return bestColor;
        }
    }
}
