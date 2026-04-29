using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    /// <summary>
    /// DTO портала
    /// </summary>
    public class PortalData
    {
        /// <summary>
        /// Координата
        /// </summary>
        [JsonPropertyName("x")]
        public double? X { get; set; }

        /// <summary>
        /// Режим игры
        /// </summary>
        [JsonPropertyName("mode")]
        public GameModeData? Mode { get; set; }
    }
}
