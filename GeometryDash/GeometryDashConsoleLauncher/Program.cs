using ControllerConsole.Menu;
using Model.Game.FileHandler;
using Model.Game.GameObjects;

namespace GeometryDash
{
    class Program
    {

    static void Main(string[] args)
        {
            //Console.Title = "Geometry Dash";
            //new ControllerConsole.Meta.MainMenuConsoleController().ProcessMessages();
            //Console.ReadKey();

            new MenuControllerConsole().Start();


            //try
            //{
            //    var map = GameMapLoader.Load();
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.ToString());
            //}
            //finally
            //{
            //    Console.ReadKey();
            //}


            //Platform platform = new Platform(0, 0, 10, 5);

            //foreach (var point in platform.Сorners)
            //{
            //    Console.WriteLine(point.X.ToString() + " " + point.Y.ToString());
            //}

            //Spike spike = new Spike(0, 0, 1.7320508076, Spike.Directions.Right);

            //foreach (var point in spike.Сorners)
            //{
            //    Console.WriteLine(point.X.ToString() + " " + point.Y.ToString());
            //}

        }
    }
}