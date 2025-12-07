using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map
{
    public class MapInicializationException : Exception
    {
        public static string NotFoundMusic { get; } = "Файл с музыкой не найден";
        public static string DefinedMusic { get; } = "Попытка добавить более чем одну музыку";
        public static string DefinedPlayer { get; } = "Попытка добавить более чем одного игрока";
        public static string NotDefinedMusic { get; } = "Не добавлено ни одной музыки";
        public static string NotDefinedPlayer { get; } = "Не добавлено игрока на карту";
        public static string NotDefinedPortals { get; } = "Не добавлено ни одного портала на карту";
        public static string NotDefinedSpikes { get; } = "Не добавлено ни одного шипа на карту";
        public static string NotDefinedPlatforms { get; } = "Не добавлено ни одной платформы на карту";
        

        private const string _exceptionName = "Ошибка инициализации игровой карты: ";
        private readonly string _message;

        public MapInicializationException(string parMessage)
        {
            _message = parMessage;
        }

        public override string ToString()
        {
            return _exceptionName + _message + base.ToString() + StackTrace;
        }
    }
}
