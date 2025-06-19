using Task3.ConfigData;
using Task3.ConfigData.Configuration;
using Task3.ConfigData.Logger;

namespace Task3.Tests
{
    public class BaseTest
    {
        [SetUp]
        public void Setup()
        {
            if (ConfigManager.AppConfig.Url == null)
                Assert.Fail("Incorrect steam url in ConfigData.json");

            DriverFactory.GetInstance().Navigate().GoToUrl(ConfigManager.AppConfig.Url);
            DriverFactory.GetInstance().Manage().Window.Maximize();

            FileLogger.Initialize(ConfigManager.AppConfig.LogFilePath);
        }

        [TearDown]
        public void TearDown()
        {
            DriverFactory.ClearInstance();
        }
    }
}