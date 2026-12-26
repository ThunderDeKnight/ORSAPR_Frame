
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
    /// Выполняет нагрузочное тестирование построителя модели рамки.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Количество байтов в одном гигабайте.
        /// </summary>
        private const double BytesInGigabyte =
            1024.0 * 1024.0 * 1024.0;

        /// <summary>
        /// Флаг остановки нагрузочного тестирования.
        /// </summary>
        private static volatile bool _stopRequested;

        /// <summary>
        /// Содержит информацию о состоянии оперативной памяти Windows.
        /// </summary>
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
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
        /// Получает сведения об использовании физической памяти Windows.
        /// </summary>
        /// <param name="memoryStatus">Структура с информацией о памяти.</param>
        /// <returns>True, если получение информации прошло успешно.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(
            ref MemoryStatus memoryStatus);

        /// <summary>
        /// Главная точка входа программы.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Console.WriteLine("НАГРУЗОЧНОЕ ТЕСТИРОВАНИЕ РАМКИ");
            Console.WriteLine("----------------------------------");

            Console.WriteLine(
                "Для остановки тестирования нажмите Ctrl + C.");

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
            Console.WriteLine("Нагрузочное тестирование завершено.");
        }

        /// <summary>
        /// Запускает основной цикл нагрузочного тестирования.
        /// </summary>
        private static void RunStressTesting()
        {
            // Создаем один объект построителя.
            FrameBuilder builder = new FrameBuilder();

            // Создаем параметры со средними значениями.
            Parameters parameters = CreateAverageParameters();

            // Получаем текущий процесс StressTesting.
            using (Process currentProcess = Process.GetCurrentProcess())
            {
                // Создаем папку для результатов тестирования.
                string resultsDirectory = Path.Combine(
                    AppContext.BaseDirectory,
                    "StressTestResults");

                Directory.CreateDirectory(resultsDirectory);

                // Формируем имя файла с учетом даты и времени запуска.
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

                using (StreamWriter writer = new StreamWriter(
                    filePath,
                    false,
                    new UTF8Encoding(true)))
                {
                    WriteHeader(writer);

                    int iteration = 0;

                    while (!_stopRequested)
                    {
                        try
                        {
                            iteration++;

                            // Получаем время работы CPU до построения.
                            TimeSpan cpuTimeBefore =
                                GetTrackedCpuTime(currentProcess);

                            // Измеряем время построения модели.
                            Stopwatch stopWatch = Stopwatch.StartNew();

                            builder.Build(parameters);

                            stopWatch.Stop();

                            // Получаем время работы CPU после построения.
                            TimeSpan cpuTimeAfter =
                                GetTrackedCpuTime(currentProcess);

                            // Вычисляем загрузку процессора.
                            double cpuUsage = CalculateCpuUsage(
                                cpuTimeBefore,
                                cpuTimeAfter,
                                stopWatch.Elapsed);

                            // Получаем используемую системную память.
                            double usedMemory = GetUsedSystemMemoryGb();

                            // Записываем результаты в файл.
                            WriteIterationResult(
                                writer,
                                iteration,
                                stopWatch.Elapsed.TotalMilliseconds,
                                usedMemory,
                                cpuUsage);

                            Console.WriteLine(
                                string.Format(
                                    CultureInfo.InvariantCulture,
                                    "Итерация {0}: время={1:F2} мс; " +
                                    "ОЗУ={2:F2} ГБ; CPU={3:F2} %",
                                    iteration,
                                    stopWatch.Elapsed.TotalMilliseconds,
                                    usedMemory,
                                    cpuUsage));
                        }
                        catch (Exception exception)
                        {
                            writer.WriteLine(
                                "# Ошибка на итерации {0}: {1}",
                                iteration,
                                exception);

                            writer.Flush();

                            Console.WriteLine(
                                "Построение завершилось ошибкой.");

                            Console.WriteLine(exception.Message);

                            break;
                        }
                    }

                    writer.Flush();
                }

                Console.WriteLine();
                Console.WriteLine("Результаты сохранены.");
            }
        }

        /// <summary>
        /// Создает параметры рамки со средними допустимыми значениями.
        /// </summary>
        /// <returns>Объект Parameters с начальными параметрами.</returns>
        private static Parameters CreateAverageParameters()
        {
            return new Parameters
            {
                FrameWidth = 360.0,
                FrameHeight = 460.0,
                BorderWidth = 75.0,
                FrameThickness = 25.0,
                StandAngle = 25.0,
                HasStand = true
            };
        }

        /// <summary>
        /// Записывает заголовки столбцов в файл результатов.
        /// </summary>
        /// <param name="writer">Поток записи.</param>
        private static void WriteHeader(StreamWriter writer)
        {
            writer.WriteLine(
                "Iteration\tBuildTimeMs\tSystemRamUsedGb\tCpuUsagePercent");

            writer.Flush();
        }

        /// <summary>
        /// Записывает результаты одной итерации в файл.
        /// </summary>
        /// <param name="writer">Поток записи.</param>
        /// <param name="iteration">Номер итерации.</param>
        /// <param name="buildTimeMs">Время построения в миллисекундах.</param>
        /// <param name="usedMemoryGb">Используемая память в гигабайтах.</param>
        /// <param name="cpuUsage">Загрузка процессора в процентах.</param>
        private static void WriteIterationResult(
            StreamWriter writer,
            int iteration,
            double buildTimeMs,
            double usedMemoryGb,
            double cpuUsage)
        {
            writer.WriteLine(
                string.Join(
                    "\t",
                    iteration.ToString(CultureInfo.InvariantCulture),
                    buildTimeMs.ToString("F2", CultureInfo.InvariantCulture),
                    usedMemoryGb.ToString("F3", CultureInfo.InvariantCulture),
                    cpuUsage.ToString("F2", CultureInfo.InvariantCulture)));

            // Сохраняем результат сразу после каждой итерации.
            writer.Flush();
        }

        /// <summary>
        /// Получает общее время работы процессора для приложения
        /// StressTesting и процессов Autodesk Inventor.
        /// </summary>
        /// <param name="currentProcess">Текущий процесс тестирования.</param>
        /// <returns>Суммарное процессорное время.</returns>
        private static TimeSpan GetTrackedCpuTime(Process currentProcess)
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

                        totalCpuTime +=
                            inventorProcess.TotalProcessorTime;
                    }
                    catch (InvalidOperationException)
                    {
                        // Процесс мог завершиться во время измерения.
                    }
                }
            }

            return totalCpuTime;
        }

        /// <summary>
        /// Вычисляет среднюю загрузку процессора за время построения.
        /// </summary>
        /// <param name="cpuTimeBefore">Процессорное время до построения.</param>
        /// <param name="cpuTimeAfter">Процессорное время после построения.</param>
        /// <param name="elapsedTime">Время выполнения построения.</param>
        /// <returns>Загрузка процессора в процентах.</returns>
        private static double CalculateCpuUsage(
            TimeSpan cpuTimeBefore,
            TimeSpan cpuTimeAfter,
            TimeSpan elapsedTime)
        {
            if (elapsedTime.TotalMilliseconds <= 0.0)
            {
                return 0.0;
            }

            double cpuTimeMs =
                (cpuTimeAfter - cpuTimeBefore).TotalMilliseconds;

            double availableCpuTimeMs =
                elapsedTime.TotalMilliseconds * Environment.ProcessorCount;

            return cpuTimeMs / availableCpuTimeMs * 100.0;
        }

        /// <summary>
        /// Получает объем используемой оперативной памяти всей системы.
        /// </summary>
        /// <returns>Используемая оперативная память в гигабайтах.</returns>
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

            return usedMemoryBytes / BytesInGigabyte;
        }

        /// <summary>
        /// Обрабатывает запрос на остановку нагрузочного тестирования.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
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
