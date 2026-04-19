using Model.Game.GameObjects;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map
{
    public class GameMap : Map
    {
        public Player Player { get; }
        public ImmutableList<Portal> Portals { get; }
        public ImmutableList<GameObject> PhysicalBarriers { get; } // border, finish, platforms, spikes
        public MapGrid Grid { get; }

        public GameMap(double parWidth, double parHeight, Player parPlayer, List<Portal> parPortals, List<GameObject> parPhysicalBarriers) : base(parWidth, parHeight)
        {
            Player = parPlayer;
            Portals = parPortals.ToImmutableList();
            PhysicalBarriers = parPhysicalBarriers.ToImmutableList();
            double gridSize = Math.Max(Player.Shape.FastBounds.ToSizes().Height, Player.Shape.FastBounds.ToSizes().Width);
            Grid = new MapGrid((int)Math.Ceiling(gridSize * 2));
            Grid.Add(Portals);
            Grid.Add(PhysicalBarriers);
        }
        
    }
}
