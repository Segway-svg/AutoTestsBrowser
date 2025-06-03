using OpenQA.Selenium;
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
            GameObject.mainPageGameName = SteamConfig.Wait.Until(o => SteamConfig.GetChromeInstance().FindElement(firstGameNameElement).Text);

            var price = SteamConfig.Wait.Until(o => SteamConfig.GetChromeInstance().FindElements(firstGamePriceElement).FirstOrDefault()?.Text.Replace(".", "").Replace(" ", ""));

            GameObject.mainPageGameReleaseDate = SteamConfig.Wait.Until(o => SteamConfig.GetChromeInstance().FindElement(firstGameReleaseDateElement).Text);
        }
    }
}
