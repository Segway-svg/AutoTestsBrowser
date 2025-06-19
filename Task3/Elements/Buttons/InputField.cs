using OpenQA.Selenium;
using Task3.ConfigData;

namespace Task3.Elements.Buttons
{
    public class InputField : BaseElement
    {
        public InputField(By locator) : base(locator) { }

        public void FillIn(string text)
        {
            var element = FindElement();

            element.SendKeys(text);
        }
    }
}