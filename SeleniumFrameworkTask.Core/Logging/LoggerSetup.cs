using Serilog;
using SeleniumFrameworkTask.Core.Config;

namespace SeleniumFrameworkTask.Core.Logging
{
    public static class LoggerSetup
    {
        private const string OutputTemplate =
            "{Timestamp:HH:mm:ss.fff} [{Level:u3}] [{TestName}] {SourceContext}: {Message:lj}{NewLine}{Exception}";

        private static readonly object Sync = new();
        private static bool _initialized;

        // Безопасно вызывать много раз: логгер создаётся один раз на весь прогон,
        // даже если в проекте несколько тестовых классов
        public static void Init()
        {
            lock (Sync)
            {
                if (_initialized)
                    return;

                var dir = ConfigManager.ResolvePath(ConfigManager.Settings.LogPath);
                Directory.CreateDirectory(dir);
                var file = Path.Combine(dir, $"test-run-{DateTime.Now:yyyyMMdd-HHmmss}.log");

                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .Enrich.With<TestNameEnricher>()
                    .WriteTo.File(file, outputTemplate: OutputTemplate)
                    .CreateLogger();

                // Закрываем логгер при завершении процесса, а не после каждого тестового класса,
                // иначе записи следующих классов пропадут
                AppDomain.CurrentDomain.ProcessExit += (_, _) => Log.CloseAndFlush();

                _initialized = true;
                Log.Information("Logger initialized. Log file: {File}", file);
            }
        }
    }
}