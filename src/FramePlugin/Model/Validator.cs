using System;
using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Выполняет проверку геометрических параметров объекта.
    /// Проверяет допустимые диапазоны значений и соблюдение условий
    /// взаимозависимости параметров.
    /// </summary>
    public class Validator
    {
        private const double MinFrameWidth = 120.0;
        private const double MaxFrameWidth = 600.0;

        private const double MinFrameHeight = 120.0;
        private const double MaxFrameHeight = 800.0;

        private const double MinBorderWidth = 15.0;

        private const double MinFrameThickness = 10.0;
        private const double MaxFrameThickness = 40.0;

        private const double MinStandAngle = 10.0;
        private const double MaxStandAngle = 40.0;

        /// <summary>
        /// Проверяет все геометрические параметры объекта.
        /// </summary>
        /// <param name="parameters">Проверяемые параметры рамки.</param>
        /// <returns>Список ошибок в виде одной строки.</returns>
        public string Validate(Parameters parameters)
        {
            if (parameters == null)
            {
                return "Параметры рамки не заданы.";
            }

            List<string> errors = new List<string>();

            ValidateFrameWidth(parameters, errors);
            ValidateFrameHeight(parameters, errors);
            ValidateBorderWidth(parameters, errors);
            ValidateFrameThickness(parameters, errors);
            ValidateStandAngle(parameters, errors);

            return string.Join(Environment.NewLine, errors);
        }

        /// <summary>
        /// Проверяет, является ли переданное числовое значение
        /// конечным числом, не равным NaN или бесконечности.
        /// </summary>
        /// <param name="value">Проверяемое числовое значение.</param>
        /// <returns>True, если значение является конечным числом,
        /// иначе False.</returns>
        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        /// <summary>
        /// Проверяет, находятся ли ширина и высота рамки
        /// в установленных допустимых диапазонах.
        /// </summary>
        /// <param name="parameters">Проверяемые параметры рамки.</param>
        /// <returns>True, если оба размера корректны,
        /// иначе False.</returns>
        private static bool AreFrameDimensionsValid(Parameters parameters)
        {
            bool isWidthValid =
                IsFinite(parameters.FrameWidth) &&
                parameters.FrameWidth >= MinFrameWidth &&
                parameters.FrameWidth <= MaxFrameWidth;

            bool isHeightValid =
                IsFinite(parameters.FrameHeight) &&
                parameters.FrameHeight >= MinFrameHeight &&
                parameters.FrameHeight <= MaxFrameHeight;

            return isWidthValid && isHeightValid;
        }

        /// <summary>
        /// Проверяет, находится ли ширина рамки L1
        /// в допустимом диапазоне от 120 до 600 мм.
        /// </summary>
        /// <param name="parameters">Проверяемые параметры рамки.</param>
        /// <param name="errors">Список, в который добавляются сообщения об ошибках.</param>
        private static void ValidateFrameWidth(
            Parameters parameters,
            List<string> errors)
        {
            double value = parameters.FrameWidth;

            if (!IsFinite(value))
            {
                errors.Add("Ширина рамки L1 должна быть числом.");
            }
            else if (value < MinFrameWidth || value > MaxFrameWidth)
            {
                errors.Add(
                    "Ширина рамки L1 должна находиться в диапазоне от 120 до 600 мм.");
            }
        }

        /// <summary>
        /// Проверяет, находится ли высота рамки H1
        /// в допустимом диапазоне от 120 до 800 мм.
        /// </summary>
        /// <param name="parameters">Проверяемые параметры рамки.</param>
        /// <param name="errors">Список, в который добавляются сообщения об ошибках.</param>
        private static void ValidateFrameHeight(
            Parameters parameters,
            List<string> errors)
        {
            double value = parameters.FrameHeight;

            if (!IsFinite(value))
            {
                errors.Add("Высота рамки H1 должна быть числом.");
            }
            else if (value < MinFrameHeight || value > MaxFrameHeight)
            {
                errors.Add(
                    "Высота рамки H1 должна находиться в диапазоне от 120 до 800 мм.");
            }
        }

        /// <summary>
        /// Проверяет ширину окантовки W с учетом минимального значения
        /// и ограничений, зависящих от габаритов рамки.
        /// </summary>
        /// <param name="parameters">Проверяемые параметры рамки.</param>
        /// <param name="errors">Список, в который добавляются сообщения об ошибках.</param>
        private static void ValidateBorderWidth(
            Parameters parameters,
            List<string> errors)
        {
            double value = parameters.BorderWidth;

            if (!IsFinite(value))
            {
                errors.Add("Ширина окантовки W должна быть числом.");
                return;
            }

            if (value < MinBorderWidth)
            {
                errors.Add("Ширина окантовки W не может быть меньше 15 мм.");
                return;
            }

            if (!AreFrameDimensionsValid(parameters))
            {
                return;
            }

            if (value > parameters.MaxBorderWidth)
            {
                errors.Add(
                    "Ширина окантовки W превышает максимально допустимое значение.");
            }
        }

        /// <summary>
        /// Проверяет, находится ли толщина рамки b
        /// в допустимом диапазоне от 10 до 40 мм.
        /// </summary>
        /// <param name="parameters">Проверяемые параметры рамки.</param>
        /// <param name="errors">Список, в который добавляются сообщения об ошибках.</param>
        private static void ValidateFrameThickness(
            Parameters parameters,
            List<string> errors)
        {
            double value = parameters.FrameThickness;

            if (!IsFinite(value))
            {
                errors.Add("Толщина рамки b должна быть числом.");
            }
            else if (value < MinFrameThickness || value > MaxFrameThickness)
            {
                errors.Add(
                    "Толщина рамки b должна находиться в диапазоне от 10 до 40 мм.");
            }
        }

        /// <summary>
        /// Проверяет, находится ли угол наклона подставки a
        /// в допустимом диапазоне от 10 до 40 градусов.
        /// </summary>
        /// <param name="parameters">Проверяемые параметры рамки.</param>
        /// <param name="errors">Список, в который добавляются сообщения об ошибках.</param>
        private static void ValidateStandAngle(
            Parameters parameters,
            List<string> errors)
        {
            double value = parameters.StandAngle;

            if (!IsFinite(value))
            {
                errors.Add("Угол наклона подставки a должен быть числом.");
            }
            else if (value < MinStandAngle || value > MaxStandAngle)
            {
                errors.Add(
                    "Угол наклона подставки a должен находиться в диапазоне " +
                    "от 10 до 40 градусов.");
            }
        }
    }
}
