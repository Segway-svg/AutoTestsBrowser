using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class NewTab : BasePage
    {
        private By newTabUnique => By.XPath("//*[@id='sampleHeading']");

        public bool IsNewTabOpened()
        {
            return IsPageOpened(newTabUnique, ConfigReader.FindElementWaitTimeout);
        }
    }
}
