using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SteamTest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamTestNunit.PageObject
{
    public class FilterTopSellersPage
    {
        private readonly WebDriverWait _wait;
        private By firstGameElement => By.XPath("");
        private By SteamLinuxCheckboxElement => By.XPath("");

        public FilterTopSellersPage()
        {
            _wait = new WebDriverWait(Driver.GetChromeInstance(), TimeSpan.FromSeconds(10));
        }

        public void ClickSteamLinuxCheckbox()
        {

        }
    }
}
