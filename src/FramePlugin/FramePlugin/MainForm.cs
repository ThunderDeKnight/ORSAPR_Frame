
namespace FramePlugin
{
    using Model;
    using System;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Wrapper;

    /// <summary>
    /// Представляет главное окно приложения для построения рамки.
    /// </summary>
    public partial class MainForm : Form
    {
        //TODO: XML-comments
        private readonly Parameters _parameters = new Parameters();
        private readonly FrameBuilder _builder = new FrameBuilder();

        /// <summary>
        /// Инициализирует главное окно и подключает обработчики событий.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            //TODO: RSDN
            textBox_L1.Text = _parameters.FrameWidth.ToString(CultureInfo.CurrentCulture);
            textBox_H1.Text = _parameters.FrameHeight.ToString(CultureInfo.CurrentCulture);
            textBox_W.Text = _parameters.BorderWidth.ToString(CultureInfo.CurrentCulture);
            textBox_b.Text = _parameters.FrameThickness.ToString(CultureInfo.CurrentCulture);
            textBox_a.Text = _parameters.StandAngle.ToString(CultureInfo.CurrentCulture);

            button_Build.Click -= button_Build_Click;
            button_Build.Click += button_Build_Click;

            textBox_L1.Leave += TextBox_FrameWidth_Leave;
            textBox_H1.Leave += TextBox_FrameHeight_Leave;
            textBox_W.Leave += TextBox_BorderWidth_Leave;
            textBox_b.Leave += TextBox_FrameThickness_Leave;
            textBox_a.Leave += TextBox_StandAngle_Leave;

            textBox_L1.KeyPress += TextBox_OnlyDigitKeyPress;
            textBox_H1.KeyPress += TextBox_OnlyDigitKeyPress;
            textBox_W.KeyPress += TextBox_OnlyDigitKeyPress;
            textBox_b.KeyPress += TextBox_OnlyDigitKeyPress;
            textBox_a.KeyPress += TextBox_OnlyDigitKeyPress;

            label_Errors.AutoSize = false;
            label_Errors.TextAlign = ContentAlignment.TopLeft;

            SetColors();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки построения рамки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void button_Build_Click(object sender, EventArgs e)
        {
            if (ValidateParameters())
            {
                BuildModel();
            }
        }

        /// <summary>
        /// Запускает построение модели рамки через Builder.
        /// Обрабатывает ошибки, возникающие при взаимодействии с Inventor.
        /// </summary>
        private void BuildModel()
        {
            try
            {
                _builder.Build(_parameters);

                label_Errors.ForeColor = Color.DarkGreen;
                label_Errors.Text = "Модель успешно построена в Autodesk Inventor!";
            }
            catch (Exception exception)
            {
                label_Errors.ForeColor = Color.Red;
                label_Errors.Text = "Ошибка построения: " + exception.Message;
            }
        }

        //TODO: duplication
        /// <summary>
        /// Обрабатывает потерю фокуса полем ширины рамки L1.
        /// </summary>
        private void TextBox_FrameWidth_Leave(object sender, EventArgs e)
        {
            ValidateParameters();
        }

        /// <summary>
        /// Обрабатывает потерю фокуса полем высоты рамки H1.
        /// </summary>
        private void TextBox_FrameHeight_Leave(object sender, EventArgs e)
        {
            ValidateParameters();
        }

        /// <summary>
        /// Обрабатывает потерю фокуса полем ширины окантовки W.
        /// </summary>
        private void TextBox_BorderWidth_Leave(object sender, EventArgs e)
        {
            ValidateParameters();
        }

        /// <summary>
        /// Обрабатывает потерю фокуса полем толщины рамки b.
        /// </summary>
        private void TextBox_FrameThickness_Leave(object sender, EventArgs e)
        {
            ValidateParameters();
        }

        /// <summary>
        /// Обрабатывает потерю фокуса полем угла наклона подставки a.
        /// </summary>
        private void TextBox_StandAngle_Leave(object sender, EventArgs e)
        {
            ValidateParameters();
        }

        /// <summary>
        /// Проверяет формат и допустимость всех введенных параметров.
        /// </summary>
        /// <returns>True, если все параметры корректны, иначе False.</returns>
        private bool ValidateParameters()
        {
            SetColors();

            _parameters.FrameWidth = ReadNumber(textBox_L1);
            _parameters.FrameHeight = ReadNumber(textBox_H1);
            _parameters.BorderWidth = ReadNumber(textBox_W);
            _parameters.FrameThickness = ReadNumber(textBox_b);
            _parameters.StandAngle = ReadNumber(textBox_a);

            string errors = _parameters.Validate();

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
        /// При ошибке преобразования возвращает NaN.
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
        /// Ограничивает ввод символов в полях параметров.
        /// Разрешает цифры, десятичные разделители и управляющие символы.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные о нажатой клавише.</param>
        private void TextBox_OnlyDigitKeyPress(object sender, KeyPressEventArgs e)
        {
            char decimalSeparator =
                CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];

            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != decimalSeparator &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }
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

            if (errors.Contains(" b "))
            {
                textBox_b.BackColor = Color.MistyRose;
            }

            if (errors.Contains(" a "))
            {
                textBox_a.BackColor = Color.MistyRose;
            }
        }

        /// <summary>
        /// Устанавливает стандартный цвет фона всех полей ввода.
        /// </summary>
        private void SetColors()
        {
            textBox_L1.BackColor = SystemColors.Window;
            textBox_H1.BackColor = SystemColors.Window;
            textBox_W.BackColor = SystemColors.Window;
            textBox_b.BackColor = SystemColors.Window;
            textBox_a.BackColor = SystemColors.Window;

            label_Errors.ForeColor = SystemColors.ControlText;
            label_Errors.Text = string.Empty;
        }
    }
}
