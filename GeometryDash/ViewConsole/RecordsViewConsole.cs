using Model.Menu.Records;
using Model.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using View;

namespace ViewConsole.Menu
{
    /// <summary>
    /// Представление рекордов в консоли
    /// </summary>
    public class RecordsViewConsole : RecordsView
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        public RecordsViewConsole() { }

        /// <summary>
        /// Рисование
        /// </summary>
        public override void Draw()
        {
            Console.Clear();

            int consoleWidth = Console.WindowWidth;
            int padding = (consoleWidth - MainMenuItem.Records.ToDescription().Length) / 2;

            Console.WriteLine(new string('=', consoleWidth));
            Console.WriteLine(new string(' ', padding) + MainMenuItem.Records.ToDescription() + new string(' ', padding));
            Console.WriteLine(new string('=', consoleWidth));
            Console.WriteLine("\n\n\n");


            List<Record> records = RecordsHandler.GetRecords();
            if (records.Count == 0)
            {
                Console.WriteLine(new string(' ', padding-3) + "Нет рекордов");
            }
            else
            {
                for (int i = 0; i < Math.Min(records.Count, RecordsHandler.MAX_STORED_RECORDS_COUNT); i++)
                {
                    Record record = records[i];
                    Console.WriteLine(new string(' ', padding-5) + $"{i + 1}. {record.Name} — {record.Score}\n");
                }
            }
        }
    }
}
