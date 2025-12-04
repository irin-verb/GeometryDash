using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    public class GameModeData
    {
        public double[] Default_Speed { get; set; }
        public double Gravity { get; set; }
        public string Movement_Mode { get; set; }
        public string Color_Scheme { get; set; }
    }
}
