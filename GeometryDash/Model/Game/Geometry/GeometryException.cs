using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry
{
    public class GeometryException : Exception
    {
        public static string PointOutOfCoords { get; } = "Точка выходит за пределы координатной плоскости: ";
        public static string InvalidCoords { get; } = "Недопустимый формат координатной плоскости: ";
        public static string NotInitializedObj { get; } = "Фигура не была полностью инициализирована после создания";

        private const string _exceptionName = "Ошибка геометрии. ";
        private readonly string _message;

        public GeometryException(string parMessage)
        {
            _message = parMessage;
        }

        public override string ToString()
        {
            return _exceptionName + _message + base.ToString() + StackTrace;
        }
    }
}
