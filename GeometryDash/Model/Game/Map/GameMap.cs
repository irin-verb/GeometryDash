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
    public class GameMap : Map
    {
        private MapObjectFactory _mapObjectFactory;


        public GameMap(double parWidth, double parHeight) : base(parWidth, parHeight) 
        {
            _mapObjectFactory = new MapObjectFactory(parWidth, parHeight);
        }

        public void AddPlayer() { }
        public void AddPlatform() { }
        public void AddSpike() { }
        public void AddBorder() { }
        public void AddPortal() { }
        public void AddFinish() { }
     

    }
}
