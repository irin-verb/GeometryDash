using Model.Game.GameObjects;
using Model.Game.GameObjects.Other;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map.Builder
{
    public class GameMapBuilder
    {
        // стоит ли игрок на портале, определен ли его режим
        //IMMULABLE ARRAY БЫСТРЕЕ

        private MapObjectFactory _mapObjectFactory;

        private double _mapWidth;
        private double _mapHeight;

        private Border _upperBorder;
        private Border _lowerBorder;
        private Finish _finish;

        private Point? _playerPosition = null;
        private double? _playerWidth = null;

        private string? _music;
        private Player? _player;

        private List<GeometryObject>? _platforms;
        private List<GeometryObject>? _spikes;
        private List<Portal>? _portals;

        public GameMapBuilder(double parWidth, double parHeight)
        {
            _mapWidth = parWidth;
            _mapHeight = parHeight;
            _mapObjectFactory = new MapObjectFactory(parWidth, parHeight);
            _upperBorder = (Border)_mapObjectFactory.CreateBorder(new Point(0, _mapHeight));
            _lowerBorder = (Border)_mapObjectFactory.CreateBorder(new Point(0, 0));
            _finish = (Finish)_mapObjectFactory.CreateFinish(new Point(_mapWidth, 0));
        }

        public void AddMusic(string parMusic)
        {
            if (_music != null)
                throw new MapInitException(MapInitException.DefinedMusic);
            if (!File.Exists(parMusic))
                throw new MapInitException(MapInitException.NotFoundMusic + parMusic);
            _music = parMusic;
        }

        public void AddPlayer(Point parPosition, double parWidth)
        {
            if (_playerPosition != null || _playerWidth != null)
                throw new MapInitException(MapInitException.DefinedPlayer);
            _playerPosition = parPosition;
            _playerWidth = parWidth;
        }

        public void AddPlatform(Point parPosition, double parWidth, double parHeight)
        {
            if (_platforms == null)
                _platforms = new List<GeometryObject>();
            try
            {
                var platform = _mapObjectFactory.CreatePlatform(parPosition, parWidth, parHeight);

                _platforms.Add(platform);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                throw new MapInitException(MapInitException.OutOfRangeObject + ex.Message);
            }
        }

        public void AddSpike(Point parPosition, double parHight, Direction parDirection)
        {
            if (_spikes == null)
                _spikes = new List<GeometryObject>();
            try
            { 
                _spikes.Add(_mapObjectFactory.CreateSpike(parPosition, parHight, parDirection)); 
            }
            catch (ArgumentOutOfRangeException ex)
            {
                throw new MapInitException(MapInitException.OutOfRangeObject + ex.Message);
            }
        }

        public void AddPortal(Point parPosition, GameMode parMode)
        {
            if (_portals == null)
                _portals = new List<Portal>();
            try
            {
                _portals.Add((Portal)_mapObjectFactory.CreatePortal(parPosition, parMode));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                throw new MapInitException(MapInitException.OutOfRangeObject + ex.Message);
            }
        }

        private void CheckAllDefinedFields()
        {
            if (_playerPosition == null || _playerWidth == null)
                throw new MapInitException(MapInitException.NotDefinedPlayer);
            if (_music == null)
                throw new MapInitException(MapInitException.NotDefinedMusic);
            if (_platforms == null)
                throw new MapInitException(MapInitException.NotDefinedPlatforms);
            if (_spikes == null)
                throw new MapInitException(MapInitException.NotDefinedSpikes);
            if (_platforms == null)
                throw new MapInitException(MapInitException.NotDefinedPortals);
        }

        private void CheckCollisions(GeometryObject parObj)
        {
            IntersectionType collision;
            IEnumerable<GeometryObject> all =
                new List<GeometryObject> { _upperBorder, _lowerBorder, _finish }
                .Concat(_platforms ?? Enumerable.Empty<GeometryObject>())
                .Concat(_spikes ?? Enumerable.Empty<GeometryObject>());
            foreach (var physObj in all)
            {
                collision = physObj.GetCollision(parObj);
                if (collision == IntersectionType.Inside || collision == IntersectionType.Cross)
                    throw new MapInitException(MapInitException.ObjectCollision + parObj.ToString() + physObj.ToString());
            }
        }

        public void Build()
        {
            CheckAllDefinedFields();
            // опр game mode  
            try ArgumentOutOfRangeException
            _player = _mapObjectFactory.CreatePlayer(_playerPosition, _playerWidth, null);
            }
        }
    }
