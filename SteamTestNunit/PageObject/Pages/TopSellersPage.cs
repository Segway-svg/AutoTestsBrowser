using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SteamTest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamTestNunit.PageObject.Pages
{
    public class TopSellersPage
    {
        private By uniqueElement => By.XPath("//*[@id='page_root']");
        private By showMoreTopSellersElement => By.XPath("//*[contains(@class, '_DialogLayout Primary Focusable')]");

        public void ClickShowMoreTopSellers()
        {
            var showMoreTopSellers = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(showMoreTopSellersElement));

            showMoreTopSellers.Click();
        }

        public bool IsPageOpened()
        {
            return SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(uniqueElement)).Displayed;
        }
    }
}
