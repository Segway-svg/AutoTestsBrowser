using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamTestNunit.PageObject
{
    public class SteamHomePage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        private By homePageContentElement => By.XPath("//*[@class = 'home_page_content']");
        private By aboutPageElement => By.XPath("//*[@class='supernav_container']//a[contains(@href, 'about')]");

        public SteamHomePage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public bool IsPageOpened()
        {
            var element = _driver.FindElement(homePageContentElement);

            return element != null;
        }

        public void ClickAboutPage()
        {
            var aboutElement = _driver.FindElement(aboutPageElement);

            aboutElement.Click();
        }
    }
}
