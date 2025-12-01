using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewConsole.Meta
{
    public class RecordsConsoleView : View.View
    {
        public const int WIDTH = 40;
        public const int HEIGHT = 7;
        public int X { get; set; }
        public int Y { get; set; }

        public RecordsConsoleView()
        {
            Init();
            Draw();
        }

        public void Init()
        {
            X = Console.BufferWidth / 2 - WIDTH / 2;
            Y = Console.BufferHeight / 2 - HEIGHT / 2;
        }

        public override void Draw()
        {
            Console.Clear();
            Console.CursorLeft = X;
            Console.CursorTop = Y;
            Console.Write("╔═════════════[ Настройки ]════════════╗");
            Console.CursorLeft = X;
            Console.CursorTop = Y + 1;
            Console.Write("║                                      ║");
            Console.CursorLeft = X;
            Console.CursorTop = Y + 2;
            Console.Write("║                                      ║");
            Console.CursorLeft = X;
            Console.CursorTop = Y + 3;
            Console.Write("║                                      ║");
            Console.CursorLeft = X;
            Console.CursorTop = Y + 4;
            Console.Write("║                                      ║");
            Console.CursorLeft = X;
            Console.CursorTop = Y + 5;
            Console.Write("║                                      ║");
            Console.CursorLeft = X;
            Console.CursorTop = Y + 6;
            Console.Write("╚══════════════════════════════════════╝");
        }
    }
}
