using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.ConfigData.Configuration;
using Task3.ConfigData.Logger;

namespace Task3.Elements
{
    public abstract class BaseElement
    {
        protected By Locator { get; }
        public BaseElement(By locator = null)
        {
            Locator = locator;
        }

        protected IWebElement FindElement()
        {
            var wait = WaitUtils.GetWebDriverWait(ConfigDataReader.ConfigData.FindElementWaitTimeout);

            return wait.Until(drv => drv.FindElement(Locator));
        }

        protected List<IWebElement> FindElements()
        {
            var wait = WaitUtils.GetWebDriverWait(ConfigDataReader.ConfigData.FindElementWaitTimeout);

            return wait.Until(drv => drv.FindElements(Locator)).ToList();
        }

        protected bool IsDisplayed()
        {
            try
            {
                return FindElement().Displayed;
            }
            catch
            {
                FileLogger.Log("Элемент не отображается");
                return false;
            }
        }

        public string GetText()
        {
            var textBlock = FindElement();

            return textBlock.Text;
        }

        public string GetAttribute(string attr)
        {
            var el = FindElement();

            var text = el.GetAttribute(attr).ToString();

            return text;
        }

        public void Click()
        {
            FindElement().Click();
        }
    }
}