using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControllerConsole.Meta
{
    public class RecordsConsoleController : Controller.Controller
    {
        private bool needExit = false;
        private ViewConsole.Meta.RecordsConsoleView _view = null;
        public RecordsConsoleController(Controller.Controller parParent)
        {
            _view = new ViewConsole.Meta.RecordsConsoleView();
        }
        public void ProcessMessages()
        {
            do
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey();

                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:

                        break;
                    case ConsoleKey.DownArrow:

                        break;
                    case ConsoleKey.Enter:

                        break;
                    case ConsoleKey.Escape:
                        needExit = true;
                        break;
                }

            } while (!needExit);
            //System.Threading.Thread.Sleep(3000);
        }
    }
}
