using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Controller.Game;
using View;
using ViewWPF.Game;

namespace ControllerWPF.Game
{
    /// <summary>
    /// Контроллер игры в WPF
    /// </summary>
    public class GameControllerWPF : GameController
    {
        /// <summary>
        /// Окно игры
        /// </summary>
        private readonly Window _gameWindow;

        /// <summary>
        /// Холст для визуализации модели
        /// </summary>
        private readonly Canvas _canvas;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parGameWindow">Окно игры</param>
        public GameControllerWPF(Window parGameWindow)
        {
            _gameWindow = parGameWindow;
            GameView = CreateGameView();
            _canvas = ((GameViewWPF)GameView).Canvas;
        }

        /// <summary>
        /// Установка обработчика прыжка игрока
        /// </summary>
        protected override void SetOnPlayerJump()
        {
            _gameWindow.KeyDown += OnPlayerJump;
        }

        /// <summary>
        /// Обработчик прыжка игрока
        /// </summary>
        /// <param name="parSender">Отправитель события</param>
        /// <param name="parKeyEventArgs">Аргументы события</param>
        private void OnPlayerJump(object parSender, KeyEventArgs parKeyEventArgs)
        {
            if (parKeyEventArgs.Key == Key.Space)
            {
                DoPlayerJump();
            }
        }

        /// <summary>
        /// Установка обработчика повторной игры игрока
        /// </summary>
        protected override void SetOnPlayAgain()
        {
            _gameWindow.KeyDown += OnPlayAgain;
        }

        /// <summary>
        /// Обработчик повторной игры игрока
        /// </summary>
        /// <param name="parSender">Отправитель события</param>
        /// <param name="parKeyEventArgs">Аргументы события</param>
        private void OnPlayAgain(object parSender, KeyEventArgs parKeyEventArgs)
        {
            if (parKeyEventArgs.Key == Key.Enter)
            {
                PlayAgain();
            }
        }

        /// <summary>
        /// Установка обработчика выхода игрока из игры
        /// </summary>
        protected override void SetOnExit()
        {
            _gameWindow.KeyDown += OnExit;
        }

        /// <summary>
        /// Обработчик выхода игрока из игры
        /// </summary>
        /// <param name="parSender">Отправитель события</param>
        /// <param name="parKeyEventArgs">Аргументы события</param>
        private void OnExit(object parSender, KeyEventArgs parKeyEventArgs)
        {
            if (parKeyEventArgs.Key == Key.Escape)
            {
                Stop();
            }
        }

        /// <summary>
        /// Отключение обработчика прыжка игрока
        /// </summary>
        protected override void ResetOnPlayerJump()
        {
            _gameWindow.KeyDown -= OnPlayerJump;
        }

        /// <summary>
        /// Отключение обработчика повторной игры игрока
        /// </summary>
        protected override void ResetOnPlayAgain()
        {
            _gameWindow.KeyDown -= OnPlayAgain;
        }

        /// <summary>
        /// Отключение обработчика выхода игрока из игры
        /// </summary>
        protected override void ResetOnExit()
        {
            _gameWindow.KeyDown -= OnExit;
        }

        /// <summary>
        /// Создание представления игры
        /// </summary>
        /// <returns>Представление игры</returns>
        protected override GameView CreateGameView()
        {
            return new GameViewWPF(_gameWindow);
        }
    }
}
