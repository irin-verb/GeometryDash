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
    public class GameViewConsole : GameView
    {
        private const int WINDOW_WIDTH = 128;
        private const int WINDOW_HEIGHT = 36;

        private double _widthScaleFactor;
        private double _heightScaleFactor;

        public GameViewConsole()
        {
            Console.SetWindowSize(WINDOW_WIDTH, WINDOW_HEIGHT);
            Console.CursorVisible = false;
            GameInstance.CanDraw += OnCanDraw;
            _widthScaleFactor = GameInstance.Map.CameraWidth / WINDOW_WIDTH;
            _heightScaleFactor = GameInstance.Map.CameraHeight / WINDOW_HEIGHT;
        }

        public override void Draw()
        {
            Console.Clear();

            var player = GameInstance.Map.Player;
            var conv = new ScreenConverter(
                player.Shape.Position, player.Shape.FastBounds.ToSizes().Height,
                _widthScaleFactor, _heightScaleFactor, WINDOW_WIDTH, WINDOW_HEIGHT
                ); 

            DrawBackground();
            //DrawGameObjects(GameInstance.Map.GetCameraObjects(), conv);
            DrawGameObject(player, conv);

            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"Очки: {GameInstance.Score}");
            Console.WriteLine($"Лучший: {GameInstance.HighScore}");
        }

        private void DrawBackground()
        {
            Console.BackgroundColor = ConsoleColorMapper.GetClosestConsoleColor(GameInstance.Map.Player.GameMode.ColorScheme.BackgroundColor);
            for (int j = 0; j < WINDOW_HEIGHT; j++)
            {
                Console.WriteLine(new string(' ', WINDOW_WIDTH));
            }
            Console.ResetColor();
        }

        private void DrawGameObjects(ImmutableList<GameObject> parObjs, ScreenConverter parConverter)
        {
            foreach ( var obj in parObjs )
            {
                DrawGameObject(obj, parConverter);
            }
        }

        /// <summary>
        /// Рисование игрового объекта
        /// </summary>
        /// <param name="parObj">Игровой объект</param>
        private void DrawGameObject(GameObject parObj, ScreenConverter parConv)
        {
            if (parObj != GameInstance.Map.Player && !parConv.IsVisible(parObj.Shape.FastBounds)) return;

            var hexColor = GameInstance.Map.Player.GameMode.ColorScheme.GetColor(parObj);
            var color = ConsoleColorMapper.GetClosestConsoleColor(hexColor);

            var shape = parObj.Shape;
            DrawGeometryObject(shape, color, parConv);
        }

        private void DrawGeometryObject(GeometryObject parObj, ConsoleColor parColor, ScreenConverter parConv)
        {
            // переводим вершины в экранные координаты
            var screenPoints = parObj.Corners .Select(p => parConv.ToScreenPoint(p)).ToList();

            if (screenPoints.Count < 2) return;

            Console.ForegroundColor = parColor;

            if (screenPoints.Count == 2)
            {
                DrawLine(screenPoints[0].X, screenPoints[0].Y, screenPoints[1].X, screenPoints[1].Y);
                Console.ResetColor();
                return;
            }

            FillPolygon(screenPoints);
            Console.ResetColor();
        }

        private void FillPolygon(List<(int X, int Y)> parPoints)
        {
            int minY = Math.Max(parPoints.Min(p => p.Y), 0);
            int maxY = Math.Min(parPoints.Max(p => p.Y), WINDOW_HEIGHT - 1);
            for (int y = minY; y <= maxY; y++)
            {
                var intersections = GetScanlineIntersections(parPoints, y);
                DrawScanline(y, intersections);
            }
        }

        private List<int> GetScanlineIntersections(List<(int X, int Y)> parPoints, int parY)
        {
            var intersections = new List<int>();
            for (int i = 0; i < parPoints.Count; i++)
            {
                var p1 = parPoints[i];
                var p2 = parPoints[(i + 1) % parPoints.Count];
                // проверяем пересечение горизонтальной линии y с ребром
                if ((p1.Y <= parY && p2.Y > parY) || (p2.Y <= parY && p1.Y > parY))
                {
                    double t = (double)(parY - p1.Y) / (p2.Y - p1.Y);
                    int x = (int)(p1.X + t * (p2.X - p1.X));
                    intersections.Add(x);
                }
            }
            intersections.Sort();
            return intersections;
        }

        private void DrawScanline(int parY, List<int> parIntersections)
        {
            for (int i = 0; i < parIntersections.Count; i += 2)
            {
                if (i + 1 >= parIntersections.Count) break;
                int xStart = parIntersections[i];
                int xEnd = parIntersections[i + 1];
                if (xEnd < 0 || xStart >= WINDOW_WIDTH)
                    continue;
                xStart = Math.Max(0, xStart);
                xEnd = Math.Min(WINDOW_WIDTH - 1, xEnd);
                Console.SetCursorPosition(xStart, parY);
                Console.Write(new string('#', xEnd - xStart + 1));
            }
        }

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
