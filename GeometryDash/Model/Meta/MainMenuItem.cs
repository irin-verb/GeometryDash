using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Menu
{
    /// <summary>
    /// Пункт главного меню
    /// </summary>
    public enum MainMenuItem
    {
        /// <summary>
        /// Играть
        /// </summary>
        [Description("Играть")]
        Play,       

        /// <summary>
        /// Рекорды
        /// </summary>
        [Description("Рекорды")]
        Records,

        /// <summary>
        /// Справка
        /// </summary>
        [Description("Правила")]
        Help,

        /// <summary>
        /// Выход
        /// </summary>
        [Description("Выход")]
        Exit
    }
}
