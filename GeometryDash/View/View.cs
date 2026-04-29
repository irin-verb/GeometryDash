using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace View
{
    /// <summary>
    /// Базовое представление
    /// </summary>
    public abstract class View
    {
        /// <summary>
        /// Обновление представления
        /// </summary>
        public abstract void Draw();
    }
}
