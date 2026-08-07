using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace OpenCartAutomation.Pages
{
    public class RegisterPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public RegisterPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // Locators
        private readonly By myAccount =
    By.XPath("//span[text()='My Account']");
        private readonly By registerLink = By.LinkText("Register");
        private readonly By heading =
    By.XPath("//h1[contains(text(),'Register Account')]");
        private readonly By continueButton =
    By.XPath("//input[@value='Continue']");
        private readonly By warningMessage = By.CssSelector(".alert-danger");

        // Personal Details
        private readonly By firstName = By.Id("input-firstname");
        private readonly By lastName = By.Id("input-lastname");
        private readonly By email = By.Id("input-email");
        private readonly By telephone = By.Id("input-telephone");

        // Address
        private readonly By address1 = By.Id("input-address-1");
        private readonly By city = By.Id("input-city");
        private readonly By postcode = By.Id("input-postcode");
        private readonly By country = By.Id("input-country");
        private readonly By state = By.Id("input-zone");

        // Password
        private readonly By password = By.Id("input-password");
        private readonly By confirmPassword = By.Id("input-confirm");

        // Newsletter
        private readonly By newsletterYes =
            By.XPath("//input[@name='newsletter' and @value='1']");
        private readonly By privacy = By.Name("agree");

        // Methods

        public void ClickMyAccount()
        {
            wait.Until(d => d.FindElement(myAccount).Displayed);
            driver.FindElement(myAccount).Click();
        }

        public void ClickRegister()
        {
            wait.Until(d => d.FindElement(registerLink).Displayed);
            driver.FindElement(registerLink).Click();
        }

        public string GetHeading()
        {
            return driver.FindElement(heading).Text;
        }

        public void ClickContinue()
        {
            driver.FindElement(continueButton).Click();
        }

        // Renamed to match your test
        public string GetWarning()
        {
            return driver.FindElement(warningMessage).Text;
        }

        public void EnterFirstName(string value)
        {
            driver.FindElement(firstName).Clear();
            driver.FindElement(firstName).SendKeys(value);
        }

        public void EnterLastName(string value)
        {
            driver.FindElement(lastName).Clear();
            driver.FindElement(lastName).SendKeys(value);
        }

        public void EnterEmail(string value)
        {
            driver.FindElement(email).Clear();
            driver.FindElement(email).SendKeys(value);
        }

        public void EnterTelephone(string value)
        {
            driver.FindElement(telephone).Clear();
            driver.FindElement(telephone).SendKeys(value);
        }

        public void EnterAddress(string value)
        {
            driver.FindElement(address1).Clear();
            driver.FindElement(address1).SendKeys(value);
        }

        public void EnterCity(string value)
        {
            driver.FindElement(city).Clear();
            driver.FindElement(city).SendKeys(value);
        }

        public void EnterPostcode(string value)
        {
            driver.FindElement(postcode).Clear();
            driver.FindElement(postcode).SendKeys(value);
        }

        public void SelectCountry(string countryName)
        {
            var select = new SelectElement(driver.FindElement(country));
            select.SelectByText(countryName);
        }

        public void SelectState(string stateName)
        {
            var select = new SelectElement(driver.FindElement(state));
            select.SelectByText(stateName);
        }

        public void EnterPassword(string value)
        {
            driver.FindElement(password).Clear();
            driver.FindElement(password).SendKeys(value);
        }

        public void EnterConfirmPassword(string value)
        {
            driver.FindElement(confirmPassword).Clear();
            driver.FindElement(confirmPassword).SendKeys(value);
        }

        public void ClickNewsletterYes()
        {
            driver.FindElement(newsletterYes).Click();
        }

        public void AcceptPrivacyPolicy()
        {
            driver.FindElement(privacy).Click();
        }
    }
}