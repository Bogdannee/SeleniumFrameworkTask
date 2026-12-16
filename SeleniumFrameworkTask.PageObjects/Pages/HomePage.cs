using OpenQA.Selenium;
using SeleniumFrameworkTask.PageObjects.Components;

namespace SeleniumFrameworkTask.PageObjects.Pages
{
    public class HomePage : EpamPage
    {
        public Header Header { get; }
        private static readonly By CodeOfConductLink = By.XPath(
            "//footer//a[contains(normalize-space(), 'Code of Ethical Conduct')]");

        public HomePage(IWebDriver driver) : base(driver)
        {
            Header = new Header(driver);
        }

        public HomePage Open()
        {
            Navigate(string.Empty);
            return this;
        }

        public HomePage DownloadCodeOfConduct()
        {
            ScrollTo(CodeOfConductLink);
            Click(CodeOfConductLink);
            return this;
        }
    }
}