using OpenQA.Selenium;
using Final.Core;
using Final.Report;

namespace Final.Pages
{
    public class LoginPage
    {
        private WebObject _txtUserName = new WebObject(By.Id("userName"), "Enter username");
        private WebObject _txtPassWord = new WebObject(By.Id("password"), "Enter password");
        private WebObject _btnLogin = new WebObject(By.Id("login"), "Click login");

        public void EnterUserName(string username)
        {
            _txtUserName.EnterText(username);
        }
        public void EnterPassWord(string password)
        {
            _txtPassWord.EnterText(password);
        }
        public void ClickLogin()
        {
            _btnLogin.CLickOnElement();
        }
        public void DoLogin(string username, string password)
        {
            ExtentReportHelper.LogInfo("Start login with valid credentials");
            EnterUserName(username);
            EnterPassWord(password);
            ClickLogin();
        }
    }
}