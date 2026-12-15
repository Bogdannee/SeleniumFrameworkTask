using OpenQA.Selenium;
using SeleniumFrameworkTask.Core.Config;

namespace SeleniumFrameworkTask.Core.Base
{
    // Страница ищет элементы по всему документу
    public abstract class BasePage : UiObject
    {
        protected BasePage(IWebDriver driver) : base(driver) { }

        protected override ISearchContext? Scope => Driver;

        // Адрес можно передать относительный (к BaseUrl) или абсолютный
        protected void Navigate(string pathOrUrl)
        {
            var url = new Uri(new Uri(ConfigManager.Settings.BaseUrl), pathOrUrl).ToString();
            Logger.Information("Navigate to {Url}", url);
            Driver.Url = url;
        }

        // Тесты не должны трогать driver.Url, поэтому адрес отдаёт страница
        public string CurrentUrl => Driver.Url;
    }
}