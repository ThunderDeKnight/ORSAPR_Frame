
namespace FramePlugin
{
    using Model;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Wrapper;

    /// <summary>
    /// Представляет главное окно приложения для построения рамки.
    /// </summary>
    public partial class MainForm : Form
    {
        //++TODO: XML-comments
        /// <summary>
        /// Содержит параметры создаваемой рамки.
        /// </summary>
        private readonly Parameters _parameters = new Parameters();

        /// <summary>
        /// Отвечает за построение трехмерной модели рамки.
        /// </summary>
        private readonly FrameBuilder _builder = new FrameBuilder();

        /// <summary>
        /// Инициализирует главное окно и подключает обработчики событий.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            checkBox_HasStand.Checked = _parameters.HasStand;

            InitializeParameterFields();
            RegisterEventHandlers();
            ConfigureErrorLabel();

            SetColors();
        }

        /// <summary>
        /// Заполняет поля ввода начальными значениями параметров.
        /// </summary>
        private void InitializeParameterFields()
        {
            textBox_L1.Text =
                _parameters.FrameWidth.ToString(CultureInfo.CurrentCulture);

            textBox_H1.Text =
                _parameters.FrameHeight.ToString(CultureInfo.CurrentCulture);

            textBox_W.Text =
                _parameters.BorderWidth.ToString(CultureInfo.CurrentCulture);

            textBox_b.Text =
                _parameters.FrameThickness.ToString(CultureInfo.CurrentCulture);

            textBox_a.Text =
                _parameters.StandAngle.ToString(CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Регистрирует обработчики событий элементов интерфейса.
        /// </summary>
        private void RegisterEventHandlers()
        {
            button_Build.Click -= button_Build_Click;
            button_Build.Click += button_Build_Click;

            checkBox_HasStand.CheckedChanged -= CheckBox_HasStand_CheckedChanged;
            checkBox_HasStand.CheckedChanged += CheckBox_HasStand_CheckedChanged;

            foreach (TextBox textBox in GetParameterTextBoxes())
            {
                textBox.Leave -= TextBox_Leave;
                textBox.Leave += TextBox_Leave;

                textBox.KeyPress -= TextBox_OnlyDigitKeyPress;
                textBox.KeyPress += TextBox_OnlyDigitKeyPress;
            }
        }

        /// <summary>
        /// Возвращает массив полей ввода пользовательских параметров.
        /// </summary>
        /// <returns>Массив TextBox с параметрами рамки.</returns>
        private TextBox[] GetParameterTextBoxes()
        {
            return new[]
            {
                textBox_L1,
                textBox_H1,
                textBox_W,
                textBox_b,
                textBox_a
            };
        }

        /// <summary>
        /// Настраивает отображение сообщений об ошибках.
        /// </summary>
        private void ConfigureErrorLabel()
        {
            label_Errors.AutoSize = false;
            label_Errors.TextAlign = ContentAlignment.TopLeft;
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки построения рамки.
        /// Перед построением проверяет корректность параметров.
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
        /// Обрабатывает ошибки при взаимодействии с Autodesk Inventor.
        /// </summary>
        private void BuildModel()
        {
            try
            {
                _builder.Build(_parameters);

                label_Errors.ForeColor = Color.DarkGreen;
                label_Errors.Text =
                    "Модель успешно построена в Autodesk Inventor!";
            }
            catch (Exception exception)
            {
                label_Errors.ForeColor = Color.Red;
                label_Errors.Text =
                    "Ошибка построения: " + exception.Message;
            }
        }

        //++TODO: duplication
        /// <summary>
        /// Выполняет проверку параметров при потере фокуса полем ввода.
        /// </summary>
        /// <param name="sender">Поле ввода, потерявшее фокус.</param>
        /// <param name="e">Данные события.</param>
        private void TextBox_Leave(object sender, EventArgs e)
        {
            ValidateParameters();
        }

        /// <summary>
        /// Обрабатывает изменение настройки наличия подставки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void CheckBox_HasStand_CheckedChanged(
            object sender,
            EventArgs e)
        {
            _parameters.HasStand = checkBox_HasStand.Checked;
        }

        /// <summary>
        /// Ограничивает ввод символов в полях параметров.
        /// Разрешает цифры, десятичные разделители и управляющие символы.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные о нажатой клавише.</param>
        private void TextBox_OnlyDigitKeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            char decimalSeparator =
                CultureInfo.CurrentCulture
                    .NumberFormat.NumberDecimalSeparator[0];

            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != decimalSeparator &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }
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
            _parameters.HasStand = checkBox_HasStand.Checked;

            IReadOnlyDictionary<Parameters.ParameterField, string> errors =
                _parameters.ValidateDetailed();

            if (errors.Count > 0)
            {
                HighlightValidationErrors(errors);

                label_Errors.ForeColor = Color.Red;
                label_Errors.Text = string.Join(
                    Environment.NewLine,
                    errors.Values);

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
        private static bool TryParseNumber(
            string text,
            out double value)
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
        /// Использует идентификаторы параметров вместо анализа текста ошибок.
        /// </summary>
        /// <param name="errors">Словарь обнаруженных ошибок.</param>
        private void HighlightValidationErrors(
            IReadOnlyDictionary<Parameters.ParameterField, string> errors)
        {
            foreach (Parameters.ParameterField field in errors.Keys)
            {
                TextBox textBox = GetTextBox(field);

                textBox.BackColor = Color.MistyRose;
            }
        }

        /// <summary>
        /// Возвращает поле ввода по идентификатору параметра.
        /// </summary>
        /// <param name="field">Идентификатор параметра.</param>
        /// <returns>Соответствующее поле ввода.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если передан неизвестный идентификатор параметра.
        /// </exception>
        private TextBox GetTextBox(Parameters.ParameterField field)
        {
            switch (field)
            {
                case Parameters.ParameterField.FrameWidth:
                    return textBox_L1;

                case Parameters.ParameterField.FrameHeight:
                    return textBox_H1;

                case Parameters.ParameterField.BorderWidth:
                    return textBox_W;

                case Parameters.ParameterField.FrameThickness:
                    return textBox_b;

                case Parameters.ParameterField.StandAngle:
                    return textBox_a;

                default:
                    throw new ArgumentOutOfRangeException(nameof(field));
            }
        }

        /// <summary>
        /// Устанавливает стандартный цвет фона всех полей ввода
        /// и сбрасывает предыдущие сообщения.
        /// </summary>
        private void SetColors()
        {
            foreach (TextBox textBox in GetParameterTextBoxes())
            {
                textBox.BackColor = SystemColors.Window;
            }

            label_Errors.ForeColor = SystemColors.ControlText;
            label_Errors.Text = string.Empty;
        }
    }
}
