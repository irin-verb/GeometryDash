using Model.Game.GameObjects;
using Model.Game.Geometry;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game
{
    /// <summary>
    /// Таблица игровых объектов
    /// </summary>
    public class GameObjGrid
    {
        /// <summary>
        /// Словарь - ключ: (gx, gy) + значение: список объектов в ячейке
        /// </summary>
        private readonly Dictionary<(int, int), List<GameObject>> _cells
            = new Dictionary<(int, int), List<GameObject>>();

        /// <summary>
        /// Размер ячейки
        /// </summary>
        public int CellSize { get; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parCellSize">Размер ячейки</param>
        public GameObjGrid(int parCellSize)
        {
            CellSize = parCellSize;
        }

        /// <summary>
        /// Ячейка таблицы, соответствующая координатам
        /// </summary>
        /// <param name="parX">Координата X</param>
        /// <param name="parY">Координата Y</param>
        /// <returns>Ячейка таблицы</returns>
        private (int X, int Y) ToGridCoords(double parX, double parY)
            => ((int)Math.Floor(parX / CellSize), (int)Math.Floor(parY / CellSize));

        /// <summary>
        /// Ячейки таблицы, которые затрагивает заданная область
        /// </summary>
        /// <param name="parBounds">Область</param>
        /// <returns>Список ячеек</returns>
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

        /// <summary>
        /// Добавить игровой объект в таблицу
        /// </summary>
        /// <param name="parObj">Объект</param>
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

        /// <summary>
        /// Добавить список объектов в таблицу
        /// </summary>
        /// <param name="parObjs">Список объектов</param>
        public void Add(IEnumerable<GameObject> parObjs)
        {
            foreach (var obj in parObjs)
                Add(obj);
        }

        /// <summary>
        /// Список игровых объектов, находящихся в заданной области
        /// </summary>
        /// <param name="parBounds">Область</param>
        /// <returns>Список объектов</returns>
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

        /// <summary>
        /// Ячейка таблицы, соответствующая координатам
        /// </summary>
        /// <param name="parPoint">Координаты</param>
        /// <returns>Ячейка</returns>
        public (int X, int Y) GetCellCoords(Point parPoint) => ToGridCoords(parPoint.X, parPoint.Y);

        /// <summary>
        /// Спискок объектов, находящихся в заданной области ячеек
        /// </summary>
        /// <param name="parX0">Левая граница области</param>
        /// <param name="parX1">Правая граница области</param>
        /// <param name="parY0">Нижняя граница области</param>
        /// <param name="parY1">Верхняя граница области</param>
        /// <returns>Список объетов</returns>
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

        /// <summary>
        /// Все игровые объекты таблицы
        /// </summary>
        /// <returns>Объекты</returns>
        public IEnumerable<GameObject> GetAllObjects() => _cells.Values.SelectMany(list => list).Distinct();

    }
}
