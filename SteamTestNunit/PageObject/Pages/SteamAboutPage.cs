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
    public class SteamAboutPage
    {
        private By homePageContentElement => By.XPath("//*[@class='supernav_container']//a[contains(@data-tooltip-content, 'Store')]");
        private By gamersOnlineElement => By.XPath("//*[@class='online_stat' and contains(*//@class, 'gamers_online')]");
        private By gamersInGameElement => By.XPath("//*[@class='online_stat' and contains(*//@class, 'gamers_in_game')]");

        public bool IsPageOpened()
        {
            return SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(homePageContentElement)).Displayed;
        }

        public void ClickHomePage()
        {
            var aboutElement = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(homePageContentElement));

            aboutElement.Click();
        }

        public long ConvertPlayersCount(string text)
        {
            string numberStr = new string(text.Where(c => char.IsDigit(c) || c == ',').ToArray()).Trim();

            long number = long.Parse(numberStr.Replace(",", ""));

            return number;
        }

        public bool IsOnlineBiggerThanInGame()
        {
            var gamersOnline = ConvertPlayersCount(SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(gamersOnlineElement)).Text);
            var gamersInGame = ConvertPlayersCount(SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(gamersInGameElement)).Text);

            return gamersOnline > gamersInGame;
        }
    }
}
