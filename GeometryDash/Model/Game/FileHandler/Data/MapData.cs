using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    public class MapData
    {
        [JsonPropertyName("dimensions")]
        public double[]? Dimensions { get; set; }

        [JsonPropertyName("player")]
        public PlayerData? Player { get; set; }

        [JsonPropertyName("platforms")]
        public List<PlatformData>? Platforms { get; set; }

        [JsonPropertyName("spikes")]
        public List<SpikeData>? Spikes { get; set; }

        [JsonPropertyName("portals")]
        public List<PortalData>? Portals { get; set; }
    }
}
