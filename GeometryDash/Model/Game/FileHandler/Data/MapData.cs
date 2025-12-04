using Model.Game.FileHandler.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    public class MapData
    {
        public int[] Dimensions { get; set; }
        public string Music { get; set; }

        public PlayerData Player { get; set; }
        public List<PlatformData> Platforms { get; set; }
        public List<SpikeData> Spikes { get; set; }
        public List<PortalData> Portals { get; set; }
    }
}
