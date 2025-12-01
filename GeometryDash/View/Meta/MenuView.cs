using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace View.Meta
{
    public abstract class MenuView : View
    {
        protected int X { get; set; }
        protected int Y { get; set; }
        protected int Width { get; set; }
        protected int Height { get; set; }

        private List<MenuItemView> _items = new List<MenuItemView>();
        protected MenuItemView[] Items
        {
            get
            {
                return _items.ToArray();
            }
        }
        public MenuView(Model.Meta.Menu parMenu)
        {
            foreach (Model.Meta.MenuItem elMenuItem in parMenu.Items)
                _items.Add(CreateMenuItem(elMenuItem));
        }
        protected abstract MenuItemView CreateMenuItem(Model.Meta.MenuItem parItem);
    }
}
