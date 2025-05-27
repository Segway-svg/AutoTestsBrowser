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
        public void TestCase1()
        {
            SteamHomePage steamHomePage = new SteamHomePage();

            Assert.True(steamHomePage.IsPageOpened());

            steamHomePage.ClickAboutPage();

            SteamAboutPage steamAboutPage = new SteamAboutPage();

            Assert.True(steamAboutPage.IsPageOpened());

            Assert.True(steamAboutPage.IsOnlineBiggerThanInGame());

            steamAboutPage.ClickHomePage();

            Assert.True(steamHomePage.IsPageOpened());
        }

        [TearDown]
        public void Dispose()
        {
            Driver.GetChromeInstance().Quit();
            Driver.GetChromeInstance().Dispose();
        }
    }
}