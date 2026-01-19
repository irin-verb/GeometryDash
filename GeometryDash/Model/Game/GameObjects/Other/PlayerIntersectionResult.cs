using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Other
{
    public enum PlayerIntersectionResult
    {
        None = 0,
        Stand = 1,
        Change = 2,
        Win = 3,
        Kill = 4
    }
}
