using Controller;
using Controller.Menu;
using Model.Menu;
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
    /// Контроллер меню в консоли
    /// </summary>
    public class MenuControllerConsole : MenuController
    {
        /// <summary>
        /// Представление меню
        /// </summary>
        private readonly MenuViewConsole _menuView = null!;

        /// <summary>
        /// Контроллер ввода имени игрока в консоли
        /// </summary>
        private readonly PlayerNameControllerConsole _playerNameControllerConsole;

        /// <summary>
        /// Контроллер рекордов в консоли
        /// </summary>
        private readonly RecordsControllerConsole _recordsControllerConsole;

        /// <summary>
        /// Контроллер справки в консоли
        /// </summary>
        private readonly HelpControllerConsole _helpControllerConsole;

        /// <summary>
        /// Конструктор
        /// </summary>
        public MenuControllerConsole()
        {
            Menu = new MainMenu();

            _menuView = new(Menu);
            _playerNameControllerConsole = new();
            _recordsControllerConsole = new();
            _helpControllerConsole = new();

            Menu[(int)MainMenuItem.Play].Selected += _playerNameControllerConsole.Start;
            Menu[(int)MainMenuItem.Records].Selected += _recordsControllerConsole.Start;
            Menu[(int)MainMenuItem.Help].Selected += _helpControllerConsole.Start;
            Menu[(int)MainMenuItem.Exit].Selected += System.Diagnostics.Process.GetCurrentProcess().Kill;

            _playerNameControllerConsole.NeedGoBack += Start;
            _recordsControllerConsole.NeedGoBack += Start;
            _helpControllerConsole.NeedGoBack += Start;
        }

        /// <summary>
        /// Запуск меню
        /// </summary>
        public override void Start()
        {
            _menuView.Draw();

            bool needGoOn = false;
            do
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                switch (keyInfo.Key)
                {
                    case ConsoleKey.Enter:
                        needGoOn = true;
                        Menu.SelectFocusedItem();
                        break;
                    case ConsoleKey.DownArrow:
                        Menu.FocusNextItem();
                        break;
                    case ConsoleKey.UpArrow:
                        Menu.FocusPreviousItem();
                        break;
                }
            } while (!needGoOn);
        }
    }
}
