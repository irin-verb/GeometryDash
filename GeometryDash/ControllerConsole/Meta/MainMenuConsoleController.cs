using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControllerConsole.Meta
{
    public class MainMenuConsoleController : Controller.Controller
    {
        private bool needExit = false;
        private Model.Meta.MainMenu _menuMain = null;
        private ViewConsole.Meta.MenuConsoleView _menuMainView = null;
        public MainMenuConsoleController()
        {
            _menuMain = new Model.Meta.MainMenu();
            _menuMainView = new ViewConsole.Meta.MenuConsoleView(_menuMain);

            _menuMain[(int)Model.Meta.MainMenu.MenuIds.Exit].Enter += () => { needExit = true; };
            _menuMain[(int)Model.Meta.MainMenu.MenuIds.Settings].Enter += CallSettings;
        }
        private void CallSettings()
        {
            RecordsConsoleController controller = new RecordsConsoleController(this);
            controller.ProcessMessages();
            _menuMainView.Draw();
        }
        public void ProcessMessages()
        {
            do
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey();

                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        _menuMain.SelectPrevItem();
                        break;
                    case ConsoleKey.DownArrow:
                        _menuMain.SelectNextItem();
                        break;
                    case ConsoleKey.Enter:
                        _menuMain.EnterSelectedItem();
                        break;
                }

            } while (!needExit);
            System.Threading.Thread.Sleep(3000);
        }
    }
}
