using SteamTest;
using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using SteamTestNunit.PageObject;

namespace SteamTestNunit
{
    public class Tests
    {
        public string url { get; set; }
        public IWebDriver browserInstance { get; set; }
        public SteamHomePage homePage { get; set; }

        [SetUp]
        public void Setup()
        {
            var config = new ConfigurationBuilder()
                            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                            .AddJsonFile("appsettings.json").Build();

            var section = config.GetSection("SteamTestConfig");
            var steamTestConfig = section.Get<SteamTestConfig>();

            url = steamTestConfig.url;

            Driver driver = new Driver();

            browserInstance = driver.GetChromeInstance();
            browserInstance.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            if (url == null)
                Assert.Fail("Incorrect steam url in appsettings.json");

            browserInstance.Navigate().GoToUrl(url);

        }

        [Test]
        public void TestCase1()
        {
            SteamHomePage steamHomePage = new SteamHomePage(browserInstance);

            try
            {
                Assert.True(steamHomePage.IsPageOpened());
            }
            catch (Exception ex)
            {
                Assert.Fail("Ќе получилось открыть главную страницу Steam");
            }

            steamHomePage.ClickAboutPage();

            SteamAboutPage steamAboutPage = new SteamAboutPage(browserInstance);

            try
            {
                Assert.True(steamAboutPage.IsPageOpened());
            }
            catch (Exception ex)
            {
                Assert.Fail("Ќе получилось открыть About страницу Steam");
            }

            Console.ReadKey();
        }




        [TearDown]
        public void Dispose()
        {
            browserInstance?.Quit();
            browserInstance?.Dispose();
        }
    }
}