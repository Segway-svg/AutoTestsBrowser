using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamTest
{
    public static class SteamConfig
    {
        private static ChromeDriver? ChromeInstance { get; set; }

        public static string? url { get; set; }
        public static WebDriverWait _wait { get; set; }

        public static void ConfigureSteamData()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json").Build();

            var section = config.GetSection("SteamTestConfig");

            var steamTestConfig = section.Get<SteamTestConfigData>();

            url = steamTestConfig?.url;

            _wait = new WebDriverWait(GetChromeInstance(), TimeSpan.FromSeconds(10));
        }

        public static IWebDriver GetChromeInstance()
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

        public static void ClearInstance()
        {
            SteamConfig.GetChromeInstance().Quit();
            ChromeInstance = null;
        }
    }
}
