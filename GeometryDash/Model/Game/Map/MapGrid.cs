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


    }
}
