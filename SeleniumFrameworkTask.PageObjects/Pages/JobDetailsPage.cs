using OpenQA.Selenium;

namespace SeleniumFrameworkTask.PageObjects.Pages
{
    public class JobDetailsPage : EpamPage
    {
        private static readonly By MainContent = By.TagName("main");

        public JobDetailsPage(IWebDriver driver) : base(driver) { }

        public string GetMainText() => GetText(MainContent);
    }
}