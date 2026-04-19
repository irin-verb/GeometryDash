using Model.Game.GameObjects;
using Model.Game.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Map.Builder
{
    public static class MapDefinitionValidator
    {
        public static void Validate(string? parMusic, IEnumerable<GameObject> parPlatforms, IEnumerable<GameObject> parSpikes, IEnumerable<Portal> parPortals)
        {
            if (parMusic == null)
                throw new MapInitException(MapInitException.NotDefinedMusic);
            if (!parPlatforms.Any())
                throw new MapInitException(MapInitException.NotDefinedPlatforms);
            if (!parSpikes.Any())
                throw new MapInitException(MapInitException.NotDefinedSpikes);
            if (!parPortals.Any())
                throw new MapInitException(MapInitException.NotDefinedPortals);
        }
    }
}
