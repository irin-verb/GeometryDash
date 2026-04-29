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
using System.Numerics;
using ViewConsole.Help;
using Model.Game.Geometry.Polygons;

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

        private double _widthScaleFactor;
        private double _heightScaleFactor;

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
            _widthScaleFactor = GameInstance.Map.CameraWidth / WINDOW_WIDTH;
            _heightScaleFactor = GameInstance.Map.CameraHeight / WINDOW_HEIGHT;

            _gameWindow = parWindow;
            DrawBase();
            GameInstance.CanDraw += OnCanDraw;

            _stopwatch.Start();
        }

        /// <summary>
        /// Рисование основных фоновых элементов игры
        /// </summary>
        private void DrawBase()
        {
            _canvas.Children.Clear();
            DrawBackground();
            DrawScoreTextBlock();
            DrawHighScoreTextBlock();
        }

        /// <summary>
        /// Рисование блока с набранными очками
        /// </summary>
        private void DrawScoreTextBlock()
        {
            TextBlock textBlock = new()
            {
                Text = $"Очки: {GameInstance.Score}",
                FontSize = 32,
                FontFamily = new FontFamily("Consolas"),
                Foreground = Brushes.Black
            };

            Canvas.SetLeft(textBlock, 10);
            Canvas.SetTop(textBlock, 10);

            _canvas.Children.Add(textBlock);
        }

        /// <summary>
        /// Рисование блока с лучшим количеством набранных очков текущего игрока
        /// </summary>
        private void DrawHighScoreTextBlock()
        {
            TextBlock textBlock = new()
            {
                Text = $"Лучший: {GameInstance.HighScore}",
                FontSize = 32,
                FontFamily = new FontFamily("Consolas"),
                Foreground = Brushes.Black
            };

            Canvas.SetLeft(textBlock, 10);
            Canvas.SetTop(textBlock, 50);

            _canvas.Children.Add(textBlock);
        }

        /// <summary>
        /// Рисование блока с сообщением об окончании игры
        /// </summary>
        private void DrawGameOverTextBlock()
        {
            double centerX = _canvas.ActualWidth / 2;
            double centerY = _canvas.ActualHeight / 2;

            TextBlock gameOverTextBlock = new()
            {
                Text = "Игра окончена",
                FontSize = 48,
                FontFamily = new FontFamily("Consolas"),
                Foreground = Brushes.Black,
                TextAlignment = TextAlignment.Center
            };
            gameOverTextBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(gameOverTextBlock, centerX - gameOverTextBlock.DesiredSize.Width / 2);
            Canvas.SetTop(gameOverTextBlock, centerY - 100);

            TextBlock playAgainTextBlock = new()
            {
                Text = "Играть снова?",
                FontSize = 32,
                FontFamily = new FontFamily("Consolas"),
                Foreground = Brushes.Black,
                TextAlignment = TextAlignment.Center
            };
            playAgainTextBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(playAgainTextBlock, centerX - playAgainTextBlock.DesiredSize.Width / 2);
            Canvas.SetTop(playAgainTextBlock, centerY);

            TextBlock optionsTextBlock = new()
            {
                Text = "Да - Enter\nНет - Escape",
                FontSize = 28,
                FontFamily = new FontFamily("Consolas"),
                Foreground = Brushes.Black,
                TextAlignment = TextAlignment.Center
            };
            optionsTextBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(optionsTextBlock, centerX - optionsTextBlock.DesiredSize.Width / 2);
            Canvas.SetTop(optionsTextBlock, centerY + 50);

            _canvas.Children.Add(gameOverTextBlock);
            _canvas.Children.Add(playAgainTextBlock);
            _canvas.Children.Add(optionsTextBlock);
        }

        /// <summary>
        /// Рисование фона игры
        /// </summary>
        private void DrawBackground()
        {
            var hex = GameInstance.Map.Player.GameMode.ColorScheme.BackgroundColor;
            var color = (Color)ColorConverter.ConvertFromString(hex);

            Rectangle background = new()
            {
                Width = WINDOW_WIDTH,
                Height = WINDOW_HEIGHT,
                Fill = new SolidColorBrush(color)
            };

            Canvas.SetLeft(background, 0);
            Canvas.SetTop(background, 0);
            _canvas.Children.Add(background);
        }

        /// <summary>
        /// Рисование по готовности нового кадра
        /// </summary>
        private void OnCanDraw() => Application.Current.Dispatcher.Invoke(Draw);

        /// <summary>
        /// Рисование
        /// </summary>
        public override void Draw()
        {
            DrawBase();
            var player = GameInstance.Map.Player;
            var conv = new ScreenConverter(
                player.Shape.Position, player.Shape.FastBounds.ToSizes().Height,
                _widthScaleFactor, _heightScaleFactor, WINDOW_WIDTH, WINDOW_HEIGHT
                );

            var objs = GameInstance.Map.GetCameraObjects();
            foreach (var obj in objs)
            {
                DrawGameObject(obj, conv);
            }
            DrawGameObject(player, conv);

        }

        /// <summary>
        /// Рисование игрового объекта
        /// </summary>
        /// <param name="parObj">Игровой объект</param>
        /// <param name="parConv">Преобразователь экранных координат</param>
        private void DrawGameObject(GameObject parObj, ScreenConverter parConv)
        {
            if (parObj != GameInstance.Map.Player && !parConv.IsVisible(parObj.Shape.FastBounds)) return;

            var hexColor = GameInstance.Map.Player.GameMode.ColorScheme.GetColor(parObj);
            var color = (Color)ColorConverter.ConvertFromString(hexColor);
            var shape = parObj.Shape;
            DrawGeometryObject(shape, color, parConv);
        }

        /// <summary>
        /// Рисование геометрического объекта
        /// </summary>
        /// <param name="parObj">Геометрический объект</param>
        /// <param name="parColor">Цвет</param>
        /// <param name="parConv">Преобразователь экранных координат</param>
        private void DrawGeometryObject(GeometryObject parShape, Color parColor, ScreenConverter ParConv)
        {
            var points = parShape.Corners
                .Select(p =>
                {
                    var (x, y) = ParConv.ToScreenPoint(p);
                    return new System.Windows.Point(x, y);
                })
                .ToList();

            if (points.Count == 0) return;

            if (points.Count == 2)
            {
                var line = new System.Windows.Shapes.Line
                {
                    X1 = points[0].X,
                    Y1 = points[0].Y,
                    X2 = points[1].X,
                    Y2 = points[1].Y,
                    Stroke = new SolidColorBrush(parColor),
                    StrokeThickness = 2
                };

                _canvas.Children.Add(line);
                return;
            }

            var polygon = new Polygon
            {
                Points = new PointCollection(points),
                Fill = new SolidColorBrush(parColor),
                Stroke = new SolidColorBrush(parColor),
                StrokeThickness = 1
            };

            _canvas.Children.Add(polygon);
        }


        /// <summary>
        /// Обновление представления при запуске игры
        /// </summary>
        protected override void OnGameStart()
        {
            _gameWindow.Width = WINDOW_WIDTH;
            _gameWindow.Height = WINDOW_HEIGHT;
            _gameWindow.Content = _canvas;
            _gameWindow.Focus();
        }

        /// <summary>
        /// Обновление представления при окончании игры
        /// </summary>
        protected override void OnGameEnd()
        {
            Application.Current.Dispatcher.Invoke(Draw);
            Application.Current.Dispatcher.Invoke(DrawGameOverTextBlock);
        }

        /// <summary>
        /// Обновление представления при повторной игре
        /// </summary>
        protected override void OnGameReplay()
        {
            DrawBase();
        }
    }





}
