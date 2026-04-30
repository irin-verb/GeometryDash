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
    /// Платформа
    /// </summary>
    public class Platform : GameObject
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Максимальная точка координатной плоскости</param>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parHeight">Высота</param>
        public Platform(Point parPosition, Point parMinCoord, Point parMaxCoord, double parWidth, double parHeight) 
            : base(new Quadrangle(parPosition, parMinCoord, parMaxCoord, parWidth, parHeight))
        { }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parPlatf">Платформа</param>
        public Platform(Platform parPlatf) : base(parPlatf) { }

        /// <summary>
        /// Результат пересечения с игроком
        /// </summary>
        /// <param name="parPlayer">Игрок</param>
        /// <returns>Результат пересечения</returns>
        public override PlayerIntersectionResult OnPlayerIntersection(Player parPlayer)
            => OnPlatformTop(parPlayer) ? PlayerIntersectionResult.Stand : PlayerIntersectionResult.Kill;

        /// <summary>
        /// Стоит ли игрок на верхней грани платформы
        /// </summary>
        /// <param name="parPlayer">Игрок</param>
        /// <returns>Игрок стоит на верхней грани</returns>
        private bool OnPlatformTop(Player parPlayer)
        {
            if (parPlayer.GameMode.MoveMode != MoveMode.Normal) return false;

            var playerBounds = parPlayer.Shape.FastBounds;
            var platformBounds = Shape.FastBounds;
            var usualGravity = parPlayer.GameMode.Gravity < 0;

            // 1. Проверка по горизонтали (игрок должен быть над платформой)
            bool horizontallyAligned =
                playerBounds.Right > platformBounds.Left &&
                playerBounds.Left < platformBounds.Right;

            // 2. Проверка по вертикали (близость к грани)
            bool nearTop = usualGravity ? 
                Math.Abs(playerBounds.Bottom - platformBounds.Top) < 1e-2 :
                Math.Abs(playerBounds.Top - platformBounds.Bottom) < 1e-2;

            // 3. Проверка направления движения
            // Игрок должен двигаться В СТОРОНУ платформы (падать на неё)
            bool falling = (usualGravity) ? parPlayer.CurrSpeedY <= 0 : parPlayer.CurrSpeedY >= 0;

            return horizontallyAligned && nearTop && falling;
        }
    }
}
