using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map.Builder
{
    public class MapInitException : Exception
    {
        public static string NotFoundMusic { get; } = "Файл с музыкой не найден: ";
        public static string DefinedMusic { get; } = "Попытка добавить более чем одну музыку";
        public static string DefinedPlayer { get; } = "Попытка добавить более чем одного игрока";
        public static string NotDefinedMusic { get; } = "Не добавлено ни одной музыки";
        public static string NotDefinedPlayer { get; } = "Не добавлено игрока на карту";
        public static string NotDefinedPortals { get; } = "Не добавлено ни одного портала на карту";
        public static string NotDefinedSpikes { get; } = "Не добавлено ни одного шипа на карту";
        public static string NotDefinedPlatforms { get; } = "Не добавлено ни одной платформы на карту";

        public static string ObjectCollision { get; } = "Объекты пересекаются:  ";
        public static string DefinedStartPortal { get; } = "Игрок должен пересекаться только с одним порталом: ";
        public static string NotDefinedStartPortal { get; } = "Игрок обязательно должен пересекаться с порталом";




        private const string _exceptionName = "Ошибка инициализации игровой карты. ";
        private readonly string _message;

        public MapInitException(string parMessage)
        {
            _message = parMessage;
        }

        public override string ToString()
        {
            return _exceptionName + _message + base.ToString() + StackTrace;
        }
    }
}
