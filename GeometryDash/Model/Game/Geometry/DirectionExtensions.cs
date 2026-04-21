using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry
{
    public static class DirectionExtensions
    {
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
