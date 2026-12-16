using OpenQA.Selenium;
using SeleniumFrameworkTask.PageObjects.Components;

namespace SeleniumFrameworkTask.PageObjects.Pages
{
    public class InsightsPage : EpamPage
    {
        public Carousel Carousel { get; }

        public InsightsPage(IWebDriver driver) : base(driver)
        {
            Carousel = new Carousel(driver);
        }

        public InsightsPage SwipeCarousel(int times)
        {
            Carousel.Swipe(times);
            return this;
        }

        public string GetActiveSlideTitle() => Carousel.GetActiveSlideTitle();

        public ArticlePage OpenActiveArticle()
        {
            Carousel.ClickReadMore();
            return new ArticlePage(Driver);
        }
    }
}