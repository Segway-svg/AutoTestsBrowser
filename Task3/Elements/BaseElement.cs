using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Task3.ConfigData;

namespace Task3.Elements
{
    public class BaseElement
    {
        protected By Locator { get; }
        public BaseElement(By locator = null)
        {
            Locator = locator;
        }

        protected WebDriverWait GetWebDriverWait(int seconds)
        {
            return new WebDriverWait(DriverFactory.GetBrowser(), TimeSpan.FromSeconds(seconds));
        }

        protected IWebElement FindElement(int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(drv => drv.FindElement(Locator));
        }

        protected bool IsDisplayed(int seconds)
        {
            try
            {
                return FindElement(seconds).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public string GetText()
        {
            var textBlock = FindElement(ConfigReader.FindElementWaitTimeout);

            return textBlock.Text;
        }

        public void Click(int seconds)
        {
            FindElement(seconds).Click();
        }
    }
}
