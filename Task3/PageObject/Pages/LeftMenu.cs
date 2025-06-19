using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class LeftMenu : BasePage
    {
        public LeftMenu() 
        {
            UniquePageLocator = By.XPath("//*[@class='element-list collapse show']");
        }  

        private Button WebTablesTabButton => new Button(By.XPath("//*[@id='item-3']//*[@class='text' and text()='Web Tables']"));
        private Button AlertsFrameWindowsTabButton => new Button(By.XPath("//*[@class='element-list collapse show']//*[@id='item-0']"));
        private Button ElementsTabButton => new Button(By.XPath("//*[@class='header-wrapper' and contains(*//text(), 'Elements')]"));
        private Button LinksTabButton => new Button(By.XPath("//*[@class='btn btn-light ' and @id='item-5' and contains(*//text(), 'Links')]"));

        public void ClickWebTablesButton()
        {
            WebTablesTabButton.Click();
        }
        public void ClickAlertsFrameWindowsTabButton()
        {
            AlertsFrameWindowsTabButton.Click();
        }
        public void ClickElementsTab()
        {
            ElementsTabButton.Click();
        }

        public void ClickLinksTab()
        {
            LinksTabButton.Click();
        }
    }
}
