using Model.Game.GameObjects.Other;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects
{
    /// <summary>
    /// Игровой объект
    /// </summary>
    public abstract class GameObject 
    {
        /// <summary>
        /// Геометрическая форма объекта
        /// </summary>
        public GeometryObject Shape { get; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parShape">Геометрическая форма</param>
        public GameObject(GeometryObject parShape)
        {
            Shape = parShape.Copy();
        }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parObj">Игровой объект</param>
        public GameObject(GameObject parObj) 
        {
            Shape = parObj.Shape.Copy();
        }

        /// <summary>
        /// Результат пересечения с игроком
        /// </summary>
        /// <param name="player">Игрок</param>
        /// <returns>Результат пересечения</returns>
        public abstract PlayerIntersectionResult OnPlayerIntersection(Player player);    

        /// <summary>
        /// Получить тип пересечения с игровым объектом
        /// </summary>
        /// <param name="parObj">Игровой объект</param>
        /// <returns>Тип пересечения</returns>
        public IntersectionType GetIntersection(GameObject parObj) => Shape.GetIntersection(parObj.Shape);

        /// <summary>
        /// Получить тип пересечения с геометрическим объектом
        /// </summary>
        /// <param name="parObj">Геометрический объект</param>
        /// <returns>Тип пересечения</returns>
        public IntersectionType GetIntersection(GeometryObject parObj) => Shape.GetIntersection(parObj);

        /// <summary>
        /// Пересекается ли с игровым объектом
        /// </summary>
        /// <param name="parObj">Игровой объект</param>
        /// <returns>Пересечение</returns>
        public bool Intersects(GameObject parObj) => GetIntersection(parObj) != IntersectionType.None;

        /// <summary>
        /// Пересекается ли с геометрическим объектом
        /// </summary>
        /// <param name="parObj">Геометрический объект</param>
        /// <returns>Пересечение</returns>
        public bool Intersects(GeometryObject parObj) => GetIntersection(parObj) != IntersectionType.None;

        /// <summary>
        /// Есть ли коллизия с игровым объектом
        /// </summary>
        /// <param name="parObj">ИГровой объект</param>
        /// <returns>Коллизия</returns>
        public bool Collides(GameObject parObj)
        {
            var type = GetIntersection(parObj);
            return type == IntersectionType.Inside || type == IntersectionType.Cross;
        }

        /// <summary>
        /// Есть ли коллизия с геометрическим объектом
        /// </summary>
        /// <param name="parObj">Геометрический объект</param>
        /// <returns>Коллизия</returns>
        public bool Collides(GeometryObject parObj)
        {
            var type = GetIntersection(parObj);
            return type == IntersectionType.Inside || type == IntersectionType.Cross;
        }

        /// <summary>
        /// Строковое представление
        /// </summary>
        /// <returns>Строка</returns>
        public override string ToString()
        {
            return GetType().Name + " " + Shape.ToString();
        }

    }
}
