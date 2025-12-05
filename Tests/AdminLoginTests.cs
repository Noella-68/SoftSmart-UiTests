using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace SoftSmart.UiTests
{
    public class LoginTests : SeleniumTestBase
    {
        [Fact]
        public void Login_WithValidCredentials_NavigatesAwayFromLogin()
        {
            var loginUrl = $"{BaseUrl}/login";
            var username = "SoftSmartTech";
            var password = "0743231039*N";

            Driver.Navigate().GoToUrl(loginUrl);

            // Username input
            var usernameInput = Driver.FindElement(
                By.CssSelector("input[aria-label='Username']")
            );
            usernameInput.Clear();
            usernameInput.SendKeys(username);

            // Password input (confirmed)
            var passwordInput = Driver.FindElement(
                By.CssSelector("input[aria-label='Password']")
            );
            passwordInput.Clear();
            passwordInput.SendKeys(password);

            // Login button
            Driver.FindElement(
                By.XPath("//button[contains(., 'LOGIN')]")
            ).Click();

            // Wait until login completes
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            wait.Until(d => !d.Url.Contains("/login"));

            Assert.DoesNotContain("/login", Driver.Url);
        }
    }
}
