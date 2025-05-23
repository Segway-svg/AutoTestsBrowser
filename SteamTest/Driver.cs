using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamTest
{
    public class Driver
    {
        private ChromeDriver ChromeInstance { get; set; }

        public IWebDriver GetChromeInstance()
        {
            if (ChromeInstance == null)
            {
                var options = new ChromeOptions();

                options.AddArgument("--incognito");
                options.AddArgument("--start-maximized");
 
                ChromeInstance = new ChromeDriver(options);
            }

            return ChromeInstance;
        }
    }
}
