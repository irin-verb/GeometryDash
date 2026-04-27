using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    public class SpikeData
    {
        [JsonPropertyName("pos")]
        public double[]? Pos { get; set; }

        [JsonPropertyName("height")]
        public double? Height { get; set; }

        [JsonPropertyName("direction")]
        public string? Direction { get; set; }
    }
}

