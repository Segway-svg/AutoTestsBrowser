using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.ConfigData.Configuration;

namespace Task3.PageObject
{
    public abstract class BasePage
    {
        protected By UniquePageLocator { get; set; }

        public virtual bool IsPageOpened()
        {
            var wait = WaitUtils.GetWebDriverWait(ConfigDataReader.ConfigData.DefaultWaitTimeout);

            return wait.Until(o => DriverFactory.GetInstance().FindElement(UniquePageLocator)).Displayed;
        }

        protected IWebElement GetElement(By locator)
        {
            var wait = WaitUtils.GetWebDriverWait(ConfigDataReader.ConfigData.FindElementWaitTimeout);

            return wait.Until(o => DriverFactory.GetInstance().FindElement(locator));
        }

        protected List<IWebElement> GetElements(By locator)
        {
            var wait = WaitUtils.GetWebDriverWait(ConfigDataReader.ConfigData.FindElementWaitTimeout);

            return wait.Until(o => DriverFactory.GetInstance().FindElements(locator)).ToList();
        }
    }
}
