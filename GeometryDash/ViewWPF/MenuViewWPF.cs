using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;
using MenuItem = Model.Menu.MenuItem;
using View;

namespace ViewWPF.Menu
{
    /// <summary>
    /// Представление меню в WPF
    /// </summary>
    public class MenuViewWPF : MenuView
    {
        /// <summary>
        /// Заголовок окна
        /// </summary>
        private const string TITLE = "Geometry Dash";

        /// <summary>
        /// Ширина окна
        /// </summary>
        private const int WINDOW_WIDTH = 1280;

        /// <summary>
        /// Высота окна
        /// </summary>
        private const int WINDOW_HEIGHT = 720;

        /// <summary>
        /// Выделен следующий пункт
        /// </summary>
        public event Action? NextItemFocused = null;

        /// <summary>
        /// Выделен предыдущий пункт
        /// </summary>
        public event Action? PreviousItemFocused = null;

        /// <summary>
        /// Выбран выделенный пункт
        /// </summary>
        public event Action? FocusedItemSelected = null;

        /// <summary>
        /// Сетка для визуализации модели
        /// </summary>
        private readonly Grid _menuGrid = new();

        /// <summary>
        /// Окно программы
        /// </summary>
        public Window Window { get; private set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parMenu">Меню</param>
        public MenuViewWPF(Model.Menu.Menu parMenu) : base(parMenu)
        {
            Window = new()
            {
                Title = TITLE,
                Width = WINDOW_WIDTH,
                Height = WINDOW_HEIGHT,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.CanMinimize
            };

            _menuGrid.Focusable = true;
            _menuGrid.RowDefinitions.Clear();

            TextBlock header = new()
            {
                Text = TITLE,
                FontSize = 44,
                FontWeight = FontWeights.Bold,
                FontFamily = new FontFamily("Consolas"),
                TextAlignment = TextAlignment.Center
            };
            _menuGrid.Children.Add(header);

            foreach (MenuItemViewWPF elMenuItemViewWPF in Items.Values.Cast<MenuItemViewWPF>())
            {
                _menuGrid.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                elMenuItemViewWPF.Parent = _menuGrid;
            }
            _menuGrid.KeyDown += OnKeyDown;
        }

        /// <summary>
        /// Создание представления для пункта меню
        /// </summary>
        /// <param name="parMenuItem">Пункт меню</param>
        /// <returns>Представление пункта меню</returns>
        public override MenuItemView CreateMenuItemView(MenuItem parMenuItem)
        {
            return new MenuItemViewWPF(parMenuItem);
        }

        /// <summary>
        /// Рисование
        /// </summary>
        public override void Draw()
        {
            _menuGrid.Focus();
            Window.Content = _menuGrid;

            if (!Window.IsVisible)
            {
                Window.Show();
            }     

            foreach (MenuItemViewWPF elMenuItemViewWPF in Items.Values.Cast<MenuItemViewWPF>())
            {
                elMenuItemViewWPF.Draw();
            }
        }

        /// <summary>
        /// Обработчик нажатий на клавишу
        /// </summary>
        /// <param name="parSender">Отправитель события</param>
        /// <param name="parEventArgs">Аргументы события</param>
        private void OnKeyDown(object parSender, KeyEventArgs parEventArgs)
        {
            switch (parEventArgs.Key)
            {
                case Key.Enter:
                    FocusedItemSelected?.Invoke();
                    break;
                case Key.Down:
                    NextItemFocused?.Invoke();
                    break;
                case Key.Up:
                    PreviousItemFocused?.Invoke();
                    break;
            }
        }
    }
}
