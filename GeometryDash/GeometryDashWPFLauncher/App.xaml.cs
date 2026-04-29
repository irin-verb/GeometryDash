using ControllerWPF.Menu;
using System.Configuration;
using System.Data;
using System.Windows;

namespace GeometryDashWPFLauncher
{
    /// <summary>
    /// Приложение
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Действие при запуске приложения
        /// </summary>
        /// <param name="e">Аргументы события</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                new MenuControllerWPF().Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.ReadKey();
            }
        }
    }

}
