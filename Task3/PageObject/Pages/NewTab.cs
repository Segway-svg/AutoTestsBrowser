using OpenQA.Selenium;
using Task3.ConfigData.Configuration;

namespace Task3.PageObject.Pages
{
    public class NewTab : BasePage
    {
        public NewTab() 
        {
            UniquePageLocator = By.XPath("//*[@id='sampleHeading']");
            Name = nameof(NewTab);
        }
    }
}
