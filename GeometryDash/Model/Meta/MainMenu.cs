using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Meta
{
    public class MainMenu : Menu
    {
        public enum MenuIds : int
        {
            PLay,
            Rules,
            Records,
            Exit
        }
        public MainMenu() : base("Главное меню")
        {
            AddMenuItem(new MenuItem((int)MenuIds.PLay, "Играть"));
            AddMenuItem(new MenuItem((int)MenuIds.Rules, "Правила"));
            AddMenuItem(new MenuItem((int)MenuIds.Records, "Рекорды"));
            AddMenuItem(new MenuItem((int)MenuIds.Exit, "Выход"));

            //SetMenuItemStatus((int)MenuIds.New, MenuItem.Statuses.Focused);
            SetMenuItemStatus((int)MenuIds.Rules, MenuItem.Statuses.Disabled);
            SelectNextItem();
        }
    }
}
