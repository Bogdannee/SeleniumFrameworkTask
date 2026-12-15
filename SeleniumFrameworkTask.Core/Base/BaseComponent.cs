using OpenQA.Selenium;

namespace SeleniumFrameworkTask.Core.Base
{
    // Компонент ищет элементы только внутри своего корня
    public abstract class BaseComponent : UiObject
    {
        private readonly By _root;

        protected BaseComponent(IWebDriver driver, By root) : base(driver) => _root = root;

        // Корень ищем заново при каждом обращении: сохранённый элемент мог бы устареть.
        // Берём первую ВИДИМУЮ копию (например, обычный и sticky-вариант блока)
        protected override ISearchContext? Scope =>
            Driver.FindElements(_root).FirstOrDefault(e => e.Displayed);
    }
}