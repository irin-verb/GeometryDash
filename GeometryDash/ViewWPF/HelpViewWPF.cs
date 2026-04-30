using Model;
using Model.Menu;
using Model.Menu.Help;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using View;

namespace ViewWPF.Menu
{
    /// <summary>
    /// Представление справки в WPF
    /// </summary>
    public class HelpViewWPF : HelpView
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
        public HelpViewWPF(Window parWindow)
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
                Text = MainMenuItem.Help.ToDescription(),
                FontSize = 44,
                FontWeight = FontWeights.Bold,
                FontFamily = new FontFamily("Consolas"),
                TextAlignment = TextAlignment.Center
            };
            Canvas.SetLeft(header, (_window.Width - 200) / 2);
            Canvas.SetTop(header, 10);
            _canvas.Children.Add(header);

            TextBlock rulesNameBlock = new TextBlock
            {
                Text = _rulesName,
                FontSize = 32,
                FontWeight = FontWeights.Bold,
                FontFamily = new FontFamily("Consolas"),
                TextAlignment = TextAlignment.Center
            };
            Canvas.SetLeft(rulesNameBlock, 300);
            Canvas.SetTop(rulesNameBlock, 70);
            _canvas.Children.Add(rulesNameBlock);

            TextBlock controlsNameBlock = new TextBlock
            {
                Text = _controlsName,
                FontSize = 32,
                FontWeight = FontWeights.Bold,
                FontFamily = new FontFamily("Consolas"),
                TextAlignment = TextAlignment.Right
            };
            Canvas.SetLeft(controlsNameBlock, _window.Width - 400);
            Canvas.SetTop(controlsNameBlock, 70);
            _canvas.Children.Add(controlsNameBlock);

            TextBlock rulesTextBlock = new TextBlock
            {
                Text = _rulesText,
                FontSize = 24,
                FontFamily = new FontFamily("Consolas"),
                TextAlignment = TextAlignment.Justify,
                TextWrapping = TextWrapping.Wrap,
                Width = 620
            };
            Canvas.SetLeft(rulesTextBlock, 50);
            Canvas.SetTop(rulesTextBlock, 110);
            _canvas.Children.Add(rulesTextBlock);

            TextBlock controlsTextBlock = new TextBlock
            {
                Text = _controlsText,
                FontSize = 24,
                FontFamily = new FontFamily("Consolas"),
                TextAlignment = TextAlignment.Left,
                TextWrapping = TextWrapping.Wrap,
                Width = 500
            };
            Canvas.SetLeft(controlsTextBlock, _window.Width - 500);
            Canvas.SetTop(controlsTextBlock, 110);
            _canvas.Children.Add(controlsTextBlock);

            _window.Content = _canvas;
        }
    }
}
