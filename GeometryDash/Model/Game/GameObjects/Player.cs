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
    /// Игрок
    /// </summary>
    public class Player : GameObject
    {
        /// <summary>
        /// Игрок жив
        /// </summary>
        public bool IsAlive { get; private set; } = true;

        /// <summary>
        /// Текущая скорость по Y
        /// </summary>
        public double CurrSpeedY { get; private set; } = 0;

        /// <summary>
        /// Текущий режим игры
        /// </summary>
        public GameMode GameMode { get; private set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parMode">Режим игры</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Максимальная точка координатной плоскости</param>
        public Player(Point parPosition, double parWidth, GameMode parMode, Point parMinCoord, Point parMaxCoord) 
            : base(new Quadrangle(parPosition, parMinCoord, parMaxCoord, parWidth, parWidth))
        {
            GameMode = parMode;
        }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parPl">Игрок</param>
        public Player(Player parPl) : base(parPl)
        {
            IsAlive = parPl.IsAlive;
            CurrSpeedY = parPl.CurrSpeedY;
            GameMode = parPl.GameMode.Copy();
        }

        /// <summary>
        /// Сменить режим игры
        /// </summary>
        /// <param name="parMode"></param>
        public void ChangeMode(GameMode parMode) 
        { 
            GameMode = parMode;
        }

        /// <summary>
        /// Убить
        /// </summary>
        public void Kill()
        {
            IsAlive = false;
        }

        /// <summary>
        /// Рассчитать следующее положение игрока
        /// </summary>
        /// <param name="parTime">Тик времени</param>
        /// <returns>Координаты</returns>
        public Point Move(double parTime)
        {
            // равномерное по X
            var x = Shape.Position.X + GameMode.SpeedX;
            // равноускоренное по Y
            CurrSpeedY += GameMode.Gravity * parTime;
            var y = Shape.Position.Y + CurrSpeedY * parTime;

            return new Point(x, y);
        } 

        /// <summary>
        /// Прыгнуть
        /// </summary>
        public void Jump()
        {
            CurrSpeedY = GameMode.SpeedJump;
        }

        /// <summary>
        /// Результат пересечения с игроком
        /// </summary>
        /// <param name="parPlayer">Игрок</param>
        /// <returns>Результат пересечения</returns>
        public override PlayerIntersectionResult OnPlayerIntersection(Player parPlayer)
            => PlayerIntersectionResult.None;

    }
}
