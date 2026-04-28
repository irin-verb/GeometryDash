using Model;
using Model.Menu;
using Model.Menu.Help;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View;

namespace ViewConsole.Menu
{
    /// <summary>
    /// Представление справки в консоли
    /// </summary>
    public class HelpViewConsole : HelpView
    {     
        /// <summary>
        /// Конструктор
        /// </summary>
        public HelpViewConsole() { }

        /// <summary>
        /// Рисование
        /// </summary>
        public override void Draw()
        {
            Console.Clear();

            int consoleWidth = Console.WindowWidth;
            int padding = (consoleWidth - MainMenuItem.Help.ToDescription().Length) / 2;

            Console.WriteLine(new string('=', consoleWidth));
            Console.WriteLine(new string(' ', padding) + MainMenuItem.Help.ToDescription() + new string(' ', padding));
            Console.WriteLine(new string('=', consoleWidth));
            Console.WriteLine("\n\n\n");

            padding = (consoleWidth - _rulesName.Length) / 2;
            Console.WriteLine(new string('=', padding) + _rulesName + new string('=', padding));
            Console.WriteLine(_rulesText);
            Console.WriteLine("\n\n\n");

            padding = (consoleWidth - _controlsName.Length) / 2;
            Console.WriteLine(new string('=', padding) + _controlsName + new string('=', padding));
            Console.WriteLine(_controlsText);
        }
    }
}
