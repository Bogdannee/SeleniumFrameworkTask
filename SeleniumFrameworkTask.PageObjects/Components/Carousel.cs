using OpenQA.Selenium;
using SeleniumFrameworkTask.Core.Base;

namespace SeleniumFrameworkTask.PageObjects.Components
{
    public class Carousel : BaseComponent
    {
        private static readonly By Root = By.CssSelector("div.slider.section:first-child");
        private static readonly By Stage = By.CssSelector("div.owl-stage-outer");
        private static readonly By ActiveSlideTitle = By.CssSelector("div.owl-item.active div.text");
        private static readonly By ActiveSlideReadMore = By.CssSelector("div.owl-item.active a.link-with-bottom-arrow");

        public Carousel(IWebDriver driver) : base(driver, Root) { }

        public void Swipe(int times)
        {
            Logger.Information("Swipe carousel {Times} time(s)", times);

            for (int i = 0; i < times; i++)
            {
                var before = GetActiveSlideTitle();

                DragHorizontally(Stage, ratio: -0.4);

                WaitUntil(
                    () => TryGetText(ActiveSlideTitle) is { } current && current != before,
                    $"active slide changed from '{before}'");
            }
        }

        public string GetActiveSlideTitle() => GetText(ActiveSlideTitle);

        public void ClickReadMore() => ClickAndWaitForUrlChange(ActiveSlideReadMore);
    }
}