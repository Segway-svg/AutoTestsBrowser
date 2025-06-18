using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Task3.ConfigData;

namespace Task3.PageObject
{
    public class BasePage
    {
        private WebDriverWait GetWebDriverWait(int seconds)
        {
            return new WebDriverWait(DriverFactory.GetInstance(), TimeSpan.FromSeconds(seconds));
        }

        protected virtual bool IsPageOpened(By locator, int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetInstance().FindElement(locator)).Displayed;
        }

        protected IWebElement GetElement(By locator, int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetInstance().FindElement(locator));
        }

        protected List<IWebElement> GetElements(By locator, int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetInstance().FindElements(locator)).ToList();
        }
    }
}
