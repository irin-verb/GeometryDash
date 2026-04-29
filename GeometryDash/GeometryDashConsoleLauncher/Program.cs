using ControllerConsole.Menu;
using Model.Game.FileHandler;
using Model.Game.GameObjects;

namespace GeometryDash
{
    class Program
    {

    static void Main(string[] args)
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