using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SteamTest;
using SteamTestNunit.PageObject.Objects;

namespace SteamTestNunit.PageObject.Pages
{
    public class TopGamePage
    {
        private By firstGameNameElement => By.XPath("//*[@id='appHubAppName']");
        private By firstGamePriceElement => By.XPath("//*[contains(@class, 'game_area_purchase_game_wrapper')]//*[@class='discount_final_price']");
        private By firstGameReleaseDateElement => By.XPath("//*[@class='release_date']//*[@class='date']");
        public void GetGameInfo()
        {
            GameObject.mainPageGameName = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(firstGameNameElement).Text);

            var price = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElements(firstGamePriceElement).FirstOrDefault()?.Text.Replace(".", "").Replace(" ", ""));

            GameObject.mainPageGameReleaseDate = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(firstGameReleaseDateElement).Text);
        }
    }
}
