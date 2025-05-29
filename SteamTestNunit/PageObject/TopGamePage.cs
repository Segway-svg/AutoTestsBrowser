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
    public class TopGamePage
    {
        private readonly WebDriverWait _wait;
        private By firstGameNameElement => By.XPath("//*[@id='appHubAppName']");
        //TODO FirstOrDef FindElementS
        private By firstGamePriceElement => By.XPath("//*[contains(@class, 'game_area_purchase_game_wrapper')]//*[@class='discount_final_price']");
        private By firstGameReleaseDateElement => By.XPath("//*[@class='release_date']//*[@class='date']");


        public TopGamePage()
        {
            _wait = new WebDriverWait(Driver.GetChromeInstance(), TimeSpan.FromSeconds(10));
        }

        public void GetGameInfo()
        {
            GameObject.mainPageGameName = _wait.Until(o => Driver.GetChromeInstance().FindElement(firstGameNameElement).Text);
            
            var price = _wait.Until(o => Driver.GetChromeInstance().FindElements(firstGamePriceElement).FirstOrDefault()?.Text.Replace(".", "").Replace(" ", ""));

            if (price == "Бесплатные")
                GameObject.mainPageGamePrice = "Бесплатно";
            else
                GameObject.mainPageGamePrice = price;
            

            GameObject.mainPageGameReleaseDate = _wait.Until(o => Driver.GetChromeInstance().FindElement(firstGameReleaseDateElement).Text);
        }
    }
}
