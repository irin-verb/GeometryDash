using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Other
{
    public static class MoveModeExtencions
    {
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
