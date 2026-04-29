using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewConsole.Help
{
    public static class ConsoleColorMapper
    {
        private static readonly Dictionary<string, ConsoleColor> _cache = new();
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

        
        //Евклидово расстояние
        private static double Distance((int R, int G, int B) parColorA, (int R, int G, int B) parColorB)
        {
            int dr = parColorA.R - parColorB.R;
            int dg = parColorA.G - parColorB.G;
            int db = parColorA.B - parColorB.B;
            return dr * dr + dg * dg + db * db; 
        }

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
