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
        private readonly WebDriverWait _wait;
        private By homePageContentElement => By.XPath("//*[@class='supernav_container']//a[contains(@data-tooltip-content, 'Store')]");


        public SteamAboutPage()
        {
            _wait = new WebDriverWait(Driver.GetChromeInstance(), TimeSpan.FromSeconds(15));
        }

        public bool IsPageOpened()
        {
            return Driver.GetChromeInstance().FindElement(homePageContentElement).Displayed;
        }

        public bool ClickHomePage()
        {
            var aboutElement = Driver.GetChromeInstance().FindElement(homePageContentElement);

            aboutElement.Click();

            return true;
        }
    }
}
