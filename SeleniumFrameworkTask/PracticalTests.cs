using NUnit.Framework;
using SeleniumFrameworkTask.Core.Assertions;
using SeleniumFrameworkTask.Core.Base;
using SeleniumFrameworkTask.Core.Helpers;
using SeleniumFrameworkTask.PageObjects.Pages;

namespace SeleniumFrameworkTask
{
    [TestFixture]
    public class PracticalTests : BaseTest
    {
        // Home -> Careers -> Job search
        private JobSearchPage OpenJobSearchPageViaNavigation()
        {
            var home = new HomePage(Driver).Open();
            home.Cookies.Accept();

            var searchPage = home.Header.GoToCareers().StartSearch();
            searchPage.Cookies.Accept();
            return searchPage;
        }

        private JobSearchPage OpenJobSearchPage()
        {
            var searchPage = new JobSearchPage(Driver).Open();
            searchPage.Cookies.Accept();
            return searchPage;
        }

        [Test]
        public void Navigation_To_Job_Search_Page_Test()
        {
            var searchPage = OpenJobSearchPageViaNavigation();

            Verify.That(searchPage.IsOpened(), Is.True,
                $"Job search page was not opened. Actual URL: {searchPage.CurrentUrl}");
        }

        [TestCase("temporary text", "Automation")]
        public void Keyword_Input_Can_Be_Cleared_Test(string temporaryText, string keyword)
        {
            var searchPage = OpenJobSearchPage();

            searchPage.EnterKeyword(temporaryText).ClearKeyword();
            Verify.That(searchPage.GetKeywordValue(), Is.Empty, "Keyword field should be empty after Clear");

            searchPage.EnterKeyword(keyword);
            Verify.That(searchPage.GetKeywordValue(), Is.EqualTo(keyword),
                "Keyword field should contain the typed keyword");
        }

        [TestCase("Ukraine", "C#")]
        public void Job_Search_Shows_Results_Test(string location, string keyword)
        {
            var searchPage = OpenJobSearchPage()
                .SelectLocation(location)
                .SelectRemote()
                .EnterKeyword(keyword)
                .ClickSearch();

            Verify.That(searchPage.IsLastJobDisplayed(), Is.True,
                "Filtered job cards should be displayed");
        }

        [TestCase("All", "Automation")]
        public void All_Steps_Test(string location, string keyword)
        {
            var jobPage = OpenJobSearchPage()
                .SelectLocation(location)
                .SelectRemote()
                .EnterKeyword(keyword)
                .ClickSearch()
                .ScrollToLastJob()
                .OpenLastJob();

            Verify.That(jobPage.GetMainText(), Does.Contain(keyword).IgnoreCase,
                $"Keyword '{keyword}' should be on the job page. URL: {jobPage.CurrentUrl}");
        }

        [TestCase("Code_of_Ethical_Conduct.pdf")]
        public void File_Download_Test(string expectedFileName)
        {
            var home = new HomePage(Driver).Open();
            home.Cookies.Accept();
            home.DownloadCodeOfConduct();

            var downloaded = DownloadHelper.WaitForFile(DownloadDir, expectedFileName);

            Verify.That(downloaded, Is.True,
                $"File '{expectedFileName}' should be downloaded. Files in folder: {DownloadHelper.ListFiles(DownloadDir)}");

            if (downloaded)
                Verify.That(DownloadHelper.GetSize(DownloadDir, expectedFileName), Is.GreaterThan(0),
                    "Downloaded file should not be empty");
        }

        [TestCase(1)]
        [TestCase(2)]
        public void Article_Title_Matches_Carousel_Test(int swipes)
        {
            var home = new HomePage(Driver).Open();
            home.Cookies.Accept();

            var insights = home.Header.GoToInsights().SwipeCarousel(swipes);

            var titleInCarousel = insights.GetActiveSlideTitle();
            var article = insights.OpenActiveArticle();

            Verify.That(article.GetTitle(), Is.EqualTo(titleInCarousel).IgnoreCase,
                "Article title should match the title noted in the carousel");
        }
    }
}