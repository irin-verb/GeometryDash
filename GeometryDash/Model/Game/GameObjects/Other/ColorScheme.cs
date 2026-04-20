using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Other
{
    public class ColorScheme
    {
        public ColorScheme() { }
        public ColorScheme(ColorScheme parSch) { }

        public ColorScheme Copy() => new ColorScheme(this);
    }
}
