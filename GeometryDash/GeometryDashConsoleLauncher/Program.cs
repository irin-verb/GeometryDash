namespace GeometryDash
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Geometry Dash";
            new ControllerConsole.Meta.MainMenuConsoleController().ProcessMessages();
            //Console.ReadKey();
        }
    }
}