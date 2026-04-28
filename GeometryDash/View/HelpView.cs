using Model.Menu.Help;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace View
{
    /// <summary>
    /// Представление справки
    /// </summary>
    public abstract class HelpView : View
    {
        /// <summary>
        /// Название надписи об управлении игры
        /// </summary>
        protected readonly string _controlsName = HelpDataProvider.GetControlsName();

        /// <summary>
        /// Текст об управлении игры
        /// </summary>
        protected readonly string _controlsText = HelpDataProvider.GetControlsText();

        /// <summary>
        /// Название надписи о правилах игры
        /// </summary>
        protected readonly string _rulesName = HelpDataProvider.GetRulesName();

        /// <summary>
        /// Текст о правилах игры
        /// </summary>
        protected readonly string _rulesText = HelpDataProvider.GetRulesText();
    }
}
