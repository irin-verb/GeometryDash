using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    /// <summary>
    /// DTO игрока
    /// </summary>
    public class PlayerData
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
    }
}
