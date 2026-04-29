using Controller;
using ControllerWPF.Game;
using Model.Menu;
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
    /// Контроллер меню в WPF
    /// </summary>
    public class MenuControllerWPF : MenuController
    {
        /// <summary>
        /// Представление меню
        /// </summary>
        private MenuViewWPF _menuView = null!;

        /// <summary>
        /// Окно программы
        /// </summary>
        private readonly Window _window;

        /// <summary>
        /// Контроллер ввода имени игрока в WPF
        /// </summary>
        private readonly PlayerNameControllerWPF _playerNameControllerWPF;
      
        /// <summary>
        /// Контроллер рекордов в WPF
        /// </summary>
        private readonly RecordsControllerWPF _recordsControllerWPF;

        /// <summary>
        /// Контроллер справки в WPF
        /// </summary>
        private readonly HelpControllerWPF _helpControllerWPF;

        /// <summary>
        /// Представление меню
        /// </summary>
        public MenuViewWPF MenuView { get => _menuView; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public MenuControllerWPF()
        {
            Menu = new MainMenu();           

            _menuView = new(Menu);
            _menuView.PreviousItemFocused += Menu.FocusPreviousItem;
            _menuView.NextItemFocused += Menu.FocusNextItem;
            _menuView.FocusedItemSelected += Menu.SelectFocusedItem;

            _window = _menuView.Window;            
            _playerNameControllerWPF = new(_window);
            _recordsControllerWPF = new(_window);
            _helpControllerWPF = new(_window);

            Menu[(int)MainMenuItem.Play].Selected += _playerNameControllerWPF.Start;
            Menu[(int)MainMenuItem.Records].Selected += _recordsControllerWPF.Start;
            Menu[(int)MainMenuItem.Help].Selected += _helpControllerWPF.Start;
            Menu[(int)MainMenuItem.Exit].Selected += System.Diagnostics.Process.GetCurrentProcess().Kill;

            _playerNameControllerWPF.NeedGoBack += Start;
            _recordsControllerWPF.NeedGoBack += Start;
            _helpControllerWPF.NeedGoBack += Start;
        }

        /// <summary>
        /// Запуск меню
        /// </summary>
        public override void Start()
        {
            _menuView.Draw();
        }
    }
}
