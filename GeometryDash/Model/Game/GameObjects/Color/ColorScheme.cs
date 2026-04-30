using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects.Color
{
    /// <summary>
    /// Цветовая схема
    /// </summary>
    public class ColorScheme
    {
        /// <summary>
        /// Название схемы
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Цвет игрока и финиша
        /// </summary>
        public string PlayerAndFinishColor { get; }

        /// <summary>
        /// Цвет шипов и границ
        /// </summary>
        public string SpikeAndBorderColor { get; } 

        /// <summary>
        /// Цвет платформ
        /// </summary>
        public string PlatformColor {  get; } 

        /// <summary>
        /// Цвет порталов
        /// </summary>
        public string PortalColor { get; }

        /// <summary>
        /// Цвет фона
        /// </summary>
        public string BackgroundColor { get; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="parName">Название схемы</param>
        /// <param name="parPlayerAndFinishColor">Цвет игрока и финиша</param>
        /// <param name="parSpikeAndBorderColor">Цвет шипов и границ</param>
        /// <param name="parPlatformColor">Цвет платформ</param>
        /// <param name="parPortalColor">Цвет порталов</param>
        /// <param name="parBackgroundColor">Цвет фона</param>
        public ColorScheme(string parName, string parPlayerAndFinishColor, string parSpikeAndBorderColor, string parPlatformColor, string parPortalColor, string parBackgroundColor)
        {
            Name = parName;
            PlayerAndFinishColor = parPlayerAndFinishColor;
            SpikeAndBorderColor = parSpikeAndBorderColor;
            PlatformColor = parPlatformColor;
            PortalColor = parPortalColor;
            BackgroundColor = parBackgroundColor;
        }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        /// <param name="parShc">Цветовая схема</param>
        public ColorScheme(ColorScheme parShc)
        {
            Name = parShc.Name;
            PlayerAndFinishColor = parShc.PlayerAndFinishColor;
            SpikeAndBorderColor = parShc.SpikeAndBorderColor;
            PlatformColor = parShc.PlatformColor;
            PortalColor = parShc.PortalColor;
            BackgroundColor = parShc.BackgroundColor;
        }

        /// <summary>
        /// Получить цвет для объекта по схеме
        /// </summary>
        /// <param name="parObj">Игровой объект</param>
        /// <returns>Цвет</returns>
        public string GetColor(GameObject parObj) =>
            parObj switch
            {
                Player => PlayerAndFinishColor,
                Finish => PlayerAndFinishColor,
                Spike => SpikeAndBorderColor,
                Border => SpikeAndBorderColor,
                Platform => PlatformColor,
                Portal => PortalColor,
                _ => "#FFFFFF"
            };


        /// <summary>
        /// Копировать цветовую схему
        /// </summary>
        /// <returns>Копия цветовой схемы</returns>
        public ColorScheme Copy() => new ColorScheme(this);

    }

}
