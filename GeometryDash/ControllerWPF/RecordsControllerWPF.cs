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
    /// Контроллер рекордов в WPF
    /// </summary>
    public class RecordsControllerWPF : RecordsController
    {
        /// <summary>
        /// Представление рекордов
        /// </summary>
        private readonly RecordsViewWPF _recordsView;

        /// <summary>
        /// Окно программы
        /// </summary>
        private readonly Window _window;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parWindow">Окно программы</param>
        public RecordsControllerWPF(Window parWindow)
        {
            _window = parWindow;
            _recordsView = new(_window);
            _recordsView.GoBackSelected += GoBack;
        }

        /// <summary>
        /// Запуск рекордов
        /// </summary>
        public override void Start()
        {
            _recordsView.Draw();
        }
    }
}
