using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model.Game.FileHandler.Data
{
    /// <summary>
    /// DTO режима игры
    /// </summary>
    public class GameModeData
    {
        /// <summary>
        /// Скорости по осям
        /// </summary>
        [JsonPropertyName("default_speed")]
        public double[]? DefaultSpeed { get; set; }

        /// <summary>
        /// Сила гравитации
        /// </summary>
        [JsonPropertyName("gravity")]
        public double? Gravity { get; set; }

        /// <summary>
        /// Режим перемещения
        /// </summary>
        [JsonPropertyName("movement_mode")]
        public string? MovementMode { get; set; }

        /// <summary>
        /// Цветовая схема
        /// </summary>
        [JsonPropertyName("color_scheme")]
        public string? ColorScheme { get; set; }
    }
}
