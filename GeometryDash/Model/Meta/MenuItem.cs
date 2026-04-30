using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Menu
{
    /// <summary>
    /// Пункт меню
    /// </summary>
    public class MenuItem
    {
        /// <summary>
        /// Выбор пункта меню
        /// </summary>
        public event Action? Selected = null;

        /// <summary>
        /// Состояние пункта меню
        /// </summary>
        private MenuItemState _state = MenuItemState.Normal;

        /// <summary>
        /// ID пункта меню
        /// </summary>
        public int ID { get; private set; }

        /// <summary>
        /// Имя пункта меню
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Состояние пункта меню
        /// </summary>
        public MenuItemState State
        {
            get => _state;
            set
            {
                _state = value;
                if (_state == MenuItemState.Selected)
                {
                    Selected?.Invoke();
                    _state = MenuItemState.Focused;
                }
            }
        }

        /// <summary>
        /// Создаёт пункт меню с заданным именем и ID
        /// </summary>
        /// <param name="parID">ID пункта меню</param>
        /// <param name="parName">Имя пункта меню</param>
        public MenuItem(int parID, string parName)
        {
            ID = parID;
            Name = parName;
        }

    }
}
