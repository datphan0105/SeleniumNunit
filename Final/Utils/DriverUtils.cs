using Final.Core;
using OpenQA.Selenium;

namespace Final.Utils
{
    public class DriverUtils
    {
        public static void MaximizeWindow()
        {
            BrowserFactory.GetWebDriver().Manage().Window.Maximize();
        }
        public static void GoToUrl(string url)
        {

            BrowserFactory.GetWebDriver().Navigate().GoToUrl(url);
        }
    }
}