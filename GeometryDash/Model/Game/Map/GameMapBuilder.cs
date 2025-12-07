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
    public class GameMapBuilder
    {
        // стоит ли игрок на портале, определен ли его режим
        // в момент инициализации сразу границы
        // отслеживать обращение к объекту? готова ли карта. выброс ошибок
       //IMMULABLE ARRAY БЫСТРЕЕ

        private MapObjectFactory _mapObjectFactory;

        private double _mapWidth;
        private double _mapHeight;

        private Border _upperBorder;
        private Border _lowerBorder;
        private Finish _finish;

        private Point? _playerPosition = null;
        private double? _playerWidth = null;

        private string? _music;
        private Player? _player;

        private List<Platform>? _platforms;
        private List<Spike>? _spikes;
        private List<Portal>? _portals;

        public GameMapBuilder(double parWidth, double parHeight)
        {
            _mapWidth = parWidth;
            _mapHeight = parHeight;
            _mapObjectFactory = new MapObjectFactory(parWidth, parHeight);
            _upperBorder = (Border)_mapObjectFactory.CreateBorder(new Point(0, _mapHeight));
            _lowerBorder = (Border)_mapObjectFactory.CreateBorder(new Point(0, 0));
            _finish = (Finish)_mapObjectFactory.CreateFinish(new Point(_mapWidth, 0));
        }

        public void AddMusic(string parMusic)
        {
            if (_music != null)
                throw new MapInicializationException(MapInicializationException.DefinedMusic);
            if (!File.Exists(parMusic))
                throw new MapInicializationException(MapInicializationException.NotFoundMusic);
            _music = parMusic;
        }

        // Отлов ошибок с коллизиями!
        public void AddPlayer(Point parPosition, double parWidth) {
            if (_playerPosition != null || _playerWidth != null)
                throw new MapInicializationException(MapInicializationException.DefinedPlayer);
            _playerPosition = parPosition;
            _playerWidth = parWidth;  
        }

        public void AddPlatform(Point parPosition, double parWidth, double parHeight) 
        {
            if (_platforms == null) 
                _platforms = new List<Platform>();
            _platforms.Add((Platform)_mapObjectFactory.CreatePlatform(parPosition, parWidth, parHeight));
        }

        public void AddSpike(Point parPosition, double parHight, Direction parDirection) 
        { 
            if (_spikes == null) 
                _spikes = new List<Spike>();
            _spikes.Add((Spike)_mapObjectFactory.CreateSpike(parPosition, parHight, parDirection));
        }

        public void AddPortal(Point parPosition, GameMode parMode) 
        {
            if (_portals == null)
                _portals = new List<Portal>();
            _portals.Add((Portal)_mapObjectFactory.CreatePortal(parPosition, parMode));
        }

        private void CheckAllDefinedFields() 
        {
            if (_playerPosition == null || _playerWidth == null)
                throw new MapInicializationException(MapInicializationException.NotDefinedPlayer);
            if (_music == null)
                throw new MapInicializationException(MapInicializationException.NotDefinedMusic);
            if (_platforms == null)
                throw new MapInicializationException(MapInicializationException.NotDefinedPlatforms);
            if (_spikes == null)
                throw new MapInicializationException(MapInicializationException.NotDefinedSpikes);
            if (_platforms == null)
                throw new MapInicializationException(MapInicializationException.NotDefinedPortals);
        }

        public GameMap Build()
        {
            CheckAllDefinedFields();
            
        // опр game mode  
        _player = _mapObjectFactory.CreatePlayer(_playerPosition, _playerWidth, null);
        }
     

    }
}
