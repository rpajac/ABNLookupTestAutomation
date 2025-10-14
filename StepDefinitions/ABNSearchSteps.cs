using ABNLookupAutomation.Pages;
using OpenQA.Selenium;
using TechTalk.SpecFlow;
using NUnit.Framework;
using ABNLookupAutomation.Helpers; // Import the ExtentManager

namespace ABNLookupAutomation.StepDefinitions
{
    [Binding]
    public class ABNSearchSteps
    {
        private readonly IWebDriver driver;
        private readonly ABNSearchPage abnSearchPage;

        public ABNSearchSteps(IWebDriver driver)
        {
            this.driver = driver;
            abnSearchPage = new ABNSearchPage(driver);
        }

        [SetUp] // This will run before each test
        public void SetUp()
        {
            // Create the report at the start of each test
            ExtentManager.CreateReport();
        }

        [Given(@"I am on the ABN Lookup homepage")]
        public void GivenIAmOnTheABNLookupHomePage()
        {
            // Log test step
            ExtentManager.CreateTest("ABN Lookup Homepage Test");
            ExtentManager.LogStep("Navigating to ABN Lookup homepage.");
            abnSearchPage.GoToHomePage();
        }

        [When(@"I enter ""(.*)"" into the search field")]
        public void WhenIEnterIntoTheSearchField(string abn)
        {
            // Log the action
            ExtentManager.LogStep($"Entering ABN: {abn} into the search field.");
            abnSearchPage.EnterSearchText(abn);
        }

        [When(@"I click the search button")]
        public void WhenIClickTheSearchButton()
        {
            // Log the action
            ExtentManager.LogStep("Clicking the search button.");
            abnSearchPage.ClickSearchButton();
        }

        [Then(@"I should see the business name ""(.*)"" displayed")]
        public void ThenIShouldSeeTheBusinessNameDisplayed(string expectedBusinessName)
        {
            // Verify and log the result
            bool result = abnSearchPage.IsBusinessNameDisplayed(expectedBusinessName);
            Assert.IsTrue(result, $"The business name '{expectedBusinessName}' was not displayed.");
            ExtentManager.LogPass($"Business name '{expectedBusinessName}' displayed successfully.");
        }

        [TearDown]
        public void TearDown()
        {
            ExtentManager.FlushReport();
        }
    }
}
