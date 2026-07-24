using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using EAAppReqnroll.UI.Driver;
using System;
namespace EAAppReqnroll.UI.Pages
{
    public class RegisterPage
    {
        // ── Get driver from Singleton ────────────────
        private readonly IWebDriver _driver;
        private WebDriverWait _wait;
     
        private const string RegisterUrl =
            "https://eaapp.somee.com/Account/Register";

        // ── Locators ─────────────────────────────────

        private readonly By _userNameField= By.Id("UserName");

          
        private readonly By _emailField
            = By.Id("Email");

        private readonly By _passwordField
            = By.Id("Password");

        private readonly By _confirmPasswordField
            = By.Id("ConfirmPassword");

        private readonly By _registerButton =
    By.XPath("//button[normalize-space()='Create Account']");

        private readonly By _validationError
            = By.CssSelector("#val-summary.validation-summary-errors li");

        private readonly By _helloUser =
                By.XPath("//a[@title='Manage' and contains(normalize-space(),'Hello')]");

        private readonly By _logoutButton =
                 By.XPath("//button[normalize-space()='Logout']");

        private readonly By _valSummaryItems =
    By.CssSelector("#val-summary.validation-summary-errors li");

        private readonly By _passwordValidationError =
    By.CssSelector("span.field-validation-error[data-valmsg-for='Password']");

        public RegisterPage()
        {
            // ✅ Singleton — always same driver instance
            _driver = DriverManager
                .Instance.GetDriver();

            _wait = new WebDriverWait(_driver,TimeSpan.FromSeconds(15));
        }

        // ── Page Actions ─────────────────────────────

        public void NavigateTo()
            => _driver.Navigate()
                .GoToUrl(RegisterUrl);


        public void EnterUserName(string username)
        {
            var field = _wait.Until(d =>
            {
                var el = d.FindElement(_userNameField);
                return el.Displayed ? el : null;
            });

            field.Clear();
            field.SendKeys(username);
        }

        public void EnterEmail(string email)
        {
            var field = _wait.Until(d =>
            {
                var el = d.FindElement(_emailField);
                return el.Displayed ? el : null;
            });

            field.Clear();
            field.SendKeys(email);
        }

        public void EnterPassword(string password)
        {
            var field = _driver
                .FindElement(_passwordField);
            field.Clear();
            field.SendKeys(password);
        }

        public void EnterConfirmPassword(
            string confirmPassword)
        {
            var field = _driver
                .FindElement(_confirmPasswordField);
            field.Clear();
            field.SendKeys(confirmPassword);
        }

        public void ClickRegisterButton()
        {
            var element = _wait.Until(d =>
            {
                var el = d.FindElement(_registerButton);
                return (el.Displayed && el.Enabled) ? el : null;
            });

            element.Click();
        }

        // ── Assertions ───────────────────────────────

        public bool IsRegistrationSuccessful()
        {
            try
            {
                _wait.Until(d => d.FindElement(_helloUser).Displayed);
                _wait.Until(d => d.FindElement(_logoutButton).Displayed);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public void Logout()
        {
            // wait until logout is visible/clickable, then click
            var btn = _wait.Until(d =>
            {
                var el = d.FindElement(_logoutButton);
                return (el.Displayed && el.Enabled) ? el : null;
            });

            btn.Click();

            // Optional: wait until logout button disappears (logged out)
            _wait.Until(d => d.FindElements(_logoutButton).Count == 0);
        }

        public bool IsUsernameAlreadyTakenMessageShown(string username)
        {
            try
            {
                var li = _wait.Until(d => d.FindElement(_valSummaryItems));
                string msg = li.Text.Trim();

                // Exact match (recommended)
                string expected = $"Username '{username}' is already taken.";

                return msg.Equals(expected, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
        public bool HasValidationErrors()
        {
            try
            {
                return _driver
                    .FindElements(_validationError)
                    .Count > 0;
            }
            catch { return false; }
        }

        public bool HasPasswordValidationError()
        {
            try
            {
                return _wait.Until(d => d.FindElements(_passwordValidationError).Count > 0);
            }
            catch
            {
                return false;
            }
        }
    }
}
