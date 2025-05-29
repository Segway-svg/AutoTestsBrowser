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

namespace SteamTestNunit.PageObject
{
    public class FilterTopSellersPage
    {
        private readonly WebDriverWait _wait;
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


        public FilterTopSellersPage()
        {
            _wait = new WebDriverWait(Driver.GetChromeInstance(), TimeSpan.FromSeconds(10));
        }

        public void ClickSteamLinuxCheckbox()
        {
            var steamLinuxCheckbox= _wait.Until(o => Driver.GetChromeInstance().FindElement(SteamLinuxCheckboxElement));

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
            var playersCountBlock = _wait.Until(o => Driver.GetChromeInstance().FindElement(playersCountBlockElement));

            playersCountBlock.Click();

            _wait.Until(d => d.FindElement(TESTTOFIND).GetCssValue("display") == "block");

            var wait = new WebDriverWait(Driver.GetChromeInstance(), TimeSpan.FromSeconds(10));

            wait.Until(ElementHasCssDisplayValue(TESTTOFIND, "block"));

            if (_wait.Until(d => d.FindElement(TESTTOFIND).GetCssValue("display") == "block"))
            {
                Driver.GetChromeInstance().Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

                var coopLan = Driver.GetChromeInstance().FindElement(coopLanElement);

                coopLan.Click();
            }
        }

        public void ClickActionCheckbox()
        {
            var genresBlock = _wait.Until(o => Driver.GetChromeInstance().FindElement(genresBlockElement));

            genresBlock.Click();

            var actionCheckbox = _wait.Until(ExpectedConditions.ElementToBeClickable(actionCheckboxElement));

            actionCheckbox.Click();
        }

        public void IsActionCheclboxSelected()
        {
            var genresBlock = _wait.Until(o => Driver.GetChromeInstance().FindElement(genresBlockElement));

        }

        public bool isSteamLinuxCheckboxSelected()
        {
            var checkboxBlockContent = _wait.Until(o => Driver.GetChromeInstance().FindElement(СheckBoxBlockContentElement));

            var isChecked = checkboxBlockContent.GetAttribute("value")?.Length != 0;

            return isChecked;
        }

        public void GetGameInfo()
        {
            GameObject.filterPageGameName = _wait.Until(o => Driver.GetChromeInstance().FindElements(gameNameElement).FirstOrDefault()?.Text);
            GameObject.filterPageGamePrice = _wait.Until(o => Driver.GetChromeInstance().FindElements(gamePriceElement).FirstOrDefault()?.Text);
            GameObject.filterPageGameReleaseDate = _wait.Until(o => Driver.GetChromeInstance().FindElements(gameReleaseDateElement).FirstOrDefault()?.Text);
        }

        public void ClickFirstGame()
        {
            var searchRows = _wait.Until(o => Driver.GetChromeInstance().FindElements(searchRowsElement).FirstOrDefault());

            searchRows.Click();
        }

        public bool IsPageOpened()
        {
            return _wait.Until(o => Driver.GetChromeInstance().FindElement(UniquePageElement)).Displayed;
        }
    }
}