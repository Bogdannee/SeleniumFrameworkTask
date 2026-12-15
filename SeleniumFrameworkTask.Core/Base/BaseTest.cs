using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using Serilog;
using SeleniumFrameworkTask.Core.Config;
using SeleniumFrameworkTask.Core.Drivers;
using SeleniumFrameworkTask.Core.Logging;
using SeleniumFrameworkTask.Core.Reporting;   // NEW

namespace SeleniumFrameworkTask.Core.Base
{
    // Общий предок всех тестовых классов: драйвер, логи, отчёт, скриншот при падении
    public abstract class BaseTest
    {
        private IWebDriver? _driver;

        // Драйвер нужен только для создания страниц: new HomePage(Driver)
        protected IWebDriver Driver =>
            _driver ?? throw new InvalidOperationException("Driver is not initialized");

        // Уникальная папка загрузок текущего теста
        protected string DownloadDir { get; private set; } = string.Empty;

        protected ILogger Logger => Log.ForContext(GetType());

        [OneTimeSetUp]
        public void BaseOneTimeSetUp()
        {
            // Повторные вызовы из других тестовых классов безопасны
            LoggerSetup.Init();
            ReportManager.Init();   // NEW
        }

        [SetUp]
        public void BaseSetUp()
        {
            var settings = ConfigManager.Settings;
            var test = TestContext.CurrentContext.Test;

            Logger.Information("===== Test started: {Test} (browser: {Browser}) =====", test.Name, settings.Browser);
            ReportManager.StartTest(test.ID, test.Name);   // NEW

            DownloadDir = Path.Combine(
                ConfigManager.ResolvePath(settings.DownloadPath), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(DownloadDir);

            _driver = DriverFactory.Create(settings.Browser, DownloadDir);
        }

        [TearDown]
        public void BaseTearDown()
        {
            var result = TestContext.CurrentContext.Result;
            var test = TestContext.CurrentContext.Test;
            string? screenshotPath = null;

            try
            {
                // Скриншот делаем ДО закрытия браузера, иначе страницы уже не будет
                if (result.Outcome.Status == TestStatus.Failed && _driver != null)
                    screenshotPath = TakeScreenshot(test.Name);
            }
            finally
            {
                if (result.Outcome.Status == TestStatus.Failed)
                    Logger.Error("===== Test finished: {Test} — FAILED: {Message} =====", test.Name, result.Message);
                else
                    Logger.Information("===== Test finished: {Test} — {Status} =====", test.Name, result.Outcome.Status);

                // NEW: итог и скриншот в HTML-отчёт
                ReportManager.FinishTest(test.ID, result.Outcome.Status, result.Message, screenshotPath);

                CloseDriver();
                DeleteDownloadDir();
            }
        }

        // Возвращает путь к файлу или null. Любая ошибка внутри глотается:
        // диагностика не должна скрывать настоящую причину падения теста
        private string? TakeScreenshot(string testName)
        {
            try
            {
                var dir = ConfigManager.ResolvePath(ConfigManager.Settings.ScreenshotPath);
                Directory.CreateDirectory(dir);

                // В имени теста бывают кавычки и другие символы, недопустимые в имени файла
                var invalid = Path.GetInvalidFileNameChars();
                var safeName = string.Concat(testName.Select(c => invalid.Contains(c) ? '_' : c));
                if (safeName.Length > 80)
                    safeName = safeName[..80];

                var path = Path.Combine(dir, $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(path);

                Logger.Information("Screenshot saved: {Path}. URL at failure: {Url}", path, Driver.Url);
                TestContext.AddTestAttachment(path, "Screenshot on failure");
                return path;
            }
            catch (Exception ex)
            {
                Logger.Warning(ex, "Could not take a screenshot");
                return null;
            }
        }

        private void CloseDriver()
        {
            try
            {
                _driver?.Quit();
                _driver?.Dispose();
            }
            catch (Exception ex)
            {
                Logger.Warning(ex, "Error while closing the driver");
            }
            finally
            {
                _driver = null;
            }
        }

        private void DeleteDownloadDir()
        {
            try
            {
                if (Directory.Exists(DownloadDir))
                    Directory.Delete(DownloadDir, recursive: true);
            }
            catch (Exception ex)
            {
                // Файл мог быть ещё занят браузером: не роняем тест из-за уборки
                Logger.Warning(ex, "Could not delete download dir {Dir}", DownloadDir);
            }
        }
    }
}