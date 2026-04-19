using Model.Game.GameObjects;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map.Builder
{
    public class GridCollisionValidator
    {

        private readonly MapGrid _grid;

        public GridCollisionValidator(MapGrid refGrid)
        {
            _grid = refGrid;
        }

        public void ValidateNoCollisions(GameObject parObj)
        {
            var candidates = _grid.Search(parObj.Shape.FastBounds);
            foreach (var other in candidates)
            {
                if (other == parObj) continue;
                if (other.Collides(parObj))
                    throw new MapInitException($"{MapInitException.ObjectCollision}{parObj} <-> {other}");
            }
        }

    }
}
