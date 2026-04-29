using Model.Game.GameObjects.Other;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects
{
    /// <summary>
    /// Граница карты
    /// </summary>
    public class Border : GameObject
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Максимальная точка координатной плоскости</param>
        public Border(Point parPosition, Point parMinCoord, Point parMaxCoord)
            : base(
                  new Line(
                      new Point(Math.Min(parMinCoord.X, parMaxCoord.X), parPosition.Y),
                      new Point(Math.Max(parMinCoord.X, parMaxCoord.X), parPosition.Y),
                      parMinCoord,
                      parMaxCoord
                      )
                  )
        { }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parBord">Граница карты</param>
        public Border(Border parBord) : base(parBord) { }

        /// <summary>
        /// Результат пересечения с игроком
        /// </summary>
        /// <param name="parPlayer">Игрок</param>
        /// <returns>Результат пересечения</returns>
        public override PlayerIntersectionResult OnPlayerIntersection(Player parPlayer)
            => PlayerIntersectionResult.Kill;
    }
}
