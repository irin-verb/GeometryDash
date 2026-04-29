using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controller
{
    /// <summary>
    /// Базовый контроллер
    /// </summary>
    public abstract class Controller
    {
        /// <summary>
        /// Необходимость перейти на предыдущий экран
        /// </summary>
        public event Action? NeedGoBack = null;

        /// <summary>
        /// Запуск раздела программы
        /// </summary>
        public abstract void Start();

        /// <summary>
        /// Перейти на предыдущий экран
        /// </summary>
        protected void GoBack()
        {
            NeedGoBack?.Invoke();
        }
    }
}
