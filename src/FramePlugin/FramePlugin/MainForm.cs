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
        private readonly Parameters _parameters = new Parameters();

        public MainForm()
        {
            InitializeComponent();

            textBox_L1.Text = _parameters.FrameWidth.ToString(CultureInfo.CurrentCulture);
            textBox_H1.Text = _parameters.FrameHeight.ToString(CultureInfo.CurrentCulture);
            textBox_W.Text = _parameters.BorderWidth.ToString(CultureInfo.CurrentCulture);
            textBox_b.Text = _parameters.FrameThickness.ToString(CultureInfo.CurrentCulture);
            textBox_a.Text = _parameters.StandAngle.ToString(CultureInfo.CurrentCulture);

            button_Build.Click += button_Build_Click;

            textBox_L1.Leave += TextBox_Leave;
            textBox_H1.Leave += TextBox_Leave;
            textBox_W.Leave += TextBox_Leave;
            textBox_b.Leave += TextBox_Leave;
            textBox_a.Leave += TextBox_Leave;

            label_Errors.AutoSize = false;
            label_Errors.TextAlign = ContentAlignment.TopLeft;
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки построения рамки.
        /// При корректных параметрах отображает сообщение об успешной сборке.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void button_Build_Click(object sender, EventArgs e)
        {
            if (ValidateParameters())
            {
                label_Errors.ForeColor = Color.DarkGreen;
                label_Errors.Text = "Успешно! Запуск Autodesk Inventor... скоро";
            }
        }

        /// <summary>
        /// Обрабатывает потерю фокуса полем ввода.
        /// Запускает проверку введенных параметров.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void TextBox_Leave(object sender, EventArgs e)
        {
            ValidateParameters();
        }

        /// <summary>
        /// Проверяет формат и допустимость всех введенных параметров.
        /// Выводит сообщения об ошибках и подсвечивает соответствующие поля.
        /// </summary>
        /// <returns>True, если все параметры корректны, иначе False.</returns>
        private bool ValidateParameters()
        {
            ClearFieldHighlights();

            _parameters.FrameWidth = ReadNumber(textBox_L1);
            _parameters.FrameHeight = ReadNumber(textBox_H1);
            _parameters.BorderWidth = ReadNumber(textBox_W);
            _parameters.FrameThickness = ReadNumber(textBox_b);
            _parameters.StandAngle = ReadNumber(textBox_a);

            Validator validator = new Validator();
            string errors = validator.Validate(_parameters);

            if (!string.IsNullOrEmpty(errors))
            {
                HighlightValidationErrors(errors);

                label_Errors.ForeColor = Color.Red;
                label_Errors.Text = errors;

                return false;
            }

            label_Errors.Text = string.Empty;

            return true;
        }

        /// <summary>
        /// Получает числовое значение из поля ввода.
        /// При ошибке преобразования возвращает NaN и подсвечивает поле.
        /// </summary>
        /// <param name="textBox">Поле с исходным текстом.</param>
        /// <returns>Полученное числовое значение.</returns>
        private double ReadNumber(TextBox textBox)
        {
            if (TryParseNumber(textBox.Text, out double value))
            {
                return value;
            }

            textBox.BackColor = Color.MistyRose;

            return double.NaN;
        }

        /// <summary>
        /// Преобразует строку в число типа double.
        /// Поддерживает текущий и инвариантный форматы чисел.
        /// </summary>
        /// <param name="text">Преобразуемая строка.</param>
        /// <param name="value">Результат преобразования.</param>
        /// <returns>True, если преобразование успешно.</returns>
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
        /// Подсвечивает поля, значения которых не прошли проверку.
        /// </summary>
        /// <param name="errors">Сообщения об ошибках.</param>
        private void HighlightValidationErrors(string errors)
        {
            if (errors.Contains("L1"))
            {
                textBox_L1.BackColor = Color.MistyRose;
            }

            if (errors.Contains("H1"))
            {
                textBox_H1.BackColor = Color.MistyRose;
            }

            if (errors.Contains("W"))
            {
                textBox_W.BackColor = Color.MistyRose;
            }

            if (errors.Contains("b"))
            {
                textBox_b.BackColor = Color.MistyRose;
            }

            if (errors.Contains("a"))
            {
                textBox_a.BackColor = Color.MistyRose;
            }
        }

        /// <summary>
        /// Возвращает исходный цвет всех полей ввода.
        /// </summary>
        private void ClearFieldHighlights()
        {
            textBox_L1.BackColor = SystemColors.Window;
            textBox_H1.BackColor = SystemColors.Window;
            textBox_W.BackColor = SystemColors.Window;
            textBox_b.BackColor = SystemColors.Window;
            textBox_a.BackColor = SystemColors.Window;
        }
    }
}
