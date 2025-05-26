using SteamTest;
using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;

namespace SteamTestNunit
{
    public class Tests
    {
        public string url { get; set; }
        public IWebDriver browserInstance { get; set; }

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

            if (url == null)
                Assert.Fail("Incorrect steam url in appsettings.json");

            browserInstance.Navigate().GoToUrl(url);
        }

        [Test]
        public void Test1()
        {
            


            Assert.Pass();
        }

        [TearDown]
        public void Dispose()
        {
            browserInstance?.Quit();
            browserInstance?.Dispose();
        }
    }
}