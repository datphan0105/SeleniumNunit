using OpenQA.Selenium;
using Final.Core;
using Final.Report;

namespace Final.Pages
{
    public class BookDetailPage
    {
        private WebObject _btnAddToCollection = new WebObject(By.XPath("//button[text()='Add To Your Collection']"), "Click Add To Collection");

        public void ClickAddToCollection()
        {
            _btnAddToCollection.CLickOnElement();
        }
        public void AcceptAddAlert(string expectedAlert)
        {
            WebObjectExtension.VerifyAndAcceptAlert(expectedAlert);
        }
        public void AddBookToCollection()
        {
            ExtentReportHelper.LogInfo("Start adding book to collection");
            ClickAddToCollection();
            AcceptAddAlert("Book added to your collection.");
        }
        
    }
}