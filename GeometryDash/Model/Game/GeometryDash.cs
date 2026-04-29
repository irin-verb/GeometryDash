using Microsoft.VisualBasic;
using Model.Game.FileHandler;
using Model.Game.GameObjects;
using Model.Menu.Records;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game
{
    /// <summary>
    /// Игра
    /// </summary>
    public class GeometryDash
    {
        /// <summary>
        /// Целевая частота кадров
        /// </summary>
        private const int TARGET_FRAME_RATE = 30;

        /// <summary>
        /// Время кадра (мс)
        /// </summary>
        private const double FRAME_TIME = 1000.0 / TARGET_FRAME_RATE;

        /// <summary>
        /// Экземпляр игры
        /// </summary>
        private static GeometryDash _instance;

        /// <summary>
        /// Игровой поток
        /// </summary>
        private Thread _gameThread;

        /// <summary>
        /// Событие для заморозки игры при проигрыше
        /// </summary>
        private readonly ManualResetEvent _gameEndEvent = new(false);

        /// <summary>
        /// Запущена ли игра
        /// </summary>
        private bool _isGameRunning;
        
        /// <summary>
        /// ИГровая карта
        /// </summary>
        public PhysicsGameMap Map { get; private set; }


        /// <summary>
        /// Имя игрока
        /// </summary>
        public string PlayerName { get; set; }

        /// <summary>
        /// Набранные очки
        /// </summary>
        public double Score { get; private set; }

        /// <summary>
        /// Лучшее количество набранных очков текущего игрока
        /// </summary>
        public double HighScore { get; private set; }


        /// <summary>
        /// Запуск игры
        /// </summary>
        public event Action? GameStarted;

        /// <summary>
        /// Конец игры
        /// </summary>
        public event Action? GameEnded;

        /// <summary>
        /// Играть снова
        /// </summary>
        public event Action? GameReplayed;

        /// <summary>
        /// Разрешение визуализировать модель
        /// </summary>
        public event Action? CanDraw;

        /// <summary>
        /// КОнструктор
        /// </summary>
        private GeometryDash()
        {
            Map = GameMapLoader.Load();
            Score = 0;
            HighScore = 0;
            _isGameRunning = false;
        }

        /// <summary>
        /// Получение экземпляра игры
        /// </summary>
        public static GeometryDash Instance => _instance ??= new GeometryDash();

        /// <summary>
        /// Инициализация игры
        /// </summary>
        private void InitializeGame()
        {
            _isGameRunning = true;
            Score = 0;
            HighScore = RecordsHandler.GetHighScore(PlayerName);
            Map.Reset();
        }

        /// <summary>
        /// Запуск игры
        /// </summary>
        public void StartGame()
        {
            if (_isGameRunning) 
            {
                return;
            }
            InitializeGame();

            _gameThread = new Thread(GameLoop) { IsBackground = true };
            _gameThread.Start();

            _gameEndEvent.Set();
            GameStarted?.Invoke();
        }

        /// <summary>
        /// Основной игровой цикл
        /// </summary>
        private void GameLoop()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            while (true)
            {
                try
                {
                    _gameEndEvent.WaitOne();
                }
                catch (ThreadInterruptedException)
                {
                    break;
                }

                double elapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
                if (elapsedMilliseconds >= FRAME_TIME)
                {
                    stopwatch.Restart();
                    UpdateGame();
                    if (_isGameRunning)
                    {
                        CanDraw?.Invoke();
                    }
                }
            }
            stopwatch.Stop();
        }

        /// <summary>
        /// Обновление состояния игры
        /// </summary>
        private void UpdateGame()
        {
            Map.Act();
            Score = Map.GetScore();
            if (!Map.Player.IsAlive)
            {
                EndGame();
            }
                
        }

        /// <summary>
        /// Конец игры
        /// </summary>
        private void EndGame()
        {
            _isGameRunning = false;
            _gameEndEvent.Reset();

            if (Score > HighScore)
            {
                HighScore = Score;
                RecordsHandler.SaveRecord(new(PlayerName, Score));
            }
            GameEnded?.Invoke();
        }

        /// <summary>
        /// Играть снова
        /// </summary>
        public void PlayGameAgain()
        {
            InitializeGame();
            _gameEndEvent.Set();
            GameReplayed?.Invoke();
        }

        /// <summary>
        /// Остановка игры
        /// </summary>
        public void StopGame()
        {
            _isGameRunning = false;
            _gameThread?.Interrupt();
            _gameThread?.Join();
        }

    }
}
