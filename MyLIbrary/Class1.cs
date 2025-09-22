using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLIbrary
{
    public class Number
    {
        public bool VinNumber(string vin)
        {
            if (vin.Length == 17)
                return true;
            else return false;
        }
    }
    public class Builder
    {
        /// <summary>
        /// Рассчитывает количество рулонов обоев для оклейки комнаты
        /// </summary>
        /// <param name="roomWidth">Ширина комнаты (м)</param>
        /// <param name="roomLength">Длина комнаты (м)</param>
        /// <param name="roomHeight">Высота комнаты (м)</param>
        /// <param name="windowWidth">Ширина окна (м)</param>
        /// <param name="windowHeight">Высота окна (м)</param>
        /// <param name="doorWidth">Ширина дверного проёма (м)</param>
        /// <param name="doorHeight">Высота дверного проёма (м)</param>
        /// <param name="rollWidth">Ширина рулона обоев (0,5 или 1 м)</param>
        /// <returns>Количество рулонов обоев</returns>
        public int PasteWallpaper(double roomWidth, double roomLength, double roomHeight,
                                double windowWidth, double windowHeight,
                                double doorWidth, double doorHeight,
                                double rollWidth)
        {
            // Площадь стен комнаты
            double wallsArea = 2 * (roomWidth + roomLength) * roomHeight;

            // Площадь вычитаемых проемов (окно и дверь)
            double openingsArea = (windowWidth * windowHeight) + (doorWidth * doorHeight);

            // Полезная площадь для оклейки
            double usefulArea = wallsArea - openingsArea;

            // Длина обоев в одном рулоне
            double rollLength = 10.5;

            // Площадь одного рулона
            double rollArea = rollWidth * rollLength;

            // Количество рулонов с запасом 10%
            double rollsNeeded = usefulArea / rollArea * 1.1;

            return (int)Math.Ceiling(rollsNeeded);
        }

        /// <summary>
        /// Рассчитывает количество метров линолеума для покрытия пола
        /// </summary>
        /// <param name="roomWidth">Ширина комнаты (м)</param>
        /// <param name="roomLength">Длина комнаты (м)</param>
        /// <param name="linoleumWidth">Ширина линолеума (2; 2,5; 3; 3,5 м)</param>
        /// <returns>Количество метров линолеума</returns>
        public double LayLinoleum(double roomWidth, double roomLength, double linoleumWidth)
        {
            // Расчет количества полос линолеума
            double stripsNeeded = Math.Ceiling(roomWidth / linoleumWidth);

            // Общая длина линолеума с запасом 5%
            double totalLength = stripsNeeded * roomLength * 1.05;

            return Math.Round(totalLength, 2);
        }

        /// <summary>
        /// Рассчитывает количество банок краски для покраски потолка
        /// </summary>
        /// <param name="roomWidth">Ширина комнаты (м)</param>
        /// <param name="roomLength">Длина комнаты (м)</param>
        /// <param name="paintConsumption">Расход краски на 1 м² (л)</param>
        /// <param name="canVolume">Объем банки (л)</param>
        /// <returns>Количество банок краски</returns>
        public int CeilingPainting(double roomWidth, double roomLength,
                                  double paintConsumption, double canVolume)
        {
            // Площадь потолка
            double ceilingArea = roomWidth * roomLength;

            // Общий расход краски с запасом 15%
            double totalPaintNeeded = ceilingArea * paintConsumption * 1.15;

            // Количество банок
            double cansNeeded = totalPaintNeeded / canVolume;

            return (int)Math.Ceiling(cansNeeded);
        }
    }
}
