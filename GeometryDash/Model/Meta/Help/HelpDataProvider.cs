using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Menu.Help
{
    /// <summary>
    /// Предоставление из ресурсов данных пункта меню "Справка"
    /// </summary>
    public static class HelpDataProvider
    {
        /// <summary>
        /// Получение из ресурсов названия надписи об управлении игры
        /// </summary>
        /// <returns>Название надписи об управлении игры</returns>
        public static string GetControlsName()
        {
            return Properties.Resources.ControlsName;
        }

        /// <summary>
        /// Получение из ресурсов текста об управлении игры
        /// </summary>
        /// <returns>Текст об управлении игры</returns>
        public static string GetControlsText()
        {
            return Properties.Resources.ControlsText;
        }

        /// <summary>
        /// Получение из ресурсов названия надписи о правилах игры
        /// </summary>
        /// <returns>Название надписи о правилах игры</returns>
        public static string GetRulesName()
        {
            return Properties.Resources.RulesName;
        }

        /// <summary>
        /// Получение из ресурсов текста о правилах игры
        /// </summary>
        /// <returns>Текст о правилах игры</returns>
        public static string GetRulesText()
        {
            return Properties.Resources.RulesText;
        }
    }
}
