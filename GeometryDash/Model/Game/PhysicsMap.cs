using Model.Game.GameObjects;
using Model.Game.Geometry.Polygons;
using Model.Game.Map;
using Model.Game.Map.Builder;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game
{
    public class PhysicsMap : Map.Map
    {
        private const double TIME_TICK = 0.5;

        private Player _initialPlayer;

        public Player Player { get; private set; }

        public ImmutableList<Portal> Portals { get; }
        public ImmutableList<GameObject> PhysicalBarriers { get; } // border, finish, platforms, spikes

        public MapGrid GlobalGrid { get; } // portals + physicalbarriers
        public MapGrid BarriersGrid { get; } // physicalbarriers

        public PhysicsMap(double parWidth, double parHeight, Player parPlayer, List<Portal> parPortals, List<GameObject> parPhysicalBarriers) : base(parWidth, parHeight)
        {
            _initialPlayer = new Player(parPlayer);
            Player = new Player(parPlayer);
            Portals = parPortals.ToImmutableList();
            PhysicalBarriers = parPhysicalBarriers.ToImmutableList();

            double gridSize = Math.Max(Player.Shape.FastBounds.ToSizes().Height, Player.Shape.FastBounds.ToSizes().Width);
            var size = (int)Math.Ceiling(gridSize * 2);

            GlobalGrid = new MapGrid(size);
            GlobalGrid.Add(Portals);
            GlobalGrid.Add(PhysicalBarriers);
            BarriersGrid = new MapGrid(size);
            BarriersGrid.Add(PhysicalBarriers);
        }

        public void Reset()
        {
            Player = new Player(_initialPlayer);
        }
        
        public double GetScore() => Player.Shape.Position.X / Width * 100;

        public void Jump()
        {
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

        public static (bool, GameObject?) ValidateNoCollisions(GameObject parObj, MapGrid parGrid)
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
