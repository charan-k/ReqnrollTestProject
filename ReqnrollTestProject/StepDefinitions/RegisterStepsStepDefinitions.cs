using NUnit.Framework;
using Reqnroll;
using EAAppReqnroll.UI.Helpers;
using EAAppReqnroll.UI.Pages;

namespace EAAppReqnroll.UI.StepDefinitions
{
    [Binding]
    public class RegisterSteps
    {
        private readonly ScenarioContext _ctx;
        private readonly RegisterPage _registerPage;

        public RegisterSteps(ScenarioContext scenarioContext)
        {
            _ctx = scenarioContext;
            _registerPage = new RegisterPage();
        }

        // -----------------------------
        // Navigation / Setup
        // -----------------------------
        [Given(@"I am on the Register page")]
        public void GivenIAmOnTheRegisterPage()
        {
            _registerPage.NavigateTo();
        }

        [Given(@"I clear the user data store")]
        public void GivenIClearTheUserDataStore()
        {
            UserDataStore.Clear();
        }

        [Given(@"the email ""(.*)"" is already registered")]
        public void GivenTheEmailIsAlreadyRegistered(string email)
        {
            _ctx["email"] = email;
            Assert.That(email, Is.Not.Empty);
        }

        
        [Given(@"I generate random registration data")]
        public void GivenIGenerateRandomRegistrationData()
        {
            string username;
            do
            {
                username = TestDataGenerator.UniqueUsername("newuser");
            }
            while (!UserDataStore.TryAddUsername(username)); // HashSet blocks duplicates

            string email = TestDataGenerator.UniqueEmail("newuser");
            string password = "Test@1234";

            _ctx["username"] = username;
            _ctx["email"] = email;
            _ctx["password"] = password;
        }

        [Given(@"I generate random username only")]
        public void GivenIGenerateRandomUsernameOnly()
        {
            string username;
            do
            {
                username = TestDataGenerator.UniqueUsername("newuser");
            }
            while (!UserDataStore.TryAddUsername(username));

            _ctx["username"] = username;
        }

        // Same as above but named for LINQ demo scenario wording
        [Given(@"I generate a unique username and email")]
        public void GivenIGenerateAUniqueUsernameAndEmail()
        {
            GivenIGenerateRandomRegistrationData();
        }

        // -----------------------------
        // LINQ check step
        // -----------------------------
        [Then(@"the generated username should be stored \(LINQ check\)")]
        public void ThenTheGeneratedUsernameShouldBeStored_LinqCheck()
        {
            var username = (string)_ctx["username"];

            var found = UserDataStore.FindUsername(username); // LINQ FirstOrDefault
            Assert.That(found, Is.Not.Null, "LINQ did not find the username in the store.");

            Assert.That(UserDataStore.UsernameExists(username), Is.True, "LINQ Any() check failed.");
        }

        // -----------------------------
        // Old atomic form steps
        // -----------------------------
        [When(@"I enter the username as ""(.*)""")]
        public void WhenIEnterTheUsernameAs(string username)
        {
            _ctx["username"] = username;
            _registerPage.EnterUserName(username);
        }

        [When(@"I enter the username as generated")]
        public void WhenIEnterTheUsernameAsGenerated()
        {
            var username = (string)_ctx["username"];
            _registerPage.EnterUserName(username);
        }

        [When(@"I enter registration email ""(.*)""")]
        public void WhenIEnterRegistrationEmail(string email)
        {
            _ctx["email"] = email;
            _registerPage.EnterEmail(email);
        }

        [When(@"I enter registration password ""(.*)""")]
        public void WhenIEnterRegistrationPassword(string password)
        {
            _ctx["password"] = password;
            _registerPage.EnterPassword(password);
        }

        [When(@"I enter confirm password ""(.*)""")]
        public void WhenIEnterConfirmPassword(string confirmPassword)
        {
            _registerPage.EnterConfirmPassword(confirmPassword);
        }

        [When(@"I click the Register button")]
        public void WhenIClickTheRegisterButton()
        {
            _registerPage.ClickRegisterButton();
        }

        // -----------------------------
        // Composite step: register using generated data
        // -----------------------------
        [When(@"I register using generated data")]
        public void WhenIRegisterUsingGeneratedData()
        {
            var username = (string)_ctx["username"];
            var email = (string)_ctx["email"];
            var password = (string)_ctx["password"];

            _registerPage.EnterUserName(username);
            _registerPage.EnterEmail(email);
            _registerPage.EnterPassword(password);
            _registerPage.EnterConfirmPassword(password);
            _registerPage.ClickRegisterButton();
        }

        // -----------------------------
        // Logout
        // -----------------------------
        [When(@"I logout")]
        public void WhenILogout()
        {
            _registerPage.Logout();
        }

        // -----------------------------
        // Duplicate username (after logout)
        // -----------------------------
        [When(@"I try to register again with the same generated username and a new email")]
        public void WhenITryToRegisterAgainWithTheSameGeneratedUsernameAndANewEmail()
        {
            var username = (string)_ctx["username"];
            var password = _ctx.ContainsKey("password") ? (string)_ctx["password"] : "Test@1234";

            // New email so only username duplication is validated
            var email2 = TestDataGenerator.UniqueEmail("dup");
            _ctx["email2"] = email2;

            _registerPage.EnterUserName(username);
            _registerPage.EnterEmail(email2);
            _registerPage.EnterPassword(password);
            _registerPage.EnterConfirmPassword(password);
            _registerPage.ClickRegisterButton();
        }

        // -----------------------------
        // Assertions (old + new)
        // -----------------------------
        [Then(@"the registration should be successful")]
        public void ThenTheRegistrationShouldBeSuccessful()
        {
            Assert.That(_registerPage.IsRegistrationSuccessful(), Is.True,
                "Expected registration success but it failed.");
        }

        [Then(@"I should see a Password validation error")]
        public void ThenIShouldSeeARegistrationValidationError()
        {
            Assert.That(_registerPage.HasPasswordValidationError(), Is.True,
                "Expected The Password must be at least 6 characters long but none found.");
        }

        [Then(@"I should see username ""(.*)"" already taken error")]
        public void ThenIShouldSeeUsernameAlreadyTakenError(string username)
        {
            Assert.That(_registerPage.IsUsernameAlreadyTakenMessageShown(username), Is.True,
                $"Expected: Username '{username}' is already taken.");
        }

        [Then(@"I should see username already taken error for the generated username")]
        public void ThenIShouldSeeUsernameAlreadyTakenErrorForTheGeneratedUsername()
        {
            var username = (string)_ctx["username"];

            Assert.That(_registerPage.IsUsernameAlreadyTakenMessageShown(username), Is.True,
                $"Expected: Username '{username}' is already taken.");
        }
    }
}