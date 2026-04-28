using Controller;
using Controller.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewConsole.Menu;

namespace ControllerConsole.Menu
{
    /// <summary>
    /// Контроллер справки в консоли
    /// </summary>
    public class HelpControllerConsole : HelpController
    {
        /// <summary>
        /// Представление справки
        /// </summary>
        private readonly HelpViewConsole _helpView = null!;

        /// <summary>
        /// Конструктор
        /// </summary>
        public HelpControllerConsole()
        {
            _helpView = new();
        }

        /// <summary>
        /// Запуск справки
        /// </summary>
        public override void Start()
        {
            _helpView.Draw();

            bool needGoBack = false;
            do
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    needGoBack = true;
                    GoBack();
                }
            } while (!needGoBack);
        }
    }
}
