using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    public class PortalData
    {
        [JsonPropertyName("x")]
        public double? X { get; set; }

        [JsonPropertyName("mode")]
        public GameModeData? Mode { get; set; }
    }
}
