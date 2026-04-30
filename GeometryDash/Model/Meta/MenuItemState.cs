using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Menu
{
    /// <summary>
    /// Состояние пункта меню
    /// </summary>
    public enum MenuItemState
    {
        /// <summary>
        /// Обычный
        /// </summary>
        Normal,

        /// <summary>
        /// Выделенный
        /// </summary>
        Focused,

        /// <summary>
        /// Выбранный
        /// </summary>
        Selected
    }
}
