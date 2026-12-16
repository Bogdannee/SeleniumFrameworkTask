using OpenQA.Selenium;

namespace SeleniumFrameworkTask.PageObjects.Pages
{
    public class CareersPage : EpamPage
    {
        private static readonly By StartSearchButton =
            By.CssSelector("div.pinned-button div[data-gtm-category='job_search_redirect']");

        public CareersPage(IWebDriver driver) : base(driver) { }

        public JobSearchPage StartSearch()
        {
            Click(StartSearchButton);
            return new JobSearchPage(Driver);
        }
    }
}