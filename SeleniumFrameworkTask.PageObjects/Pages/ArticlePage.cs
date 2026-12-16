using OpenQA.Selenium;

namespace SeleniumFrameworkTask.PageObjects.Pages
{
    public class ArticlePage : EpamPage
    {
        private static readonly By[] TitleLocators =
        {
            By.TagName("h1"),
            By.CssSelector("div.single-section.section:first-child div.text p")
        };

        public ArticlePage(IWebDriver driver) : base(driver) { }

        public string GetTitle()
        {
            string? title = null;

            WaitUntil(() =>
            {
                title = TitleLocators.Select(TryGetText).FirstOrDefault(t => !string.IsNullOrWhiteSpace(t));
                return title != null;
            }, "article title is displayed");

            return title!;
        }
    }
}