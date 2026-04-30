using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    /// <summary>
    /// DTO игровой карты
    /// </summary>
    public class MapData
    {
        /// <summary>
        /// Размеры карты
        /// </summary>
        [JsonPropertyName("dimensions")]
        public double[]? Dimensions { get; set; }

        /// <summary>
        /// Игрок
        /// </summary>
        [JsonPropertyName("player")]
        public PlayerData? Player { get; set; }

        /// <summary>
        /// Платформы
        /// </summary>
        [JsonPropertyName("platforms")]
        public List<PlatformData>? Platforms { get; set; }

        /// <summary>
        /// Шипы
        /// </summary>
        [JsonPropertyName("spikes")]
        public List<SpikeData>? Spikes { get; set; }

        /// <summary>
        /// Порталы
        /// </summary>
        [JsonPropertyName("portals")]
        public List<PortalData>? Portals { get; set; }
    }
}
