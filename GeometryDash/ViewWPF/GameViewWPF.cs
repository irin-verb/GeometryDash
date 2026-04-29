using Model.Game.GameObjects;
using Model.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Media.Imaging;
using System.Diagnostics;
using View;

namespace ViewWPF.Game
{
    /// <summary>
    /// Представление игры в WPF
    /// </summary>
    public class GameViewWPF : GameView
    {
        /// <summary>
        /// Ширина окна
        /// </summary>
        private const int WINDOW_WIDTH = 1280;

        /// <summary>
        /// Высота окна
        /// </summary>
        private const int WINDOW_HEIGHT = 720;

        /// <summary>
        /// Окно игры
        /// </summary>
        private readonly Window _gameWindow;

        /// <summary>
        /// Холст для визуализации модели
        /// </summary>
        private readonly Canvas _canvas = new();

        /// <summary>
        /// Секундомер для измерения времени смены кадра
        /// </summary>
        private readonly Stopwatch _stopwatch = new();


        /// <summary>
        /// Холст для визуализации модели
        /// </summary>
        public Canvas Canvas { get => _canvas; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parWindow">Окно игры</param>
        public GameViewWPF(Window parWindow)
        {
            _gameWindow = parWindow;
            _stopwatch.Start();
        }

        protected override void OnGameStart()
        {
            throw new NotImplementedException();
        }

        protected override void OnGameEnd()
        {
            throw new NotImplementedException();
        }

        protected override void OnGameReplay()
        {
            throw new NotImplementedException();
        }

        public override void Draw()
        {
            throw new NotImplementedException();
        }
    }
}
