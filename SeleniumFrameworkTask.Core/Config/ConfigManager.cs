using Microsoft.Extensions.Configuration;

namespace SeleniumFrameworkTask.Core.Config
{
    public static class ConfigManager
    {
        private static readonly Lazy<AppSettings> Loaded = new(Load);

        public static AppSettings Settings => Loaded.Value;

        private static AppSettings Load()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.local.json", optional: true)
                .AddEnvironmentVariables(prefix: "TEST_")
                .Build();

            var settings = config.GetSection("Settings").Get<AppSettings>()
                ?? throw new InvalidOperationException("Section 'Settings' is missing in appsettings.json");

            settings.Validate();
            return settings;
        }

        public static string ResolvePath(string path) =>
            Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);
    }
}