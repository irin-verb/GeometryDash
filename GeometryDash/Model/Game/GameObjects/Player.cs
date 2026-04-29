using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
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
        /// Игрок может прыгать
        /// </summary>
        public bool CanJump { get; private set; }

        /// <summary>
        /// Текущая скорость по Y
        /// </summary>
        public double CurrSpeedY { get; private set; }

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
            CurrSpeedY = 0;
            GameMode = parMode.Copy();
            CanJump = (GameMode.MoveMode == MoveMode.Flight);
        }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPosition">Координаты</param>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parMode">Режим игры</param>
        /// <param name="parMinCoord">Минимальная точка координатной плоскости</param>
        /// <param name="parMaxCoord">Максимальная точка координатной плоскости</param>
        /// <param name="parIsAlive">Игрок жив</param>
        /// <param name="parCanJump">Игрок может прыгать</param>
        /// <param name="parCurrSpeedY">Текущая скорость игрока</param>
        public Player(Point parPosition, double parWidth, GameMode parMode, Point parMinCoord, Point parMaxCoord, bool parIsAlive, bool parCanJump, double parCurrSpeedY)
            : base(new Quadrangle(parPosition, parMinCoord, parMaxCoord, parWidth, parWidth))
        {
            CurrSpeedY = parCurrSpeedY;
            GameMode = parMode.Copy();
            CanJump = parCanJump;
            IsAlive = parIsAlive;
        }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parPl">Игрок</param>
        public Player(Player parPl) : base(parPl)
        {
            IsAlive = parPl.IsAlive;
            CanJump = parPl.CanJump;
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
            CanJump = (GameMode.MoveMode == MoveMode.Flight);
        }

        /// <summary>
        /// Убить
        /// </summary>
        public void Kill()
        {
            IsAlive = false;
            CanJump = false;
        }

        /// <summary>
        /// Установить возможность прыгать
        /// </summary>
        /// <param name="parCanJump">Флаг может ли прыгать</param>
        public void SetJump(bool parCanJump)
        {
            CanJump = parCanJump;
        }

        /// <summary>
        /// Обнулить скорость движения по оси ординат
        /// </summary>
        public void ResetYVelocity()
        {
            CurrSpeedY = 0f;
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
        /// Перемещение игрока
        /// </summary>
        /// <param name="parPoint">Новые координаты</param>
        /// <returns>Передвинутый игрок</returns>
        public Player MoveTo(Point parPoint)
        {
            var sizes = Shape.FastBounds.ToSizes();
            var (minX, maxX) = (Shape.MinCoord.X, Shape.MaxCoord.X - sizes.Width);
            var (minY, maxY) = (Shape.MinCoord.Y, Shape.MaxCoord.Y - sizes.Height);
            var x = parPoint.X < minX ? minX : parPoint.X > maxX ? maxX : parPoint.X;
            var y = parPoint.Y < minY ? minY : parPoint.Y > maxY ? maxY : parPoint.Y;
            var pos = new Point(x, y);
            return new Player(pos, sizes.Width, GameMode, Shape.MinCoord, Shape.MaxCoord, IsAlive, CanJump, CurrSpeedY);
        }

        /// <summary>
        /// Прыгнуть
        /// </summary>
        public void Jump()
        {
            if (CanJump) CurrSpeedY = GameMode.SpeedJump;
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
