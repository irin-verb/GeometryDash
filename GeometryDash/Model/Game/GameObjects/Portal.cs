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
    /// Портал
    /// </summary>
    public class Portal : GameObject
    {
        /// <summary>
        /// Режим игры
        /// </summary>
        public GameMode GameMode { get; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parMode">Режим игры</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Максимальная точка координатной плоскости</param>
        public Portal(Point parPosition, GameMode parMode, Point parMinCoord, Point parMaxCoord)
            : base(
                  new Line (
                      new Point(parPosition.X, Math.Min(parMinCoord.Y, parMaxCoord.Y)),
                      new Point(parPosition.X, Math.Max(parMinCoord.Y, parMaxCoord.Y)),
                      parMinCoord,
                      parMaxCoord
                      )
                  )
        {
            GameMode = parMode;
        }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parPortal">Портал</param>
        public Portal(Portal parPortal) : base(parPortal) 
        {
            GameMode = parPortal.GameMode.Copy();
        }

        /// <summary>
        /// Результат пересечения с игроком
        /// </summary>
        /// <param name="parPlayer">Игрок</param>
        /// <returns>Результат пересечения</returns>
        public override PlayerIntersectionResult OnPlayerIntersection(Player parPlayer)
            => PlayerIntersectionResult.Change;

    }
}
