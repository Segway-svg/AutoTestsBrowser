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
    public class TopSellersPage
    {
        private readonly WebDriverWait _wait;
        private By uniqueElement => By.XPath("//*[@id='page_root']");
        private By showMoreTopSellersElement => By.XPath("//*[contains(@class, '_DialogLayout Primary Focusable')]");

        public TopSellersPage()
        {
            _wait = new WebDriverWait(Driver.GetChromeInstance(), TimeSpan.FromSeconds(10));
        }

        public void ClickShowMoreTopSellers()
        {
            var showMoreTopSellers = _wait.Until(o => Driver.GetChromeInstance().FindElement(showMoreTopSellersElement));

            showMoreTopSellers.Click();
        }

        public bool IsPageOpened()
        {
            return _wait.Until(o => Driver.GetChromeInstance().FindElement(uniqueElement)).Displayed;
        }
    }
}
