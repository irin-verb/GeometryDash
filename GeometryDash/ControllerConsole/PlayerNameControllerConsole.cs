using Controller;
using ControllerConsole.Game;
using Model.Menu.PlayerName;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewConsole.Menu;

namespace ControllerConsole.Menu
{
    /// <summary>
    /// Контроллер ввода имени игрока в консоли
    /// </summary>
    public class PlayerNameControllerConsole : PlayerNameController
    {
        /// <summary>
        /// Представление ввода имени игрока
        /// </summary>
        private readonly PlayerNameViewConsole _playerNameView;

        /// <summary>
        /// Контроллер игры в консоли
        /// </summary>
        private readonly GameControllerConsole _gameControllerConsole;

        /// <summary>
        /// Конструктор
        /// </summary>
        public PlayerNameControllerConsole()
        {
            _playerNameView = new(PlayerNameHandler.PlayerName);

            _gameControllerConsole = new();
            _gameControllerConsole.NeedGoBack += Start;
        }

        /// <summary>
        /// Запуск ввода имени игрока
        /// </summary>
        public override void Start()
        {
            _playerNameView.Draw();

            bool needGoBack = false;
            do
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                switch (keyInfo.Key)
                {
                    case ConsoleKey.Backspace:
                        if (PlayerNameHandler.PlayerName.Length > 0)
                        {
                            PlayerNameHandler.PlayerName =
                                PlayerNameHandler.PlayerName.Remove(
                                PlayerNameHandler.PlayerName.Length - 1);
                        }                       
                        break;
                    case ConsoleKey.Enter:
                        if (PlayerNameHandler.PlayerName.Length >= 3)
                        {
                            OnGameStart();
                        }
                        break;
                    case ConsoleKey.Escape:
                        needGoBack = true;
                        GoBack();
                        break;
                    default:
                        if (PlayerNameHandler.PlayerName.Length < 20)
                        {
                            PlayerNameHandler.PlayerName += keyInfo.KeyChar;
                        }                            
                        break;
                }
                _playerNameView.PlayerName = PlayerNameHandler.PlayerName;
                _playerNameView.Draw();
            } while (!needGoBack);
        }

        /// <summary>
        /// Запустить игру
        /// </summary>
        private void OnGameStart()
        {
            PlayerNameHandler.SetGamePlayerName();
            _gameControllerConsole.Start();
        }
    }
}
