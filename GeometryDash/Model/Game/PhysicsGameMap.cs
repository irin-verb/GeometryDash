using Model.Game.GameObjects;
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
    public class PhysicsGameMap : Map.Map
    {
        private const double TIME_TICK = 0.5;
        private const int CAMERA_WIDTH = 16;
        private const int CAMERA_HIGHT = 6;


        public double CameraWidth { get; }
        public double CameraHeight { get; }


        private Player _initialPlayer;

        private ImmutableList<GameObject>? _cachedCameraObjects;
        private (int X, int Y)? _lastPlayerCell;


        public Player Player { get; private set; }

        public ImmutableList<Portal> Portals { get; }
        public ImmutableList<GameObject> PhysicalBarriers { get; } // border, finish, platforms, spikes

        public GameObjGrid GlobalGrid { get; } // portals + physicalbarriers
        public GameObjGrid BarriersGrid { get; } // physicalbarriers

        public PhysicsGameMap(double parWidth, double parHeight, Player parPlayer, List<Portal> parPortals, List<GameObject> parPhysicalBarriers) : base(parWidth, parHeight)
        {
            _initialPlayer = new Player(parPlayer);
            Player = new Player(parPlayer);
            Portals = parPortals.ToImmutableList();
            PhysicalBarriers = parPhysicalBarriers.ToImmutableList();

            double gridSize = Math.Max(Player.Shape.FastBounds.ToSizes().Height, Player.Shape.FastBounds.ToSizes().Width);
            var size = (int)Math.Ceiling(gridSize * 2);

            GlobalGrid = new GameObjGrid(size);
            GlobalGrid.Add(Portals);
            GlobalGrid.Add(PhysicalBarriers);
            BarriersGrid = new GameObjGrid(size);
            BarriersGrid.Add(PhysicalBarriers);

            CameraWidth = (CAMERA_WIDTH + 1) * GlobalGrid.CellSize;;
            CameraHeight = (CAMERA_HIGHT * 2 + 1) * GlobalGrid.CellSize ;
        }

        public void Reset()
        {
            Player = new Player(_initialPlayer);
        }
        
        public double GetScore() => Player.Shape.Position.X / Width * 100;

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

        public void Jump()
        {
            //Player.Kill();
            // ДЛЯ ПРЫЖКА _ ПРОВЕРКА НА STAND ПРИ РЕЖИМЕ ПЕРЕМЕЩЕНИЯ NORMAL
            //Player.Jump();
        }

        public void Act()
        {
            var tempPos = Player.Move(TIME_TICK);
            // пробегаемся по всем ФИЗ барьерам + границы карты (прав, лев) 
            // ВАЖНО при коллизии коррекция в обратную от объекта сторону - бежим вперед - а корректир назад
            // СНАЧАЛА коррекция по быстрым границам, затем более точная. 
            // задаем новую позицию (нового  игрока)

            // после коррекции смотрим уже на коллизии и тип реакции
            // Stand БЫЛО БЫ НЕПЛОХО ХРАНИТЬ ГДЕ_ТО
            // Change собственно меняем режим игрока на режим портала 
            // Win Kill убиваем игрока
        }

        public static (bool, GameObject?) ValidateNoCollisions(GameObject parObj, GameObjGrid parGrid)
        {
            var candidates = parGrid.Search(parObj.Shape.FastBounds);
            foreach (var other in candidates)
            {
                if (other == parObj) continue;
                if (other.Collides(parObj))
                    return (false, other);
            }
            return (true, null);
        }


    }
}
