using BugzillaWebDriver.BaseClasses;
using BugzillaWebDriver.ComponentHelper;
using OpenQA.Selenium;
using Reqnroll;
using System;

namespace BWapp.BehaviorDrivenDevelopment.StepDefinitions
{
    [Binding]
    public class BwappLoginStepDefinitions
    {
        [Given("user is on bWAPP login page")]
        public void GivenUserIsOnBWAPPLoginPage()
        {
            NavigationHelper.NavigateToHomePage();
            ButtonHelper.ClickButton(By.XPath("//*[@id=\"menu\"]/table/tbody/tr/td[1]"));

        }

        [When("user enters username {string}")]
        public void WhenUserEntersUsername(string login)
        {
            TextBoxHelper.TypeInTextBox(By.Id("login"), login);
        }

        [When("user enters password {string}")]
        public void WhenUserEntersPassword(string password)
        {
            TextBoxHelper.TypeInTextBox(By.Id("password"), password);
        }

        [When("user clicks on login button")]
        public void WhenUserClicksOnLoginButton()
        {
            ButtonHelper.ClickButton(By.XPath("/html/body/div[2]/form/button"));
        }

        [Then("user is redirected to bWAPP portal")]
        public void ThenUserIsRedirectedToBWAPPPortal()
        {
            var title = PageHelper.GetPageTitle();
            Assert.AreEqual("bWAPP - Portal", title, "L'utilisateur n'est pas connecté");
         
        }

        [When("user clicks on logout button")]
        public void WhenUserClicksOnLogoutButton()
        {
            LinkHelper.ClickLink(By.LinkText("Logout"));
            AlertHelper.Accept();
        }

        [Then("user is redirected to bWAPP login page")]
        public void ThenUserIsRedirectedToBWAPPLoginPage()
        {
            var title = PageHelper.GetPageTitle();

            Assert.AreEqual(
                "bWAPP - Login",
                title,
                "L'utilisateur n'est pas redirigé vers la page de login après déconnexion."
            );
        }

        [When("user clicks on info menu")]
        public void WhenUserClicksOnInfoMenu()
        {
            ButtonHelper.ClickButton(By.LinkText("Info"));
        }

        [Then("user is redirected to bWAPP info page")]
        public void ThenUserIsRedirectedToBWAPPInfoPage()
        {
            var title = PageHelper.GetPageTitle();

            Assert.AreEqual(
                "bWAPP - Info",
                title,
                "L'utilisateur n'est pas sur la page Info."
            );
        }

        [Then("user should be on page {string}")]
        public void ThenUserShouldBeOnPage(string expectedTitle)
        {
            var title = PageHelper.GetPageTitle();

            Assert.AreEqual(
                expectedTitle,
                title,
                $"L'utilisateur n'est pas sur la page attendue : {expectedTitle}"
            );
        }

    }
}
