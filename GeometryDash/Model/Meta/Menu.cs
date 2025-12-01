using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Meta
{
    public class Menu
    {
        private Menu _parent = null;
        private Dictionary<int, MenuItem> _items = new Dictionary<int, MenuItem>();
        private Dictionary<int, MenuItem> _orderedItems = new Dictionary<int, MenuItem>();
        private MenuItem _lastSelectedItem = null;
        private int _selectedItemIndex = -1;
        public string Name { get; private set; }
        public MenuItem[] Items
        {
            get
            {
                return _items.Values.ToArray();
            }
        }
        public MenuItem this[int parId]
        {
            get
            {
                return _items[parId];
            }
        }
        public Menu(string parName, Menu parParent = null)
        {
            Name = parName;
            _parent = parParent;
        }
        public void AddMenuItem(MenuItem parMenuItem)
        {
            _items.Add(parMenuItem.Id, parMenuItem);
            _orderedItems.Add(_orderedItems.Count, parMenuItem);
        }
        public void SetMenuItemStatus(int parId, MenuItem.Statuses parStatus)
        {
            MenuItem menuItem = _items[parId];
            if (parStatus == MenuItem.Statuses.Focused || parStatus == MenuItem.Statuses.Selected)
            {
                if (_lastSelectedItem != null)
                    _lastSelectedItem.Status = MenuItem.Statuses.None;
                _lastSelectedItem = menuItem;
            }
            menuItem.Status = parStatus;
        }
        public void EnterSelectedItem()
        {
            if (_selectedItemIndex == -1)
                return;
            SetMenuItemStatus(_orderedItems[_selectedItemIndex].Id, MenuItem.Statuses.Selected);
        }
        public void SelectNextItem()
        {
            if (_selectedItemIndex == -1 || _selectedItemIndex == _orderedItems.Count - 1)
                _selectedItemIndex = 0;
            else
                _selectedItemIndex++;

            SetMenuItemStatus(_orderedItems[_selectedItemIndex].Id, MenuItem.Statuses.Focused);
        }
        public void SelectPrevItem()
        {
            if (_selectedItemIndex == -1 || _selectedItemIndex == 0)
                _selectedItemIndex = _orderedItems.Count - 1;
            else
                _selectedItemIndex--;

            SetMenuItemStatus(_orderedItems[_selectedItemIndex].Id, MenuItem.Statuses.Focused);
        }
    }
}
