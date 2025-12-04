using Model.Game.Geometry;
using Model.Game.PhysicalObjects;
using Model.Game.Physics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map
{
    public class MapObjectFactory : Map
    {
        public MapObjectFactory(double parWidth, double parHeight) : base(parWidth, parHeight) { }

        public PhysicalObject CreateSpike(Point parPosition, double parHight, Direction parDirection)
         => new Spike(parPosition, MinPoint, MaxPoint, parHight, parDirection);

        public PhysicalObject CreatePlatform(Point parPosition, double parWidth, double parHeight)
            => new Platform(parPosition, MinPoint, MaxPoint, parWidth, parHeight);

        public PhysicalObject CreateBorder(Point parPosition)
            => new Border(parPosition, MinPoint, MaxPoint);

        public PhysicalObject CreateFinish(Point parPosition)
            => new Finish(parPosition, MinPoint, MaxPoint);

        public PhysicalObject CreatePortal(Point parPosition, GameMode parMode)
            => new Portal(parPosition, parMode, MinPoint, MaxPoint);

        public PhysicalObject CreatePlayer(Point parPosition, double parWidth, GameMode parMode)
            => new Player(parPosition, parWidth, parMode, MinPoint, MaxPoint);

        public PhysicalObject CreatePlayer(Point parPosition, double parWidth)
            => new Player(parPosition, parWidth, MinPoint, MaxPoint);

    }
}
