using SteamTest;
using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SteamTestNunit.PageObject.Objects;
using SteamTestNunit.PageObject.Pages;

namespace SteamTestNunit
{
    public class Tests
    {   
        [SetUp]
        public void Setup()
        {
            SteamConfig.ConfigureSteamData();

            if (SteamConfig.url == null)
                Assert.Fail("Incorrect steam url in appsettings.json");
            
            SteamConfig.GetChromeInstance().Navigate().GoToUrl(SteamConfig.url);

            SteamConfig.GetChromeInstance().Manage().Window.Maximize();
        }

        [Test]
        public void SteamHomeAboutPageTest()
        {
            SteamHomePage steamHomePage = new SteamHomePage();

            Assert.True(steamHomePage.IsPageOpened());

            steamHomePage.ClickAboutPage();

            SteamAboutPage steamAboutPage = new SteamAboutPage();

            Assert.True(steamAboutPage.IsPageOpened());

            Assert.True(steamAboutPage.IsOnlineBiggerThanInGame());

            steamAboutPage.ClickHomePage();

            Assert.True(steamHomePage.IsPageOpened());

            steamHomePage.ClickTopSeller();

            TopSellersPage topSellersPage = new TopSellersPage();

            topSellersPage.ClickShowMoreTopSellers();
        }

        [Test]
        public void SteamTopSellerTest()
        {
            SteamHomePage steamHomePage = new SteamHomePage();

            steamHomePage.ClickTopSeller();

            TopSellersPage topSellersPage = new TopSellersPage();

            topSellersPage.IsPageOpened();

            topSellersPage.ClickShowMoreTopSellers();

            FilterTopSellersPage filterTopSellersPage = new FilterTopSellersPage();

            Assert.True(filterTopSellersPage.IsPageOpened());

            filterTopSellersPage.ClickSteamLinuxCheckbox();

            Assert.True(filterTopSellersPage.isSteamLinuxCheckboxSelected());

            filterTopSellersPage.ClickPlayersCountCheckbox();

            filterTopSellersPage.ClickActionCheckbox();

            filterTopSellersPage.GetGameInfo();

            filterTopSellersPage.ClickFirstGame();

            TopGamePage topGamePage = new TopGamePage();

            topGamePage.GetGameInfo();

            Assert.True(GameObject.CompareFilterAndMainGameInfo());
        }

        [TearDown]
        public void Dispose()
        {
            SteamConfig.GetChromeInstance().Quit();
            SteamConfig.ClearInstance();
        }
    }
}