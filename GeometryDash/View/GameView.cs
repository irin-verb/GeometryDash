using Model.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace View
{
    /// <summary>
    /// Представление игры
    /// </summary>
    public abstract class GameView : View
    {
        /// <summary>
        /// Экземпляр игры
        /// </summary>
        protected GeometryDash GameInstance { get; private set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public GameView()
        {
            GameInstance = GeometryDash.Instance;

            GameInstance.GameStarted += OnGameStart;
            GameInstance.GameEnded += OnGameEnd;
            GameInstance.GameReplayed += OnGameReplay;
        }

        /// <summary>
        /// Обновление представления при запуске игры
        /// </summary>
        protected abstract void OnGameStart();

        /// <summary>
        /// Обновление представления при окончании игры
        /// </summary>
        protected abstract void OnGameEnd();

        /// <summary>
        /// Обновление представления при повторной игре
        /// </summary>
        protected abstract void OnGameReplay();
    }
}
