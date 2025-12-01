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
            New,
            Settings,
            Records,
            Exit
        }
        public MainMenu() : base("Главное меню")
        {
            AddMenuItem(new MenuItem((int)MenuIds.Settings, "Настройки"));
            AddMenuItem(new MenuItem((int)MenuIds.New, "Новая игра"));
            AddMenuItem(new MenuItem((int)MenuIds.Records, "Рекорды"));

            AddMenuItem(new MenuItem((int)MenuIds.Exit, "Выход"));

            //SetMenuItemStatus((int)MenuIds.New, MenuItem.Statuses.Focused);
            SetMenuItemStatus((int)MenuIds.Settings, MenuItem.Statuses.Disabled);
            SelectNextItem();
        }
    }
}
