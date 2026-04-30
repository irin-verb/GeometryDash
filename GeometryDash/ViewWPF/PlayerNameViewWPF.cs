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
using System.Windows.Threading;
using View;

namespace ViewWPF.Menu
{
    /// <summary>
    /// Представление ввода имени игрока в WPF
    /// </summary>
    public class PlayerNameViewWPF : PlayerNameView
    {     
        /// <summary>
        /// Окно программы
        /// </summary>
        private readonly Window _window;

        /// <summary>
        /// Поле для ввода имени игрока
        /// </summary>
        private TextBox _playerNameTextBox = null!;

        /// <summary>
        /// Холст для визуализации модели
        /// </summary>
        private readonly Canvas _canvas = new();

        /// <summary>
        /// Запуск игры
        /// </summary>
        public event Action<string>? GameStarted = null;

        /// <summary>
        /// Переход на предыдущий экран
        /// </summary>
        public event Action? GoBackSelected = null;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parWindow">Окно программы</param>
        /// <param name="parPlayerName">Имя игрока</param>
        public PlayerNameViewWPF(Window parWindow, string parPlayerName)
        {          
            _window = parWindow;
            _playerNameTextBox = new()
            {
                MaxLength = 20,
                Width = 600,
                Height = 50,
                FontSize = 36,
                FontFamily = new FontFamily("Consolas"),
                Text = parPlayerName,
                TextAlignment = TextAlignment.Center
            };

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
            switch (parArgs.Key)
            {
                case Key.Enter:
                    if (_playerNameTextBox.Text.Length < 3)
                    {
                        MessageBox.Show("Имя игрока должно состоять хотя бы из 3 символов");
                    }
                    else
                    {
                        GameStarted?.Invoke(_playerNameTextBox.Text);
                    }                    
                    break;
                case Key.Escape:
                    GoBackSelected?.Invoke();
                    break;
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
                Text = "Имя игрока",
                FontSize = 44,
                FontWeight = FontWeights.Bold,
                FontFamily = new FontFamily("Consolas"),
                TextAlignment = TextAlignment.Center
            };
            Canvas.SetLeft(header, (_window.Width - 200) / 2);
            Canvas.SetTop(header, 10);
            _canvas.Children.Add(header);
            
            Canvas.SetLeft(_playerNameTextBox, (_window.Width - _playerNameTextBox.Width) / 2);
            Canvas.SetTop(_playerNameTextBox, (_window.Height - _playerNameTextBox.Height) / 2);
            _canvas.Children.Add(_playerNameTextBox);           

            _window.Content = _canvas;

            Application.Current.Dispatcher.InvokeAsync(_playerNameTextBox.Focus, DispatcherPriority.ApplicationIdle);
        }
    }
}
