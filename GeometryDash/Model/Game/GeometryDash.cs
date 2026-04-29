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
    public class GeometryDash
    {
        /// <summary>
        /// Соотношение высоты земли и неба
        /// </summary>
        public const double GROUND_RATIO = 0.2;

        /// <summary>
        /// Предпочитаемая ширина окна
        /// </summary>
        public const int PREFERRED_WINDOW_WIDTH = 1280;

        /// <summary>
        /// Предпочитаемая высота окна
        /// </summary>
        public const int PREFERRED_WINDOW_HEIGHT = 720;

        /// <summary>
        /// Целевая частота кадров
        /// </summary>
        private const int TARGET_FRAME_RATE = 60;

        /// <summary>
        /// Время кадра (мс)
        /// </summary>
        private const double FRAME_TIME = 1000.0 / TARGET_FRAME_RATE;


        private static GeometryDash _instance;

        private Thread _gameThread;
        private readonly ManualResetEvent _gameEndEvent = new(false);
        private bool _isGameRunning;
        
        public PhysicsMap Map { get; private set; }

        public string PlayerName { get; set; }
        public double Score { get; private set; }
        public double HighScore { get; private set; }

        public event Action? GameStarted;
        public event Action? GameEnded;
        public event Action? GameReplayed;
        public event Action? CanDraw;

        private GeometryDash()
        {
            Map = GameMapLoader.Load();
            Score = 0;
            HighScore = 0;
            _isGameRunning = false;
        }
        public static GeometryDash Instance => _instance ??= new GeometryDash();

        private void InitializeGame()
        {
            _isGameRunning = true;
            Score = 0;
            HighScore = RecordsHandler.GetHighScore(PlayerName);
            Map.Reset();
        }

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

        private void UpdateGame()
        {
            Map.Act();
            Score = Map.GetScore();
            if (!Map.Player.IsAlive)
            {
                EndGame();
            }
                
        }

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

        public void PlayGameAgain()
        {
            InitializeGame();
            _gameEndEvent.Set();
            GameReplayed?.Invoke();
        }

        public void StopGame()
        {
            _isGameRunning = false;
            _gameThread?.Interrupt();
            _gameThread?.Join();
        }

    }
}
