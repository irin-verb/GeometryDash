using Model.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View;

namespace ViewConsole.Menu
{
    /// <summary>
    /// Представление меню в консоли
    /// </summary>
    public class MenuViewConsole : MenuView
    {
        /// <summary>
        /// Заголовок окна
        /// </summary>
        private const string TITLE = "GeometryDash";

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parMenu">Меню</param>
        public MenuViewConsole(Model.Menu.Menu parMenu) : base(parMenu)
        {
            Console.Title = TITLE;
        }

        /// <summary>
        /// Создание представления для пункта меню
        /// </summary>
        /// <param name="parMenuItem">Пункт меню</param>
        /// <returns>Представление пункта меню</returns>
        public override MenuItemView CreateMenuItemView(MenuItem parMenuItem)
        {
            return new MenuItemViewConsole(parMenuItem);
        }

        /// <summary>
        /// Рисование
        /// </summary>
        public override void Draw()
        {                       
            Console.Clear();

            int consoleWidth = Console.WindowWidth;
            int padding = (consoleWidth - TITLE.Length) / 2;

            Console.WriteLine(new string('=', consoleWidth));
            Console.WriteLine(new string(' ', padding) + TITLE + new string(' ', padding));
            Console.WriteLine(new string('=', consoleWidth));
            Console.WriteLine();

            foreach (MenuItemViewConsole elMenuItemView in Items.Values.Cast<MenuItemViewConsole>())
            {
                elMenuItemView.Draw();
            }
        }
    }
}
