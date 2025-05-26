using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SteamTest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamTestNunit.PageObject
{
    public class SteamAboutPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private By homePageContentElement => By.XPath("//*[@id='about_greeting']");

        public SteamAboutPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public bool IsPageOpened()
        {
            var element = _driver.FindElement(homePageContentElement);

            return element != null;
        }


    }
}
