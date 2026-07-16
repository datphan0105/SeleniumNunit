using Final.Report;
using Final.Utils;

namespace Final.Tests
{
    [SetUpFixture]
    public class TestRunSetup
    {
        [OneTimeSetUp]
        public void BeforeAllTests()
        {
            ConfigurationUtils.ReadConfiguration("Configurations\\appsettings.json");
            string projectPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
            string reportPath = Path.Combine(projectPath, "TestResults", "index.html");
            ExtentReportHelper.InitializeReport(reportPath);
        }

        [OneTimeTearDown]
        public void AfterAllTests()
        {
            ExtentReportHelper.Flush();
        }
    }
}