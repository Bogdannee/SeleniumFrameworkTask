using System.Collections.Concurrent;
using System.Net;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Serilog;
using SeleniumFrameworkTask.Core.Config;

namespace SeleniumFrameworkTask.Core.Reporting
{
    public static class ReportManager
    {
        private static readonly object Sync = new();
        private static readonly ConcurrentDictionary<string, ExtentTest> Tests = new();
        private static ExtentReports? _extent;

        public static void Init()
        {
            lock (Sync)
            {
                if (_extent != null)
                    return;

                var dir = ConfigManager.ResolvePath(ConfigManager.Settings.ReportPath);
                Directory.CreateDirectory(dir);
                var file = Path.Combine(dir, $"report-{DateTime.Now:yyyyMMdd-HHmmss}.html");

                _extent = new ExtentReports();
                _extent.AttachReporter(new ExtentSparkReporter(file));
                _extent.AddSystemInfo("Browser", ConfigManager.Settings.Browser.ToString());
                _extent.AddSystemInfo("Base URL", ConfigManager.Settings.BaseUrl);

                Log.Information("HTML report: {File}", file);
            }
        }

        public static void StartTest(string testId, string testName)
        {
            lock (Sync)
            {
                Tests[testId] = _extent!.CreateTest(Encode(testName));
            }
        }

        public static void Pass(string message) => Current()?.Pass(Encode(message));

        public static void Fail(string message) => Current()?.Fail(Encode(message));

        public static void FinishTest(string testId, TestStatus status, string? message, string? screenshotPath)
        {
            if (!Tests.TryRemove(testId, out var test))
                return;

            switch (status)
            {
                case TestStatus.Passed:
                    test.Pass("Test passed");
                    break;

                case TestStatus.Failed:
                    var text = Encode(message ?? "Test failed");
                    if (screenshotPath != null && File.Exists(screenshotPath))
                    {
                        var base64 = Convert.ToBase64String(File.ReadAllBytes(screenshotPath));
                        test.Fail(text, MediaEntityBuilder
                            .CreateScreenCaptureFromBase64String(base64, "Screenshot on failure").Build());
                    }
                    else
                    {
                        test.Fail(text);
                    }
                    break;

                case TestStatus.Skipped:
                    test.Skip(Encode(message ?? "Test skipped"));
                    break;

                default:
                    test.Warning(Encode(message ?? status.ToString()));
                    break;
            }

            Flush();
        }

        public static void Flush()
        {
            lock (Sync)
            {
                _extent?.Flush();
            }
        }

        private static ExtentTest? Current() =>
            Tests.TryGetValue(TestContext.CurrentContext.Test.ID, out var test) ? test : null;

        private static string Encode(string text) => WebUtility.HtmlEncode(text);
    }
}