using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Final.Report;

namespace Final.Core
{
    public static class WebObjectExtension
    {

        public static WebDriverWait Wait => new WebDriverWait(BrowserFactory.GetWebDriver(), TimeSpan.FromSeconds(10));
        public static IWebElement WaitForElementToBeVisible(this WebObject webObject)
        {
            Wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            return Wait.Until(ExpectedConditions.ElementIsVisible(webObject.By));
        }
        public static IWebElement WaitForElementToBeClickable(this WebObject webObject)
        {
            Wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            return Wait.Until(ExpectedConditions.ElementToBeClickable(webObject.By));
        }
        public static bool IsElementDisplayed(this WebObject webObject)
        {
            return WaitForElementToBeVisible(webObject).Displayed;
        }
        //action on element
        public static void CLickOnElement(this WebObject webObject)
        {
            var element = WaitForElementToBeClickable(webObject);
            ExtentReportHelper.LogInfo("Click on element" + webObject.Name);
            element.Click();
        }
        public static void EnterText(this WebObject webObject, string text)
        {
            var element = WaitForElementToBeVisible(webObject);
            ExtentReportHelper.LogInfo("Enter text '" + text + "' into element: " + webObject.Name);
            element.Clear();
            element.SendKeys(text);
        }
        public static string GetText(this WebObject webObject)
        {
            var element = WaitForElementToBeVisible(webObject);
            return element.Text.Trim();
        }
        public static bool AreResultMatched(this WebObject webObject, string expectedTitle)
        {
            try
            {
                return Wait.Until(driver =>
                {
                    var elements = driver.FindElements(webObject.By);

                    return elements.Any(element =>
                        element.Text.Trim()
                            .Contains(expectedTitle,
                                StringComparison.OrdinalIgnoreCase));
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }
        public static void VerifyAndAcceptAlert(string expectedMessage)
        {
            IAlert alert = Wait.Until(ExpectedConditions.AlertIsPresent());

            Assert.That(
                alert.Text.Trim(),
                Is.EqualTo(expectedMessage));

            alert.Accept();
        }
    }
}