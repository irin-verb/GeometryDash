using Model.Game.FileHandler.Data;
using Model.Game.GameObjects;
using Model.Game.GameObjects.Color;
using Model.Game.GameObjects.Other;
using Model.Game.Geometry;
using Model.Game.Map;
using Model.Game.Map.Builder;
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
        private static string _fileName = "map.json";
        private static string _resoursesFolder = "Resourses";

        public static GameMap Load()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string fullPath = Path.Combine(baseDirectory, _resoursesFolder, _fileName);

            // первичное чтение
            if (!File.Exists(fullPath))
                throw new MapLoadException(MapLoadException.FileNotFound + fullPath);
            var json = File.ReadAllText(fullPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            MapData data = JsonSerializer.Deserialize<MapData>(json, options) 
                ?? throw new MapLoadException(MapLoadException.InvalidJsonFile);
            if (data == null) throw new MapLoadException(MapLoadException.FileEmpty + fullPath);
            MapDataValidator.Validate(data);

            // строитель и основные параметры карты
            var (mapW, mapH) = (data.Dimensions[0], data.Dimensions[1]);
            var (playerX, playerY) = (data.Player.Pos[0], data.Player.Pos[1]);
            var playerPos = new Point(playerX, playerY);
            var playerW = (double)data.Player.Width;

            var builder = new GameMapBuilder(mapW, mapH, playerPos, playerW);

            // платформы
            foreach (var p in data.Platforms ?? []) 
                builder.AddPlatform(new Point(p.Pos[0], p.Pos[1]), (double)p.Width, (double)p.Height);

            // шипы
            foreach (var s in data.Spikes ?? [])
            {
                    var direction = ParseDirection(s.Direction);
                    builder.AddSpike(new Point(s.Pos[0], s.Pos[1]), (double)s.Height, direction);
            }

            // порталы
            foreach (var portal in data.Portals ?? [])
            {
                var velocityX = portal.Mode.DefaultSpeed[0];
                var velocityJump = portal.Mode.DefaultSpeed[1];
                var gravity = (double)portal.Mode.Gravity;

                MoveMode moveMode;
                ColorScheme colorScheme;
                moveMode = ParseMovementMode(portal.Mode.MovementMode);
                colorScheme = ParseColorScheme(portal.Mode.ColorScheme);

                var mode = new GameMode(velocityX, velocityJump, gravity, moveMode, colorScheme);
                builder.AddPortal(new Point((double)portal.X, 0), mode);
            }

            return builder.Build();   
        }

        private static Direction ParseDirection(string parDirectionName)
        {
            try
            {
                var res = DirectionExtensions.ToDirection(parDirectionName);
                return res;
            }
            catch
            {
                throw new MapLoadException(MapLoadException.UnnownDirection + parDirectionName);
            }
        }

        private static MoveMode ParseMovementMode(string parModeName)  
        { 
            try
            {
                var res = MoveModeExtencions.ToMode(parModeName);
                return res;
            }
            catch
            {
                throw new MapLoadException(MapLoadException.UnknownMode + parModeName);
            }
            
        }

        private static ColorScheme ParseColorScheme(string parTypeName)
        {
            try
            {
                ColorSchemeType type = ColorSchemeTypeExtensions.ToColorSchemeType(parTypeName);
                var res = ColorSchemeFactory.Create(type);
                return res;
            }
            catch
            {
                throw new MapLoadException(MapLoadException.UnknownColorScheme + parTypeName);
            }
        }


    }
}
