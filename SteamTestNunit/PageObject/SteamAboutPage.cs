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
        private By homePageContentElement => By.XPath("//*[@id='about_greeting']");

        public SteamAboutPage()
        {
            _wait = new WebDriverWait(Driver.GetChromeInstance(), TimeSpan.FromSeconds(15));
        }

        public bool IsPageOpened()
        {
            return Driver.GetChromeInstance().FindElement(homePageContentElement).Displayed;
        }
    }
}
