using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Serilog;
using SeleniumFrameworkTask.Core.Config;

namespace SeleniumFrameworkTask.Core.Base
{
    // Общий предок страниц и компонентов: ВСЕ действия с Selenium проходят только здесь.
    // Страницы и компоненты работают с локаторами (By) и не видят IWebElement
    public abstract class UiObject
    {
        protected readonly IWebDriver Driver;
        // SourceContext в логе = имя класса, поэтому видно, кто выполнил действие
        protected readonly ILogger Logger;
        private readonly WebDriverWait _wait;

        protected UiObject(IWebDriver driver)
        {
            Driver = driver;
            Logger = Log.ForContext(GetType());

            // Единственное место с логикой ожидания. Игнорируем только stale:
            // условия всегда ищут элемент заново, поэтому это безопасно
            _wait = new WebDriverWait(driver, ConfigManager.Settings.ExplicitWait);
            _wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        }

        // Где искать: у страницы весь документ, у компонента его корень.
        // null = область ещё не появилась, ожидание продолжается
        protected abstract ISearchContext? Scope { get; }

        // ---------- Действия (каждое пишет в лог) ----------

        protected void Click(By locator)
        {
            Logger.Information("Click {Locator}", locator);
            // Ждём состояния (виден и доступен), клик делаем отдельным шагом, не внутри Until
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

        // Ответ «есть/нет» вместо исключения: для проверок в тестах
        protected bool IsDisplayed(By locator)
        {
            try { WaitVisible(locator); return true; }
            catch (WebDriverTimeoutException) { return false; }
        }

        // ---------- Прокрутка и жесты ----------

        // Прокрутка колесом мыши через Actions API
        protected void ScrollTo(By locator)
        {
            Logger.Information("Scroll to {Locator}", locator);
            new Actions(Driver).ScrollToElement(WaitPresent(locator)).Perform();
        }

        // Элемент в центр экрана без плавной прокрутки (нужно для react-select)
        protected void ScrollIntoViewCenter(By locator)
        {
            Logger.Information("ScrollIntoView {Locator}", locator);
            ((IJavaScriptExecutor)Driver).ExecuteScript(
                "arguments[0].scrollIntoView({block: 'center'});", WaitPresent(locator));
        }

        // Зажать ЛКМ и тянуть по горизонтали: ratio — доля ширины элемента, минус = влево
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

        // ---------- Ожидания состояний ----------

        // Ждёт произвольное условие, например «слайд сменился»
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

        // ---------- Приватный поиск (наружу не виден) ----------

        private IWebElement WaitPresent(By locator) =>
            _wait.Until(_ => Scope?.FindElements(locator).FirstOrDefault())!;

        private IWebElement WaitVisible(By locator) =>
            _wait.Until(_ => Scope?.FindElements(locator).FirstOrDefault(e => e.Displayed))!;

        private IWebElement WaitClickable(By locator) =>
            _wait.Until(_ => Scope?.FindElements(locator).FirstOrDefault(e => e.Displayed && e.Enabled))!;
    }
}