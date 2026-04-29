using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewConsole.Help
{
    public class ScreenConverter
    {
        private readonly Point _playerPos;
        private readonly double _playerHeight;
        private readonly double _scaleX;
        private readonly double _scaleY;
        private readonly int _windowWidth;
        private readonly int _windowHeight;

        public ScreenConverter(Point parPlayerPos, double parPlayerHeight, double parScaleX, double parScaleY, int parWindowWidth, int parWindowHeight)
        {
            _playerPos = parPlayerPos;
            _playerHeight = parPlayerHeight;
            _scaleX = parScaleX;
            _scaleY = parScaleY;
            _windowWidth = parWindowWidth;
            _windowHeight = parWindowHeight;
        }

        // точка - экран
        public (int X, int Y) ToScreenPoint(Point parPos)
        {
            double relativeX = parPos.X - _playerPos.X;
            double relativeY = parPos.Y - _playerPos.Y;
            int x = (int)(relativeX / _scaleX);
            int y = (int)(_windowHeight / 2 - (relativeY + _playerHeight / 2) / _scaleY);
            return (x, y);
        }

        // размеры - экран
        public (int W, int H) ToScreenSize(double parWidth, double parHeight)
        {
            int w = Math.Max(1, (int)(parWidth / _scaleX));
            int h = Math.Max(1, (int)(parHeight / _scaleY));
            return (w, h);
        }

        // Bounds - экран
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

        public Bounds ScreenBounds => new Bounds(0, _windowWidth, 0, _windowHeight);

        public bool IsVisible(Bounds parBounds)
        {
            return ToScreenBounds(parBounds).Intersects(ScreenBounds);
        }

    }
}
