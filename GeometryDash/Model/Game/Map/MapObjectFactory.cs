using Model.Game.GameObjects;
using Model.Game.GameObjects.Other;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map
{
    /// <summary>
    /// Фабрика игровых объектов
    /// </summary>
    public class MapObjectFactory : Map
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parWidth">Высота</param>
        /// <param name="parHeight">Ширина</param>
        public MapObjectFactory(double parWidth, double parHeight) : base(parWidth, parHeight) { }

        /// <summary>
        /// Создание шипа
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parHight">Высота</param>
        /// <param name="parDirection">Направление</param>
        /// <returns>Шип</returns>
        public GameObject CreateSpike(Point parPosition, double parHight, Direction parDirection)
         => new Spike(parPosition, MinPoint, MaxPoint, parHight, parDirection);

        /// <summary>
        /// Создание платформы
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parHeight">Высота</param>
        /// <returns>Платформа</returns>
        public GameObject CreatePlatform(Point parPosition, double parWidth, double parHeight)
            => new Platform(parPosition, MinPoint, MaxPoint, parWidth, parHeight);

        /// <summary>
        /// Создание границы
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <returns>Граница</returns>
        public GameObject CreateBorder(Point parPosition)
            => new Border(parPosition, MinPoint, MaxPoint);

        /// <summary>
        /// Создание финиша
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <returns>Финиш</returns>
        public GameObject CreateFinish(Point parPosition)
            => new Finish(parPosition, MinPoint, MaxPoint);

        /// <summary>
        /// Создание портала
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parMode">Режим игры</param>
        /// <returns>Портал</returns>
        public GameObject CreatePortal(Point parPosition, GameMode parMode)
            => new Portal(parPosition, parMode, MinPoint, MaxPoint);

        /// <summary>
        /// Создание игрока
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parMode">Режим игры</param>
        /// <returns>Игрок</returns>
        public GameObject CreatePlayer(Point parPosition, double parWidth, GameMode parMode)
            => new Player(parPosition, parWidth, parMode, MinPoint, MaxPoint);

        /// <summary>
        /// Создание квадрата
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parWidth">Ширина</param>
        /// <returns>Квадрат</returns>
        public GeometryObject CreateSquare(Point parPosition, double parWidth) 
            => new Quadrangle(parPosition, MinPoint, MaxPoint, parWidth, parWidth);

    }
}
