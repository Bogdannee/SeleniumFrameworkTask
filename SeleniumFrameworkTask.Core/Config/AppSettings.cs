namespace SeleniumFrameworkTask.Core.Config
{
    // Строго типизированные настройки. Свойства с set читаются из JSON,
    // свойства только с get (TimeSpan) вычисляются и из JSON не читаются
    public sealed class AppSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string JobSearchUrl { get; set; } = string.Empty;
        public BrowserType Browser { get; set; }

        public int ImplicitWaitSeconds { get; set; }
        public int ExplicitWaitSeconds { get; set; }
        public int DownloadWaitSeconds { get; set; }

        public string DownloadPath { get; set; } = string.Empty;
        public string ScreenshotPath { get; set; } = string.Empty;
        public string LogPath { get; set; } = string.Empty;
        public string ReportPath { get; set; } = string.Empty;

        public TimeSpan ImplicitWait => TimeSpan.FromSeconds(ImplicitWaitSeconds);
        public TimeSpan ExplicitWait => TimeSpan.FromSeconds(ExplicitWaitSeconds);
        public TimeSpan DownloadWait => TimeSpan.FromSeconds(DownloadWaitSeconds);

        // Проверяем конфиг сразу при загрузке: ошибка должна быть понятной и ранней
        public void Validate()
        {
            RequireAbsoluteUrl(BaseUrl, nameof(BaseUrl));
            RequireAbsoluteUrl(JobSearchUrl, nameof(JobSearchUrl));

            RequirePositive(ImplicitWaitSeconds, nameof(ImplicitWaitSeconds));
            RequirePositive(ExplicitWaitSeconds, nameof(ExplicitWaitSeconds));
            RequirePositive(DownloadWaitSeconds, nameof(DownloadWaitSeconds));

            RequireNotEmpty(DownloadPath, nameof(DownloadPath));
            RequireNotEmpty(ScreenshotPath, nameof(ScreenshotPath));
            RequireNotEmpty(LogPath, nameof(LogPath));
            RequireNotEmpty(ReportPath, nameof(ReportPath));
        }

        private static void RequireAbsoluteUrl(string value, string name)
        {
            if (!Uri.TryCreate(value, UriKind.Absolute, out _))
                throw new InvalidOperationException($"Settings:{name} must be an absolute URL. Actual: '{value}'");
        }

        private static void RequirePositive(int value, string name)
        {
            if (value <= 0)
                throw new InvalidOperationException($"Settings:{name} must be greater than 0. Actual: {value}");
        }

        private static void RequireNotEmpty(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"Settings:{name} must not be empty.");
        }
    }
}