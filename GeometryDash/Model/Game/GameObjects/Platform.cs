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
        {
            var res = PlayerIntersectionResult.Kill;
            if ((!Collides(parPlayer)) && OnPlatformTop(parPlayer))  
            {
                res = PlayerIntersectionResult.Stand;
            }
            return res;
        }

        /// <summary>
        /// Стоит ли игрок на верхней грани платформы
        /// </summary>
        /// <param name="parPlayer">Игрок</param>
        /// <returns>Игрок стоит на верхней грани</returns>
        private bool OnPlatformTop(Player parPlayer)
        {
            if (parPlayer.GameMode.MoveMode != MoveMode.Normal) return false;
            var gravityReverced = parPlayer.GameMode.Gravity < 0;

            var quadr = (Quadrangle)Shape;
            var (aQ, bQ) = gravityReverced ? quadr.GetBottomSide() : quadr.GetTopSide();
            var (minQ, maxQ) = (quadr.MinCoord, quadr.MaxCoord);

            var line = new Line(aQ, bQ, minQ, maxQ);
            return parPlayer.GetIntersection(line) == IntersectionType.Touch;
        }
    }
}
