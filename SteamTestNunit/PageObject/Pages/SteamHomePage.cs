using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SteamTest;
using OpenQA.Selenium.Interactions;

namespace SteamTestNunit.PageObject.Pages
{
    public class SteamHomePage
    {
        private By homePageContentElement => By.XPath("//*[@class = 'home_page_content']");
        private By aboutPageElement => By.XPath("//*[@class='supernav_container']//a[contains(@href, 'about')]");

        private By popUpMenuElement => By.XPath("//*[contains(@class, 'popup_block_new')]//*[contains(@href, 'topsell')]");

        private By noteWorthyElement => By.XPath("//*[@id='noteworthy_tab']//*[@class='pulldown_desktop']");
        private By topSellerElement => By.XPath("//*[@class='popup_menu_item' and contains(@href, 'top')]");

        public bool IsPageOpened()
        {
            return SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(homePageContentElement)).Displayed;
        }

        public void ClickAboutPage()
        {
            var aboutPage = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(aboutPageElement));

            aboutPage.Click();
        }

        public void ClickTopSeller()
        {
            var noteWorthy = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(noteWorthyElement));

            new Actions(SteamConfig.GetChromeInstance())
                .MoveToElement(noteWorthy)
                .Perform();

            var popUpMenu = SteamConfig._wait.Until(drv =>
            {
                var menu = drv.FindElement(popUpMenuElement);
                return menu.Displayed && menu.Enabled ? menu : null;
            });

            popUpMenu.Click();
        }
    }
}