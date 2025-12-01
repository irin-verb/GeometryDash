using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ViewConsole.Meta
{
    public class MenuItemConsoleView : View.Meta.MenuItemView
    {
        private int HEIGHT = 1;
        public MenuItemConsoleView(Model.Meta.MenuItem parMenuItem) : base(parMenuItem)
        {
            if (parMenuItem != null)
            {
                Height = HEIGHT;
                Width = MenuItem.Name.Length;
            }
            parMenuItem.NeedRedraw += Draw;
        }
        public override void Draw()
        {
            Console.CursorLeft = X;
            Console.CursorTop = Y;

            ConsoleColor savColor = Console.ForegroundColor;

            switch (this.MenuItem.Status)
            {
                case Model.Meta.MenuItem.Statuses.Disabled:
                    Console.ForegroundColor = ConsoleColor.Gray;
                    break;
                case Model.Meta.MenuItem.Statuses.Focused:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case Model.Meta.MenuItem.Statuses.Selected:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case Model.Meta.MenuItem.Statuses.None:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
            }

            Console.Write(MenuItem.Name);

            Console.ForegroundColor = savColor;
        }
    }
}
