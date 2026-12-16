using OpenQA.Selenium;
using SeleniumFrameworkTask.Core.Base;

namespace SeleniumFrameworkTask.PageObjects.Components
{
    public class CookieBanner : BaseComponent
    {
        private static readonly By Root = By.Id("onetrust-banner-sdk");
        private static readonly By AcceptButton = By.Id("onetrust-accept-btn-handler");

        public CookieBanner(IWebDriver driver) : base(driver, Root) { }

        public void Accept()
        {
            WaitUntilStable(AcceptButton);
            Click(AcceptButton);

            WaitUntilGone(AcceptButton);
        }
    }
}