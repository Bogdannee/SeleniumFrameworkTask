using OpenQA.Selenium;
using SeleniumFrameworkTask.Core.Config;

namespace SeleniumFrameworkTask.PageObjects.Pages
{
    public class JobSearchPage : EpamPage
    {
        private static readonly By LocationInput =
            By.CssSelector("div[data-testid='country-dropdown'] input.dropdown__input");
        private static readonly By SelectedLocation =
            By.CssSelector("[data-testid='country-dropdown'] [data-testid='dropdown-value']");
        private static readonly By KeywordInput = By.XPath("//input[@data-testid='search-input']");
        private static readonly By RemoteLabel = By.XPath(
            "//div[not(@data-testid = 'mobile-filter-item')]/fieldset[@aria-labelledby='Workplace type-filter-title']//label[contains(@for, 'checkbox-vacancy_type-Remote')]");
        private static readonly By SearchButton = By.Name("submit_search_box_button");
        private static readonly By LastJobLink = By.CssSelector(
            "div[class^='JobCard_panel_']:last-child a[data-testid='job-card-link']");

        public JobSearchPage(IWebDriver driver) : base(driver) { }

        public JobSearchPage Open()
        {
            Navigate(ConfigManager.Settings.JobSearchUrl);
            return this;
        }

        public bool IsOpened()
        {
            var expectedSegment = new Uri(ConfigManager.Settings.JobSearchUrl)
                .AbsolutePath.TrimEnd('/').Split('/').Last();

            var urlMatches = TryWaitUntil(
                () => new Uri(Driver.Url).AbsolutePath.TrimEnd('/')
                    .EndsWith("/" + expectedSegment, StringComparison.OrdinalIgnoreCase),
                $"URL ends with /{expectedSegment}");

            return urlMatches && IsDisplayed(KeywordInput);
        }

        public JobSearchPage SelectLocation(string location)
        {
            ScrollIntoViewCenter(LocationInput);
            Type(LocationInput, location);
            Click(LocationOption(location));

            WaitUntilTextContains(SelectedLocation, location);
            return this;
        }

        public JobSearchPage SelectRemote()
        {
            Click(RemoteLabel);
            return this;
        }

        public JobSearchPage EnterKeyword(string keyword)
        {
            Type(KeywordInput, keyword);
            return this;
        }

        public JobSearchPage ClearKeyword()
        {
            Clear(KeywordInput);
            return this;
        }

        public string GetKeywordValue() => GetAttribute(KeywordInput, "value");

        public JobSearchPage ClickSearch()
        {
            Click(SearchButton);
            return this;
        }

        public bool IsLastJobDisplayed() => IsDisplayed(LastJobLink);

        public JobSearchPage ScrollToLastJob()
        {
            ScrollTo(LastJobLink);
            return this;
        }

        public JobDetailsPage OpenLastJob()
        {
            ClickAndWaitForUrlChange(LastJobLink);
            WaitUntilGone(LastJobLink);

            return new JobDetailsPage(Driver);
        }

        private static By LocationOption(string location) => By.XPath(
            $"//div[@role='listbox']//div[@role='option' and contains(., '{location}')]");
    }
}