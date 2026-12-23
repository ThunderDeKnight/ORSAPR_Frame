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
        //TODO: XML-comments
        private const double MinFrameWidth = 120.0;
        private const double MaxFrameWidth = 600.0;

        private const double MinFrameHeight = 120.0;
        private const double MaxFrameHeight = 800.0;

        private const double MinBorderWidth = 15.0;

        private const double MinFrameThickness = 10.0;
        private const double MaxFrameThickness = 40.0;

        private const double MinStandAngle = 10.0;
        private const double MaxStandAngle = 40.0;

        private double _frameWidth;
        private double _frameHeight;
        private double _borderWidth;
        private double _frameThickness;
        private double _standAngle;

        /// <summary>
        /// Инициализирует параметры рамки значениями по умолчанию.
        /// </summary>
        public Parameters()
        {
            _frameWidth = 150.0;
            _frameHeight = 200.0;
            _borderWidth = 15.0;
            _frameThickness = 30.0;
            _standAngle = 15.0;
        }

        //TODO: autoprops
        /// <summary>
        /// Возвращает или задает ширину рамки L1.
        /// </summary>
        public double FrameWidth
        {
            get
            {
                return _frameWidth;
            }

            set
            {
                _frameWidth = value;
            }
        }

        /// <summary>
        /// Возвращает или задает высоту рамки H1.
        /// </summary>
        public double FrameHeight
        {
            get
            {
                return _frameHeight;
            }

            set
            {
                _frameHeight = value;
            }
        }

        /// <summary>
        /// Возвращает или задает ширину окантовки W.
        /// </summary>
        public double BorderWidth
        {
            get
            {
                return _borderWidth;
            }

            set
            {
                _borderWidth = value;
            }
        }

        /// <summary>
        /// Возвращает максимально допустимую ширину окантовки
        /// с учетом ширины и высоты рамки.
        /// </summary>
        public double MaxBorderWidth
        {
            get
            {
                double maxByWidth = (FrameWidth - 90.0) / 2.0;
                double maxByHeight = (FrameHeight - 90.0) / 2.0;

                return Math.Min(maxByWidth, maxByHeight);
            }
        }

        /// <summary>
        /// Возвращает или задает толщину рамки b.
        /// </summary>
        public double FrameThickness
        {
            get
            {
                return _frameThickness;
            }

            set
            {
                _frameThickness = value;
            }
        }

        /// <summary>
        /// Возвращает или задает угол наклона подставки a в градусах.
        /// </summary>
        public double StandAngle
        {
            get
            {
                return _standAngle;
            }

            set
            {
                _standAngle = value;
            }
        }

        /// <summary>
        /// Возвращает толщину задней стенки x.
        /// </summary>
        public double BackWallThickness
        {
            get
            {
                return 3.0;
            }
        }

        /// <summary>
        /// Возвращает высоту подставки c.
        /// </summary>
        public double StandHeight
        {
            get
            {
                return FrameHeight / 2.0;
            }
        }

        /// <summary>
        /// Возвращает ширину подставки k.
        /// </summary>
        public double StandWidth
        {
            get
            {
                return 30.0;
            }
        }

        /// <summary>
        /// Возвращает длину подставки m.
        /// </summary>
        public double StandLength
        {
            get
            {
                double angleInRadians = StandAngle * Math.PI / 180.0;

                return StandHeight * Math.Tan(angleInRadians);
            }
        }

        /// <summary>
        /// Проверяет диапазоны значений и геометрические ограничения
        /// взаимозависимых параметров рамки.
        /// </summary>
        /// <returns>Сообщения об ошибках или пустую строку,
        /// если параметры корректны.</returns>
        public string Validate()
        {
            List<string> errors = new List<string>();

            ValidateFrameWidth(errors);
            ValidateFrameHeight(errors);
            ValidateBorderWidth(errors);
            ValidateFrameThickness(errors);
            ValidateStandAngle(errors);

            return string.Join(Environment.NewLine, errors);
        }

        /// <summary>
        /// Проверяет, является ли значение конечным числом,
        /// не равным NaN или бесконечности.
        /// </summary>
        /// <param name="value">Проверяемое числовое значение.</param>
        /// <returns>True, если значение является конечным числом;
        /// иначе False.</returns>
        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        /// <summary>
        /// Проверяет, находятся ли ширина и высота рамки
        /// в установленных допустимых диапазонах.
        /// </summary>
        /// <returns>True, если оба размера корректны;
        /// иначе False.</returns>
        private bool AreFrameDimensionsValid()
        {
            bool isWidthValid =
                IsFinite(FrameWidth) &&
                FrameWidth >= MinFrameWidth &&
                FrameWidth <= MaxFrameWidth;

            bool isHeightValid =
                IsFinite(FrameHeight) &&
                FrameHeight >= MinFrameHeight &&
                FrameHeight <= MaxFrameHeight;

            return isWidthValid && isHeightValid;
        }

        /// <summary>
        /// Проверяет, находится ли ширина рамки L1
        /// в допустимом диапазоне от 120 до 600 мм.
        /// </summary>
        /// <param name="errors">Список сообщений об ошибках.</param>
        private void ValidateFrameWidth(List<string> errors)
        {
            if (!IsFinite(FrameWidth))
            {
                errors.Add("Ширина рамки L1 должна быть числом.");
            }
            else if (FrameWidth < MinFrameWidth || FrameWidth > MaxFrameWidth)
            {
                //TODO: use consts
                errors.Add(
                    "Ширина рамки L1 должна находиться в диапазоне от 120 до 600 мм.");
            }
        }

        /// <summary>
        /// Проверяет, находится ли высота рамки H1
        /// в допустимом диапазоне от 120 до 800 мм.
        /// </summary>
        /// <param name="errors">Список сообщений об ошибках.</param>
        private void ValidateFrameHeight(List<string> errors)
        {
            if (!IsFinite(FrameHeight))
            {
                errors.Add("Высота рамки H1 должна быть числом.");
            }
            else if (FrameHeight < MinFrameHeight || FrameHeight > MaxFrameHeight)
            {
                errors.Add(
                    "Высота рамки H1 должна находиться в диапазоне от 120 до 800 мм.");
            }
        }

        /// <summary>
        /// Проверяет ширину окантовки W с учетом минимального значения
        /// и ограничений, зависящих от габаритов рамки.
        /// </summary>
        /// <param name="errors">Список сообщений об ошибках.</param>
        private void ValidateBorderWidth(List<string> errors)
        {
            if (!IsFinite(BorderWidth))
            {
                errors.Add("Ширина окантовки W должна быть числом.");
                return;
            }

            if (BorderWidth < MinBorderWidth)
            {
                errors.Add("Ширина окантовки W не может быть меньше 15 мм.");
                return;
            }

            if (!AreFrameDimensionsValid())
            {
                return;
            }

            if (BorderWidth > MaxBorderWidth)
            {
                errors.Add(
                    "Ширина окантовки W превышает максимально допустимое значение.");
            }
        }

        /// <summary>
        /// Проверяет, находится ли толщина рамки b
        /// в допустимом диапазоне от 10 до 40 мм.
        /// </summary>
        /// <param name="errors">Список сообщений об ошибках.</param>
        private void ValidateFrameThickness(List<string> errors)
        {
            if (!IsFinite(FrameThickness))
            {
                errors.Add("Толщина рамки b должна быть числом.");
            }
            else if (FrameThickness < MinFrameThickness ||
                     FrameThickness > MaxFrameThickness)
            {
                errors.Add(
                    "Толщина рамки b должна находиться в диапазоне от 10 до 40 мм.");
            }
        }

        /// <summary>
        /// Проверяет, находится ли угол наклона подставки a
        /// в допустимом диапазоне от 10 до 40 градусов.
        /// </summary>
        /// <param name="errors">Список сообщений об ошибках.</param>
        private void ValidateStandAngle(List<string> errors)
        {
            if (!IsFinite(StandAngle))
            {
                errors.Add("Угол наклона подставки a должен быть числом.");
            }
            else if (StandAngle < MinStandAngle || StandAngle > MaxStandAngle)
            {
                errors.Add(
                    "Угол наклона подставки a должен находиться в диапазоне от 10 до 40 градусов.");
            }
        }
    }
}
