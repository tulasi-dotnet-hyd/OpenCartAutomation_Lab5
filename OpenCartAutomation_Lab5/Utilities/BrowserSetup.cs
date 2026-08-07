using OpenQA.Selenium;
using OpenQA.Selenium.Edge;

namespace OpenCartAutomation.Utilities
{
    public class BrowserSetup
    {
        public IWebDriver Driver = null!;

        public void StartBrowser()
        {
            Driver = new EdgeDriver();

            Driver.Manage().Window.Maximize();

            Driver.Navigate().GoToUrl("https://tutorialsninja.com/demo/");
        }

        public void CloseBrowser()
        {
            //if (Driver != null)
            //{
            //    Driver.Quit();
            //}
        }
    }
}