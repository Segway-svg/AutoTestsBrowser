using Task3.ConfigData;

namespace Task3
{
    public class Tests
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

        [Test]
        public void Test1()
        {


        }

        [TearDown]
        public void TearDown() 
        {
            DriverFactory.ClearInstance();
        }
    }
}