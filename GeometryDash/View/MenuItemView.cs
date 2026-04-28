using Model.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace View
{
    /// <summary>
    /// Представление пункта меню
    /// </summary>
    public abstract class MenuItemView : View
    {
        /// <summary>
        /// Пункт меню
        /// </summary>
        protected MenuItem MenuItem { get; set; }

        /// <summary>
        /// Позиция по X
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// Позиция по Y
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// Ширина
        /// </summary>
        public int Width { get; protected set; }

        /// <summary>
        /// Высота
        /// </summary>
        public int Height { get; protected set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parMenuItem">Пункт меню</param>
        public MenuItemView(MenuItem parMenuItem)
        {
            MenuItem = parMenuItem;
        }
    }
}
