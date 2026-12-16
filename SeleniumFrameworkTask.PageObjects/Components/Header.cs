using OpenQA.Selenium;
using SeleniumFrameworkTask.Core.Base;
using SeleniumFrameworkTask.PageObjects.Pages;

namespace SeleniumFrameworkTask.PageObjects.Components
{
    public class Header : BaseComponent
    {
        private static readonly By Root = By.CssSelector("ul[class*='top-navigation__row']");
        private static readonly By CareersLink = By.XPath(
            ".//a[contains(@class,'top-navigation__item-link') and text()='Careers']");
        private static readonly By InsightsLink = By.XPath(
            ".//a[contains(@class,'top-navigation__item-link') and text()='Insights']");

        public Header(IWebDriver driver) : base(driver, Root) { }

        public CareersPage GoToCareers()
        {
            Click(CareersLink);
            return new CareersPage(Driver);
        }

        public InsightsPage GoToInsights()
        {
            Click(InsightsLink);
            return new InsightsPage(Driver);
        }
    }
}