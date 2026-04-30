using ControllerConsole.Menu;
using Model.Game.FileHandler;
using Model.Game.GameObjects;
using Model.Menu.Records;

namespace GeometryDash
{
    /// <summary>
    /// Приложение
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входа в приложение
        /// </summary>
        static void Main()
        {
            try
            {
                new MenuControllerConsole().Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.ReadKey();
            }
        }
    }
}