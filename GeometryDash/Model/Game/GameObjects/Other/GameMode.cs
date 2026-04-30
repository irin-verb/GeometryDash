using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.GameObjects.Color;
using Model.Game.Geometry;

namespace Model.Game.GameObjects.Other
{
    /// <summary>
    /// Режим игры
    /// </summary>
    public class GameMode
    {
        /// <summary>
        /// Скорость по оси X
        /// </summary>
        public double SpeedX { get; private set; }

        /// <summary>
        /// Скорость по оси Y при прыжке
        /// </summary>
        public double SpeedJump { get; private set; }

        /// <summary>
        /// Ускорение гравитации
        /// </summary>
        public double Gravity { get; private set; }

        /// <summary>
        /// Режим перемещения
        /// </summary>
        public MoveMode MoveMode { get; private set; }

        /// <summary>
        /// Цветовая схема
        /// </summary>
        public ColorScheme ColorScheme { get; private set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parSpeedX">Скорость по оси X</param>
        /// <param name="parSpeedJump">Скорость по оси Y при прыжке</param>
        /// <param name="parGravity">Ускорение гравитации</param>
        /// <param name="parMoveMode">Режим перемещения</param>
        /// <param name="parColorScheme">Цветовая схема</param>
        /// <exception cref="ArgumentException">Недопустимые значения скоростей и ускорения</exception>
        public GameMode(double parSpeedX, double parSpeedJump, double parGravity, MoveMode parMoveMode, ColorScheme parColorScheme)
        {
            if (parSpeedX == 0 || parSpeedJump == 0 || parGravity == 0)
                throw new ArgumentException();

            MoveMode = parMoveMode;
            ColorScheme = parColorScheme;

            SpeedX = parSpeedX > 0 ? parSpeedX : -parSpeedX;
            Gravity = parGravity;
            SpeedJump = parGravity < 0 ? Math.Abs(parSpeedJump) : -Math.Abs(parSpeedJump);
        }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parMode">Режим игры</param>
        public GameMode(GameMode parMode)
        {
            MoveMode = parMode.MoveMode;
            ColorScheme = parMode.ColorScheme.Copy();

            SpeedX = parMode.SpeedX;
            Gravity = parMode.Gravity;
            SpeedJump = parMode.SpeedJump;
        }

        /// <summary>
        /// Копировать режим игры
        /// </summary>
        /// <returns>Копия режима игры</returns>
        public GameMode Copy() => new GameMode(this);

    }
}
