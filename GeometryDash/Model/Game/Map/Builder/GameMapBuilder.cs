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
using static System.Runtime.InteropServices.JavaScript.JSType;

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

        private List<GameObject> _platforms = new();
        private List<GameObject> _spikes = new();
        private List<Portal> _portals = new();

        private MapGrid _physicalBarriersGrid;
        private MapGrid _portalBarriersGrid;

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
        }

        public GameMapBuilder AddPlatform(Point parPosition, double parWidth, double parHeight)
        {
            var platform = _factory.CreatePlatform(parPosition, parWidth, parHeight);
            CheckCollisions(platform, _physicalBarriersGrid);
            _platforms.Add(platform);
            _physicalBarriersGrid.Add(platform);
            return this;
        }

        public GameMapBuilder AddSpike(Point parPosition, double parHight, Direction parDirection)
        { 
            var spike = _factory.CreateSpike(parPosition, parHight, parDirection);
            CheckCollisions(spike, _physicalBarriersGrid);
            _spikes.Add(spike);
            _physicalBarriersGrid.Add(spike);
            return this;
        }

        public GameMapBuilder AddPortal(Point parPosition, GameMode parMode)
        {
            var portal = _factory.CreatePortal(parPosition, parMode);
            CheckCollisions(portal, _portalBarriersGrid);
            _portals.Add((Portal)portal);
            _portalBarriersGrid.Add(portal);
            return this;
        }

        public PhysicsMap Build()
        {
            Validate();
            var tempPlayer = _factory.CreateSquare(_playerPosition, _playerWidth);
            var mode = FindStartPortalMode(tempPlayer);
            var player = (Player)_factory.CreatePlayer(_playerPosition, _playerWidth, mode);
            CheckCollisions(player, _physicalBarriersGrid);
            IEnumerable<GameObject> allBarriers = new GameObject[] { _upperBorder, _lowerBorder, _finish }.Concat(_platforms).Concat(_spikes);
            return new PhysicsMap(_mapWidth, _mapHeight, player, _portals, allBarriers.ToList());
        }

        private static void CheckCollisions(GameObject parObj, MapGrid parGrid)
        {
            var (valid, obj) = PhysicsMap.ValidateNoCollisions(parObj, parGrid);
            if (!valid) throw new MapInitException($"{MapInitException.ObjectCollision}{parObj} <-> {obj}");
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

        private void Validate()
        {
            if (!_platforms.Any())
                throw new MapInitException(MapInitException.NotDefinedPlatforms);
            if (!_spikes.Any())
                throw new MapInitException(MapInitException.NotDefinedSpikes);
            if (!_portals.Any())
                throw new MapInitException(MapInitException.NotDefinedPortals);
        }
        
 
    }
}
