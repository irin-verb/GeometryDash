using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Menu
{
    /// <summary>
    /// Главное меню игры
    /// </summary>
    public class MainMenu : Menu
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        public MainMenu()
        {
            AddItem(new MenuItem((int)MainMenuItem.Play, MainMenuItem.Play.ToDescription()));
            AddItem(new MenuItem((int)MainMenuItem.Help, MainMenuItem.Help.ToDescription()));
            AddItem(new MenuItem((int)MainMenuItem.Records, MainMenuItem.Records.ToDescription()));
            AddItem(new MenuItem((int)MainMenuItem.Exit, MainMenuItem.Exit.ToDescription()));

            FocusItemByID((int)MainMenuItem.Play);
        }
    }
}
