using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    public class GameModeData
    {
        [JsonPropertyName("default_speed")]
        public double[]? DefaultSpeed { get; set; }

        [JsonPropertyName("gravity")]
        public double? Gravity { get; set; }

        [JsonPropertyName("movement_mode")]
        public string? MovementMode { get; set; }

        [JsonPropertyName("color_scheme")]
        public string? ColorScheme { get; set; }
    }
}
