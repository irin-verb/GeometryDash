using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace View.Meta
{
    public abstract class MenuItemView : View
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; protected set; }
        public int Height { get; protected set; }

        private Model.Meta.MenuItem _menuItem = null;
        protected Model.Meta.MenuItem MenuItem
        {
            get { return _menuItem; }
        }

        public MenuItemView(Model.Meta.MenuItem parMenuItemBase)
        {
            _menuItem = parMenuItemBase;
        }
    }
}
