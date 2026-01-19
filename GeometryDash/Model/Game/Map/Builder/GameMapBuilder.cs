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
        private MapObjectFactory _factory;

        private readonly double _mapWidth;
        private readonly double _mapHeight;

        private readonly Border _upperBorder;
        private readonly Border _lowerBorder;
        private readonly Finish _finish;

        private Point? _playerPosition = null;
        private double? _playerWidth = null;
        private string? _music;

        private List<GameObject> _platforms = new();
        private List<GameObject> _spikes = new();
        private List<Portal> _portals = new();


        public GameMapBuilder(double parWidth, double parHeight)
        {
            _mapWidth = parWidth;
            _mapHeight = parHeight;
            _factory = new MapObjectFactory(parWidth, parHeight);
            _upperBorder = (Border)_factory.CreateBorder(new Point(0, _mapHeight));
            _lowerBorder = (Border)_factory.CreateBorder(new Point(0, 0));
            _finish = (Finish)_factory.CreateFinish(new Point(_mapWidth, 0));
        }

        private IEnumerable<GameObject> AllBarriers 
            => new GameObject[] { _upperBorder, _lowerBorder, _finish }
            .Concat(_platforms).Concat(_spikes);
        private static bool IsHit(IntersectionType parType) 
            => parType == IntersectionType.Inside || parType == IntersectionType.Cross;
        private static bool IsIntersected(IntersectionType parType)
            => parType != IntersectionType.None;
        private void CheckCollisions(GameObject parObj)
        {
            foreach (var other in AllBarriers)
            {
                if (IsHit(other.GetIntersection(parObj)))
                    throw new MapInitException(MapInitException.ObjectCollision + parObj.ToString() + " <-> " + other.ToString());
            }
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
            if (_playerPosition != null)
                throw new MapInitException(MapInitException.DefinedPlayer);
            _playerPosition = parPosition;
            _playerWidth = parWidth;
        }

        public void AddPlatform(Point parPosition, double parWidth, double parHeight)
        {
            var platform = _factory.CreatePlatform(parPosition, parWidth, parHeight);
            CheckCollisions(platform);
            _platforms.Add(platform);
        }

        public void AddSpike(Point parPosition, double parHight, Direction parDirection)
        { 
            var spike = _factory.CreateSpike(parPosition, parHight, parDirection);
            CheckCollisions(spike);
            _spikes.Add(spike);
        }

        public void AddPortal(Point parPosition, GameMode parMode)
        {
            var portal = _factory.CreatePortal(parPosition, parMode);
            if (IsIntersected(_finish.GetIntersection(portal)))
                throw new MapInitException(MapInitException.ObjectCollision + portal.ToString() + " <-> " + _finish.ToString());
            _portals.Add((Portal)portal);
        }

        private void CheckAllDefinedFields()
        {
            if (_playerPosition == null || _playerWidth == null)
                throw new MapInitException(MapInitException.NotDefinedPlayer);
            if (_music == null)
                throw new MapInitException(MapInitException.NotDefinedMusic);
            if (_platforms.Count == 0)
                throw new MapInitException(MapInitException.NotDefinedPlatforms);
            if (_spikes.Count == 0)
                throw new MapInitException(MapInitException.NotDefinedSpikes);
            if (_portals.Count == 0)
                throw new MapInitException(MapInitException.NotDefinedPortals);
        }

        private GameMode FindStartPortalMode(GeometryObject parPlayer)
        {
            Portal? res = null;
            foreach (var portal in _portals)
            {
                if (IsIntersected(portal.GetIntersection(parPlayer)))
                {
                    if (res != null)
                        throw new MapInitException(MapInitException.DefinedStartPortal + res.ToString() +" <-> " + portal.ToString());
                    res = portal;
                }
            }
            if (res == null)
                throw new MapInitException(MapInitException.NotDefinedStartPortal);
            return res.GameMode;
        }

        public GameMap Build()
        {
            CheckAllDefinedFields();
            var tempPlayer = _factory.CreateSquare(_playerPosition.Value, _playerWidth.Value);
            var mode = FindStartPortalMode(tempPlayer);
            var player = (Player)_factory.CreatePlayer(_playerPosition.Value, _playerWidth.Value, mode);
            CheckCollisions(player);
            return new GameMap(_mapWidth, _mapHeight, player, _portals, AllBarriers.ToList());
        }
    }
}
