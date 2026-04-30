using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Menu;

namespace View
{
    /// <summary>
    /// Представление меню
    /// </summary>
    public abstract class MenuView : View
    {
        /// <summary>
        /// Представления пунктов меню
        /// </summary>
        protected Dictionary<int, MenuItemView> Items { get; set; } = new();

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parMenu">Модель меню, для которого создаётся представление</param>
        public MenuView(Model.Menu.Menu parMenu)
        {
            foreach (MenuItem elMenuItem in parMenu.Items)
            {
                Items.Add(elMenuItem.ID, CreateMenuItemView(elMenuItem));
            }

            parMenu.NeedRedraw += Draw;
        }

        /// <summary>
        /// Создание представления для пункта меню
        /// </summary>
        /// <param name="parMenuItem">Пункт меню</param>
        /// <returns>Представление пункта меню</returns>
        public abstract MenuItemView CreateMenuItemView(MenuItem parMenuItem);
    }
}
