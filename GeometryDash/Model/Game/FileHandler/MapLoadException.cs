using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.FileHandler
{
    public class MapLoadException : Exception
    {
        public static string InvalidJsonFile { get; } = "Неправильный формат JSON-фалйа";
        public static string FileNotFound { get; } = "Файл не найден: ";
        public static string FileEmpty { get; } = "Файл пуст: ";



        public static string Invalid { get; } = "Отсутствует или неправильного формата ";

        public static string Dimensions { get; } = "размерность игровой карты (\"dimensions\": [float, float])";

        public static string Player { get; } = "игрок  (\"player\")";
        public static string PlayerPos { get; } = "позиция (\"pos\": [float, float]) у игрока (\"player\")";
        public static string PlayerWidth { get; } = "ширина (\"width\": float) у игрока (\"player\")";

        public static string PlatformPos { get; } = "позиция (\"pos\": [float, float]) у платформы (\"platforms\")";
        public static string PlatformWidth { get; } = "ширина (\"width\": float) у платформы (\"platforms\")";
        public static string PlatformHeight { get; } = "высота (\"height\": float) у платформы (\"platforms\")";

        public static string SpikePos { get; } = "позиция (\"pos\": [float, float]) у шипа (\"spikes\")";
        public static string SpikeHeight { get; } = "высота (\"height\": float) у шипа (\"spikes\")";
        public static string SpikeDirection { get; } = "направление (\"direction\": \"string\") у шипа (\"spikes\")";

        public static string PostalX { get; } = "позиция (\"x\": float) у портала (\"portals\")";
        public static string PostalMode { get; } = "режим игры (\"mode\") у портала (\"portals\")";
        public static string PostalDefaultSpeed { get; } = "скорость (\"default_speed\": [ float, float ]) режима игры (\"mode\") у портала (\"portals\")";
        public static string PostalGravity { get; } = "гравитация (\"gravity\": float) режима игры (\"mode\") у портала (\"portals\")";
        public static string PostalMoveMode { get; } = "режим перемещения (\"movement_mode\": \"string\") режима игры (\"mode\") у портала (\"portals\")";
        public static string PostalColorScheme { get; } = "цветовая схема (\"color_scheme\": \"string\") режима игры (\"mode\") у портала (\"portals\")";


        public static string UnnownDirection { get; } = "Неизвестное направление шипа: ";
        public static string UnknownColorScheme { get; } = "Неизвестная цветовая схема: ";
        public static string UnknownMode { get; } = "Неизвестный режим перемещения: ";



        private const string _exceptionName = "Ошибка загрузки игровой карты. ";
        private readonly string _message;

        public MapLoadException(string parMessage)
        {
            _message = parMessage;
        }

        public override string ToString()
        {
            return _exceptionName + _message + base.ToString() + StackTrace;
        }
    }
}
