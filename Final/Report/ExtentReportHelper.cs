using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework.Interfaces;

namespace Final.Report
{
    public class ExtentReportHelper
    {
        static AventStack.ExtentReports.ExtentReports ExtentManager;
        [ThreadStatic]
        public static ExtentTest ExtentTest;
         [ThreadStatic]
        public static ExtentTest Node;
        public static void InitializeReport(string reportPath, string hostName, string environment, string browser)
        {
            ExtentHtmlReporter htmlReporter = new ExtentHtmlReporter(reportPath);
            ExtentManager = new AventStack.ExtentReports.ExtentReports();
            ExtentManager.AttachReporter(htmlReporter);
            ExtentManager.AddSystemInfo("Host Name", hostName);
            ExtentManager.AddSystemInfo("Environment",environment);
            ExtentManager.AddSystemInfo("Browser", browser);
            Console.WriteLine("Initialize report");
        }
        public static  void Flush()
        {
            Console.WriteLine("Before flush");
            ExtentManager.Flush();
            Console.WriteLine("After flush");
        }
        public static void CreateTest(string name)
        {
            ExtentTest = ExtentManager.CreateTest(name);;
            Console.WriteLine("Create test");
        }
        public static void CreateNode(string name)
        {
            Node = ExtentTest.CreateNode(name);
            Console.WriteLine("Create node");
        }
        public static void CreateTestResult(TestStatus status, string stacktrace, string className,string testName)
        {
            Status logstatus;
            switch (status)
            {
                case TestStatus.Failed:
                    logstatus = Status.Fail;
                    Node.Fail("#Test Name: "+ testName + "#Status: "+ logstatus + stacktrace);
                    break;
                case TestStatus.Inconclusive:
                    logstatus = Status.Warning;
                    Node.Log( logstatus,"#Test Name: "+ testName + "#Status: "+ logstatus);
                    break;
                case TestStatus.Skipped:
                    logstatus = Status.Skip;
                    Node.Skip("#Test Name: "+ testName + "#Status: "+ logstatus);
                    break;
                case TestStatus.Passed:
                    logstatus = Status.Pass;
                    Node.Log(logstatus, "#Test Name: "+ testName + "#Status: "+ logstatus);
                    break;
            }
        }

       public static void InitializeReport(string reportPath)
        {
            string folderPath = Path.GetDirectoryName(reportPath)!;
            Directory.CreateDirectory(folderPath);
            InitializeReport(
                reportPath,
                "Localhost",
                "QA",
                "Chrome"
            );
        }
        public static void LogInfo(string message)
        {
            Node.Info(message);
        }
        public static void LogPass(string message)
        {
            Node.Pass(message);
        }
        public static void LogFail(string message)
        {
            Node.Fail(message);
        }
    }
}