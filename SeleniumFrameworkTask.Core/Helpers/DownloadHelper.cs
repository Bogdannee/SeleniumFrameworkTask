using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Serilog;
using SeleniumFrameworkTask.Core.Config;

namespace SeleniumFrameworkTask.Core.Helpers
{
    public static class DownloadHelper
    {
        private static readonly string[] TempExtensions = { ".crdownload", ".part", ".tmp" };

        public static bool WaitForFile(string downloadDir, string fileName)
        {
            var wait = new DefaultWait<string>(downloadDir)
            {
                Timeout = ConfigManager.Settings.DownloadWait,
                PollingInterval = TimeSpan.FromMilliseconds(500)
            };

            try
            {
                wait.Until(dir => File.Exists(Path.Combine(dir, fileName)) && !HasTempFiles(dir));
                Log.Information("File downloaded: {File}", Path.Combine(downloadDir, fileName));
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                Log.Warning("File '{File}' was not downloaded. Files in folder: {Files}",
                    fileName, ListFiles(downloadDir));
                return false;
            }
        }

        public static string ListFiles(string downloadDir) =>
            Directory.Exists(downloadDir)
                ? string.Join(", ", Directory.GetFiles(downloadDir).Select(Path.GetFileName))
                : "(папка не существует)";

        public static long GetSize(string downloadDir, string fileName) =>
            new FileInfo(Path.Combine(downloadDir, fileName)).Length;

        private static bool HasTempFiles(string dir) =>
            Directory.GetFiles(dir).Any(f =>
                TempExtensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase));
    }
}