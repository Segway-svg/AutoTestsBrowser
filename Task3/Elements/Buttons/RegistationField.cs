using OpenQA.Selenium;
using Task3.ConfigData;

namespace Task3.Elements.Buttons
{
    public class RegistationField : BaseElement
    {
        public RegistationField(By locator) : base(locator) { }

        public void SendKeys(int seconds, string text)
        {
            var element = FindElement(seconds);

            element.SendKeys(text);
        }
    }
}