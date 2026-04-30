using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Other
{
    /// <summary>
    /// Перечесление результатов пересечения игрока с игровыми объектами
    /// </summary>
    public enum PlayerIntersectionResult
    {
        /// <summary>
        /// Ничего
        /// </summary>
        None = 0,

        /// <summary>
        /// Игрок стоит платформе сверху
        /// </summary>
        Stand = 1,

        /// <summary>
        /// Смена режима игры у игрока
        /// </summary>
        Change = 2,

        /// <summary>
        /// Победа игрока
        /// </summary>
        Win = 3,

        /// <summary>
        /// Смерть игрока
        /// </summary>
        Kill = 4
    }
}
