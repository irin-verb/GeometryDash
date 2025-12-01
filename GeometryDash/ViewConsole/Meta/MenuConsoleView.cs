using Model.Meta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View.Meta;

namespace ViewConsole.Meta
{
    public class MenuConsoleView : View.Meta.MenuView
    {
        public const int WIDTH = 40;
        public const int HEIGHT = 40;

        public MenuConsoleView(Model.Meta.Menu parMenu) : base(parMenu)
        {
            Init();
            Draw();
        }
        protected override MenuItemView CreateMenuItem(MenuItem parItem)
        {
            /*if (parItem is Model.Meta.MenuSubItem)
                return new ViewMenuSubItemConsole((Model.Menu.MenuSubItem)parItem);
            else*/ if (parItem is Model.Meta.MenuItem)
                return new MenuItemConsoleView(parItem);

            return null;
        }
        public override void Draw()
        {
            Console.Clear();
            MenuItemView[] items = Items;
            foreach (MenuItemView elViewMenuItemBase in items)
            {
                elViewMenuItemBase.Draw();
            }
        }

        private void Init()
        {
            Console.WindowHeight = HEIGHT;
            Console.WindowWidth = WIDTH;

            Console.SetBufferSize(WIDTH, HEIGHT);
            Console.CursorVisible = false;

            int height = 0;
            int maxWidth = 0;
            MenuItemView[] items = Items;
            foreach (MenuItemView elViewMenuItemBase in items)
            {
                height += elViewMenuItemBase.Height;
                if (elViewMenuItemBase.Width > maxWidth)
                    maxWidth = elViewMenuItemBase.Width;
            }
            Height = height;
            Width = maxWidth;

            X = Console.WindowWidth / 2 - Width / 2;
            Y = Console.WindowHeight / 2 - Height / 2;

            int y = Y;
            foreach (MenuItemView elViewMenuItemBase in items)
            {
                elViewMenuItemBase.X = X;
                elViewMenuItemBase.Y = y++;
            }
        }
    }
}
