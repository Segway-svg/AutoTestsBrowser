using OpenQA.Selenium;
using Task3.ConfigData.Utils;

namespace Task3.Elements.Buttons
{
    public class InputField : BaseElement
    {
        public InputField(By locator) : base(locator) { }

        public void FillIn(string text)
        {
            var element = WaitUtils.FindElement(Locator);

            element.SendKeys(text);
        }
    }
}