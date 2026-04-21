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
        public static string FileNotFound { get; } = "Файл не найден: ";
        public static string FileEmpty { get; } = "Файл пуст: ";
        public static string NotFoundMusic { get; } = "Файл с музыкой не найден: ";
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
