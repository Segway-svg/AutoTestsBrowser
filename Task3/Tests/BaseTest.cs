using Task3.ConfigData;
using Task3.ConfigData.Configuration;

namespace Task3.Tests
{
    public class BaseTest
    {
        [SetUp]
        public void Setup()
        {
            ConfigReader.ConfigureData();

            DriverFactory.GetBrowser(ConfigReader.Browser);

            if (ConfigReader.Url == null)
                Assert.Fail("Incorrect steam url in appsettings.json");

            DriverFactory.GetBrowser().Navigate().GoToUrl(ConfigReader.Url);

            DriverFactory.GetBrowser().Manage().Window.Maximize();
        }

        [TearDown]
        public void TearDown()
        {
            DriverFactory.ClearInstance();
        }
    }
}