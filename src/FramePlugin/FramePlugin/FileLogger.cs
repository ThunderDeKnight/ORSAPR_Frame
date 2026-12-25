
namespace FramePlugin
{
    using Serilog;
    using System;
    using System.Globalization;
    using System.IO;
    using System.Text;

    /// <summary>
    /// Обеспечивает ведение журнала работы программы
    /// с помощью фреймворка Serilog.
    /// </summary>
    public static class FileLogger
    {
        /// <summary>
        /// Объект для синхронизации инициализации и завершения журналирования.
        /// </summary>
        private static readonly object SyncRoot = new object();

        /// <summary>
        /// Путь к папке хранения журналов программы.
        /// </summary>
        private static readonly string LogDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "FramePlugin",
            "Logs");

        /// <summary>
        /// Определяет, был ли инициализирован механизм журналирования.
        /// </summary>
        private static bool _isInitialized;

        /// <summary>
        /// Инициализирует Serilog и настраивает сохранение записей в файл.
        /// Повторная инициализация не выполняется.
        /// </summary>
        public static void Initialize()
        {
            lock (SyncRoot)
            {
                if (_isInitialized)
                {
                    return;
                }

                Directory.CreateDirectory(LogDirectory);

                string logFilePath = Path.Combine(
                    LogDirectory,
                    "FramePlugin-.log");

                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .WriteTo.File(
                        path: logFilePath,
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 31,
                        outputTemplate:
                            "[{Timestamp:dd.MM.yyyy HH:mm:ss.fff zzz}] " +
                            "[{Level:u3}] {Message:lj}{NewLine}{Exception}",
                        encoding: new UTF8Encoding(false))
                    .CreateLogger();

                _isInitialized = true;

                Log.Information("Журналирование инициализировано.");
            }
        }

        /// <summary>
        /// Записывает информационное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void Info(string message)
        {
            EnsureInitialized();

            Log.Information("{LogMessage}", message ?? string.Empty);
        }

        /// <summary>
        /// Записывает отладочное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void Debug(string message)
        {
            EnsureInitialized();

            Log.Debug("{LogMessage}", message ?? string.Empty);
        }

        /// <summary>
        /// Записывает предупреждение.
        /// </summary>
        /// <param name="message">Текст предупреждения.</param>
        public static void Warning(string message)
        {
            EnsureInitialized();

            Log.Warning("{LogMessage}", message ?? string.Empty);
        }

        /// <summary>
        /// Записывает сообщение об ошибке и информацию об исключении.
        /// </summary>
        /// <param name="message">Описание ошибки.</param>
        /// <param name="exception">Возникшее исключение.</param>
        public static void Error(string message, Exception exception)
        {
            EnsureInitialized();

            Log.Error(
                exception,
                "{LogMessage}",
                message ?? string.Empty);
        }

        /// <summary>
        /// Записывает критическую ошибку.
        /// </summary>
        /// <param name="message">Описание критической ошибки.</param>
        public static void Fatal(string message)
        {
            EnsureInitialized();

            Log.Fatal("{LogMessage}", message ?? string.Empty);
        }

        /// <summary>
        /// Возвращает путь к файлу журнала за текущий день.
        /// </summary>
        /// <returns>Полный путь к файлу журнала.</returns>
        public static string GetCurrentLogFilePath()
        {
            string fileName = string.Format(
                CultureInfo.InvariantCulture,
                "FramePlugin-{0:yyyyMMdd}.log",
                DateTime.Now);

            return Path.Combine(LogDirectory, fileName);
        }

        /// <summary>
        /// Завершает работу механизма журналирования
        /// и освобождает используемые ресурсы.
        /// </summary>
        public static void Shutdown()
        {
            lock (SyncRoot)
            {
                if (!_isInitialized)
                {
                    return;
                }

                Log.Information("Журналирование завершено.");

                Log.CloseAndFlush();

                _isInitialized = false;
            }
        }

        /// <summary>
        /// Проверяет инициализацию Serilog.
        /// При необходимости запускает журналирование.
        /// </summary>
        private static void EnsureInitialized()
        {
            if (!_isInitialized)
            {
                Initialize();
            }
        }
    }
}
