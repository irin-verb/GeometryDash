using Model.Game.FileHandler.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.FileHandler
{
    /// <summary>
    /// Валидатор DTO игровой карты
    /// </summary>
    public static class MapDataValidator
    {
        /// <summary>
        /// Проверить данные карты
        /// </summary>
        /// <param name="parData">Данные карты</param>
        /// <exception cref="MapLoadException">Ошибка загрузки игровой карты</exception>
        public static void Validate(MapData parData)
        {
            if (!IsArrayOfTwo(parData.Dimensions))
                throw new MapLoadException(MapLoadException.Invalid + MapLoadException.Dimensions);

            ValidatePlayer(parData.Player);
            ValidatePlatforms(parData.Platforms);
            ValidateSpikes(parData.Spikes);
            ValidatePortals(parData.Portals);
        }

        /// <summary>
        /// Непустой двумерный массив
        /// </summary>
        /// <param name="parArr">Массив</param>
        /// <returns>Непустой и двумерный</returns>
        private static bool IsArrayOfTwo(double[]? parArr) => parArr != null && parArr.Length == 2;

        /// <summary>
        /// Проверить данные игрока
        /// </summary>
        /// <param name="parPLayer">Данные игрока</param>
        /// <exception cref="MapLoadException">Ошибка загрузки игровой карты</exception>
        private static void ValidatePlayer(PlayerData? parPLayer)
        {
            string message = MapLoadException.Invalid;

            if (parPLayer == null)
                throw new MapLoadException(message + MapLoadException.Player);
            if (!IsArrayOfTwo(parPLayer.Pos))
                throw new MapLoadException(message + MapLoadException.PlayerPos);
            if (parPLayer.Width == null)
                throw new MapLoadException(message + MapLoadException.PlayerWidth);
        }

        /// <summary>
        /// Проверить данные платформ
        /// </summary>
        /// <param name="parPlatforms">Список платформ</param>
        /// <exception cref="MapLoadException">Ошибка загрузки игровой карты</exception>
        private static void ValidatePlatforms(List<PlatformData>? parPlatforms)
        {
            string message = MapLoadException.Invalid;
            if (parPlatforms == null) return;
            
            foreach (var platf in parPlatforms)
            {
                if (!IsArrayOfTwo(platf.Pos))
                    throw new MapLoadException(message + MapLoadException.PlatformPos);
                if (platf.Height == null)
                    throw new MapLoadException(message + MapLoadException.PlatformHeight);
                if (platf.Width == null)
                    throw new MapLoadException(message + MapLoadException.PlatformWidth);
            }
        }

        /// <summary>
        /// Проверить данные шипов
        /// </summary>
        /// <param name="parSpikes">Список шипов</param>
        /// <exception cref="MapLoadException">Ошибка загрузки игровой карты</exception>
        private static void ValidateSpikes(List<SpikeData>? parSpikes)
        {
            string message = MapLoadException.Invalid;
            if (parSpikes == null) return;

            foreach (var spike in parSpikes)
            {
                if (!IsArrayOfTwo(spike.Pos))
                    throw new MapLoadException(message + MapLoadException.SpikePos);
                if (spike.Height == null)
                    throw new MapLoadException(message + MapLoadException.SpikeHeight);
                if (spike.Direction == null)
                    throw new MapLoadException(message + MapLoadException.SpikeDirection);
            }
        }

        /// <summary>
        /// Проверить данные порталов
        /// </summary>
        /// <param name="parPortals">Список порталов</param>
        /// <exception cref="MapLoadException">Ошибка загрузки игровой карты</exception>
        private static void ValidatePortals(List<PortalData>? parPortals)
        {
            string message = MapLoadException.Invalid;
            if (parPortals == null) return;

            foreach (var portal in parPortals)
            {
                if (portal.X == null)
                    throw new MapLoadException(message + MapLoadException.PostalX);
                if (portal.Mode == null)
                    throw new MapLoadException(message + MapLoadException.PostalMode);

                var mode = portal.Mode;
                if (!IsArrayOfTwo(mode.DefaultSpeed))
                    throw new MapLoadException(message + MapLoadException.PostalDefaultSpeed);
                if (mode.Gravity == null)
                    throw new MapLoadException(message + MapLoadException.PostalGravity);
                if (mode.MovementMode == null)
                    throw new MapLoadException(message + MapLoadException.PostalMoveMode);
                if (mode.ColorScheme == null)
                    throw new MapLoadException(message + MapLoadException.PostalColorScheme);
            }
        }

    }
}
