using Controller;
using ControllerWPF.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewWPF.Menu;

namespace ControllerWPF.Menu
{
    /// <summary>
    /// Контроллер ввода имени игрока в WPF
    /// </summary>
    public class PlayerNameControllerWPF : PlayerNameController
    {
        /// <summary>
        /// Представление ввода имени игрока
        /// </summary>
        private readonly PlayerNameViewWPF _playerNameView;

        /// <summary>
        /// Контроллер игры в WPF
        /// </summary>
        private readonly GameControllerWPF _gameControllerWPF;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parWindow">Окно программы</param>
        public PlayerNameControllerWPF(Window parWindow)
        {
            _playerNameView = new(parWindow, PlayerNameHandler.PlayerName);
            _playerNameView.GoBackSelected += GoBack;
            _playerNameView.GameStarted += OnGameStart;

            _gameControllerWPF = new(parWindow);
            _gameControllerWPF.NeedGoBack += Start;
        }

        /// <summary>
        /// Запуск ввода имени игрока
        /// </summary>
        public override void Start()
        {
            _playerNameView.Draw();
        }

        /// <summary>
        /// Запустить игру
        /// </summary>
        /// <param name="parPlayerName">Имя игрока</param>
        private void OnGameStart(string parPlayerName)
        {
            PlayerNameHandler.PlayerName = parPlayerName;
            PlayerNameHandler.SetGamePlayerName();
            _gameControllerWPF.Start();
        }
    }
}
