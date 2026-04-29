using Model.Game.GameObjects;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map
{
    public class MapGrid
    {
        // ключ: (gx, gy), значение: список объектов в ячейке
        private readonly Dictionary<(int, int), List<GameObject>> _cells
            = new Dictionary<(int, int), List<GameObject>>();

        public int CellSize {  get; }
        public MapGrid(int parCellSize)
        {
            CellSize = parCellSize;

        }

        private (int X, int Y) ToGridCoords(double parX, double parY) 
            => ((int)Math.Floor(parX / CellSize), (int)Math.Floor(parY / CellSize));

        //какие ячейки сетки пересекает заданная область
        private List<(int X, int Y)> GetCoveredCells(Bounds parBounds)
        {
            var (x0, y0) = ToGridCoords(parBounds.Left, parBounds.Bottom);
            var (x1, y1) = ToGridCoords(parBounds.Right, parBounds.Top);
            var result = new List<(int, int)>();
            for (int x = x0; x <= x1; x++)
                for (int y = y0; y <= y1; y++)
                    result.Add((x, y));
            return result;
        }

        public void Add(GameObject parObj)
        {
            var bounds = parObj.Shape.FastBounds;
            var cells = GetCoveredCells(bounds);
            foreach (var c in cells)
            {
                if (!_cells.TryGetValue(c, out var list))
                {
                    list = new List<GameObject>();
                    _cells[c] = list;
                }
                list.Add(parObj);
            }
        }

        public void Add(IEnumerable<GameObject> parObjs)
        {
            foreach (var obj in parObjs)
                Add(obj);
        }

        //какие объекты находятся в заданной области
        public List<GameObject> Search(Bounds parBounds)
        {
            var result = new HashSet<GameObject>();
            var cells = GetCoveredCells(parBounds);
            foreach (var c in cells)
            {
                if (_cells.TryGetValue(c, out var list))
                {
                    foreach (var obj in list)
                        result.Add(obj);
                }
            }
            return result.ToList();
        }

        public (int X, int Y) GetCellCoords(Point parPoint) => ToGridCoords(parPoint.X, parPoint.Y);

        // какие объекты находятся в заданном квадрате ячеек
        public List<GameObject> SearchCells(int parX0, int parX1, int parY0, int parY1)
        {
            var res = new HashSet<GameObject>();
            for (int x = parX0; x <= parX1; x++)
            {
                for (int y = parY0; y <= parY1; y++)
                {
                    if (_cells.TryGetValue((x, y), out var list))
                    {
                        foreach (var obj in list)
                        {
                            res.Add(obj);
                        }
                    }
                }
            }
            return res.ToList();
        }

    }
}
