using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Serilog;
using SeleniumFrameworkTask.Core.Config;
using System.Drawing;

namespace SeleniumFrameworkTask.Core.Base
{

    public abstract class UiObject
    {
        protected readonly IWebDriver Driver;
        protected readonly ILogger Logger;
        private readonly WebDriverWait _wait;

        protected UiObject(IWebDriver driver)
        {
            Driver = driver;
            Logger = Log.ForContext(GetType());

            _wait = new WebDriverWait(driver, ConfigManager.Settings.ExplicitWait);
            _wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        }

        protected abstract ISearchContext? Scope { get; }

        protected void Click(By locator)
        {
            Logger.Information("Click {Locator}", locator);
            WaitClickable(locator).Click();
        }

        protected void Type(By locator, string text)
        {
            Logger.Information("Type '{Text}' into {Locator}", text, locator);
            WaitVisible(locator).SendKeys(text);
        }

        protected void Clear(By locator)
        {
            Logger.Information("Clear {Locator}", locator);
            WaitVisible(locator).Clear();
        }

        protected string GetText(By locator)
        {
            var text = WaitVisible(locator).Text.Trim();
            Logger.Debug("GetText {Locator} = '{Text}'", locator, text);
            return text;
        }

        protected string GetAttribute(By locator, string name)
        {
            var value = WaitVisible(locator).GetAttribute(name) ?? string.Empty;
            Logger.Debug("GetAttribute {Name} of {Locator} = '{Value}'", name, locator, value);
            return value;
        }

        protected bool IsDisplayed(By locator)
        {
            try { WaitVisible(locator); return true; }
            catch (WebDriverTimeoutException) { return false; }
        }

        protected void ScrollTo(By locator)
        {
            Logger.Information("Scroll to {Locator}", locator);
            new Actions(Driver).ScrollToElement(WaitPresent(locator)).Perform();
        }

        protected void ScrollIntoViewCenter(By locator)
        {
            Logger.Information("ScrollIntoView {Locator}", locator);
            ((IJavaScriptExecutor)Driver).ExecuteScript(
                "arguments[0].scrollIntoView({block: 'center'});", WaitPresent(locator));
        }

        protected void DragHorizontally(By locator, double ratio, int steps = 8)
        {
            Logger.Information("Drag {Locator} by {Ratio} of width", locator, ratio);
            var element = WaitVisible(locator);
            int stepSize = (int)(element.Size.Width * ratio / steps);

            var actions = new Actions(Driver).MoveToElement(element).ClickAndHold();
            for (int i = 0; i < steps; i++)
                actions.MoveByOffset(stepSize, 0);
            actions.Release().Perform();
        }

        protected void WaitUntil(Func<bool> condition, string description)
        {
            Logger.Debug("Wait until: {Description}", description);
            _wait.Until(_ => condition());
        }

        protected void WaitUntilGone(By locator)
        {
            Logger.Debug("Wait until gone: {Locator}", locator);
            _wait.Until(_ => Scope?.FindElements(locator).Any(e => e.Displayed) != true);
        }

        protected void WaitUntilTextContains(By locator, string text)
        {
            Logger.Debug("Wait until {Locator} text contains '{Text}'", locator, text);
            _wait.Until(_ => Scope?.FindElements(locator)
                .FirstOrDefault(e => e.Displayed)?.Text
                .Contains(text, StringComparison.OrdinalIgnoreCase) == true);
        }

        protected void ClickAndWaitForUrlChange(By locator)
        {
            var urlBefore = Driver.Url;

            Click(locator);

            WaitUntil(() => Driver.Url != urlBefore, "URL changed after click");
        }

        protected string? TryGetText(By locator) =>
            Scope?.FindElements(locator).FirstOrDefault(e => e.Displayed)?.Text.Trim();

        protected void WaitUntilStable(By locator)
        {
            Logger.Debug("Wait until stable: {Locator}", locator);
            Point? previous = null;

            _wait.Until(_ =>
            {
                var element = Scope?.FindElements(locator).FirstOrDefault(e => e.Displayed);
                if (element == null)
                {
                    previous = null;
                    return false;
                }

                var current = element.Location;
                var stable = previous.HasValue && previous.Value == current;
                previous = current;
                return stable;
            });
        }

        protected bool TryWaitUntil(Func<bool> condition, string description)
        {
            try
            {
                WaitUntil(condition, description);
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                Logger.Warning("Condition was not met: {Description}", description);
                return false;
            }
        }

        private IWebElement WaitPresent(By locator) =>
            _wait.Until(_ => Scope?.FindElements(locator).FirstOrDefault())!;

        private IWebElement WaitVisible(By locator) =>
            _wait.Until(_ => Scope?.FindElements(locator).FirstOrDefault(e => e.Displayed))!;

        private IWebElement WaitClickable(By locator) =>
            _wait.Until(_ => Scope?.FindElements(locator).FirstOrDefault(e => e.Displayed && e.Enabled))!;
    }
}