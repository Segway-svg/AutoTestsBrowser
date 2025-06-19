using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Communication;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using Task3.ConfigData.Configuration;
using Task3.Tests;

namespace Task3.ConfigData
{
    public static class DriverFactory
    {
        private static IWebDriver _driver;
        public static IWebDriver GetInstance()
        {
            var browser = ConfigDataReader.ConfigData.Browser.ToLower().Replace(" ", "").Replace("-", "").Trim();

            if (_driver == null)
            {
                switch (browser)
                {
                    case "chrome":
                        var chromeOptions = new ChromeOptions();
                        chromeOptions.AddArgument("--incognito");
                        chromeOptions.AddArgument("--lang=en-US");
                        _driver = new ChromeDriver(chromeOptions);
                        break;
                    case "firefox":
                        var fireFoxOptions = new FirefoxOptions();
                        fireFoxOptions.AddArgument("-private");
                        fireFoxOptions.SetPreference("intl.accept_languages", "en-US");
                        _driver = new FirefoxDriver(fireFoxOptions);
                        break;
                    default:
                        throw new ArgumentException($"Unsupported browser type: {ConfigDataReader.ConfigData.Browser}");
                }
            }
            return _driver;
        }

        public static void ClearInstance()
        {
            if (_driver != null)
            {
                GetInstance().Quit();
                _driver = null;
            }
        }
    }
}
