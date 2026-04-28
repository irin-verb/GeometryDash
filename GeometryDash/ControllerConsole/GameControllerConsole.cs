using Controller;
using Controller.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View;
using ViewConsole;

namespace ControllerConsole.Game
{
    /// <summary>
    /// Контроллер игры в консоли
    /// </summary>
    public class GameControllerConsole : GameController
    {
        /// <summary>
        /// Необходимо ли перейти на предыдущий экран
        /// </summary>
        private bool _needGoBack;

        /// <summary>
        /// Клавиша нажата
        /// </summary>
        private event Action<ConsoleKeyInfo> KeyDown = null!;

        /// <summary>
        /// Конструктор
        /// </summary>
        public GameControllerConsole()
        {
            GameView = CreateGameView();
        }

        /// <summary>
        /// Установка обработчика прыжка игрока
        /// </summary>
        protected override void SetOnPlayerJump()
        {
            KeyDown += OnPlayerJump;
        }

        /// <summary>
        /// Обработчик прыжка игрока
        /// </summary>
        /// <param name="parKeyInfo">Информация о нажатой клавише</param>
        private void OnPlayerJump(ConsoleKeyInfo parKeyInfo)
        {
            if (parKeyInfo.Key == ConsoleKey.Spacebar)
            {
                DoPlayerJump();
            }
        }

        /// <summary>
        /// Установка обработчика повторной игры игрока
        /// </summary>
        protected override void SetOnPlayAgain()
        {
            KeyDown += OnPlayAgain;
        }

        /// <summary>
        /// Обработчик повторной игры игрока
        /// </summary>
        /// <param name="parKeyInfo">Информация о нажатой клавише</param>
        private void OnPlayAgain(ConsoleKeyInfo parKeyInfo)
        {
            if (parKeyInfo.Key == ConsoleKey.Enter)
            {
                PlayAgain();
            }
        }

        /// <summary>
        /// Установка обработчика выхода игрока из игры
        /// </summary>
        protected override void SetOnExit()
        {
            KeyDown += OnExit;
        }

        /// <summary>
        /// Обработчик выхода игрока из игры
        /// </summary>
        /// <param name="parKeyInfo">Информация о нажатой клавише</param>
        private void OnExit(ConsoleKeyInfo parKeyInfo)
        {
            if (parKeyInfo.Key == ConsoleKey.Escape)
            {
                _needGoBack = true;
                Stop();
            }
        }

        /// <summary>
        /// Отключение обработчика прыжка игрока
        /// </summary>
        protected override void ResetOnPlayerJump()
        {
            KeyDown -= OnPlayerJump;
        }

        /// <summary>
        /// Отключение обработчика повторной игры игрока
        /// </summary>
        protected override void ResetOnPlayAgain()
        {
            KeyDown -= OnPlayAgain;
        }

        /// <summary>
        /// Отключение обработчика выхода игрока из игры
        /// </summary>
        protected override void ResetOnExit()
        {
            KeyDown -= OnExit;
        }

        /// <summary>
        /// Создание представления игры
        /// </summary>
        /// <returns>Представление игры</returns>
        protected override GameView CreateGameView()
        {
            return new GameViewConsole();
        }

        /// <summary>
        /// Запуск игры
        /// </summary>
        public override void Start()
        {
            base.Start();

            _needGoBack = false;
            do
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                KeyDown?.Invoke(key);
            } while (!_needGoBack);
        }
    }
}
