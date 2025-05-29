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
        //private By coopLanElement => By.XPath("//*[@id=\"additional_search_options\"]/div[5]/div[2]/div[7]");
        //private By coopLanElement => By.XPath("//*[@id='additional_search_options']/div[5]/div[2]/div[8]/span/span/span[1]");
        //private By coopLanElement => By.XPath("//*[@id=\"additional_search_options\"]/div[5]/div[2]/div[9]");
        private By coopLanElement => By.XPath("//*[@id=\"additional_search_options\"]/div[5]/div[2]/div[9]/span");

        private By SteamLinuxCheckboxElement => By.XPath("//*[contains(@data-collapse-name, 'os')]//*[contains(@data-loc, 'Steam')]");




        private By TESTTOFIND => By.XPath("//*[@id='additional_search_options']/div[5]/div[2]");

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
                //var coopLan = _wait.Until(drv =>
                //{
                //    var element = drv.FindElement(coopLanElement);
                //    return element.Displayed && element.Enabled ? element : null;
                //});

                //var coopLan = _wait.Until(ExpectedConditions.ElementToBeClickable(coopLanElement));

                //new Actions(Driver.GetChromeInstance())
                //    .MoveToElement(coopLan)
                //    .Perform();

                Driver.GetChromeInstance().Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

                var coopLan = Driver.GetChromeInstance().FindElement(coopLanElement);

                coopLan.Click();
            }
        }

        public bool isSteamLinuxCheckboxSelected()
        {
            var checkboxBlockContent = _wait.Until(o => Driver.GetChromeInstance().FindElement(СheckBoxBlockContentElement));

            var isChecked = checkboxBlockContent.GetAttribute("value")?.Length != 0;

            return isChecked;
        }

        public bool IsPageOpened()
        {
            return _wait.Until(o => Driver.GetChromeInstance().FindElement(UniquePageElement)).Displayed;
        }
    }
}