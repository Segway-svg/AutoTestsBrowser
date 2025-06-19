using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.ConfigData.Configuration;

namespace Task3.PageObject
{
    public abstract class BasePage
    {
        protected By UniquePageLocator { get; set; }
        protected string Name { get; set; }

        public bool IsPageOpened()
        {
            var wait = WaitUtils.GetWebDriverWait(ConfigManager.AppConfig.DefaultWaitTimeout);

            return wait.Until(o => DriverFactory.GetInstance().FindElement(UniquePageLocator)).Displayed;
        }

        protected IWebElement GetElement(By locator)
        {
            var wait = WaitUtils.GetWebDriverWait(ConfigManager.AppConfig.FindElementWaitTimeout);

            return wait.Until(o => DriverFactory.GetInstance().FindElement(locator));
        }

        protected List<IWebElement> GetElements(By locator)
        {
            var wait = WaitUtils.GetWebDriverWait(ConfigManager.AppConfig.FindElementWaitTimeout);

            return wait.Until(o => DriverFactory.GetInstance().FindElements(locator)).ToList();
        }
    }
}
