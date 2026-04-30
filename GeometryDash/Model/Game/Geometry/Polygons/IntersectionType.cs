using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.Geometry.Polygons
{
    /// <summary>
    /// Перечесление типов пересечения геометрических объектов
    /// </summary>
    public enum IntersectionType
    {
        /// <summary>
        /// Пересечения нет
        /// </summary>
        None = 0,

        /// <summary>
        /// Объект лежит внутри другого
        /// </summary>
        Inside = 1,

        /// <summary>
        /// Объекты касаются
        /// </summary>
        Touch = 2,

        /// <summary>
        /// Объекты пересекаются
        /// </summary>
        Cross = 3
    }
}
