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
            ConfigDataReader.GetConfig();

            if (ConfigDataReader.ConfigData.Url == null)
                Assert.Fail("Incorrect steam url in ConfigData.json");

            DriverFactory.GetInstance().Navigate().GoToUrl(ConfigDataReader.ConfigData.Url);
            DriverFactory.GetInstance().Manage().Window.Maximize();

            FileLogger.Initialize(ConfigDataReader.ConfigData.LogFilePath);
        }

        [TearDown]
        public void TearDown()
        {
            DriverFactory.ClearInstance();
        }
    }
}