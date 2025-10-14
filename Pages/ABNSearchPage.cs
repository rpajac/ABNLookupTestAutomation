using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace ABNLookupAutomation.Pages
{
    public class ABNSearchPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Locators for ABN Lookup
        private readonly By searchField = By.Id("SearchText");
        private readonly By searchButton = By.Id("MainSearchButton");
        private readonly By businessNameElement = By.XPath("//td[contains(@class, 'businessName')]"); // Assuming this class holds the business name

        public ABNSearchPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void GoToHomePage()
        {
            driver.Navigate().GoToUrl("https://abr.business.gov.au/");
        }

        public void EnterSearchText(string text)
        {
            var input = wait.Until(d => d.FindElement(searchField));
            input.Clear();
            input.SendKeys(text);
        }

        public void ClickSearchButton()
        {
            var button = wait.Until(d => d.FindElement(searchButton));
            button.Click();
        }

public bool IsBusinessNameDisplayed(string businessName)
{
    try
    {
        // Create dynamic XPath with business name
        string xpath = $"//td//span[@itemprop='legalName' and contains(text(), '{businessName}')]";
        
        // Find the element and check if it's displayed
        var businessNameElement = wait.Until(d => d.FindElement(By.XPath(xpath)));
        return businessNameElement.Displayed;
    }
    catch (WebDriverTimeoutException)
    {
        return false;
    }
}

    }
}
