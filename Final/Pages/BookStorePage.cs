using OpenQA.Selenium;
using Final.Core;
using Final.Report;

namespace Final.Pages
{
    public class BookStorePage
    {
        private WebObject _txtSearch = new WebObject(By.Id("searchBox"), "Enter book name to search");
        private WebObject _btnSearch = new WebObject(By.XPath("//button[preceding-sibling::input[@id='searchBox']]"), "Click search");
        private WebObject _bookTitles = new WebObject(By.XPath("//span[contains(@id,'see-book')]"), "Book titles");
        private WebObject _lnkBookName = new WebObject(By.XPath("//a[@href='/books?search=9781449325862']"), "Click Book Name");

        public void EnterBookName(string bookname)
        {
            _txtSearch.EnterText(bookname);
        }
        public void ClickSearch()
        {
            _btnSearch.CLickOnElement();
        }
        public void ClickBookName()
        {
            _lnkBookName.CLickOnElement();
        }

        public void DoSearch(string bookname)
        {
            ExtentReportHelper.LogInfo("Start searching for book");
            EnterBookName(bookname);
            ClickSearch();
        }
        public void GoToBookDetail(string bookname)
        {
            ExtentReportHelper.LogInfo("Start navigating to book detail page");
            DoSearch(bookname);
            ClickBookName();
        }
        public bool AreSearchBooksResultsMatched(string expectedtitle)
        {
            return _bookTitles.AreResultMatched(expectedtitle);
        }
    }
}