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
        private By gamersOnlineElement => By.XPath("//*[@class='online_stat' and contains(*//@class, 'gamers_online')]");
        private By gamersInGameElement => By.XPath("//*[@class='online_stat' and contains(*//@class, 'gamers_in_game')]");

        public SteamAboutPage()
        {
            _wait = new WebDriverWait(Driver.GetChromeInstance(), TimeSpan.FromSeconds(10));
        }

        public bool IsPageOpened()
        {
            return _wait.Until(o => Driver.GetChromeInstance().FindElement(homePageContentElement)).Displayed;
        }

        public bool ClickHomePage()
        {
            var aboutElement = _wait.Until(o => Driver.GetChromeInstance().FindElement(homePageContentElement));

            aboutElement.Click();

            return true;
        }

        public long ConvertPlayersCount(string text)
        {
            string numberStr = new string(text.Where(c => char.IsDigit(c) || c == ',').ToArray()).Trim();

            long number = long.Parse(numberStr.Replace(",", ""));

            return number;
        }

        public bool IsOnlineBiggerThanInGame()
        {
            var gamersOnline = ConvertPlayersCount(_wait.Until(o => Driver.GetChromeInstance().FindElement(gamersOnlineElement)).Text);
            var gamersInGame = ConvertPlayersCount(_wait.Until(o => Driver.GetChromeInstance().FindElement(gamersInGameElement)).Text);

            return gamersOnline > gamersInGame;
        }
    }
}
