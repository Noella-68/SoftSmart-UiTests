using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;

namespace SoftSmart.UiTests
{
    public class SeleniumTestBase : IDisposable
    {
        protected IWebDriver Driver;
        protected string BaseUrl = "https://softsmartai.footspark.com";

        public SeleniumTestBase()
        {
            var options = new ChromeOptions();
            // For headless mode during CI:
            // options.AddArgument("--headless=new");

            Driver = new ChromeDriver(options);
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            Driver.Manage().Window.Maximize();
        }

        public void Dispose()
        {
            Driver.Quit();
            Driver.Dispose();
        }
    }
}
