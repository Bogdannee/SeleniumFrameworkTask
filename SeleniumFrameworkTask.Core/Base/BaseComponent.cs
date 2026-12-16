using OpenQA.Selenium;

namespace SeleniumFrameworkTask.Core.Base
{
    public abstract class BaseComponent : UiObject
    {
        private readonly By _root;

        protected BaseComponent(IWebDriver driver, By root) : base(driver) => _root = root;

        protected override ISearchContext? Scope =>
            Driver.FindElements(_root).FirstOrDefault(e => e.Displayed);
    }
}