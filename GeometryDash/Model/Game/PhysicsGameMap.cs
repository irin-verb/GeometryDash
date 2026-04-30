using Model.Game.GameObjects;
using Model.Game.GameObjects.Other;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using Model.Game.Map.Builder;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game
{
    /// <summary>
    /// Игровая карта симулирующая физику
    /// </summary>
    public class PhysicsGameMap : Map.Map
    {
        /// <summary>
        /// Игровой тик
        /// </summary>
        private const double TIME_TICK = 0.01;

        /// <summary>
        /// Ширина игровой камеры в ячейках вправо от игрока
        /// </summary>
        private const int CAMERA_WIDTH = 16;
        /// <summary>
        /// Высота игровой камеры в ячейках вниз и вверх от игрока
        /// </summary>
        private const int CAMERA_HIGHT = 6;

        /// <summary>
        /// Ширина игровой камеры в координатах
        /// </summary>
        public double CameraWidth { get; }
        /// <summary>
        /// Высота игровой камеры в координатах
        /// </summary>
        public double CameraHeight { get; }

        /// <summary>
        /// Начальное состояние игрока
        /// </summary>
        private Player _initialPlayer;

        /// <summary>
        /// Кэш объектов видимых камерой
        /// </summary>
        private ImmutableList<GameObject>? _cachedCameraObjects;
        /// <summary>
        /// Последнее положение игрока по игровой таблице
        /// </summary>
        private (int X, int Y)? _lastPlayerCell;


        /// <summary>
        /// Игрок
        /// </summary>
        public Player Player { get; private set; }

        /// <summary>
        /// Список порталов
        /// </summary>
        public ImmutableList<Portal> Portals { get; }

        /// <summary>
        /// Список шипов
        /// </summary>
        public ImmutableList<GameObject> Spikes { get; }

        /// <summary>
        /// Список физических препятствий - границы, платформы, финиш
        /// </summary>
        public ImmutableList<GameObject> PhysicalBarriers { get; }

        /// <summary>
        /// Игровая таблица со всеми объектами - границы, платформы, финиш, порталы, шипы
        /// </summary>
        public GameObjGrid GlobalGrid { get; } 

        /// <summary>
        /// Таблица физических препятствий
        /// </summary>
        public GameObjGrid BarriersGrid { get; } 


        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parWidth">Ширина карты</param>
        /// <param name="parHeight">Высота карты</param>
        /// <param name="parPlayer">Игрок</param>
        /// <param name="parPortals">Список порталов</param>
        /// <param name="parSpikes">Список шипов</param>
        /// <param name="parPhysicalBarriers">Список границ, платформ, финиша</param>
        public PhysicsGameMap(double parWidth, double parHeight, Player parPlayer, List<Portal> parPortals, List<GameObject> parSpikes, List<GameObject> parPhysicalBarriers) : base(parWidth, parHeight)
        {
            _initialPlayer = new Player(parPlayer);
            Player = new Player(parPlayer);
            Portals = parPortals.ToImmutableList();
            Spikes = parSpikes.ToImmutableList();
            PhysicalBarriers = parPhysicalBarriers.ToImmutableList();

            double gridSize = Math.Max(Player.Shape.FastBounds.ToSizes().Height, Player.Shape.FastBounds.ToSizes().Width);
            var size = (int)Math.Ceiling(gridSize * 2);

            GlobalGrid = new GameObjGrid(size);
            GlobalGrid.Add(Portals);
            GlobalGrid.Add(Spikes);
            GlobalGrid.Add(PhysicalBarriers);
            BarriersGrid = new GameObjGrid(size);
            BarriersGrid.Add(PhysicalBarriers);

            CameraWidth = (CAMERA_WIDTH + 1) * GlobalGrid.CellSize;;
            CameraHeight = (CAMERA_HIGHT * 2 + 1) * GlobalGrid.CellSize ;
        }

        /// <summary>
        /// Обнулить состояние игрока на карте
        /// </summary>
        public void Reset()
        {
            Player = new Player(_initialPlayer);
        }
        
        /// <summary>
        /// Текущий рекорд игрока
        /// </summary>
        /// <returns></returns>
        public double GetScore() => Player.Shape.Position.X / Width * 100;


        /// <summary>
        /// Получить список объектов, охватываемых камерой
        /// </summary>
        /// <returns>Список игровых объектов</returns>
        public ImmutableList<GameObject> GetCameraObjects()
        {
            var (i, j) = GlobalGrid.GetCellCoords(Player.Shape.Position);
            // если игрок в той же ячейке — возвращаем кэш
            if (_lastPlayerCell.HasValue && _lastPlayerCell.Value == (i, j))
                if (_cachedCameraObjects != null)
                    return _cachedCameraObjects;

            var res = GlobalGrid.SearchCells(i, i + CAMERA_WIDTH, j - CAMERA_HIGHT, j + CAMERA_HIGHT).ToImmutableList();
            // обновляем кэш
            _lastPlayerCell = (i, j);
            _cachedCameraObjects = res;
            return res;
        }

        /// <summary>
        /// Симуляция изменений на карте за тик времени
        /// </summary>
        public void Act()
        {
            if (!Player.IsAlive) return;

            var newPos = CalculatePlayerMove(Player.Move(TIME_TICK));

            Player = Player.MoveTo(newPos);
            var candidates = GlobalGrid.Search(Player.Shape.FastBounds);

            bool playerStanded = false;
            foreach (var obj in candidates)
            {
                if (Player.Intersects(obj))
                {
                    var result = obj.OnPlayerIntersection(Player);
                    switch (result)
                    {
                        case PlayerIntersectionResult.Kill:
                        case PlayerIntersectionResult.Win:
                            Player.Kill(); 
                            return;

                        case PlayerIntersectionResult.Change:
                            if (obj is Portal portal)
                                Player.ChangeMode(portal.GameMode);
                            break;

                        case PlayerIntersectionResult.Stand:
                            playerStanded = true;
                            break;
                    }
                }    
            }
            Player.SetJump(Player.GameMode.MoveMode == MoveMode.Flight || playerStanded);
            if (playerStanded) Player.ResetYVelocity();
        }

        /// <summary>
        /// Определить допустимые (без коллизий с физическими преградами) 
        /// координаты игрока при его движении по направлению к точке
        /// </summary>
        /// <param name="targetPos">Точка в которую движется игрок</param>
        /// <returns>Допустимая точка</returns>
        private Point CalculatePlayerMove(Point targetPos)
        {
            var oldPos = Player.Shape.Position;
            double dx = targetPos.X - oldPos.X;
            double dy = targetPos.Y - oldPos.Y;

            // X 
            var posAfterX = new Point(oldPos.X + dx, oldPos.Y);
            var tempPlayer = Player.MoveTo(posAfterX);

            var collisionsX = ValidateNoCollisions(tempPlayer, BarriersGrid).Item2;
            if (collisionsX.Count > 0)
            {
                if (dx > 0)
                {
                    double minLeft = collisionsX.Min(o => o.Shape.FastBounds.Left);
                    var width = tempPlayer.Shape.FastBounds.ToSizes().Width;
                    posAfterX = new Point(minLeft - width, oldPos.Y);
                }
                else if (dx < 0)
                {
                    double maxRight = collisionsX.Max(o => o.Shape.FastBounds.Right);
                    posAfterX = new Point(maxRight, oldPos.Y);
                }
            }

            // Y 
            var posAfterY = new Point(posAfterX.X, posAfterX.Y + dy);
            tempPlayer = Player.MoveTo(posAfterY);

            var collisionsY = ValidateNoCollisions(tempPlayer, BarriersGrid).Item2;
            if (collisionsY.Count > 0)
            {
                if (dy > 0)
                {
                    double minBottom = collisionsY.Min(o => o.Shape.FastBounds.Bottom);
                    var height = tempPlayer.Shape.FastBounds.ToSizes().Height;
                    posAfterY = new Point(posAfterX.X, minBottom - height);
                    Player.ResetYVelocity();
                }
                else if (dy < 0)
                {
                    double maxTop = collisionsY.Max(o => o.Shape.FastBounds.Top);
                    posAfterY = new Point(posAfterX.X, maxTop);
                    Player.ResetYVelocity();
                }
            }
            return posAfterY;
        }

        /// <summary>
        /// Проверка коллизий игрового объекта с объектами в таблице
        /// </summary>
        /// <param name="parObj">Игровой объект</param>
        /// <param name="parGrid">Таблица игровых объектов</param>
        /// <returns>Флаг, нет ли коллизий + список объектов, с которыми происходит коллизия</returns>
        public static (bool, List<GameObject>) ValidateNoCollisions(GameObject parObj, GameObjGrid parGrid)
        {
            var list = new List<GameObject>();
            var noCollisions = true;
            var candidates = parGrid.Search(parObj.Shape.FastBounds);
            foreach (var other in candidates)
            {
                if (other == parObj) continue;
                if (other.Collides(parObj))
                {
                    noCollisions = false;
                    list.Add(other);
                }
            }
            return (noCollisions, list);
        }


    }
}
