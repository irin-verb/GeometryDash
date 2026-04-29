using Model.Menu.Records;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;
using Model.Menu;
using Model;
using View;

namespace ViewWPF.Menu
{
    /// <summary>
    /// Представление рекордов в WPF
    /// </summary>
    public class RecordsViewWPF : RecordsView
    {     
        /// <summary>
        /// Холст для визуализации модели
        /// </summary>
        private readonly Canvas _canvas = new();

        /// <summary>
        /// Окно программы
        /// </summary>
        private readonly Window _window;

        /// <summary>
        /// Переход на предыдущий экран
        /// </summary>
        public event Action? GoBackSelected = null;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parWindow">Окно программы</param>
        public RecordsViewWPF(Window parWindow)
        {
            _window = parWindow;
            _canvas.Focusable = true;
            _canvas.KeyDown += OnKeyDown;
        }

        /// <summary>
        /// Обработчик нажатий на клавишу
        /// </summary>
        /// <param name="parSender">Отправитель события</param>
        /// <param name="parArgs">Аргументы события</param>
        private void OnKeyDown(object parSender, KeyEventArgs parArgs)
        {
            if (parArgs.Key == Key.Escape)
            {
                GoBackSelected?.Invoke();
            }
        }

        /// <summary>
        /// Рисование
        /// </summary>
        public override void Draw()
        {
            _canvas.Focus();
            _canvas.Children.Clear();           

            TextBlock header = new()
            {
                Text = MainMenuItem.Records.ToDescription(),
                FontSize = 44,
                FontWeight = FontWeights.Bold,
                FontFamily = new FontFamily("Consolas"),
                TextAlignment = TextAlignment.Center
            };
            Canvas.SetLeft(header, (_window.Width - 200) / 2);
            Canvas.SetTop(header, 10);
            _canvas.Children.Add(header);


            List<Record> records = RecordsHandler.GetRecords();
            for (int i = 0; i < Math.Min(records.Count, RecordsHandler.MAX_STORED_RECORDS_COUNT); i++)
            {
                Record record = records[i];
                TextBlock recordBlock = new()
                {
                    Text = $"{i + 1}. {record.Name} — {record.Score}",
                    FontSize = 36,
                    FontFamily = new FontFamily("Consolas"),
                    Foreground = Brushes.Black
                };
                Canvas.SetLeft(recordBlock, (_window.Width - 300) / 2);
                Canvas.SetTop(recordBlock, 100 + i * 50);
                _canvas.Children.Add(recordBlock);
            }

            _window.Content = _canvas;
        }
    }
}
