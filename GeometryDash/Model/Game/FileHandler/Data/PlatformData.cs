using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    /// <summary>
    /// DTO платформы
    /// </summary>
    public class PlatformData
    {
        /// <summary>
        /// Координаты
        /// </summary>
        [JsonPropertyName("pos")]
        public double[]? Pos { get; set; }

        /// <summary>
        /// Ширина
        /// </summary>
        [JsonPropertyName("width")]
        public double? Width { get; set; }

        /// <summary>
        /// Высота
        /// </summary>
        [JsonPropertyName("height")]
        public double? Height { get; set; }
    }
}
