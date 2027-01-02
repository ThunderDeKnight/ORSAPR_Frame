namespace StressTesting
{
    using Model;
    using System;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Runtime.InteropServices;
    using System.Text;
    using Wrapper;

    /// <summary>
    /// Выполняет нагрузочное тестирование построения рамки
    /// и сохраняет результаты в CSV-файл.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Количество байтов в одном гигабайте.
        /// </summary>
        private const double BytesPerGigabyte =
            1024.0 * 1024.0 * 1024.0;

        /// <summary>
        /// Минимальное рекомендуемое количество успешных итераций.
        /// Тест не останавливается автоматически 
        /// после достижения этого значения.
        /// </summary>
        private const int RecommendedMinimumIterations = 1000;

        /// <summary>
        /// Флаг остановки нагрузочного тестирования.
        /// </summary>
        private static volatile bool _stopRequested;

        /// <summary>
        /// Структура для получения информации об оперативной памяти Windows.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct MemoryStatus
        {
            public uint Length;
            public uint MemoryLoad;
            public ulong TotalPhysicalMemory;
            public ulong AvailablePhysicalMemory;
            public ulong TotalPageFile;
            public ulong AvailablePageFile;
            public ulong TotalVirtual;
            public ulong AvailableVirtual;
            public ulong AvailableExtendedVirtual;
        }

        /// <summary>
        /// Получает сведения об использовании физической памяти системы.
        /// </summary>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(
            ref MemoryStatus memoryStatus);

        /// <summary>
        /// Главная точка входа приложения.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("НАГРУЗОЧНОЕ ТЕСТИРОВАНИЕ ПЛАГИНА");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine(
                "Рекомендуется выполнить не менее " +
                RecommendedMinimumIterations + " успешных итераций.");
            Console.WriteLine(
                "Тест продолжает работу до нажатия Ctrl + C.");
            Console.WriteLine();

            Console.CancelKeyPress += Console_CancelKeyPress;

            try
            {
                RunStressTesting();
            }
            catch (Exception exception)
            {
                Console.WriteLine("Ошибка нагрузочного тестирования:");
                Console.WriteLine(exception);
            }

            Console.WriteLine();
            Console.WriteLine("Нагрузочное тестирование завершено.");
        }

        /// <summary>
        /// Создает объекты тестирования и запускает цикл построения моделей.
        /// </summary>
        private static void RunStressTesting()
        {
            FrameBuilder builder = new FrameBuilder();

            // Средние значения параметров согласно
            // диапазонам класса Parameters.
            Parameters parameters = new Parameters
            {
                FrameWidth = 360.0,
                FrameHeight = 460.0,
                BorderWidth = 75.0,
                FrameThickness = 25.0,
                StandAngle = 25.0,
                HasStand = true
            };

            string resultsDirectory = Path.Combine(
                AppContext.BaseDirectory,
                "StressTestResults");

            Directory.CreateDirectory(resultsDirectory);

            string fileName = string.Format(
                CultureInfo.InvariantCulture,
                "StressTest_{0:yyyyMMdd_HHmmss}.csv",
                DateTime.Now);

            string filePath = Path.Combine(resultsDirectory, fileName);

            Console.WriteLine("Параметры тестирования:");
            Console.WriteLine("L1 = 360 мм; H1 = 460 мм; W = 75 мм;");
            Console.WriteLine("b = 25 мм; a = 25°; подставка включена.");
            Console.WriteLine();
            Console.WriteLine("Файл результатов:");
            Console.WriteLine(filePath);
            Console.WriteLine();

            int iteration = 0;
            int successfulIterations = 0;
            bool minimumCountReported = false;

            // В CSV используется точка с запятой как разделитель столбцов.
            // Числа записываются с учетом региональных настроек Windows,
            // чтобы Excel корректно распознавал десятичный разделитель.
            using (Process currentProcess = Process.GetCurrentProcess())
            using (StreamWriter writer = new StreamWriter(
                filePath,
                false,
                new UTF8Encoding(true)))
            {
                writer.WriteLine(
                    "Итерация;Время построения, мс;" +
                    "Использование ОЗУ системы, ГБ;" +
                    "Загрузка ЦП тестируемых процессов, %");

                writer.Flush();

                // Цикл продолжается до Ctrl+C или возникновения ошибки.
                while (!_stopRequested)
                {
                    iteration++;

                    double buildTimeMs = 0.0;
                    double usedMemoryGb = 0.0;
                    double cpuUsagePercent = 0.0;

                    bool measurementsCompleted = false;
                    Exception operationError = null;
                    Exception closeError = null;

                    Stopwatch stopwatch = null;

                    try
                    {
                        TimeSpan cpuBefore =
                            GetTrackedCpuTime(currentProcess);

                        stopwatch = Stopwatch.StartNew();

                        // Создаем новую деталь Autodesk Inventor.
                        builder.Build(parameters);

                        stopwatch.Stop();

                        TimeSpan cpuAfter =
                            GetTrackedCpuTime(currentProcess);

                        buildTimeMs = stopwatch.Elapsed.TotalMilliseconds;
                        cpuUsagePercent = CalculateCpuUsage(
                            cpuBefore,
                            cpuAfter,
                            stopwatch.Elapsed);

                        // Память измеряется,
                        // пока построенная деталь открыта.
                        usedMemoryGb = GetUsedSystemMemoryGb();

                        measurementsCompleted = true;
                    }
                    catch (Exception exception)
                    {
                        operationError = exception;
                    }
                    finally
                    {
                        if (stopwatch != null)
                        {
                            stopwatch.Stop();
                        }

                        // Закрываем созданную деталь, чтобы
                        // документы Inventor не накапливались
                        // в течение длительного теста.
                        try
                        {
                            builder.CloseCurrentDocument();
                        }
                        catch (Exception exception)
                        {
                            closeError = exception;
                        }
                    }

                    // Записываем измерения, если построение и
                    // измерения успешны.
                    // Даже если закрытие документа завершилось ошибкой,
                    // результаты уже выполненного построения сохраняются.
                    if (measurementsCompleted)
                    {
                        WriteCsvRow(
                            writer,
                            iteration,
                            buildTimeMs,
                            usedMemoryGb,
                            cpuUsagePercent);

                        successfulIterations++;

                        // Не выводим сообщение после каждой итерации,
                        // чтобы не засорять консоль при длительном тесте.
                        if (successfulIterations == 1 ||
                            successfulIterations % 10 == 0)
                        {
                            Console.WriteLine(
                                string.Format(
                                    CultureInfo.CurrentCulture,
                                    "Успешных итераций: {0}; " +
                                    "время: {1:F2} мс; " +
                                    "ОЗУ: {2:F3} ГБ; ЦП: {3:F2} %",
                                    successfulIterations,
                                    buildTimeMs,
                                    usedMemoryGb,
                                    cpuUsagePercent));
                        }
                    }

                    if (operationError != null)
                    {
                        Console.WriteLine();
                        Console.WriteLine(
                            "Ошибка построения или измерения на итерации " +
                            iteration + ":");
                        Console.WriteLine(operationError);
                    }

                    if (closeError != null)
                    {
                        Console.WriteLine();
                        Console.WriteLine(
                            "Не удалось закрыть документ " +
                            "Inventor после итерации " +
                            iteration + ":");
                        Console.WriteLine(closeError);
                    }

                    // При ошибке останавливаем тест, чтобы не накапливать
                    // незакрытые документы и не искажать
                    // последующие измерения.
                    if (operationError != null || closeError != null)
                    {
                        break;
                    }

                    if (!minimumCountReported &&
                        successfulIterations >= RecommendedMinimumIterations)
                    {
                        minimumCountReported = true;
                        Console.WriteLine();
                        Console.WriteLine(
                            string.Format(
                                CultureInfo.InvariantCulture,
                                "Достигнуто {0} успешных итераций. " +
                                "Тест продолжается; " +
                                "для завершения нажмите Ctrl + C.",
                                RecommendedMinimumIterations));
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("Результаты сохранены в CSV-файл:");
            Console.WriteLine(filePath);
            Console.WriteLine(
                "Количество успешных итераций: " + successfulIterations);
            Console.WriteLine("Количество попыток: " + iteration);
        }

        /// <summary>
        /// Записывает результаты одной итерации в CSV-файл.
        /// </summary>
        private static void WriteCsvRow(
            StreamWriter writer,
            int iteration,
            double buildTimeMs,
            double usedMemoryGb,
            double cpuUsagePercent)
        {
            CultureInfo numberCulture = CultureInfo.CurrentCulture;

            string row = string.Join(
                ";",
                iteration.ToString(CultureInfo.InvariantCulture),
                buildTimeMs.ToString("F2", numberCulture),
                usedMemoryGb.ToString("F3", numberCulture),
                cpuUsagePercent.ToString("F2", numberCulture));

            writer.WriteLine(row);
            writer.Flush();
        }

        /// <summary>
        /// Получает суммарное время работы ЦП приложения тестирования
        /// и процессов Autodesk Inventor.
        /// </summary>
        /// <param name="currentProcess">Текущий процесс тестирования</param>
        /// <returns>Суммарное процессорное время.</returns>
        private static TimeSpan GetTrackedCpuTime(
            Process currentProcess)
        {
            currentProcess.Refresh();

            TimeSpan totalCpuTime = currentProcess.TotalProcessorTime;

            Process[] inventorProcesses =
                Process.GetProcessesByName("Inventor");

            foreach (Process inventorProcess in inventorProcesses)
            {
                using (inventorProcess)
                {
                    try
                    {
                        inventorProcess.Refresh();
                        totalCpuTime += inventorProcess.TotalProcessorTime;
                    }
                    catch (InvalidOperationException)
                    {
                        // Процесс Inventor мог завершиться
                        // во время измерения
                    }
                    catch (Win32Exception)
                    {
                        // Недостаточно прав для получения информации о процессе
                    }
                }
            }

            return totalCpuTime;
        }

        /// <summary>
        /// Вычисляет среднюю загрузку логических процессоров
        /// процессами StressTesting и Autodesk Inventor.
        /// </summary>
        /// <param name="cpuBefore">Процессорное время до построения.</param>
        /// <param name="cpuAfter">Процессорное время 
        /// после построения.</param>
        /// <param name="elapsedTime">Время построения.</param>
        /// <returns>Загрузка ЦП тестируемыми процессами 
        /// в процентах.</returns>
        private static double CalculateCpuUsage(
            TimeSpan cpuBefore,
            TimeSpan cpuAfter,
            TimeSpan elapsedTime)
        {
            if (elapsedTime.TotalMilliseconds <= 0.0)
            {
                return 0.0;
            }

            double cpuTimeMs =
                (cpuAfter - cpuBefore).TotalMilliseconds;

            double availableCpuTimeMs =
                elapsedTime.TotalMilliseconds * Environment.ProcessorCount;

            double usage =
                cpuTimeMs / availableCpuTimeMs * 100.0;

            return Math.Max(0.0, Math.Min(100.0, usage));
        }

        /// <summary>
        /// Получает объем используемой оперативной памяти всей системы.
        /// </summary>
        /// <returns>Используемая память в гигабайтах.</returns>
        private static double GetUsedSystemMemoryGb()
        {
            MemoryStatus memoryStatus = new MemoryStatus
            {
                Length = (uint)Marshal.SizeOf(typeof(MemoryStatus))
            };

            if (!GlobalMemoryStatusEx(ref memoryStatus))
            {
                throw new Win32Exception(
                    Marshal.GetLastWin32Error(),
                    "Не удалось получить информацию об использовании ОЗУ.");
            }

            ulong usedMemoryBytes =
                memoryStatus.TotalPhysicalMemory -
                memoryStatus.AvailablePhysicalMemory;

            return usedMemoryBytes / BytesPerGigabyte;
        }

        /// <summary>
        /// Обрабатывает запрос на остановку нагрузочного тестирования.
        /// </summary>
        private static void Console_CancelKeyPress(
            object sender,
            ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            _stopRequested = true;

            Console.WriteLine();
            Console.WriteLine(
                "Получен запрос на остановку. " +
                "Текущая итерация будет завершена.");
        }
    }
}
