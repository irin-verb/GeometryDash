using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry
{
    /// <summary>
    /// Ошибка геометрии
    /// </summary>
    public class GeometryException : Exception
    {
        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string PointOutOfCoords { get; } = "Точка выходит за пределы координатной плоскости: ";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string InvalidCoords { get; } = "Недопустимый формат координатной плоскости: ";

        /// <summary>
        /// Строковое описание ошибки
        /// </summary>
        public static string NoCorners { get; } = "Фигура без вершин";

        /// <summary>
        /// Общее название типа ошибок
        /// </summary>
        private const string _exceptionName = "Ошибка геометрии. ";

        /// <summary>
        /// Сообщение об ошибке
        /// </summary>
        private readonly string _message;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parMessage">Сообщение</param>
        public GeometryException(string parMessage)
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
