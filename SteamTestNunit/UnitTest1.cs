using SteamTest;
using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using SteamTestNunit.PageObject;
using OpenQA.Selenium.Support.UI;

namespace SteamTestNunit
{
    public class Tests
    {   
        [SetUp]
        public void Setup()
        {
            var config = new ConfigurationBuilder()
                            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                            .AddJsonFile("appsettings.json").Build();

            var section = config.GetSection("SteamTestConfig");
            
            var steamTestConfig = section.Get<SteamTestConfig>();

            if (steamTestConfig?.url == null)
                Assert.Fail("Incorrect steam url in appsettings.json");

            Driver.GetChromeInstance().Navigate().GoToUrl(steamTestConfig.url);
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

            Console.ReadKey();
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
            Driver.GetChromeInstance().Quit();
            Driver.ClearInstance();
        }
    }
}