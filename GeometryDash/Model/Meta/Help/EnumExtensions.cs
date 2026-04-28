using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Методы расширения для работы с перечислениями 
    /// </summary>
    public static class EnumExtensions
    {
        /// <summary>
        /// Возвращает описание для значения перечисления
        /// </summary>
        /// <param name="parValue">Значение перечисления, для которого требуется получить описание</param>
        /// <returns>Строковое описание для значения перечисления</returns>
        public static string ToDescription(this Enum parValue)
        {
            var fieldInfo = parValue.GetType().GetField(parValue.ToString());
            var descriptionAttribute = fieldInfo?.GetCustomAttribute<DescriptionAttribute>();
            return descriptionAttribute?.Description ?? parValue.ToString();
        }
    }
}
