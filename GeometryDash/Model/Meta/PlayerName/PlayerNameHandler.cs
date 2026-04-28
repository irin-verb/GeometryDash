using Model.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Model.Menu.PlayerName
{
    /// <summary>
    /// Обработчик ввода имени игрока
    /// </summary>
    public class PlayerNameHandler
    {
        /// <summary>
        /// Имя игрока
        /// </summary>
        public string PlayerName { get; set; } = string.Empty;

        /// <summary>
        /// Установить имя игрока у экземпляра игры
        /// </summary>
        public void SetGamePlayerName()
        {
            GeometryDash game = GeometryDash.Instance;
            game.PlayerName = PlayerName;
        }
    }
}
