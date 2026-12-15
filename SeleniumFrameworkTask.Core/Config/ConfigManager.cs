using Microsoft.Extensions.Configuration;

namespace SeleniumFrameworkTask.Core.Config
{
    // Единая точка доступа к настройкам. Файл читается один раз при первом обращении
    public static class ConfigManager
    {
        private static readonly Lazy<AppSettings> Loaded = new(Load);

        public static AppSettings Settings => Loaded.Value;

        private static AppSettings Load()
        {
            // Порядок важен: каждый следующий источник перекрывает предыдущий
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.local.json", optional: true)
                // Переменная TEST_Settings__Browser=Firefox перекрывает Settings:Browser
                .AddEnvironmentVariables(prefix: "TEST_")
                .Build();

            var settings = config.GetSection("Settings").Get<AppSettings>()
                ?? throw new InvalidOperationException("Section 'Settings' is missing in appsettings.json");

            settings.Validate();
            return settings;
        }

        // Относительные пути считаем от папки сборки, абсолютные оставляем как есть
        public static string ResolvePath(string path) =>
            Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);
    }
}