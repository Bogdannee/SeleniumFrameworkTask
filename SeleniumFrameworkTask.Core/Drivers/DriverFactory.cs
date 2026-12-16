using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using Serilog;
using SeleniumFrameworkTask.Core.Config;

namespace SeleniumFrameworkTask.Core.Drivers
{
    public static class DriverFactory
    {
        public static IWebDriver Create(BrowserType browser, string downloadDir)
        {
            Log.Information("Creating {Browser} driver, download dir: {Dir}", browser, downloadDir);

            IWebDriver driver = browser switch
            {
                BrowserType.Chrome => new ChromeDriver(ChromeSettings(downloadDir)),
                BrowserType.Edge => new EdgeDriver(EdgeSettings(downloadDir)),
                BrowserType.Firefox => new FirefoxDriver(FirefoxSettings(downloadDir)),
                _ => throw new ArgumentOutOfRangeException(nameof(browser), browser, "Unsupported browser")
            };

            try
            {
                driver.Manage().Window.Maximize();
                driver.Manage().Timeouts().ImplicitWait = ConfigManager.Settings.ImplicitWait;
            }
            catch
            {
                driver.Quit();
                throw;
            }

            return driver;
        }

        private static ChromeOptions ChromeSettings(string downloadDir)
        {
            var options = new ChromeOptions();
            options.AddUserProfilePreference("download.default_directory", downloadDir);
            options.AddUserProfilePreference("download.prompt_for_download", false);
            options.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
            return options;
        }

        private static EdgeOptions EdgeSettings(string downloadDir)
        {
            var options = new EdgeOptions();
            options.AddUserProfilePreference("download.default_directory", downloadDir);
            options.AddUserProfilePreference("download.prompt_for_download", false);
            options.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
            return options;
        }

        private static FirefoxOptions FirefoxSettings(string downloadDir)
        {
            var options = new FirefoxOptions();
            options.SetPreference("browser.download.folderList", 2);
            options.SetPreference("browser.download.dir", downloadDir);
            options.SetPreference("browser.download.useDownloadDir", true);
            options.SetPreference("browser.helperApps.neverAsk.saveToDisk", "application/pdf");
            options.SetPreference("pdfjs.disabled", true);
            return options;
        }
    }
}