using OpenQA.Selenium;
using Final.Core;

namespace Final.Pages
{
    public class HomePage
    {
        private WebObject _lnkBooks = new WebObject(By.XPath("//div[@class='home-content']//a[@href='/books']"), "Select Book Store Application");
        private WebObject _lnkForms = new WebObject(By.XPath("//div[@class='home-content']//a[@href='/forms']"), "Select Forms");
        private WebObject _mnuBookStore = new WebObject(By.XPath("//ul[@class='menu-list']//a[@href='/books']"), "Select Book Store Option");
        private WebObject _mnuPracticeForm = new WebObject(By.XPath("//ul[@class='menu-list']//a[@href='/automation-practice-form']"), "Select Practice Form Option");
        private WebObject _mnuLogin = new WebObject(By.XPath("//ul[@class='menu-list']//a[@href='/login']"), "Select Login Option");
        private WebObject _mnuProfile = new WebObject(By.XPath("//ul[@class='menu-list']//a[@href='/profile']"), "Select Profile Option");
        public void ClickBooks()
        {
            _lnkBooks.CLickOnElement();
        }
        public void ClickForms()
        {
            _lnkForms.CLickOnElement();
        }
        public void ClickBookStore()
        {
            _mnuBookStore.CLickOnElement();
        }
        public void ClickPracticeForm()
        {
            _mnuPracticeForm.CLickOnElement();
        }
        public void ClickLogin()
        {
            _mnuLogin.CLickOnElement();
        }
        public void ClickProfile()
        {
            _mnuProfile.CLickOnElement();
        }
        public void GoToPracticeForm()
        {
            ClickForms();
            ClickPracticeForm();
        }
        public void GoToBookStore()
        {
            ClickBooks();
            ClickBookStore();
        }
        public void GoToLogin()
        {
            ClickBooks();
            ClickLogin();
        }

    }
}