using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Color
{
    public class ColorScheme
    {
        public string Name { get; }
        public string PlayerAndFinishColor { get; }
        public string ObstaclesColor { get; } // платформы, шипы, границы
        public string PortalColor { get; }
        public string BackgroundColor { get; }


        public ColorScheme(string parName, string parPlayerAndFinishColor, string parObstaclesColor, string parPortalColor, string parBackgroundColor)
        {
            Name = parName;
            PlayerAndFinishColor = parPlayerAndFinishColor;
            ObstaclesColor = parObstaclesColor;
            PortalColor = parPortalColor;
            BackgroundColor = parBackgroundColor;
        }

        public ColorScheme(ColorScheme parShc)
        {
            Name = parShc.Name;
            PlayerAndFinishColor = parShc.PlayerAndFinishColor;
            ObstaclesColor = parShc.ObstaclesColor;
            PortalColor = parShc.PortalColor;
            BackgroundColor = parShc.BackgroundColor;
        }

        public ColorScheme Copy() => new ColorScheme(this);

    }

}
