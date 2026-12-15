using NUnit.Framework;
using SeleniumFrameworkTask.Core.Assertions;
using SeleniumFrameworkTask.Core.Base;
using SeleniumFrameworkTask.Core.Config;

namespace SeleniumFrameworkTask
{
    [TestFixture]
    public class SmokeTests : BaseTest
    {
        [Test]
        public void Browser_Opens_Base_Url()
        {
            Driver.Url = ConfigManager.Settings.BaseUrl;

            var expectedHost = new Uri(ConfigManager.Settings.BaseUrl).Host;
            Verify.That(Driver.Url, Does.Contain(expectedHost), "Browser should open the base URL");
        }

        // Запускается только вручную: проверяет скриншот, лог и отчёт при падении
        [Test, Explicit("Намеренно падает")]
        public void Failing_Test_Takes_Screenshot()
        {
            Driver.Url = ConfigManager.Settings.BaseUrl;
            Verify.That(Driver.Title, Is.EqualTo("Wrong title"), "Page title should match");
        }
    }
}