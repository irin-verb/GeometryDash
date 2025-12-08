using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map.Builder
{
    public class MapInitException : Exception
    {
        public static readonly string NotFoundMusic = "Файл с музыкой не найден: ";
        public static readonly string DefinedMusic = "Попытка добавить более чем одну музыку";
        public static readonly string DefinedPlayer = "Попытка добавить более чем одного игрока";
        public static readonly string NotDefinedMusic = "Не добавлено ни одной музыки";
        public static readonly string NotDefinedPlayer = "Не добавлено игрока на карту";
        public static readonly string NotDefinedPortals = "Не добавлено ни одного портала на карту";
        public static readonly string NotDefinedSpikes = "Не добавлено ни одного шипа на карту";
        public static readonly string NotDefinedPlatforms = "Не добавлено ни одной платформы на карту";

        public static readonly string OutOfRangeMap = "Карта недопустимого размера";
        public static readonly string OutOfRangeObject = "Объект выходит за границы карты: ";
        public static readonly string ObjectCollision = "Объекты пересекаются:  ";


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
