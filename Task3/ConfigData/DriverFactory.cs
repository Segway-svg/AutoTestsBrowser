using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

namespace Task3.ConfigData
{
    public static class DriverFactory
    {
        private static ChromeDriver ChromeInstance { get; set; }
        private static FirefoxDriver FirefoxInstance { get; set; }

        public static IWebDriver GetBrowser(string browser = "")
        {
            if (ChromeInstance != null) return ChromeInstance;
            else if (FirefoxInstance != null) return FirefoxInstance;

            browser = browser.ToLower().Replace(" ", "").Replace("-", "").Trim();

            switch (browser)
            {
                case "chrome":
                    return (ChromeDriver)GetChromeInstance();
                case "firefox":
                    return GetFirefoxInstance();
                default:
                    throw new ArgumentException("Unsupported browser type");
            }
        }

        private static IWebDriver GetChromeInstance()
        {
            if (ChromeInstance == null)
            {
                var options = new ChromeOptions();

                options.AddArgument("--incognito");
                options.AddArgument("--lang=en-US");

                ChromeInstance = new ChromeDriver(options);
            }

            return ChromeInstance;
        }

        private static IWebDriver GetFirefoxInstance()
        {
            if (FirefoxInstance == null)
            {
                var options = new FirefoxOptions();

                options.AddArgument("-private");
                options.SetPreference("intl.accept_languages", "en-US");

                FirefoxInstance = new FirefoxDriver(options);
            }

            return FirefoxInstance;
        }

        public static void ClearInstance()
        {
            if (ChromeInstance != null)
            {
                GetChromeInstance().Quit();
                ChromeInstance = null;
            }

            if (FirefoxInstance != null)
            {
                GetFirefoxInstance().Quit();
                FirefoxInstance = null;
            }
        }
    }
}
