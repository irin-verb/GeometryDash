using Model.Game.GameObjects;
using Model.Game.GameObjects.Other;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using Model.Game.Map.Builder;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game
{
    public class PhysicsGameMap : Map.Map
    {
        private const double EPS = 1e-3;
        private const double TIME_TICK = 0.05;
        private const int CAMERA_WIDTH = 16;
        private const int CAMERA_HIGHT = 6;

        public double CameraWidth { get; }
        public double CameraHeight { get; }


        private Player _initialPlayer;

        private ImmutableList<GameObject>? _cachedCameraObjects;
        private (int X, int Y)? _lastPlayerCell;


        public Player Player { get; private set; }

        public ImmutableList<Portal> Portals { get; }
        public ImmutableList<GameObject> Spikes { get; }
        public ImmutableList<GameObject> PhysicalBarriers { get; } // border, finish, platforms

        public GameObjGrid GlobalGrid { get; } // portals + spikes + physicalbarriers
        public GameObjGrid BarriersGrid { get; } // physicalbarriers

        public PhysicsGameMap(double parWidth, double parHeight, Player parPlayer, List<Portal> parPortals, List<GameObject> parSpikes, List<GameObject> parPhysicalBarriers) : base(parWidth, parHeight)
        {
            _initialPlayer = new Player(parPlayer);
            Player = new Player(parPlayer);
            Portals = parPortals.ToImmutableList();
            Spikes = parSpikes.ToImmutableList();
            PhysicalBarriers = parPhysicalBarriers.ToImmutableList();

            double gridSize = Math.Max(Player.Shape.FastBounds.ToSizes().Height, Player.Shape.FastBounds.ToSizes().Width);
            var size = (int)Math.Ceiling(gridSize * 2);

            GlobalGrid = new GameObjGrid(size);
            GlobalGrid.Add(Portals);
            GlobalGrid.Add(Spikes);
            GlobalGrid.Add(PhysicalBarriers);
            BarriersGrid = new GameObjGrid(size);
            BarriersGrid.Add(PhysicalBarriers);

            CameraWidth = (CAMERA_WIDTH + 1) * GlobalGrid.CellSize;;
            CameraHeight = (CAMERA_HIGHT * 2 + 1) * GlobalGrid.CellSize ;
        }

        public void Reset()
        {
            Player = new Player(_initialPlayer);
        }
        
        public double GetScore() => Player.Shape.Position.X / Width * 100;

        public ImmutableList<GameObject> GetCameraObjects()
        {
            var (i, j) = GlobalGrid.GetCellCoords(Player.Shape.Position);
            // если игрок в той же ячейке — возвращаем кэш
            if (_lastPlayerCell.HasValue && _lastPlayerCell.Value == (i, j))
                if (_cachedCameraObjects != null)
                    return _cachedCameraObjects;

            var res = GlobalGrid.SearchCells(i, i + CAMERA_WIDTH, j - CAMERA_HIGHT, j + CAMERA_HIGHT).ToImmutableList();
            // обновляем кэш
            _lastPlayerCell = (i, j);
            _cachedCameraObjects = res;
            return res;
        }

        public void Jump()
        {
            Player.Jump();
        }

        public void Act()
        {
            if (!Player.IsAlive) return;

            var newPos = CalculatePlayerMove(Player.Move(TIME_TICK));

            Player = Player.MoveTo(newPos);
            var candidates = GlobalGrid.Search(Player.Shape.FastBounds);

            bool playerStanded = false;
            foreach (var obj in candidates)
            {
                if (Player.Intersects(obj))
                {
                    var result = obj.OnPlayerIntersection(Player);
                    switch (result)
                    {
                        case PlayerIntersectionResult.Kill:
                        case PlayerIntersectionResult.Win:
                            Player.Kill(); 
                            return;

                        case PlayerIntersectionResult.Change:
                            if (obj is Portal portal)
                                Player.ChangeMode(portal.GameMode);
                            break;

                        case PlayerIntersectionResult.Stand:
                            playerStanded = true;
                            break;
                    }
                }    
            }
            Player.SetJump(Player.GameMode.MoveMode == MoveMode.Flight || playerStanded);
            if (playerStanded) Player.ResetYVelocity();
        }

        private Point CalculatePlayerMove(Point targetPos)
        {
            var oldPos = Player.Shape.Position;
            double dx = targetPos.X - oldPos.X;
            double dy = targetPos.Y - oldPos.Y;

            // X 
            var posAfterX = new Point(oldPos.X + dx, oldPos.Y);
            var tempPlayer = Player.MoveTo(posAfterX);

            var collisionsX = ValidateNoCollisions(tempPlayer, BarriersGrid).Item2;
            if (collisionsX.Count > 0)
            {
                if (dx > 0)
                {
                    double minLeft = collisionsX.Min(o => o.Shape.FastBounds.Left);
                    var width = tempPlayer.Shape.FastBounds.ToSizes().Width;
                    posAfterX = new Point(minLeft - width, oldPos.Y);
                }
                else if (dx < 0)
                {
                    double maxRight = collisionsX.Max(o => o.Shape.FastBounds.Right);
                    posAfterX = new Point(maxRight, oldPos.Y);
                }
            }

            // Y 
            var posAfterY = new Point(posAfterX.X, posAfterX.Y + dy);
            tempPlayer = Player.MoveTo(posAfterY);

            var collisionsY = ValidateNoCollisions(tempPlayer, BarriersGrid).Item2;
            if (collisionsY.Count > 0)
            {
                if (dy > 0)
                {
                    double minBottom = collisionsY.Min(o => o.Shape.FastBounds.Bottom);
                    var height = tempPlayer.Shape.FastBounds.ToSizes().Height;
                    posAfterY = new Point(posAfterX.X, minBottom - height);
                    Player.ResetYVelocity();
                }
                else if (dy < 0)
                {
                    double maxTop = collisionsY.Max(o => o.Shape.FastBounds.Top);
                    posAfterY = new Point(posAfterX.X, maxTop);
                    Player.ResetYVelocity();
                }
            }
            return posAfterY;
        }

        public static (bool, List<GameObject>) ValidateNoCollisions(GameObject parObj, GameObjGrid parGrid)
        {
            var list = new List<GameObject>();
            var noCollisions = true;
            var candidates = parGrid.Search(parObj.Shape.FastBounds);
            foreach (var other in candidates)
            {
                if (other == parObj) continue;
                if (other.Collides(parObj))
                {
                    noCollisions = false;
                    list.Add(other);
                }
            }
            return (noCollisions, list);
        }


    }
}
