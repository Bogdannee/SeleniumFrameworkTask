using OpenQA.Selenium;
using SeleniumFrameworkTask.Core.Config;

namespace SeleniumFrameworkTask.Core.Base
{
    public abstract class BasePage : UiObject
    {
        protected BasePage(IWebDriver driver) : base(driver) { }

        protected override ISearchContext? Scope => Driver;

        protected void Navigate(string pathOrUrl)
        {
            var url = new Uri(new Uri(ConfigManager.Settings.BaseUrl), pathOrUrl).ToString();
            Logger.Information("Navigate to {Url}", url);
            Driver.Url = url;
        }

        public string CurrentUrl => Driver.Url;
    }
}