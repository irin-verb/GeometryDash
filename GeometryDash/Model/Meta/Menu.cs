using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Menu
{
    /// <summary>
    /// Меню игры
    /// </summary>
    public class Menu
    {
        /// <summary>
        /// Необходимость перерисовки
        /// </summary>
        public event Action? NeedRedraw = null;

        /// <summary>
        /// Пункты меню
        /// </summary>
        private readonly Dictionary<int, MenuItem> _items = new();

        /// <summary>
        /// Индекс выделенного пункта меню
        /// </summary>
        public int FocusedItemIndex { get; protected set; } = -1;

        /// <summary>
        /// Пункты меню
        /// </summary>
        public IList<MenuItem> Items => _items.Values.ToList();

        /// <summary>
        /// Индексатор для получения пункта меню
        /// </summary>
        /// <param name="parID">Индекс пункта меню</param>
        /// <returns>Пункт меню с указанным индексом</returns>
        public MenuItem this[int parID]
        {
            get => _items[parID];
        }

        /// <summary>
        /// Добавление пункта меню
        /// </summary>
        /// <param name="parMenuItem">Пункт меню</param>
        protected void AddItem(MenuItem parMenuItem)
        {
            _items.Add(parMenuItem.ID, parMenuItem);
        }

        /// <summary>
        /// Выделение предыдущего пункта меню
        /// </summary>
        public void FocusPreviousItem()
        {
            int focusedItemIndex = FocusedItemIndex;
            FocusedItemIndex = FocusedItemIndex > 0 ? FocusedItemIndex - 1 : _items.Count - 1;

            _items[FocusedItemIndex].State = MenuItemState.Focused;
            _items[focusedItemIndex].State = MenuItemState.Normal;

            NeedRedraw?.Invoke();
        }

        /// <summary>
        /// Выделение следующего пункта меню
        /// </summary>
        public void FocusNextItem()
        {
            int focusedItemIndex = FocusedItemIndex;
            FocusedItemIndex = FocusedItemIndex < _items.Count - 1 ? FocusedItemIndex + 1 : 0;

            _items[FocusedItemIndex].State = MenuItemState.Focused;
            _items[focusedItemIndex].State = MenuItemState.Normal;

            NeedRedraw?.Invoke();
        }

        /// <summary>
        /// Выделение пункта меню по индексу
        /// </summary>
        /// <param name="parID">Индекс пункта меню</param>
        public void FocusItemByID(int parID)
        {
            FocusedItemIndex = Items.IndexOf(this[parID]);

            _items[FocusedItemIndex].State = MenuItemState.Focused;

            NeedRedraw?.Invoke();
        }

        /// <summary>
        /// Выбрать выделенный пункт меню
        /// </summary>
        public void SelectFocusedItem()
        {
            _items[FocusedItemIndex].State = MenuItemState.Selected;
        }
    }
}
