
namespace StressTesting
{
    using Microsoft.VisualBasic;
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
    /// Выполняет нагрузочное тестирование построения рамки.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Количество байтов в одном гигабайте.
        /// </summary>
        private const double BytesPerGigabyte =
            1024.0 * 1024.0 * 1024.0;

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
            Console.WriteLine("НАГРУЗОЧНОЕ ТЕСТИРОВАНИЕ РАМКИ");
            Console.WriteLine("----------------------------------");
            Console.WriteLine(
                "Рекомендуемое количество итераций: 100.");

            Console.WriteLine(
                "Для остановки нажмите Ctrl + C.");

            Console.WriteLine();

            Console.CancelKeyPress += Console_CancelKeyPress;

            try
            {
                RunStressTesting();
            }
            catch (Exception exception)
            {
                Console.WriteLine(
                    "Ошибка нагрузочного тестирования:");

                Console.WriteLine(exception);
            }

            Console.WriteLine();
            Console.WriteLine(
                "Нагрузочное тестирование завершено.");
        }

        /// <summary>
        /// Создает объекты тестирования и запускает цикл построения моделей.
        /// </summary>
        private static void RunStressTesting()
        {
            FrameBuilder builder = new FrameBuilder();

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
                "StressTest_{0:yyyyMMdd_HHmmss}.tsv",
                DateTime.Now);

            string filePath = Path.Combine(
                resultsDirectory,
                fileName);

            Console.WriteLine("Файл результатов:");
            Console.WriteLine(filePath);
            Console.WriteLine();

            int iteration = 0;

            using (Process currentProcess = Process.GetCurrentProcess())
            using (StreamWriter writer = new StreamWriter(
                filePath,
                false,
                new UTF8Encoding(true)))
            {
                writer.WriteLine(
                    "Iteration\tBuildTimeMs\tSystemRamUsedGb\tCpuUsagePercent");

                writer.Flush();

                while (!_stopRequested)
                {
                    iteration++;

                    TimeSpan cpuBefore =
                        GetTrackedCpuTime(currentProcess);

                    Stopwatch stopwatch = Stopwatch.StartNew();

                    double buildTimeMs = 0.0;
                    double usedMemoryGb = 0.0;
                    double cpuUsage = 0.0;

                    Exception operationError = null;
                    Exception closeError = null;

                    try
                    {
                        // Создаем и строим новую деталь Inventor.
                        builder.Build(parameters);

                        stopwatch.Stop();

                        // Измеряем загрузку CPU после построения.
                        TimeSpan cpuAfter =
                            GetTrackedCpuTime(currentProcess);

                        buildTimeMs =
                            stopwatch.Elapsed.TotalMilliseconds;

                        cpuUsage = CalculateCpuUsage(
                            cpuBefore,
                            cpuAfter,
                            stopwatch.Elapsed);

                        // Измеряем ОЗУ, пока созданный документ открыт.
                        usedMemoryGb = GetUsedSystemMemoryGb();
                    }
                    catch (Exception exception)
                    {
                        operationError = exception;
                    }
                    finally
                    {
                        stopwatch.Stop();

                        // Обязательно закрываем текущую деталь.
                        try
                        {
                            builder.CloseCurrentDocument();
                        }
                        catch (Exception exception)
                        {
                            closeError = exception;
                        }
                    }

                    // При ошибке построения или измерения останавливаем тест.
                    if (operationError != null)
                    {
                        Console.WriteLine(
                            "Ошибка построения или измерения:");

                        Console.WriteLine(operationError);
                    }

                    // При ошибке закрытия также останавливаем тест,
                    // чтобы не накапливать открытые документы.
                    if (closeError != null)
                    {
                        Console.WriteLine(
                            "Не удалось закрыть документ Inventor:");

                        Console.WriteLine(closeError);
                    }

                    if (operationError != null || closeError != null)
                    {
                        break;
                    }

                    // Сохраняем результаты успешной итерации.
                    writer.WriteLine(
                        string.Format(
                            CultureInfo.InvariantCulture,
                            "{0}\t{1:F2}\t{2:F3}\t{3:F2}",
                            iteration,
                            buildTimeMs,
                            usedMemoryGb,
                            cpuUsage));

                    writer.Flush();

                    Console.WriteLine(
                        string.Format(
                            CultureInfo.InvariantCulture,
                            "Итерация {0}: время={1:F2} мс; " +
                            "ОЗУ={2:F3} ГБ; CPU={3:F2} %",
                            iteration,
                            buildTimeMs,
                            usedMemoryGb,
                            cpuUsage));
                }
            }

            Console.WriteLine();
            Console.WriteLine("Результаты сохранены.");
            Console.WriteLine("Выполнено итераций: " + iteration);
        }

        /// <summary>
        /// Получает суммарное время работы CPU приложения и Inventor.
        /// </summary>
        /// <param name="currentProcess">Текущий процесс тестирования.</param>
        /// <returns>Суммарное процессорное время.</returns>
        private static TimeSpan GetTrackedCpuTime(
            Process currentProcess)
        {
            currentProcess.Refresh();

            TimeSpan totalCpuTime =
                currentProcess.TotalProcessorTime;

            Process[] inventorProcesses =
                Process.GetProcessesByName("Inventor");

            foreach (Process inventorProcess in inventorProcesses)
            {
                using (inventorProcess)
                {
                    try
                    {
                        inventorProcess.Refresh();

                        totalCpuTime +=
                            inventorProcess.TotalProcessorTime;
                    }
                    catch (InvalidOperationException)
                    {
                        // Процесс Inventor мог завершиться во время измерения.
                    }
                    catch (Win32Exception)
                    {
                        // Недостаточно прав для получения информации о процессе.
                    }
                }
            }

            return totalCpuTime;
        }

        /// <summary>
        /// Вычисляет среднюю загрузку процессора в процентах.
        /// </summary>
        /// <param name="cpuBefore">Процессорное время до построения.</param>
        /// <param name="cpuAfter">Процессорное время после построения.</param>
        /// <param name="elapsedTime">Время построения.</param>
        /// <returns>Загрузка CPU в процентах.</returns>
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
                elapsedTime.TotalMilliseconds *
                Environment.ProcessorCount;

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
            MemoryStatus memoryStatus = new MemoryStatus();

            memoryStatus.Length =
                (uint)Marshal.SizeOf(typeof(MemoryStatus));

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
                "Получен запрос на остановку тестирования...");
        }
    }
}
