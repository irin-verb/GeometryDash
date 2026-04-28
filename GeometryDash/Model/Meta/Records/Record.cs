using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Menu.Records
{
    /// <summary>
    /// Рекорд игрока
    /// </summary>
    [Serializable]
    public class Record
    {
        /// <summary>
        /// Имя игрока
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Набранные очки
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public Record() { }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parName">Имя игрока</param>
        /// <param name="parScore">Набранные очки</param>
        public Record(string parName, double parScore)
        {
            Name = parName;
            Score = parScore;
        }
    }
}
