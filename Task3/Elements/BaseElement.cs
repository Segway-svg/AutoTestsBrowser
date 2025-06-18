using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Task3.ConfigData;
using Task3.ConfigData.Logger;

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
            return new WebDriverWait(DriverFactory.GetInstance(), TimeSpan.FromSeconds(seconds));
        }

        public IWebElement FindElement(int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(drv => drv.FindElement(Locator));
        }

        public List<IWebElement> FindElements(int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(drv => drv.FindElements(Locator)).ToList();
        }

        protected bool IsDisplayed(int seconds)
        {
            try
            {
                return FindElement(seconds).Displayed;
            }
            catch
            {
                FileLogger.Log("Элемент не отображается");
                return false;
            }
        }

        public virtual string GetText(int seconds)
        {
            var textBlock = FindElement(seconds);

            return textBlock.Text;
        }

        public void Click(int seconds)
        {
            FindElement(seconds).Click();
        }
    }
}