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
    /// <summary>
    /// Строитель игровой карты
    /// </summary>
    public class GameMapBuilder
    {
        /// <summary>
        /// Фабрика игровых объектов
        /// </summary>
        private MapObjectFactory _factory;

        /// <summary>
        /// Ширина карты
        /// </summary>
        private readonly double _mapWidth;
        /// <summary>
        /// Высота карты
        /// </summary>
        private readonly double _mapHeight;

        /// <summary>
        /// Верхняя граница карты
        /// </summary>
        private readonly Border _upperBorder;
        /// <summary>
        /// Нижняя граница карты
        /// </summary>
        private readonly Border _lowerBorder;
        /// <summary>
        /// Финиш карты
        /// </summary>
        private readonly Finish _finish;

        /// <summary>
        /// Координаты игрока
        /// </summary>
        private Point _playerPosition;
        /// <summary>
        /// Ширина игрока
        /// </summary>
        private double _playerWidth;

        /// <summary>
        /// Список платформ
        /// </summary>
        private List<GameObject> _platforms = new();
        /// <summary>
        /// Список шипов
        /// </summary>
        private List<GameObject> _spikes = new();
        /// <summary>
        /// Список порталов
        /// </summary>
        private List<Portal> _portals = new();

        /// <summary>
        /// Таблица физических препятствий
        /// </summary>
        private GameObjGrid _physicalBarriersGrid;
        /// <summary>
        /// Таблица порталов
        /// </summary>
        private GameObjGrid _portalBarriersGrid;


        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parWidth">Ширина карты</param>
        /// <param name="parHeight">Высота карты</param>
        /// <param name="parPlayerPosition">Координаты игрока</param>
        /// <param name="parPlayerWidth">Ширина игрока</param>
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
            _portalBarriersGrid = new GameObjGrid(gridSize);
            _physicalBarriersGrid = new GameObjGrid(gridSize);
            _physicalBarriersGrid.Add(_finish);
            _physicalBarriersGrid.Add(_upperBorder);
            _physicalBarriersGrid.Add(_lowerBorder);
            _portalBarriersGrid.Add(_finish);
        
        }

        /// <summary>
        /// Добавить платформу
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parHeight">Высота</param>
        public void AddPlatform(Point parPosition, double parWidth, double parHeight)
        {
            var platform = _factory.CreatePlatform(parPosition, parWidth, parHeight);
            CheckCollisions(platform, _physicalBarriersGrid);
            _platforms.Add(platform);
            _physicalBarriersGrid.Add(platform);
        }

        /// <summary>
        /// Добавить шип
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parHight">Высота</param>
        /// <param name="parDirection">Направлние</param>
        public void AddSpike(Point parPosition, double parHight, Direction parDirection)
        { 
            var spike = _factory.CreateSpike(parPosition, parHight, parDirection);
            CheckCollisions(spike, _physicalBarriersGrid);
            _spikes.Add(spike);
            _physicalBarriersGrid.Add(spike);
        }

        /// <summary>
        /// Добавить портал
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parMode">Режим игры</param>
        public void AddPortal(Point parPosition, GameMode parMode)
        {
            var portal = _factory.CreatePortal(parPosition, parMode);
            CheckCollisions(portal, _portalBarriersGrid);
            _portals.Add((Portal)portal);
            _portalBarriersGrid.Add(portal);
        }

        /// <summary>
        /// Сформировать карту
        /// </summary>
        /// <returns>Игровая карта</returns>
        public PhysicsGameMap Build()
        {
            Validate();
            var tempPlayer = _factory.CreateSquare(_playerPosition, _playerWidth);
            var mode = FindStartPortalMode(tempPlayer);
            var player = (Player)_factory.CreatePlayer(_playerPosition, _playerWidth, mode);
            CheckCollisions(player, _physicalBarriersGrid);
            IEnumerable<GameObject> allBarriers = new GameObject[] { _upperBorder, _lowerBorder, _finish }.Concat(_platforms).Concat(_spikes);
            return new PhysicsGameMap(_mapWidth, _mapHeight, player, _portals, allBarriers.ToList());
        }

        /// <summary>
        /// Проверка коллизий игрового объекта в таблицей объектов
        /// </summary>
        /// <param name="parObj">Игровой объект</param>
        /// <param name="parGrid">Таблица игровых объектов</param>
        /// <exception cref="MapInitException">Ошибка инициализации карты</exception>
        private static void CheckCollisions(GameObject parObj, GameObjGrid parGrid)
        {
            var (valid, obj) = PhysicsGameMap.ValidateNoCollisions(parObj, parGrid);
            if (!valid) throw new MapInitException($"{MapInitException.ObjectCollision}{parObj} <-> {obj}");
        }

        /// <summary>
        /// Определить стартовый игровой режим
        /// </summary>
        /// <param name="parPlayer">Геометрическая форма игрока</param>
        /// <returns>Игровой режим</returns>
        /// <exception cref="MapInitException">Ошибка инициализации карты</exception>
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

        /// <summary>
        /// Валидация целостности карты
        /// </summary>
        /// <exception cref="MapInitException">Ошибка инициализации карты</exception>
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
