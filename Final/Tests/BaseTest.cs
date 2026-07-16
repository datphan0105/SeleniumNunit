using Final.Utils;
using Final.Core;
using Final.Report;

namespace Final.Tests
{
    public class BaseTest
    {
        [SetUp]
        public void BaseSetup()
        {
            ExtentReportHelper.CreateTest(TestContext.CurrentContext.Test.ClassName ?? "");
            ExtentReportHelper.CreateNode(TestContext.CurrentContext.Test.Name);
            BrowserFactory.InitializeDriver(ConfigurationUtils.GetConfigurationByKey("Browser"));
            DriverUtils.MaximizeWindow();
            DriverUtils.GoToUrl(ConfigurationUtils.GetConfigurationByKey("TestUrl"));
        }
        [TearDown]
        public void BaseTearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var stackTrace = string.IsNullOrEmpty(TestContext.CurrentContext.Result.StackTrace) ? "" : string.Format("{0}", TestContext.CurrentContext.Result.StackTrace);
            ExtentReportHelper.CreateTestResult(status, stackTrace, TestContext.CurrentContext.Test.ClassName ?? "", TestContext.CurrentContext.Test.Name);
            BrowserFactory.QuitDriver();
        }
    }
}