using Model.Game.GameObjects;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map
{
    public class MapGrid
    {
        private readonly int _cellSize;

        // ключ: (gx, gy), значение: список объектов в ячейке
        private readonly Dictionary<(int, int), List<GameObject>> _cells
            = new Dictionary<(int, int), List<GameObject>>();

        public MapGrid(int parCellSize)
        {
            _cellSize = parCellSize;

        }

        private (int X, int Y) ToGridCoords(double parX, double parY) 
            => ((int)Math.Floor(parX / _cellSize), (int)Math.Floor(parY / _cellSize));

        private List<(int X, int Y)> GetCoveredCells(Bounds parBounds)
        {
            var (gx0, gy0) = ToGridCoords(parBounds.Right, parBounds.Top);
            var (gx1, gy1) = ToGridCoords(parBounds.Left, parBounds.Bottom);
            var result = new List<(int, int)>();
            for (int gx = gx0; gx <= gx1; gx++)
                for (int gy = gy0; gy <= gy1; gy++)
                    result.Add((gx, gy));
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


    }
}
