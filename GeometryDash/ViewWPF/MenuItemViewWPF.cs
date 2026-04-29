using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows;
using System.Windows.Controls;
using MenuItem = Model.Menu.MenuItem;
using Model.Menu;
using View;

namespace ViewWPF.Menu
{
    /// <summary>
    /// Представление пункта меню в WPF
    /// </summary>
    public class MenuItemViewWPF : MenuItemView
    {
        /// <summary>
        /// Логический родитель
        /// </summary>
        private FrameworkElement _parent = null!;

        /// <summary>
        /// Блок для отображения пункта меню
        /// </summary>
        private readonly TextBlock _menuItemBlock = new()
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Center,
            TextAlignment = TextAlignment.Center,
            Margin = new(500, 100, 500, -50),
            Padding = new(20),
            FontFamily = new FontFamily("Consolas")
        };

        /// <summary>
        /// Пункт меню
        /// </summary>
        private readonly MenuItem _menuItem;

        /// <summary>
        /// Логический родитель
        /// </summary>
        public FrameworkElement Parent
        {
            get => _parent;
            set
            {
                _parent = value;
                ((IAddChild)_parent)?.AddChild(_menuItemBlock);
            }
        }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parMenuItem">Пункт меню</param>
        public MenuItemViewWPF(MenuItem parMenuItem) : base(parMenuItem)
        {
            _menuItem = parMenuItem;
            _menuItemBlock.Text = parMenuItem.Name;
            _menuItemBlock.FontSize = 32;
            Grid.SetRow(_menuItemBlock, parMenuItem.ID);
        }

        /// <summary>
        /// Рисование
        /// </summary>
        public override void Draw()
        {
            _menuItemBlock.Text = _menuItem.Name;
            _menuItemBlock.Foreground = new SolidColorBrush(Colors.Black);          
            if (MenuItem.State == MenuItemState.Focused)
            {
                _menuItemBlock.Background = new SolidColorBrush(Colors.Gray);
            }
            else
            {
                _menuItemBlock.Background = new SolidColorBrush(Colors.DarkGray);
            }
        }
    }
}
