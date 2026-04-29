using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.GameObjects.Other;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;

namespace Model.Game.GameObjects
{
    /// <summary>
    /// Шип
    /// </summary>
    public class Spike : GameObject
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Максимальная точка координатной плоскости</param>
        /// <param name="parHight">Высота</param>
        /// <param name="parDirection">Направление</param>
        public Spike(Point parPosition, Point parMinCoord, Point parMaxCoord, double parHight, Direction parDirection) 
            : base(new Triangle(parPosition, parMinCoord, parMaxCoord, parHight, parDirection))
        { }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parSpike">Шип</param>
        public Spike(Spike parSpike): base(parSpike) { }

        /// <summary>
        /// Результат пересечения с игроком
        /// </summary>
        /// <param name="parPlayer">Игрок</param>
        /// <returns>Результат пересечения</returns>
        public override PlayerIntersectionResult OnPlayerIntersection(Player parPlayer)
            => PlayerIntersectionResult.Kill;

    }
}
