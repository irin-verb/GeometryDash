using Model.Game;
using Model.Game.GameObjects;
using Model.Game.GameObjects.Color;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View;
using ViewConsole.Help;

namespace ViewConsole
{
    /// <summary>
    /// Представление игры в консоли
    /// </summary>
    public class GameViewConsole : GameView
    {
        /// <summary>
        /// Ширина окна
        /// </summary>
        private const int WINDOW_WIDTH = 128;
        /// <summary>
        /// Высота окна
        /// </summary>
        private const int WINDOW_HEIGHT = 36;

        /// <summary>
        /// Коэффициент масштабирования по ширине
        /// </summary>
        private double _widthScaleFactor;
        /// <summary>
        /// Коэффициент масштабирования по высоте
        /// </summary>
        private double _heightScaleFactor;



        /// <summary>
        /// Конструктор
        /// </summary>
        public GameViewConsole()
        {
            Console.SetWindowSize(WINDOW_WIDTH, WINDOW_HEIGHT);
            Console.CursorVisible = false;
            GameInstance.CanDraw += OnCanDraw;
            _widthScaleFactor = GameInstance.Map.CameraWidth / WINDOW_WIDTH;
            _heightScaleFactor = GameInstance.Map.CameraHeight / WINDOW_HEIGHT;
        }

        /// <summary>
        /// Рисование 
        /// </summary>
        public override void Draw()
        {
            //Console.Clear();

            var player = GameInstance.Map.Player;
            var conv = new ScreenConverter(
                player.Shape.Position, player.Shape.FastBounds.ToSizes().Height,
                _widthScaleFactor, _heightScaleFactor, WINDOW_WIDTH, WINDOW_HEIGHT
                );

            DrawBackground();
            var objs = GameInstance.Map.GetCameraObjects();
            foreach (var obj in objs)
            {
                DrawGameObject(obj, conv);
            }
            DrawGameObject(player, conv);

            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"Очки: {GameInstance.Score}");
            Console.WriteLine($"Лучший: {GameInstance.HighScore}");
        }

        /// <summary>
        /// Рисование фона игры
        /// </summary>
        private void DrawBackground()
        {
            Console.BackgroundColor = ConsoleColorMapper.GetClosestConsoleColor(GameInstance.Map.Player.GameMode.ColorScheme.BackgroundColor);
            for (int j = 0; j < WINDOW_HEIGHT; j++)
            {
                Console.WriteLine(new string(' ', WINDOW_WIDTH));
            }
            Console.ResetColor();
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
            var color = ConsoleColorMapper.GetClosestConsoleColor(hexColor);

            var shape = parObj.Shape;
            DrawGeometryObject(shape, color, parConv);
        }

        /// <summary>
        /// Рисование геометрического объекта
        /// </summary>
        /// <param name="parObj">Геометрический объект</param>
        /// <param name="parColor">Цвет</param>
        /// <param name="parConv">Преобразователь экранных координат</param>
        private void DrawGeometryObject(GeometryObject parObj, ConsoleColor parColor, ScreenConverter parConv)
        {
            // переводим вершины в экранные координаты
            var screenPoints = parObj.Corners.Select(p => parConv.ToScreenPoint(p)).ToList();

            if (screenPoints.Count < 2) return;

            Console.ForegroundColor = parColor;

            if (screenPoints.Count == 2)
            {
                DrawLine(screenPoints[0].X, screenPoints[0].Y, screenPoints[1].X, screenPoints[1].Y);
                Console.ResetColor();
                return;
            }

            var min = parConv.ToScreenPoint(new Point(parObj.FastBounds.Left, parObj.FastBounds.Top));
            var max = parConv.ToScreenPoint(new Point(parObj.FastBounds.Right, parObj.FastBounds.Top));
            var absSizes = parObj.FastBounds.ToSizes();
            var sizes = parConv.ToScreenSize(absSizes.Width, absSizes.Height);
            DrawRectangle(min.X, min.Y, sizes.W, sizes.H);

            Console.ResetColor();
        }

        /// <summary>
        /// Рисование прямоугольника
        /// </summary>
        /// <param name="parX">Позиция по оси X</param>
        /// <param name="parY">Позиция по оси Y</param>
        /// <param name="parWidth">Ширина</param>
        /// <param name="parHeight">Высота</param>
        private void DrawRectangle(int parX, int parY, int parWidth, int parHeight)
        {
            for (int i = 0; i < parHeight; i++)
            {
                int y = parY + i;

                if (y < 0 || y >= WINDOW_HEIGHT) continue;

                int startX = Math.Max(0, parX);
                int endX = Math.Min(WINDOW_WIDTH, parX + parWidth);

                int width = endX - startX;
                if (width <= 0) continue;

                Console.SetCursorPosition(startX, y);
                Console.Write(new string('#', width));
            }
        }

        /// <summary>
        /// Рисование отрезка
        /// </summary>
        /// <param name="parX0">Координата X начала отрезка</param>
        /// <param name="parY0">Координата Y начала отрезка</param>
        /// <param name="parX1">Координата X конца отрезка</param>
        /// <param name="parY1">Координата Y конца отрезка</param>
        private void DrawLine(int parX0, int parY0, int parX1, int parY1)
        {
            // алгоритм Брезенхэма
            int dx = Math.Abs(parX1 - parX0);
            int dy = Math.Abs(parY1 - parY0);
            int sx = parX0 < parX1 ? 1 : -1;
            int sy = parY0 < parY1 ? 1 : -1;
            int err = dx - dy;
            while (true)
            {
                if (parX0 >= 0 && parX0 < WINDOW_WIDTH && parY0 >= 0 && parY0 < WINDOW_HEIGHT)
                {
                    Console.SetCursorPosition(parX0, parY0);
                    Console.Write('.');
                }
                if (parX0 == parX1 && parY0 == parY1)
                    break;
                int e2 = 2 * err;
                if (e2 > -dy)
                {
                    err -= dy;
                    parX0 += sx;
                }
                if (e2 < dx)
                {
                    err += dx;
                    parY0 += sy;
                }
            }
        }

        /// <summary>
        /// Обновление представления при запуске игры
        /// </summary>
        protected override void OnGameStart()
        {
            Console.Clear();
        }

        /// <summary>
        /// Обновление представления при окончании игры
        /// </summary>
        protected override void OnGameEnd()
        {
            Draw();

            string gameOverText = "Игра окончена";
            int consoleWidth = Console.WindowWidth;
            int padding = (consoleWidth - gameOverText.Length) / 2;

            Console.WriteLine("\n\n\n\n\n");
            Console.WriteLine(new string(' ', padding) + gameOverText + new string(' ', padding));

            string playAgainText = "Играть снова? (Да - Enter, Нет - Escape)";
            padding = (consoleWidth - playAgainText.Length) / 2;

            Console.WriteLine(new string(' ', padding) + playAgainText + new string(' ', padding));
        }

        /// <summary>
        /// Обновление представления при повторной игре
        /// </summary>
        protected override void OnGameReplay()
        {
            Console.Clear();
        }

        /// <summary>
        /// Рисование по готовности нового кадра
        /// </summary>
        private void OnCanDraw()
        {
            Draw();
        }
    }
}
