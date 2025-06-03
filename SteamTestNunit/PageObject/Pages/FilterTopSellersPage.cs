using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SteamTest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.Interactions;
using SteamTestNunit.PageObject.Objects;

namespace SteamTestNunit.PageObject.Pages
{
    public class FilterTopSellersPage
    {
        private By firstGameElement => By.XPath("");
        private By СheckBoxBlockContentElement => By.XPath("//*[@id='os']");
        private By UniquePageElement => By.XPath("//*[@class='page_content']");
        private By playersCountBlockElement => By.XPath("//*[@data-collapse-name='category3']");
        private By coopLanElement => By.XPath("//*[@id=\"additional_search_options\"]/div[5]/div[2]/div[9]/span");

        private By SteamLinuxCheckboxElement => By.XPath("//*[contains(@data-collapse-name, 'os')]//*[contains(@data-loc, 'Steam')]");
        private By actionCheckboxElement => By.XPath("//*[@id=\"TagFilter_Container\"]/div[2]/span[1]/span/span[1]");
        private By genresBlockElement => By.XPath("//*[@id='additional_search_options']/div[3]/div[1]");

        private By TESTTOFIND => By.XPath("//*[@id='additional_search_options']/div[5]/div[2]");
        private By searchRowsElement => By.XPath("//*[@id='search_resultsRows']//a");
        private By gameNameElement => By.XPath("//*[@id='search_resultsRows']//span[contains(@class, 'title')]");
        private By gamePriceElement => By.XPath("//*[@id='search_resultsRows']//*[contains(@class, 'discount_final_price')]");
        private By gameReleaseDateElement => By.XPath("//*[@id='search_resultsRows']//*[contains(@class, 'col search_released responsive_secondrow')]");

        public void ClickSteamLinuxCheckbox()
        {
            var steamLinuxCheckbox = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(SteamLinuxCheckboxElement));

            steamLinuxCheckbox.Click();
        }

        public static Func<IWebDriver, bool> ElementHasCssDisplayValue(By locator, string expectedValue)
        {
            return driver =>
            {
                var element = driver.FindElement(locator);
                return element.GetCssValue("display") == expectedValue;
            };
        }

        public void ClickPlayersCountCheckbox()
        {
            var playersCountBlock = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(playersCountBlockElement));

            playersCountBlock.Click();

            SteamConfig._wait.Until(d => d.FindElement(TESTTOFIND).GetCssValue("display") == "block");

            var wait = new WebDriverWait(SteamConfig.GetChromeInstance(), TimeSpan.FromSeconds(10));

            wait.Until(ElementHasCssDisplayValue(TESTTOFIND, "block"));

            if (SteamConfig._wait.Until(d => d.FindElement(TESTTOFIND).GetCssValue("display") == "block"))
            {
                SteamConfig.GetChromeInstance().Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

                var coopLan = SteamConfig.GetChromeInstance().FindElement(coopLanElement);

                coopLan.Click();
            }
        }

        public void ClickActionCheckbox()
        {
            var genresBlock = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(genresBlockElement));

            genresBlock.Click();

            var actionCheckbox = SteamConfig._wait.Until(ExpectedConditions.ElementToBeClickable(actionCheckboxElement));

            actionCheckbox.Click();
        }

        public void IsActionCheclboxSelected()
        {
            var genresBlock = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(genresBlockElement));

        }

        public bool isSteamLinuxCheckboxSelected()
        {
            var checkboxBlockContent = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(СheckBoxBlockContentElement));

            var isChecked = checkboxBlockContent.GetAttribute("value")?.Length != 0;

            return isChecked;
        }

        public void GetGameInfo()
        {
            GameObject.filterPageGameName = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElements(gameNameElement).FirstOrDefault()?.Text);
            GameObject.filterPageGamePrice = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElements(gamePriceElement).FirstOrDefault()?.Text);
            GameObject.filterPageGameReleaseDate = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElements(gameReleaseDateElement).FirstOrDefault()?.Text);
        }

        public void ClickFirstGame()
        {
            var searchRows = SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElements(searchRowsElement).FirstOrDefault());

            searchRows.Click();
        }

        public bool IsPageOpened()
        {
            return SteamConfig._wait.Until(o => SteamConfig.GetChromeInstance().FindElement(UniquePageElement)).Displayed;
        }
    }
}