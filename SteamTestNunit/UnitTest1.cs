using SteamTest;

namespace SteamTestNunit
{
    public class Tests
    {

        [SetUp]
        public void Setup()
        {


        }

        [Test]
        public void Test1()
        {
            Driver driver = new Driver();
            var chromeInstance = driver.GetChromeInstance();

            chromeInstance.Navigate().GoToUrl("https://store.steampowered.com/");


            Assert.Pass();
        }
    }
}