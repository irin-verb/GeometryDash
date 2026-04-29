using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Model.Menu.Records
{
    /// <summary>
    /// Обработчик рекордов
    /// </summary>
    public static class RecordsHandler
    {
        /// <summary>
        /// Компаратор для расположения рекордов по убыванию при сортировке
        /// </summary>
        private class DescendingRecordComparer : IComparer<Record>
        {
            /// <summary>
            /// Сравнение набранных очков двух рекордов
            /// </summary>
            /// <param name="parRecord1">Рекорд 1</param>
            /// <param name="parRecord2">Рекорд 2</param>
            /// <returns>
            /// Положительное значение, если очки 2-го рекорда больше 1-го; 
            /// отрицательное значение, если очки 1-го рекорда больше 2-го;
            /// ноль, если очки обоих рекордов равны.
            /// </returns>
            public int Compare(Record parRecord1, Record parRecord2)
            {
               return Math.Sign(parRecord2.Score - parRecord1.Score);
            }               
        }

        /// <summary>
        /// Название файла с рекордами
        /// </summary>
        public const string RECORDS_FILE_NAME = "Files/records.json";

        /// <summary>
        /// Максимальное количество хранимых рекордов
        /// </summary>
        public const int MAX_STORED_RECORDS_COUNT = 10;

        /// <summary>
        /// Компаратор рекордов для сортировки
        /// </summary>
        private static readonly IComparer<Record> _recordComparer = new DescendingRecordComparer();

        /// <summary>
        /// Получение рекордов из файла
        /// </summary>
        /// <returns>Сохраненные рекорды</returns>
        public static List<Record> GetRecords()
        {
            List<Record> records = new();
            try
            {
                using StreamReader inputFileStream = new(RECORDS_FILE_NAME);
                string jsonString = inputFileStream.ReadToEnd();
                Record[] recordsArray = JsonSerializer.Deserialize<Record[]>(jsonString) ?? Array.Empty<Record>();
                records.AddRange(recordsArray);
            }
            catch (Exception ex)
            {
                if (!(ex is FileNotFoundException || ex is JsonException))
                    throw;
            }
            records.Sort(_recordComparer);
            return records;
        }

        /// <summary>
        /// Получение лучшего количества набранных очков игрока из файла
        /// </summary>
        /// <param name="parPlayerName">Имя игрока</param>
        /// <returns>
        /// Количество набранных очков игрока, если есть рекорд с его именем;
        /// 0, если нет рекорда с именем игрока.
        /// </returns>
        public static double GetHighScore(string parPlayerName)
        {
            List<Record> records = new();
            try
            {
                using StreamReader inputFileStream = new(RECORDS_FILE_NAME);
                string jsonString = inputFileStream.ReadToEnd();
                Record[] recordsArray = JsonSerializer.Deserialize<Record[]>(jsonString) ?? Array.Empty<Record>();
                records.AddRange(recordsArray);
            }
            catch (Exception ex)
            {
                if (!(ex is FileNotFoundException || ex is JsonException))
                    throw;
            }
            records.Sort(_recordComparer);

            Record? playerRecord = records.FirstOrDefault(record => record.Name == parPlayerName);
            return playerRecord?.Score ?? 0;
        }

        /// <summary>
        /// Сохранение рекорда
        /// </summary>
        /// <param name="parNewRecord">Сохраняемый рекорд</param>
        public static void SaveRecord(Record parNewRecord)
        {
            List<Record> records = GetRecords();

            Record? existingRecord = records.FirstOrDefault(record => record.Name == parNewRecord.Name);
            if (existingRecord != null)
            {
                existingRecord.Score = parNewRecord.Score;
            }
            else
            {
                records.Add(parNewRecord);
            }

            string jsonString = JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true });
            using StreamWriter outputFileStream = new(RECORDS_FILE_NAME, false);
            outputFileStream.Write(jsonString);
        }

    }
}
