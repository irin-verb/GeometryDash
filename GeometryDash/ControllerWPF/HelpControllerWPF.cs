using Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewWPF.Menu;

namespace ControllerWPF.Menu
{
    /// <summary>
    /// Контроллер справки в WPF
    /// </summary>
    public class HelpControllerWPF : HelpController
    {
        /// <summary>
        /// Представление справки
        /// </summary>
        private readonly HelpViewWPF _helpView = null!;

        /// <summary>
        /// Окно программы
        /// </summary>
        private readonly Window _window;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parWindow">Окно программы</param>
        public HelpControllerWPF(Window parWindow)
        {
            _window = parWindow;
            _helpView = new(_window);
            _helpView.GoBackSelected += GoBack;
        }

        /// <summary>
        /// Запуск справки
        /// </summary>
        public override void Start()
        {
            _helpView.Draw();
        }
    }
}
