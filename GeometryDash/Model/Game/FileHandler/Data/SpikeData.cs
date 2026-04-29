using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    /// <summary>
    /// DTO шипа
    /// </summary>
    public class SpikeData
    {
        /// <summary>
        /// Координаты
        /// </summary>
        [JsonPropertyName("pos")]
        public double[]? Pos { get; set; }

        /// <summary>
        /// ВЫсота
        /// </summary>
        [JsonPropertyName("height")]
        public double? Height { get; set; }

        /// <summary>
        /// Направление
        /// </summary>
        [JsonPropertyName("direction")]
        public string? Direction { get; set; }
    }
}

