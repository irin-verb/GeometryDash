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
    /// Финиш карты
    /// </summary>
    public class Finish : GameObject
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Максимальная точка координатной плоскости</param>
        public Finish(Point parPosition, Point parMinCoord, Point parMaxCoord)
            : base(
                  new Line(
                      new Point(parPosition.X, Math.Min(parMinCoord.Y, parMaxCoord.Y)),
                      new Point(parPosition.X, Math.Max(parMinCoord.Y, parMaxCoord.Y)),
                      parMinCoord,
                      parMaxCoord
                      )
                  )
        { }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parFinish">Финиш карты</param>
        public Finish(Finish parFinish) : base(parFinish) { }

        /// <summary>
        /// Результат пересечения с игроком
        /// </summary>
        /// <param name="parPlayer">Игрок</param>
        /// <returns>Результат пересечения</returns>
        public override PlayerIntersectionResult OnPlayerIntersection(Player parPlayer)
            => PlayerIntersectionResult.Win;

    }
}
