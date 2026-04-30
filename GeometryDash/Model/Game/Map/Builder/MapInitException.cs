using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map.Builder
{
    /// <summary>
    /// Ошибка инициализации карты
    /// </summary>
    public class MapInitException : Exception
    {
        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string NotDefinedPortals { get; } = "Не добавлено ни одного портала на карту";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string NotDefinedSpikes { get; } = "Не добавлено ни одного шипа на карту";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string NotDefinedPlatforms { get; } = "Не добавлено ни одной платформы на карту";


        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string ObjectCollision { get; } = "Объекты пересекаются:  ";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string DefinedStartPortal { get; } = "Игрок должен пересекаться только с одним порталом: ";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string NotDefinedStartPortal { get; } = "Игрок обязательно должен пересекаться с порталом";


        /// <summary>
        /// Общее название типа ошибок
        /// </summary>
        private const string _exceptionName = "Ошибка инициализации игровой карты. ";

        /// <summary>
        /// Сообщение об ошибке
        /// </summary>
        private readonly string _message;


        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parMessage">Сообщение</param>
        public MapInitException(string parMessage)
        {
            _message = parMessage;
        }

        /// <summary>
        /// Строковое представление
        /// </summary>
        /// <returns>Строка</returns>
        public override string ToString()
        {
            return _exceptionName + _message + base.ToString() + StackTrace;
        }
    }
}
