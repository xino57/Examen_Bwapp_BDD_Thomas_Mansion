using BugzillaWebDriver.BaseClasses;
using BugzillaWebDriver.ComponentHelper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using Reqnroll;

namespace BWapp.BehaviorDrivenDevelopment.StepDefinitions
{
    [Binding]
    public class CreateBWAPPUserStepDefinitions
    {
        [Given("user is on bWAPP new user page")]
        public void GivenUserIsOnBWAPPNewUserPage()
        {
            NavigationHelper.NavigateToHomePage();

            ButtonHelper.ClickButton(By.LinkText("New User"));
        }

        [When("user enters new user login {string}")]
        public void WhenUserEntersNewUserLogin(string login)
        {
            TextBoxHelper.TypeInTextBox(By.Id("login"), login);
        }

        [When("user enters new user email {string}")]
        public void WhenUserEntersNewUserEmail(string email)
        {
            TextBoxHelper.TypeInTextBox(By.Id("email"), email);
        }

        [When("user enters new user password {string}")]
        public void WhenUserEntersNewUserPassword(string password)
        {
            TextBoxHelper.TypeInTextBox(By.Id("password"), password);
        }

        [When("user confirms new user password {string}")]
        public void WhenUserConfirmsNewUserPassword(string passwordConfirmation)
        {
            TextBoxHelper.TypeInTextBox(By.Id("password_conf"), passwordConfirmation);
        }

        [When("user enters new user secret {string}")]
        public void WhenUserEntersNewUserSecret(string secret)
        {
            TextBoxHelper.TypeInTextBox(By.Id("secret"), secret);
        }

        [When("user clicks on create user button")]
        public void WhenUserClicksOnCreateUserButton()
        {
           ButtonHelper.ClickButton(By.XPath("//*[@id=\"main\"]/form/button"));
        }

        [Then("user is created successfully")]
        public void ThenUserIsCreatedSuccessfully()
        {
            var successMessage = ObjectRepository.Driver.FindElement(By.XPath("//*[@id='main']/font"));

            Assert.AreEqual(
                "User successfully created!",
                successMessage.Text,
                "Le message de succès de création utilisateur n'est pas affiché."
            );
        }
    }
}