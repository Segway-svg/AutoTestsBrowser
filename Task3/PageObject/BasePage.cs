using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Task3.ConfigData;

namespace Task3.PageObject
{
    public class BasePage
    {
        private WebDriverWait GetWebDriverWait(int seconds)
        {
            return new WebDriverWait(DriverFactory.GetBrowser(), TimeSpan.FromSeconds(seconds));
        }

        protected bool IsPageOpened(By locator, int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetBrowser().FindElement(locator)).Displayed;
        }

        protected IWebElement GetElement(By locator, int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetBrowser().FindElement(locator));
        }

        protected List<IWebElement> GetElements(By locator, int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetBrowser().FindElements(locator)).ToList();
        }
    }
}
