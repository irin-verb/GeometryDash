using Model.Game.Color;
using Model.Game.FileHandler.Data;
using Model.Game.GameObjects;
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
        public static GameMap Load(string parPath)
        {
            // первичное чтение
            if (!File.Exists(parPath))
                throw new MapLoadException(MapLoadException.FileNotFound + parPath);
            var json = File.ReadAllText(parPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            MapData data = JsonSerializer.Deserialize<MapData>(json, options) ?? throw new Exception("Invalid JSON");
            if (data == null) throw new MapLoadException(MapLoadException.FileEmpty + parPath);

            // строитель и основные параметры карты
            var (mapW, mapH) = (data.Dimensions[0], data.Dimensions[1]);
            var (playerX, playerY) = (data.Player.Pos[0], data.Player.Pos[1]);
            var playerPos = new Point(playerX, playerY);
            var playerW = data.Player.Width;

            var builder = new GameMapBuilder(mapW, mapH, playerPos, playerW);

            // музыка
            var music = data.Music;
            if (!File.Exists(music))
                throw new MapLoadException(MapLoadException.NotFoundMusic + music);
            builder.AddMusic(music);

            // платформы
            foreach (var p in data.Platforms ?? [])
                builder.AddPlatform(new Point(p.Pos[0], p.Pos[1]), p.Width, p.Height);

            // шипы
            foreach (var s in data.Spikes ?? [])
            {
                try
                {
                    var direction = ParseDirection(s.Direction);
                    builder.AddSpike(new Point(s.Pos[0], s.Pos[1]), s.Height, direction);
                }
                catch
                {
                    throw new MapLoadException(MapLoadException.UnnownDirection + s.Direction);
                }
            }

            // порталы
            foreach (var portal in data.Portals ?? [])
            {
                var velocityX = portal.Mode.DefaultSpeed[0];
                var velocityJump = portal.Mode.DefaultSpeed[1];
                var gravity = portal.Mode.Gravity;

                MoveMode moveMode;
                ColorScheme colorScheme;
                try
                {
                    moveMode = ParseMovementMode(portal.Mode.MovementMode);
                }
                catch
                {
                    throw new MapLoadException(MapLoadException.UnknownMode + portal.Mode.MovementMode);
                }
                try
                {
                    colorScheme = ParseColorScheme(portal.Mode.ColorScheme);
                }
                catch
                {
                    throw new MapLoadException(MapLoadException.UnknownColorScheme + portal.Mode.ColorScheme);
                }

                var mode = new GameMode(velocityX, velocityJump, gravity, moveMode, colorScheme);
                builder.AddPortal(new Point(portal.X, 0), mode);
            }

            return builder.Build();   
        }

        private static Direction ParseDirection(string parDirectionName) => DirectionExtensions.ToDirection(parDirectionName);
        private static MoveMode ParseMovementMode(string parModeName) => MoveModeExtencions.ToMode(parModeName);

        private static ColorScheme ParseColorScheme(string parTypeName)
        {
            ColorSchemeType type = ColorSchemeTypeExtensions.ToColorSchemeType(parTypeName);
            return ColorSchemeFactory.Create(type);
        }


    }
}
