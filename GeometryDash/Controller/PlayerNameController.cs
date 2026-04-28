using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controller
{
    /// <summary>
    /// Контроллер ввода имени игрока
    /// </summary>
    public abstract class PlayerNameController : Controller
    {
        /// <summary>
        /// Обработчик ввода имени игрока
        /// </summary>
        protected Model.Menu.PlayerName.PlayerNameHandler? PlayerNameHandler { get; set; } = new();

    }
}
