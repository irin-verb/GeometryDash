using Model.Game.Exceptions;
using Model.Game.Geometry;
using Model.Game.PhysicalObjects;
using Model.Game.Physics;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map
{
    public class GameMap : Map
    {
        // стоит ли игрок на портале, определен ли его режим
        // в момент инициализации сразу границы
        // отслеживать обращение к объекту? готова ли карта. выброс ошибок
       //IMMULABLE ARRAY БЫСТРЕЕ


        private MapObjectFactory _mapObjectFactory;
        
        public string Music {  get; private set; }
        public Player Player { get; private set; }
        public List<PhysicalObject> Obstacles; // границы мира, шипы, платформы
        public List<PhysicalObject> TransparentLines; // порталы, финиш
        
        

        public GameMap(double parWidth, double parHeight) : base(parWidth, parHeight) 
        {
            _mapObjectFactory = new MapObjectFactory(parWidth, parHeight);
        }

        public void AddMusic(string parMusic)
        {
            if (!File.Exists(parMusic))
                throw new MapInitializationException();
            Music = parMusic;
        }

        public void AddPlayer(Point parPosition, double parWidth) {

            try
            {
            }
            catch (ArgumentOutOfRangeException ex) 
            {
                throw new MapInitializationException();
            }
        }
        public void AddPlatform() { }
        public void AddSpike() { }
        public void AddBorder() { }
        public void AddPortal() { }
        public void AddFinish() { }
        public bool IsValid() {  return true; }
     

    }
}
