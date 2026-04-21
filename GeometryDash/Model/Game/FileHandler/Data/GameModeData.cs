using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    public class GameModeData
    {
        public double[] DefaultSpeed { get; set; }
        public double Gravity { get; set; }
        public string MovementMode { get; set; }
        public string ColorScheme { get; set; }
    }
}
