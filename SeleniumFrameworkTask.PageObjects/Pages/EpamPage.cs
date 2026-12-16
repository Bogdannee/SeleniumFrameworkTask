using OpenQA.Selenium;
using SeleniumFrameworkTask.Core.Base;
using SeleniumFrameworkTask.PageObjects.Components;

namespace SeleniumFrameworkTask.PageObjects.Pages
{
    public abstract class EpamPage : BasePage
    {
        public CookieBanner Cookies { get; }

        protected EpamPage(IWebDriver driver) : base(driver)
        {
            Cookies = new CookieBanner(driver);
        }
    }
}