using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Содержит геометрические параметры объекта.
    /// </summary>
    public class Parameters
    {
        /// <summary>
        /// Ширина рамки.
        /// </summary>
        public double FrameWidth { get; set; } = 150.0;

        /// <summary>
        /// Высота рамки.
        /// </summary>
        public double FrameHeight { get; set; } = 200.0;

        /// <summary>
        /// Ширина окантовки.
        /// </summary>
        public double BorderWidth { get; set; } = 15.0;

        /// <summary>
        /// Максимально допустимая ширина окантовки.
        /// </summary>
        public double MaxBorderWidth
        {
            get
            {
                double maxByWidth = (FrameWidth - 90.0) / 2.0;
                double maxByHeight = (FrameHeight - 90.0) / 2.0;

                // Ширина окантовки W имеет границы от 15 мм до
                // минимального значения ((L1-90) / 2) и ((H1-90) / 2)
                return System.Math.Min(maxByWidth, maxByHeight);
            }
        }

        /// <summary>
        /// Толщина рамки.
        /// </summary>
        public double FrameThickness { get; set; } = 30.0;

        /// <summary>
        /// Угол наклона подставки.
        /// </summary>
        public double StandAngle { get; set; } = 15.0;

        /// <summary>
        /// Толщина задней стенки.
        /// </summary>
        public double BackWallThickness { get; } = 3.0;

        /// <summary>
        /// Высота подставки.
        /// </summary>
        public double StandHeight 
        {
            get 
            {
                return FrameHeight / 2.0;
            }
        }

        /// <summary>
        /// Ширина подставки.
        /// </summary>
        public double StandWidth { get; } = 30.0;

        /// <summary>
        /// Длина подставки.
        /// </summary>
        public double StandLength
        {
            get 
            {
                double angleInRadians = StandAngle * System.Math.PI / 180.0;

                return StandHeight * System.Math.Tan(angleInRadians);
            }
        }
    }
}
