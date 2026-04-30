using Model.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using View;

namespace Controller.Game
{
    /// <summary>
    /// Контроллер игры
    /// </summary>
    public abstract class GameController : Controller
    {
        /// <summary>
        /// Экземпляр игры
        /// </summary>
        private readonly GeometryDash _gameInstance;

        /// <summary>
        /// Экземпляр игры
        /// </summary>
        protected GeometryDash GameInstance
        {
            get => _gameInstance;
        }

        /// <summary>
        /// Представление игры
        /// </summary>
        protected GameView GameView { get; set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public GameController()
        {
            _gameInstance = GeometryDash.Instance;
            _gameInstance.GameEnded += End;
        }

        /// <summary>
        /// Установка обработчика прыжка игрока
        /// </summary>
        protected abstract void SetOnPlayerJump();

        /// <summary>
        /// Установка обработчика повторной игры игрока
        /// </summary>
        protected abstract void SetOnPlayAgain();

        /// <summary>
        /// Установка обработчика выхода игрока из игры
        /// </summary>
        protected abstract void SetOnExit();

        /// <summary>
        /// Отключение обработчика прыжка игрока
        /// </summary>
        protected abstract void ResetOnPlayerJump();

        /// <summary>
        /// Отключение обработчика повторной игры игрока
        /// </summary>
        protected abstract void ResetOnPlayAgain();

        /// <summary>
        /// Отключение обработчика выхода игрока из игры
        /// </summary>
        protected abstract void ResetOnExit();

        /// <summary>
        /// Создание представления игры
        /// </summary>
        /// <returns>Представление игры</returns>
        protected abstract GameView CreateGameView();

        /// <summary>
        /// Запуск игры
        /// </summary>
        public override void Start()
        {
            SetOnPlayerJump();

            _gameInstance.StartGame();
        }

        /// <summary>
        /// Конец игры
        /// </summary>
        private void End()
        {
            ResetOnPlayerJump();
            SetOnPlayAgain();
            SetOnExit();
        }

        /// <summary>
        /// Играть снова
        /// </summary>
        protected void PlayAgain()
        {
            SetOnPlayerJump();
            ResetOnPlayAgain();
            ResetOnExit();

            _gameInstance.PlayGameAgain();
        }

        /// <summary>
        /// Остановка игры
        /// </summary>
        protected void Stop()
        {
            ResetOnPlayAgain();
            ResetOnExit();

            _gameInstance.StopGame();
            GoBack();
        }

        /// <summary>
        /// Прыгнуть игроком
        /// </summary>
        protected void DoPlayerJump()
        {
            _gameInstance.Map.Player.Jump();
        }

    }
}
