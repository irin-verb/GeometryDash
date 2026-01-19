using Model.Game.GameObjects;
using Model.Game.GameObjects.Other;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using Model.Game.PhysicalObjects;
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

        public GameObject CreateSpike(Point parPosition, double parHight, Direction parDirection)
         => new Spike(parPosition, MinPoint, MaxPoint, parHight, parDirection);

        public GameObject CreatePlatform(Point parPosition, double parWidth, double parHeight)
            => new Platform(parPosition, MinPoint, MaxPoint, parWidth, parHeight);

        public GameObject CreateBorder(Point parPosition)
            => new Border(parPosition, MinPoint, MaxPoint);

        public GameObject CreateFinish(Point parPosition)
            => new Finish(parPosition, MinPoint, MaxPoint);

        public GameObject CreatePortal(Point parPosition, GameMode parMode)
            => new Portal(parPosition, parMode, MinPoint, MaxPoint);

        public GameObject CreatePlayer(Point parPosition, double parWidth, GameMode parMode)
            => new Player(parPosition, parWidth, parMode, MinPoint, MaxPoint);

        public GeometryObject CreateSquare(Point parPosition, double parWidth) 
            => new Quadrangle(parPosition, MinPoint, MaxPoint, parWidth, parWidth);

    }
}
