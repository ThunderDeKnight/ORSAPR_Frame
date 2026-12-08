using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Model;


namespace FramePlugin
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            button_Build.Click -= button_Build_Click;
            button_Build.Click += button_Build_Click;

            textBox_L1.TextChanged += FrameDimensions_TextChanged;
            textBox_H1.TextChanged += FrameDimensions_TextChanged;

            label_Errors.AutoSize = false;
            label_Errors.TextAlign = ContentAlignment.TopLeft;

            UpdateBorderWidthRangeLabel();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки построения рамки.
        /// Получает параметры, проверяет их корректность
        /// и отображает результат условной сборки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void button_Build_Click(object sender, EventArgs e)
        {
            ClearFieldHighlights();
            label_Errors.Text = string.Empty;

            double frameWidth;
            double frameHeight;
            double borderWidth;
            double frameThickness;
            double standAngle;

            TryReadNumber(textBox_L1, out frameWidth);
            TryReadNumber(textBox_H1, out frameHeight);
            TryReadNumber(textBox_W, out borderWidth);
            TryReadNumber(textBox_b, out frameThickness);
            TryReadNumber(textBox_a, out standAngle);

            Parameters parameters = new Parameters
            {
                FrameWidth = frameWidth,
                FrameHeight = frameHeight,
                BorderWidth = borderWidth,
                FrameThickness = frameThickness,
                StandAngle = standAngle
            };

            Validator validator = new Validator();

            string validationErrors = validator.Validate(parameters);

            if (!string.IsNullOrEmpty(validationErrors))
            {
                HighlightValidationErrors(validationErrors);

                label_Errors.Text = validationErrors;
                label_Errors.ForeColor = Color.Red;

                return;
            }

            label_Errors.ForeColor = Color.DarkGreen;
            label_Errors.Text = "Параметры корректны. Удачная сборка!";
        }

        /// <summary>
        /// Пытается преобразовать текст из поля ввода в число типа double.
        /// При неудачном преобразовании устанавливает значение NaN.
        /// </summary>
        /// <param name="textBox">Поле с исходным текстом.</param>
        /// <param name="value">Полученное числовое значение.</param>
        /// <returns>True, если преобразование выполнено успешно.</returns>
        private bool TryReadNumber(TextBox textBox, out double value)
        {
            if (TryParseNumber(textBox.Text, out value))
            {
                return true;
            }

            textBox.BackColor = Color.MistyRose;
            value = double.NaN;

            return false;
        }

        /// <summary>
        /// Выполняет преобразование строки в число типа double.
        /// </summary>
        /// <param name="text">Преобразуемая строка.</param>
        /// <param name="value">Полученное числовое значение.</param>
        /// <returns>True, если строка содержит корректное число.</returns>
        private static bool TryParseNumber(string text, out double value)
        {
            return double.TryParse(
                text,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out value)
                ||
                double.TryParse(
                    text,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value);
        }

        /// <summary>
        /// Выводит список ошибок в области предупреждений.
        /// </summary>
        /// <param name="errors">Список сообщений об ошибках.</param>
        private void ShowErrors(List<string> errors)
        {
            label_Errors.Text = string.Join(
                Environment.NewLine,
                errors);

            label_Errors.ForeColor = Color.Red;
        }

        /// <summary>
        /// Подсвечивает поля, значения которых не прошли проверку.
        /// Определяет соответствующий параметр по тексту ошибки.
        /// </summary>
        /// <param name="validationErrors">Сообщения об ошибках валидации.</param>
        private void HighlightValidationErrors(string validationErrors)
        {
            string[] errors = validationErrors.Split(
                new[] { Environment.NewLine },
                StringSplitOptions.RemoveEmptyEntries);

            foreach (string error in errors)
            {
                if (error.IndexOf("L1", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    textBox_L1.BackColor = Color.MistyRose;
                }

                if (error.IndexOf("H1", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    textBox_H1.BackColor = Color.MistyRose;
                }

                if (error.IndexOf("W", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    textBox_W.BackColor = Color.MistyRose;
                }

                if (error.IndexOf("b", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    textBox_b.BackColor = Color.MistyRose;
                }

                if (error.IndexOf("a", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    textBox_a.BackColor = Color.MistyRose;
                }
            }
        }

        /// <summary>
        /// Возвращает исходный цвет всех полей ввода параметров.
        /// Используется перед выполнением новой проверки.
        /// </summary>
        private void ClearFieldHighlights()
        {
            textBox_L1.BackColor = SystemColors.Window;
            textBox_H1.BackColor = SystemColors.Window;
            textBox_W.BackColor = SystemColors.Window;
            textBox_b.BackColor = SystemColors.Window;
            textBox_a.BackColor = SystemColors.Window;
        }

        /// <summary>
        /// Обрабатывает изменение размеров рамки.
        /// Обновляет отображаемую максимальную ширину окантовки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void FrameDimensions_TextChanged(object sender, EventArgs e)
        {
            UpdateBorderWidthRangeLabel();
        }

        /// <summary>
        /// Пересчитывает и отображает допустимую верхнюю границу
        /// ширины окантовки на основании размеров рамки.
        /// </summary>
        private void UpdateBorderWidthRangeLabel()
        {
            double frameWidth;
            double frameHeight;

            if (!TryParseNumber(textBox_L1.Text, out frameWidth) ||
                !TryParseNumber(textBox_H1.Text, out frameHeight))
            {
                label8.Text = "от 15 мм";
                return;
            }

            Parameters parameters = new Parameters
            {
                FrameWidth = frameWidth,
                FrameHeight = frameHeight
            };

            double maxBorderWidth = parameters.MaxBorderWidth;

            if (double.IsNaN(maxBorderWidth) ||
                double.IsInfinity(maxBorderWidth) ||
                maxBorderWidth < 15.0)
            {
                label8.Text = "Недопустимо";
                return;
            }

            label8.Text = "15 - " +
                maxBorderWidth.ToString(
                    "0.##",
                    CultureInfo.CurrentCulture) +
                " мм";
        }
    }
}
