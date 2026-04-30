
using Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewConsole.Menu;

namespace ControllerConsole.Menu
{
    /// <summary>
    /// Контроллер рекордов в консоли
    /// </summary>
    public class RecordsControllerConsole : RecordsController
    {
        /// <summary>
        /// Представление рекордов
        /// </summary>
        private readonly RecordsViewConsole _recordsView;

        /// <summary>
        /// Конструктор
        /// </summary>
        public RecordsControllerConsole()
        {
            _recordsView = new();
        }

        /// <summary>
        /// Запуск рекордов
        /// </summary>
        public override void Start()
        {
            _recordsView.Draw();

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
