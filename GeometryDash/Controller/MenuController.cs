using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controller
{
    /// <summary>
    /// Контроллер меню
    /// </summary>
    public abstract class MenuController : Controller
    {
        /// <summary>
        /// Модель меню
        /// </summary>
        protected Model.Menu.MainMenu? Menu { get; set; }

    }
}
