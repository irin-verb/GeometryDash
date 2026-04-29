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
        public string SpikeAndBorderColor { get; } 
        public string PlatformColor {  get; } 
        public string PortalColor { get; }
        public string BackgroundColor { get; }


        public ColorScheme(string parName, string parPlayerAndFinishColor, string parSpikeAndBorderColor, string parPlatformColor, string parPortalColor, string parBackgroundColor)
        {
            Name = parName;
            PlayerAndFinishColor = parPlayerAndFinishColor;
            SpikeAndBorderColor = parSpikeAndBorderColor;
            PlatformColor = parPlatformColor;
            PortalColor = parPortalColor;
            BackgroundColor = parBackgroundColor;
        }

        public ColorScheme(ColorScheme parShc)
        {
            Name = parShc.Name;
            PlayerAndFinishColor = parShc.PlayerAndFinishColor;
            SpikeAndBorderColor = parShc.SpikeAndBorderColor;
            PlatformColor = parShc.PlatformColor;
            PortalColor = parShc.PortalColor;
            BackgroundColor = parShc.BackgroundColor;
        }

        public string GetColor(GameObject parObj) =>
            parObj switch
            {
                Player => PlayerAndFinishColor,
                Finish => PlayerAndFinishColor,
                Spike => SpikeAndBorderColor,
                Border => SpikeAndBorderColor,
                Platform => PlatformColor,
                Portal => PortalColor,
                _ => "#FFFFFF"
            };


    public ColorScheme Copy() => new ColorScheme(this);

    }

}
