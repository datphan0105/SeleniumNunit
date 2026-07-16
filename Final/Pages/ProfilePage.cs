using OpenQA.Selenium;
using Final.Core;
using Final.Report;

namespace Final.Pages
{
    public class ProfilePage
    {
        private WebObject _btnGoToBookStore = new WebObject(By.Id("gotoStore"), "Click Go To Book Store");
        private WebObject _btnDelete = new WebObject(By.XPath("//div[@class='action-buttons']//span[@title='Delete']"), "Click Delete button");
        private WebObject _txtSearch = new WebObject(By.Id("searchBox"), "Enter book name to search");
        private WebObject _btnSearch = new WebObject(By.XPath("//button[preceding-sibling::input[@id='searchBox']]"), "Click search");
        private WebObject _bookTitles = new WebObject(By.XPath("//span[contains(@id,'see-book')]"), "Book titles");
        private WebObject _btnOkSubmit = new WebObject(By.Id("closeSmallModal-ok"), "Submit Delete");

        public void ClickGoToBookStore()
        {
            _btnGoToBookStore.CLickOnElement();
        }
        public void EnterBookName(string bookname)
        {
            _txtSearch.EnterText(bookname);
        }
        public void ClickSearch()
        {
            _btnSearch.CLickOnElement();
        }
        public void ClickDelete()
        {
            _btnDelete.CLickOnElement();
        }
        public void ClickSubmitDelete()
        {
            _btnOkSubmit.CLickOnElement();
        }
        public void DoSearch(string bookname)
        {
            ExtentReportHelper.LogInfo("Start searching for book in profile page");
            EnterBookName(bookname);
            ClickSearch();
        }
        public void AcceptDeleteAlert(string expectedAlert)
        {
            WebObjectExtension.VerifyAndAcceptAlert(expectedAlert);
        }
        public void DoDelete(string bookname)
        {
            ExtentReportHelper.LogInfo("Start deleting book from collection");
            EnterBookName(bookname);
            ClickSearch();
            ClickDelete();
            ClickSubmitDelete();
            AcceptDeleteAlert("Book deleted.");
        }
        public bool DeleteBookIfExists(string bookName)
        {
            DoSearch(bookName);

            if (_bookTitles.AreResultMatched(bookName))
            {
                DoDelete(bookName);
                return true;
            }

            return false;
        }
        public bool IsDeletedBookNotDisplayed(string expectedtitle)
        {
            return !_bookTitles.AreResultMatched(expectedtitle);
        }
    }
}