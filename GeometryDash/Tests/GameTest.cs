using Model.Game;
using Model.Game.GameObjects;
using Model.Game.Geometry;
using Model.Game.Map.Builder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Tests
{
    [TestClass]
    public class GameTest
    {
        private GeometryDash _game;

        [TestInitialize]
        public void Setup()
        {
            string filePath = "records.json";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            _game = GeometryDash.Instance;
            _game.PlayerName = "TestPlayer";
        }

        [TestMethod]
        public void TestInitialization()
        {
            _game.StartGame();
            Assert.AreEqual(0, _game.Score);
            Assert.IsTrue(_game.Map.Player.IsAlive);
        }

        [TestMethod]
        public void TestScoreIncreasesOnUpdate()
        {
            _game.StartGame();
            _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            Assert.IsTrue(_game.Score > 0);
        }

        [TestMethod]
        public void TestPLayerMoveWithTime()
        {
            _game.StartGame();
            Point startPos = _game.Map.Player.Shape.Position;
            for (int i = 0; i < 1000; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            }
            Point endPos = _game.Map.Player.Shape.Position;
            Assert.IsTrue(startPos.X != endPos.X && startPos.Y != endPos.Y);
        }

        [TestMethod]
        public void TestGameResetsCorrectlyOnPlayAgain()
        {
            _game.StartGame();
            for (int i = 0; i < 1000; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            }
            _game.PlayGameAgain();
            Assert.AreEqual(0, _game.Score);
            Assert.IsTrue(_game.Map.Player.IsAlive);
        }

        [TestMethod]
        public void TestHighScoreRecorded()
        {
            _game.StartGame();
            for (int i = 0; i < 50; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            }
            _game.GetType().GetMethod("EndGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            Assert.IsTrue(Math.Abs(_game.HighScore - _game.Map.GetScore()) < 1e-3);
        }


        [TestMethod]
        public void TestFinishIsSpawned()
        {
            _game.StartGame();
            for (int i = 0; i < 10; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            }
            Assert.IsTrue(_game.Map.GlobalGrid.GetAllObjects().Any(o => o is Finish));
        }

        [TestMethod]
        public void TestBorderIsSpawned()
        {
            _game.StartGame();
            for (int i = 0; i < 10; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            }
            Assert.IsTrue(_game.Map.GlobalGrid.GetAllObjects().Any(o => o is Border));
        }

        [TestMethod]
        public void TestPlatformIsSpawned()
        {
            _game.StartGame();
            for (int i = 0; i < 10; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            }
            Assert.IsTrue(_game.Map.GlobalGrid.GetAllObjects().Any(o => o is Platform));
        }

        [TestMethod]
        public void TestSpikeIsSpawned()
        {
            _game.StartGame();
            for (int i = 0; i < 10; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            }
            Assert.IsTrue(_game.Map.GlobalGrid.GetAllObjects().Any(o => o is Spike));
        }

        [TestMethod]
        public void TestPortalIsSpawned()
        {
            _game.StartGame();
            for (int i = 0; i < 10; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            }
            Assert.IsTrue(_game.Map.GlobalGrid.GetAllObjects().Any(o => o is Portal));
        }

        [TestMethod]
        public void TestThereIsStartPortal()
        {
            _game.StartGame();

            Portal? startPortal = null;
            foreach (var portal in _game.Map.Portals)
            {
                if (portal.Intersects(_game.Map.Player))
                    startPortal = portal;
            }

            _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);

            Assert.IsTrue(startPortal != null);
        }

        [TestMethod]
        public void TestHighScoreIsNotUpdatedWhenScoreIsLower()
        {
            _game.StartGame();

            for (int i = 0; i < 50; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            }
            _game.GetType().GetMethod("EndGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            
            var highScore = _game.Map.GetScore();

            _game.PlayGameAgain();

            for (int i = 0; i < 40; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);
            }
            _game.GetType().GetMethod("EndGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);

            Assert.IsTrue(Math.Abs(_game.HighScore - highScore) < 1e-3);
        }


        [TestMethod]
        public void TestGameThreadWaitsWhenGameEnds()
        {
            _game.StartGame();
            var gameEndEventField = _game.GetType().GetField("_gameEndEvent", BindingFlags.NonPublic | BindingFlags.Instance);
            var gameEndEvent = (ManualResetEvent)gameEndEventField.GetValue(_game);

            _game.GetType().GetMethod("EndGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);

            bool isThreadWaiting = !gameEndEvent.WaitOne(100);

            Assert.IsTrue(isThreadWaiting);
        }

        [TestMethod]
        public void TestEventTriggeredWhenGameEnds()
        {
            bool eventTriggered = false;
            _game.GameEnded += () => eventTriggered = true;

            _game.StartGame();
            _game.Map.Player.Kill();

            _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);

            Assert.IsTrue(eventTriggered);
        }

        [TestMethod]
        public void TestGameThreadTerminatesWhenGameStops()
        {
            _game.StartGame();
            var gameThreadField = typeof(GeometryDash).GetField("_gameThread", BindingFlags.NonPublic | BindingFlags.Instance);
            var gameThread = (Thread)gameThreadField?.GetValue(_game);

            _game.StopGame();

            Assert.IsNotNull(gameThread);
            Assert.IsFalse(gameThread.IsAlive);
        }

        [TestMethod]
        public void TestPlayerDoesNotMoveAfterDeath()
        {
            _game.StartGame();

            _game.Map.Player.Kill();
            var posBefore = _game.Map.Player.Shape.Position;

            _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);

            var posAfter = _game.Map.Player.Shape.Position;

            Assert.AreEqual(posBefore, posAfter);
        }

        [TestMethod]
        public void TestJumpChangesVelocity()
        {
            _game.StartGame();

            var player = _game.Map.Player;

            player.SetJump(true);
            player.Jump();

            Assert.AreNotEqual(0, player.CurrSpeedY);
        }

        [TestMethod]
        public void TestMapResetRestoresPlayerPosition()
        {
            _game.StartGame();

            var initialPos = _game.Map.Player.Shape.Position;

            for (int i = 0; i < 50; i++)
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);

            _game.Map.Reset();

            var resetPos = _game.Map.Player.Shape.Position;

            Assert.AreEqual(initialPos, resetPos);
        }

        [TestMethod]
        public void TestScoreDoesNotDecrease()
        {
            _game.StartGame();

            double prevScore = 0;

            for (int i = 0; i < 100; i++)
            {
                _game.GetType().GetMethod("UpdateGame", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_game, null);

                Assert.IsTrue(_game.Score >= prevScore);
                prevScore = _game.Score;
            }
        }

        [TestMethod]
        public void TestCanDrawEventTriggered()
        {
            bool triggered = false;

            _game.CanDraw += () => triggered = true;

            _game.StartGame();

            Thread.Sleep(50); // даём потоку время

            Assert.IsTrue(triggered);
        }

        [TestMethod]
        public void TestGameStartedEventTriggered()
        {
            bool triggered = false;
            _game.GameStarted += () => triggered = true;

            _game.StartGame();

            Assert.IsTrue(triggered);
        }

        [TestMethod]
        public void TestGameReplayedEventTriggered()
        {
            bool triggered = false;

            _game.StartGame();
            _game.GameReplayed += () => triggered = true;

            _game.PlayGameAgain();

            Assert.IsTrue(triggered);
        }

        [TestMethod]
        public void TestGridContainsObjects()
        {
            _game.StartGame();

            var objects = _game.Map.GlobalGrid.GetAllObjects();

            Assert.IsTrue(objects.Any());
        }

        [TestCleanup]
        public void Cleanup()
        {
            _game.StopGame();
        }
    }
}
