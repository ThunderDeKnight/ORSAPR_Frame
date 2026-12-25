namespace FramePlugin
{
    using System;
    using System.Windows.Forms;

    /// <summary>
    /// Содержит главную точку входа приложения.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// Инициализирует журналирование и запускает главное окно.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            FileLogger.Initialize();

            FileLogger.Info("Программа запущена.");

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                Application.Run(new MainForm());
            }
            catch (Exception exception)
            {
                FileLogger.Error(
                    "Произошла необработанная ошибка приложения.",
                    exception);

                MessageBox.Show(
                    "Произошла непредвиденная ошибка: " +
                    exception.Message,
                    "Ошибка приложения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                FileLogger.Shutdown();
            }
        }
    }
}
