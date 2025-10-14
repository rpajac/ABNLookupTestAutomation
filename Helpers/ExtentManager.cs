using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;

namespace ABNLookupAutomation.Helpers
{
    public static class ExtentManager
    {
        private static ExtentReports _extent;
        private static ExtentTest _test;
        private static ExtentSparkReporter _sparkReporter;
        private static readonly string ReportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", $"ExtentReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");

        public static void CreateReport()
        {
            if (_extent == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));

                _sparkReporter = new ExtentSparkReporter(ReportPath);
                _sparkReporter.Config.DocumentTitle = "Automation Report";
                _sparkReporter.Config.ReportName = "ABN Lookup - Dummy Tests";

                _extent = new ExtentReports();
                _extent.AttachReporter(_sparkReporter);
            }
        }

        public static void CreateTest(string testName)
        {
            _test = _extent.CreateTest(testName);
        }

        public static void LogStep(string message)
        {
            _test.Info(message);
        }

        public static void LogPass(string message)
        {
            _test.Pass(message);
        }

        public static void LogFail(string message)
        {
            _test.Fail(message);
        }

        public static void FlushReport()
        {
            _extent.Flush();
        }
        public static void AddScreenCaptureToReport(string screenshotPath)
        {
            _test.AddScreenCaptureFromPath(screenshotPath);
        }

    }
}
