using ABNLookupAutomation.Helpers;
using BoDi;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace ABNLookupAutomation.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly IObjectContainer _objectContainer;
        private IWebDriver _driver;

        public Hooks(ScenarioContext scenarioContext, IObjectContainer objectContainer)
        {
            _scenarioContext = scenarioContext;
            _objectContainer = objectContainer;
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            // Setup ChromeDriver using WebDriverManager
            new DriverManager().SetUpDriver(new ChromeConfig());
            _driver = new ChromeDriver();

            _driver.Manage().Window.Maximize();

            // Register driver in SpecFlow's container so it's available in step definitions
            _objectContainer.RegisterInstanceAs<IWebDriver>(_driver);

            // Create Extent Report
            ExtentManager.CreateReport();
        }

        [AfterScenario]
        public void AfterScenario()
        {
            try
            {
                ExtentManager.FlushReport();
            }
            finally
            {
                _driver.Quit();
            }
        }
    }
}
