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
        /// Минимальная допустимая ширина рамки в миллиметрах.
        /// </summary>
        private const double MinFrameWidth = 120.0;

        /// <summary>
        /// Максимальная допустимая ширина рамки в миллиметрах.
        /// </summary>
        private const double MaxFrameWidth = 600.0;

        /// <summary>
        /// Минимальная допустимая высота рамки в миллиметрах.
        /// </summary>
        private const double MinFrameHeight = 120.0;

        /// <summary>
        /// Максимальная допустимая высота рамки в миллиметрах.
        /// </summary>
        private const double MaxFrameHeight = 800.0;

        /// <summary>
        /// Минимальная допустимая ширина окантовки в миллиметрах.
        /// </summary>
        private const double MinBorderWidth = 15.0;

        /// <summary>
        /// Минимальная допустимая толщина рамки в миллиметрах.
        /// </summary>
        private const double MinFrameThickness = 10.0;

        /// <summary>
        /// Максимальная допустимая толщина рамки в миллиметрах.
        /// </summary>
        private const double MaxFrameThickness = 40.0;

        /// <summary>
        /// Минимальный допустимый угол наклона подставки в градусах.
        /// </summary>
        private const double MinStandAngle = 10.0;

        /// <summary>
        /// Максимальный допустимый угол наклона подставки в градусах.
        /// </summary>
        private const double MaxStandAngle = 40.0;

        /// <summary>
        /// Минимальный размер внутреннего проема рамки в миллиметрах.
        /// </summary>
        private const double MinInnerOpening = 90.0;

        /// <summary>
        /// Толщина задней стенки рамки в миллиметрах.
        /// </summary>
        private const double BackWallThicknessValue = 3.0;

        /// <summary>
        /// Ширина подставки в миллиметрах.
        /// </summary>
        private const double StandWidthValue = 30.0;

        /// <summary>
        /// Коэффициент определения высоты подставки 
        /// относительно высоты рамки.
        /// </summary>
        private const double StandHeightCoefficient = 0.5;

        /// <summary>
        /// Значение коэффициента перевода градусов в радианы.
        /// </summary>
        private const double DegreesToRadiansCoefficient = Math.PI / 180.0;

        //TODO: RSDN +
        /// <summary>
        /// Определяет параметр рамки, для которого обнаружена ошибка.
        /// </summary>
        public enum ParameterField
        {
            //TODO: XML-comments +
            /// <summary>
            /// Ширина рамки L1.
            /// </summary>
            FrameWidth,

            /// <summary>
            /// Высота рамки H1.
            /// </summary>
            FrameHeight,

            /// <summary>
            /// Ширина окантовки W.
            /// </summary>
            BorderWidth,

            /// <summary>
            /// Толщина рамки b.
            /// </summary>
            FrameThickness,

            /// <summary>
            /// Угол наклона подставки a.
            /// </summary>
            StandAngle
        }

        /// <summary>
        /// Инициализирует параметры рамки значениями по умолчанию.
        /// </summary>
        public Parameters()
        {
            FrameWidth = 150.0;
            FrameHeight = 200.0;
            BorderWidth = 15.0;
            FrameThickness = 30.0;
            StandAngle = 15.0;
            HasStand = true;
        }

        /// <summary>
        /// Возвращает или задает ширину рамки L1 в миллиметрах.
        /// </summary>
        public double FrameWidth { get; set; }

        /// <summary>
        /// Возвращает или задает высоту рамки H1 в миллиметрах.
        /// </summary>
        public double FrameHeight { get; set; }

        /// <summary>
        /// Возвращает или задает ширину окантовки W в миллиметрах.
        /// </summary>
        public double BorderWidth { get; set; }

        /// <summary>
        /// Возвращает или задает толщину рамки b в миллиметрах.
        /// </summary>
        public double FrameThickness { get; set; }

        /// <summary>
        /// Возвращает или задает угол наклона подставки a в градусах.
        /// </summary>
        public double StandAngle { get; set; }

        /// <summary>
        /// Определяет необходимость построения опорной подставки.
        /// </summary>
        public bool HasStand { get; set; }

        /// <summary>
        /// Возвращает максимально допустимую ширину окантовки
        /// с учетом ширины и высоты рамки.
        /// </summary>
        public double MaxBorderWidth
        {
            get
            {
                double maxByWidth =
                    (FrameWidth - MinInnerOpening) / 2.0;

                double maxByHeight =
                    (FrameHeight - MinInnerOpening) / 2.0;

                return Math.Min(maxByWidth, maxByHeight);
            }
        }


        /// <summary>
        /// Возвращает толщину задней стенки рамки в миллиметрах.
        /// </summary>
        public double BackWallThickness
        {
            get
            {
                return BackWallThicknessValue;
            }
        }

        /// <summary>
        /// Возвращает высоту подставки в миллиметрах.
        /// </summary>
        public double StandHeight
        {
            get
            {
                return FrameHeight * StandHeightCoefficient;
            }
        }

        /// <summary>
        /// Возвращает ширину подставки в миллиметрах.
        /// </summary>
        public double StandWidth
        {
            get
            {
                return StandWidthValue;
            }
        }

        /// <summary>
        /// Возвращает длину подставки в миллиметрах.
        /// Вычисляется на основе высоты подставки и угла ее наклона.
        /// </summary>
        public double StandLength
        {
            get
            {
                double angleInRadians =
                    StandAngle * DegreesToRadiansCoefficient;

                return StandHeight * Math.Tan(angleInRadians);
            }
        }

        /// <summary>
        /// Проверяет параметры рамки и возвращает структурированные ошибки.
        /// Для каждой ошибки указывается соответствующий параметр.
        /// </summary>
        /// <returns>
        /// Словарь, содержащий идентификаторы параметров 
        /// и сообщения об ошибках.
        /// Если ошибок нет, возвращается пустой словарь.
        /// </returns>
        public IReadOnlyDictionary<ParameterField, string> ValidateDetailed()
        {
            Dictionary<ParameterField, string> errors =
                new Dictionary<ParameterField, string>();

            ValidateFrameWidth(errors);
            ValidateFrameHeight(errors);
            ValidateBorderWidth(errors);
            ValidateFrameThickness(errors);
            ValidateStandAngle(errors);

            return errors;
        }

        /// <summary>
        /// Проверяет параметры рамки и формирует общую строку ошибок.
        /// </summary>
        /// <returns>
        /// Сообщения об ошибках или пустая строка,
        /// если все параметры корректны.
        /// </returns>
        public string Validate()
        {
            IReadOnlyDictionary<ParameterField, string> errors =
                ValidateDetailed();

            return string.Join(Environment.NewLine, errors.Values);
        }

        /// <summary>
        /// Проверяет, является ли значение конечным числом,
        /// не равным NaN или бесконечности.
        /// </summary>
        /// <param name="value">Проверяемое числовое значение.</param>
        /// <returns>
        /// True, если значение является конечным числом;
        /// иначе False.
        /// </returns>
        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        /// <summary>
        /// Проверяет, находятся ли ширина и высота рамки
        /// в установленных допустимых диапазонах.
        /// </summary>
        /// <returns>
        /// True, если оба размера корректны;
        /// иначе False.
        /// </returns>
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
        /// Проверяет допустимость ширины рамки L1.
        /// </summary>
        /// <param name="errors">Словарь обнаруженных ошибок.</param>
        private void ValidateFrameWidth(
            Dictionary<ParameterField, string> errors)
        {
            if (!IsFinite(FrameWidth))
            {
                errors[ParameterField.FrameWidth] =
                    "Ширина рамки L1 должна быть числом.";
            }
            else if (FrameWidth < MinFrameWidth ||
                     FrameWidth > MaxFrameWidth)
            {
                errors[ParameterField.FrameWidth] =
                    $"Ширина рамки L1 должна находиться в диапазоне " +
                    $"от {MinFrameWidth} до {MaxFrameWidth} мм.";
            }
        }

        /// <summary>
        /// Проверяет допустимость высоты рамки H1.
        /// </summary>
        /// <param name="errors">Словарь обнаруженных ошибок.</param>
        private void ValidateFrameHeight(
            Dictionary<ParameterField, string> errors)
        {
            if (!IsFinite(FrameHeight))
            {
                errors[ParameterField.FrameHeight] =
                    "Высота рамки H1 должна быть числом.";
            }
            else if (FrameHeight < MinFrameHeight ||
                     FrameHeight > MaxFrameHeight)
            {
                errors[ParameterField.FrameHeight] =
                    $"Высота рамки H1 должна находиться в диапазоне " +
                    $"от {MinFrameHeight} до {MaxFrameHeight} мм.";
            }
        }

        /// <summary>
        /// Проверяет ширину окантовки W с учетом минимального значения
        /// и ограничений, зависящих от габаритов рамки.
        /// </summary>
        /// <param name="errors">Словарь обнаруженных ошибок.</param>
        private void ValidateBorderWidth(
            Dictionary<ParameterField, string> errors)
        {
            if (!IsFinite(BorderWidth))
            {
                errors[ParameterField.BorderWidth] =
                    "Ширина окантовки W должна быть числом.";

                return;
            }

            if (BorderWidth < MinBorderWidth)
            {
                errors[ParameterField.BorderWidth] =
                    $"Ширина окантовки W не может быть меньше " +
                    $"{MinBorderWidth} мм.";

                return;
            }

            if (!AreFrameDimensionsValid())
            {
                return;
            }

            if (BorderWidth > MaxBorderWidth)
            {
                errors[ParameterField.BorderWidth] =
                    $"Ширина окантовки W превышает максимально " +
                    $"допустимое значение ({MaxBorderWidth} мм).";
            }
        }

        /// <summary>
        /// Проверяет допустимость толщины рамки b.
        /// </summary>
        /// <param name="errors">Словарь обнаруженных ошибок.</param>
        private void ValidateFrameThickness(
            Dictionary<ParameterField, string> errors)
        {
            if (!IsFinite(FrameThickness))
            {
                errors[ParameterField.FrameThickness] =
                    "Толщина рамки b должна быть числом.";
            }
            else if (FrameThickness < MinFrameThickness ||
                     FrameThickness > MaxFrameThickness)
            {
                errors[ParameterField.FrameThickness] =
                    $"Толщина рамки b должна находиться в диапазоне " +
                    $"от {MinFrameThickness} до {MaxFrameThickness} мм.";
            }
        }

        /// <summary>
        /// Проверяет допустимость угла наклона подставки a.
        /// </summary>
        /// <param name="errors">Словарь обнаруженных ошибок.</param>
        private void ValidateStandAngle(
            Dictionary<ParameterField, string> errors)
        {
            if (!IsFinite(StandAngle))
            {
                errors[ParameterField.StandAngle] =
                    "Угол наклона подставки a должен быть числом.";
            }
            else if (StandAngle < MinStandAngle ||
                     StandAngle > MaxStandAngle)
            {
                errors[ParameterField.StandAngle] =
                    $"Угол наклона подставки a должен находиться " +
                    $"в диапазоне от {MinStandAngle} до " +
                    $"{MaxStandAngle} градусов.";
            }
        }
    }
}
