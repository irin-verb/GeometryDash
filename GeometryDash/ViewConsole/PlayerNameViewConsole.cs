using Model.Menu;
using Model;
using View;

namespace ViewConsole.Menu
{
    /// <summary>
    /// Представление ввода имени игрока в консоли
    /// </summary>
    public class PlayerNameViewConsole : PlayerNameView
    {
        /// <summary>
        /// Имя игрока
        /// </summary>
        public string PlayerName { get; set; } = string.Empty;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parPlayerName">Имя игрока</param>
        public PlayerNameViewConsole(string parPlayerName)
        {
            PlayerName = parPlayerName;
        }

        /// <summary>
        /// Рисование
        /// </summary>
        public override void Draw()
        {
            Console.Clear();

            string playerNameText = "Имя игрока";
            int consoleWidth = Console.WindowWidth;
            int padding = (consoleWidth - playerNameText.Length) / 2;

            Console.WriteLine(new string('=', consoleWidth));
            Console.WriteLine(new string(' ', padding) + playerNameText + new string(' ', padding));
            Console.WriteLine(new string('=', consoleWidth));
            Console.WriteLine("\n\n\n");

            string playerNameTextBox = $"[{PlayerName}]";
            padding = (consoleWidth - playerNameTextBox.Length) / 2;
            Console.WriteLine(new string(' ', padding) + playerNameTextBox + new string(' ', padding));

            if (PlayerName.Length < 3)
            {
                string errorText = "Имя игрока должно состоять хотя бы из 3 символов";
                padding = (consoleWidth - errorText.Length) / 2;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(new string(' ', padding) + errorText + new string(' ', padding));
                Console.ResetColor();
            }
        }
    }
}
