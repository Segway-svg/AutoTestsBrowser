using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SteamTest;

namespace SteamTestNunit.PageObject
{
    public class SteamHomePage
    {
        private readonly WebDriverWait _wait;

        private By homePageContentElement => By.XPath("//*[@class = 'home_page_content']");
        private By aboutPageElement => By.XPath("//*[@class='supernav_container']//a[contains(@href, 'about')]");

        public SteamHomePage()
        {
            _wait = new WebDriverWait(Driver.GetChromeInstance(), TimeSpan.FromSeconds(10));
        }

        public bool IsPageOpened()
        {
            return _wait.Until(o => Driver.GetChromeInstance().FindElement(homePageContentElement)).Displayed;
        }

        public bool ClickAboutPage()
        {
            var aboutElement = _wait.Until(o => Driver.GetChromeInstance().FindElement(aboutPageElement));

            aboutElement.Click();

            return true;
        }
    }
}
