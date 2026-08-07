using NUnit.Framework;
using OpenCartAutomation.Utilities;
using OpenCartAutomation.Pages;

namespace OpenCartAutomation.Tests
{
    public class RegisterTest
    {
        BrowserSetup browser = null!;
        RegisterPage registerPage = null!;

        [SetUp]
        public void Setup()
        {
            browser = new BrowserSetup();
            browser.StartBrowser();

            browser.Driver.Navigate()
                .GoToUrl("https://tutorialsninja.com/demo/");

            Console.WriteLine("URL: " + browser.Driver.Url);
            Console.WriteLine("Title: " + browser.Driver.Title);
        }

        [Test]
        public void VerifyRegisterPageWarning()
        {
            registerPage = new RegisterPage(browser.Driver);

            registerPage.ClickMyAccount();

            registerPage.ClickRegister();

            Assert.That(
                registerPage.GetHeading(),
                Is.EqualTo("Register Account")
            );

            registerPage.ClickContinue();

            Assert.That(
                registerPage.GetWarning(),
                Does.Contain(
                    "Warning: You must agree to the Privacy Policy!"
                )
            );
        }

        [TearDown]
        public void Close()
        {
            browser.CloseBrowser();
        }
    }
}