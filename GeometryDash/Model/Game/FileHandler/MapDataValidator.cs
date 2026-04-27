using Model.Game.FileHandler.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.FileHandler
{
    public static class MapDataValidator
    {
        public static void Validate(MapData parData)
        {
            if (!ArrayOfTwo(parData.Dimensions))
                throw new MapLoadException(MapLoadException.Invalid + MapLoadException.Dimensions);

            ValidatePlayer(parData.Player);
            ValidatePlatforms(parData.Platforms);
            ValidateSpikes(parData.Spikes);
            ValidatePortals(parData.Portals);
        }

        private static bool ArrayOfTwo(double[]? parArr) => parArr != null && parArr.Length == 2;

        private static void ValidatePlayer(PlayerData? parPLayer)
        {
            string message = MapLoadException.Invalid;

            if (parPLayer == null)
                throw new MapLoadException(message + MapLoadException.Player);
            if (!ArrayOfTwo(parPLayer.Pos))
                throw new MapLoadException(message + MapLoadException.PlayerPos);
            if (parPLayer.Width == null)
                throw new MapLoadException(message + MapLoadException.PlayerWidth);
        }  

        private static void ValidatePlatforms(List<PlatformData>? parPlatforms)
        {
            string message = MapLoadException.Invalid;
            if (parPlatforms == null) return;
            
            foreach (var platf in parPlatforms)
            {
                if (!ArrayOfTwo(platf.Pos))
                    throw new MapLoadException(message + MapLoadException.PlatformPos);
                if (platf.Height == null)
                    throw new MapLoadException(message + MapLoadException.PlatformHeight);
                if (platf.Width == null)
                    throw new MapLoadException(message + MapLoadException.PlatformWidth);
            }
        }

        private static void ValidateSpikes(List<SpikeData>? parSpikes)
        {
            string message = MapLoadException.Invalid;
            if (parSpikes == null) return;

            foreach (var spike in parSpikes)
            {
                if (!ArrayOfTwo(spike.Pos))
                    throw new MapLoadException(message + MapLoadException.SpikePos);
                if (spike.Height == null)
                    throw new MapLoadException(message + MapLoadException.SpikeHeight);
                if (spike.Direction == null)
                    throw new MapLoadException(message + MapLoadException.SpikeDirection);
            }
        }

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
                if (!ArrayOfTwo(mode.DefaultSpeed))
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
