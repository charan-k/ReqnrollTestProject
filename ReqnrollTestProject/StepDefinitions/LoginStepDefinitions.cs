using System;
using Reqnroll;

namespace ReqnrollTestProject.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        [Given("I click the login link")]
        public void GivenIClickTheLoginLink()
        {
            Console.WriteLine("I Clicked the login link");
        }

        [When("I enter the username as {string} and Password as {string}")]
        public void WhenIEnterTheUsernameAsAndPasswordAs(string admin, string password)
        {
            Console.WriteLine($"I entered the username as {admin} and Password as {password}");

        }

        [When("I click the login button")]
        public void WhenIClickTheLoginButton()
        {
            Console.WriteLine("I clicked the login button");
        }

        [Then("I should be logged in successfully")]
        public void ThenIShouldBeLoggedInSuccessfully()
        {
            Console.WriteLine("I should be logged in successfully");
        }

    }
}
