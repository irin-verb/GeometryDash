using Model.Game.Exceptions;
using Model.Game.FileHandler.Data;
using Model.Game.Geometry;
using Model.Game.Map.Builder;
using Model.Game.PhysicalObjects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Model.Game.FileHandler
{
    public static class GameMapLoader
    {
        public static GameMapBuilder Load(string parPath)
        {
            if (!File.Exists(parPath)) 
                throw new FileNotFoundException(); //!!!!!!!!!!!!!!!!!!!!!!!!!!! Ошибка инициализации карты

            string json = File.ReadAllText(parPath);
            JsonSerializerOptions options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            MapData data = JsonSerializer.Deserialize<MapData>(json, options);

            if (data == null)
                throw new MapInitializationException();

            double mapWidth = data.Dimensions[0];
            double mapHeight = data.Dimensions[1];
 
            GameMapBuilder resultMap = new GameMapBuilder(mapWidth, mapHeight);
            resultMap.AddMusic(data.Music);
            resultMap.AddPlayer(new Point(data.Player.Pos[0], data.Player.Pos[1]), data.Player.Width);
            foreach (var p in data.Platforms)
            {
                resultMap.AddPlatform();
                result.Platforms.Add(new Platform(
                    new Point(p.Pos[0], p.Pos[1]),
                    p.Width,
                    p.Height,
                    min, max
                ));
            }

            // Spikes
            foreach (var s in data.Spikes)
            {
                result.Spikes.Add(new Spike(
                    new Point(s.Pos[0], s.Pos[1]),
                    s.Height,
                    s.Direction,
                    min, max
                ));
            }

            // Portals
            foreach (var portal in data.Portals)
            {
                result.Portals.Add(new Portal(
                    new Point(portal.X, 0),
                    portal.Mode,
                    min, max
                ));
            }

            return result;
        }

    }
}
