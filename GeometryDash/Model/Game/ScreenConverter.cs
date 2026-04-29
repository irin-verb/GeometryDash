using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewConsole.Help
{
    /// <summary>
    /// Конвертер координат на карте в координаты экрана
    /// </summary>
    public class ScreenConverter
    {
        /// <summary>
        /// Координаты игрока
        /// </summary>
        private readonly Point _playerPos;
        /// <summary>
        /// Высота игрока
        /// </summary>
        private readonly double _playerHeight;
        /// <summary>
        /// Коэффициент масштабирования по X
        /// </summary>
        private readonly double _scaleX;
        /// <summary>
        /// Коэффициент масштабирования по Y
        /// </summary>
        private readonly double _scaleY;
        /// <summary>
        /// Ширина окна
        /// </summary>
        private readonly int _windowWidth;
        /// <summary>
        /// Высота окна
        /// </summary>
        private readonly int _windowHeight;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPlayerPos">Координаты игрока</param>
        /// <param name="parPlayerHeight">ВЫсота игрока</param>
        /// <param name="parScaleX">Коэффициент масштабирования по X</param>
        /// <param name="parScaleY">Коэффициент масштабирования по Y</param>
        /// <param name="parWindowWidth">Ширина окна</param>
        /// <param name="parWindowHeight">ЫВсота окна</param>
        public ScreenConverter(Point parPlayerPos, double parPlayerHeight, double parScaleX, double parScaleY, int parWindowWidth, int parWindowHeight)
        {
            _playerPos = parPlayerPos;
            _playerHeight = parPlayerHeight;
            _scaleX = parScaleX;
            _scaleY = parScaleY;
            _windowWidth = parWindowWidth;
            _windowHeight = parWindowHeight;
        }

        /// <summary>
        /// Конвертровать координаты точки в экранные
        /// </summary>
        /// <param name="parPos">Точка на карте</param>
        /// <returns>Координаты на экране</returns>
        public (int X, int Y) ToScreenPoint(Point parPos)
        {
            double relativeX = parPos.X - _playerPos.X;
            double relativeY = parPos.Y - _playerPos.Y;
            int x = (int)(relativeX / _scaleX);
            int y = (int)(_windowHeight / 2 - (relativeY + _playerHeight / 2) / _scaleY);
            return (x, y);
        }

        /// <summary>
        /// Конвертировать значения границ в экранные
        /// </summary>
        /// <param name="parBounds">Границы</param>
        /// <returns>Экранные границы</returns>
        public Bounds ToScreenBounds(Bounds parBounds)
        {
            double relLeft = parBounds.Left - _playerPos.X;
            double relRight = parBounds.Right - _playerPos.X;
            double relBottom = parBounds.Bottom - _playerPos.Y;
            double relTop = parBounds.Top - _playerPos.Y;

            double screenLeft = relLeft / _scaleX;
            double screenRight = relRight / _scaleX;

            double screenBottom = _windowHeight / 2 - (relBottom + _playerHeight / 2) / _scaleY;
            double screenTop = _windowHeight / 2 - (relTop + _playerHeight / 2) / _scaleY;

            return new Bounds(
                Math.Min(screenLeft, screenRight),
                Math.Max(screenLeft, screenRight),
                Math.Min(screenBottom, screenTop),
                Math.Max(screenBottom, screenTop)
            );
        }

        /// <summary>
        /// Конвертировать значения размеров в экранные
        /// </summary>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parHeight">ВЫсота</param>
        /// <returns>Экранные размеры</returns>
        public (int W, int H) ToScreenSize(double parWidth, double parHeight)
        {
            int w = Math.Max(1, (int)(parWidth / _scaleX));
            int h = Math.Max(1, (int)(parHeight / _scaleY));
            return (w, h);
        }

        /// <summary>
        /// ГРаницы экрана
        /// </summary>
        public Bounds ScreenBounds => new Bounds(0, _windowWidth, 0, _windowHeight);

        /// <summary>
        /// Видны ли границы объекта в пределах экрана
        /// </summary>
        /// <param name="parBounds">Границы</param>
        /// <returns>Видимость</returns>
        public bool IsVisible(Bounds parBounds)
        {
            return ToScreenBounds(parBounds).Intersects(ScreenBounds);
        }

    }
}
