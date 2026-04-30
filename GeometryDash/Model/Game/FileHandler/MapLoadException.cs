using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.FileHandler
{
    /// <summary>
    /// Ошибка загрузки игровой карты
    /// </summary>
    public class MapLoadException : Exception
    {
        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string InvalidJsonFile { get; } = "Неправильный формат JSON-фалйа";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string FileNotFound { get; } = "Файл не найден: ";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string FileEmpty { get; } = "Файл пуст: ";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string Invalid { get; } = "Отсутствует или неправильного формата ";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string Dimensions { get; } = "размерность игровой карты (\"dimensions\": [float, float])";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string Player { get; } = "игрок  (\"player\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PlayerPos { get; } = "позиция (\"pos\": [float, float]) у игрока (\"player\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PlayerWidth { get; } = "ширина (\"width\": float) у игрока (\"player\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PlatformPos { get; } = "позиция (\"pos\": [float, float]) у платформы (\"platforms\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PlatformWidth { get; } = "ширина (\"width\": float) у платформы (\"platforms\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PlatformHeight { get; } = "высота (\"height\": float) у платформы (\"platforms\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string SpikePos { get; } = "позиция (\"pos\": [float, float]) у шипа (\"spikes\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string SpikeHeight { get; } = "высота (\"height\": float) у шипа (\"spikes\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string SpikeDirection { get; } = "направление (\"direction\": \"string\") у шипа (\"spikes\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PostalX { get; } = "позиция (\"x\": float) у портала (\"portals\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PostalMode { get; } = "режим игры (\"mode\") у портала (\"portals\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PostalDefaultSpeed { get; } = "скорость (\"default_speed\": [ float, float ]) режима игры (\"mode\") у портала (\"portals\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PostalGravity { get; } = "гравитация (\"gravity\": float) режима игры (\"mode\") у портала (\"portals\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PostalMoveMode { get; } = "режим перемещения (\"movement_mode\": \"string\") режима игры (\"mode\") у портала (\"portals\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PostalColorScheme { get; } = "цветовая схема (\"color_scheme\": \"string\") режима игры (\"mode\") у портала (\"portals\")";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string UnnownDirection { get; } = "Неизвестное направление шипа: ";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string UnknownColorScheme { get; } = "Неизвестная цветовая схема: ";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string UnknownMode { get; } = "Неизвестный режим перемещения: ";


        /// <summary>
        /// Общее название типа ошибок
        /// </summary>
        private const string _exceptionName = "Ошибка загрузки игровой карты. ";

        /// <summary>
        /// Сообщение об ошибке
        /// </summary>
        private readonly string _message;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parMessage">Сообщение</param>
        public MapLoadException(string parMessage)
        {
            _message = parMessage;
        }

        /// <summary>
        /// Строковое представление ошибки
        /// </summary>
        /// <returns>Строковое представлние</returns>
        public override string ToString()
        {
            return _exceptionName + _message + base.ToString() + StackTrace;
        }
    }
}
