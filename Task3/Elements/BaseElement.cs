using OpenQA.Selenium;
using Task3.ConfigData.Logger;
using Task3.ConfigData.Utils;

namespace Task3.Elements
{
    public abstract class BaseElement
    {
        protected By Locator { get; }
        public BaseElement(By locator = null)
        {
            Locator = locator;
        }

        public bool IsDisplayed()
        {
            try
            {
                return WaitUtils.FindElement(Locator).Displayed;
            }
            catch
            {
                FileLogger.Log("Элемент не отображается");
                return false;
            }
        }

        public string GetText()
        {
            var textBlock = WaitUtils.FindElement(Locator);

            return textBlock.Text;
        }

        public string GetAttribute(string attr)
        {
            var el = WaitUtils.FindElement(Locator);

            var text = el.GetAttribute(attr).ToString();

            return text;
        }

        public void Click()
        {
            WaitUtils.FindElement(Locator).Click();
        }
    }
}