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

        private Point _playerPosition;
        private double _playerWidth;

        private string? _music;
        private List<GameObject> _platforms = new();
        private List<GameObject> _spikes = new();
        private List<Portal> _portals = new();

        private MapGrid _physicalBarriersGrid;
        private MapGrid _portalBarriersGrid;
        private GridCollisionValidator _barriersCollisionValidator;
        private GridCollisionValidator _portalCollisionValidator;

        public GameMapBuilder(double parWidth, double parHeight, Point parPlayerPosition, double parPlayerWidth)
        {
            _mapWidth = parWidth;
            _mapHeight = parHeight;
            _playerPosition = parPlayerPosition;
            _playerWidth = parPlayerWidth;

            _factory = new MapObjectFactory(parWidth, parHeight);
            _upperBorder = (Border)_factory.CreateBorder(new Point(0, _mapHeight));
            _lowerBorder = (Border)_factory.CreateBorder(new Point(0, 0));
            _finish = (Finish)_factory.CreateFinish(new Point(_mapWidth, 0));

            var gridSize = (int)Math.Ceiling(_playerWidth * 2);
            _portalBarriersGrid = new MapGrid(gridSize);
            _physicalBarriersGrid = new MapGrid(gridSize);
            _physicalBarriersGrid.Add(_finish);
            _physicalBarriersGrid.Add(_upperBorder);
            _physicalBarriersGrid.Add(_lowerBorder);
            _portalBarriersGrid.Add(_finish);

            _barriersCollisionValidator = new GridCollisionValidator(_physicalBarriersGrid);
            _portalCollisionValidator = new GridCollisionValidator(_portalBarriersGrid);
        }

        public GameMapBuilder AddMusic(string parMusic)
        {
            if (_music != null)
                throw new MapInitException(MapInitException.DefinedMusic);
            if (!File.Exists(parMusic))
                throw new MapInitException(MapInitException.NotFoundMusic + parMusic);
            _music = parMusic;
            return this;
        }

        public GameMapBuilder AddPlatform(Point parPosition, double parWidth, double parHeight)
        {
            var platform = _factory.CreatePlatform(parPosition, parWidth, parHeight);
            _barriersCollisionValidator.ValidateNoCollisions(platform);
            _platforms.Add(platform);
            _physicalBarriersGrid.Add(platform);
            return this;
        }

        public GameMapBuilder AddSpike(Point parPosition, double parHight, Direction parDirection)
        { 
            var spike = _factory.CreateSpike(parPosition, parHight, parDirection);
            _barriersCollisionValidator.ValidateNoCollisions(spike);
            _spikes.Add(spike);
            _physicalBarriersGrid.Add(spike);
            return this;
        }

        public GameMapBuilder AddPortal(Point parPosition, GameMode parMode)
        {
            var portal = _factory.CreatePortal(parPosition, parMode);
            _portalCollisionValidator.ValidateNoCollisions(portal);
            _portals.Add((Portal)portal);
            _portalBarriersGrid.Add(portal);
            return this;
        }

        private GameMode FindStartPortalMode(GeometryObject parPlayer)
        {
            Portal? res = null;
            foreach (var portal in _portals)
            {
                if (portal.Intersects(parPlayer))
                {
                    if (res != null)
                        throw new MapInitException($"{MapInitException.DefinedStartPortal}{res} <-> {portal}");
                    res = portal;
                }
            }
            if (res == null)
                throw new MapInitException(MapInitException.NotDefinedStartPortal);
            return res.GameMode;
        }

        public GameMap Build()
        {
            MapDefinitionValidator.Validate(_music, _platforms, _spikes, _portals);
            var tempPlayer = _factory.CreateSquare(_playerPosition, _playerWidth);
            var mode = FindStartPortalMode(tempPlayer);
            var player = (Player)_factory.CreatePlayer(_playerPosition, _playerWidth, mode);
            _barriersCollisionValidator.ValidateNoCollisions(player);

            IEnumerable<GameObject> allBarriers = new GameObject[] { _upperBorder, _lowerBorder, _finish }.Concat(_platforms).Concat(_spikes);
            return new GameMap(_mapWidth, _mapHeight, player, _portals, allBarriers.ToList());
        }
 
    }
}
