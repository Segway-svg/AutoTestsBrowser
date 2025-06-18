using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Task3.ConfigData;

namespace Task3.PageObject
{
    public abstract class BasePage
    {
        protected virtual bool IsPageOpened(By locator, int seconds)
        {
            var wait = WaitUtils.GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetInstance().FindElement(locator)).Displayed;
        }

        protected IWebElement GetElement(By locator, int seconds)
        {
            var wait = WaitUtils.GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetInstance().FindElement(locator));
        }

        protected List<IWebElement> GetElements(By locator, int seconds)
        {
            var wait = WaitUtils.GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetInstance().FindElements(locator)).ToList();
        }
    }
}
