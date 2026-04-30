using Model.Menu;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View;

namespace ViewConsole.Menu
{
    /// <summary>
    /// Представление пункта меню в консоли
    /// </summary>
    public class MenuItemViewConsole : MenuItemView
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parMenuItem">Пункт меню</param>
        public MenuItemViewConsole(MenuItem parMenuItem) : base(parMenuItem) { }

        /// <summary>
        /// Рисование
        /// </summary>
        public override void Draw()
        {
            Console.ForegroundColor = ConsoleColor.Black;
            if (MenuItem.State is MenuItemState.Focused or MenuItemState.Selected)
            {
                Console.BackgroundColor = ConsoleColor.DarkGray;
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Gray;
            }

            string menuText = MenuItem.Name;
            int consoleWidth = Console.WindowWidth;
            int padding = (consoleWidth - menuText.Length) / 2;

            Console.WriteLine(new string(' ', padding) + menuText + new string(' ', padding));

            Console.ResetColor();
        }
    }
}
