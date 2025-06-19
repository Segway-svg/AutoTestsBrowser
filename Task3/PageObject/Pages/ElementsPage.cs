using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class ElementsPage : BasePage
    {
        public ElementsPage() 
        {
            UniquePageLocator = By.XPath("//*[@id='RightSide_Advertisement']");
        }

        private By ElementsWebTablesPageUniqueElement => By.XPath("//*[@id='searchBox']");

        private Button AddButton => new Button(By.XPath("//*[@id='addNewRecordButton']"));

        private Button NewTabButton => new Button(By.XPath("//*[@id='tabButton']"));

        private Button HomeLink => new Button(By.XPath("//*[@id='simpleLink']"));

        //public bool IsElementsWebTablesPageOpened()
        //{
        //    return IsPageOpened(ElementsWebTablesPageUniqueElement, ConfigDataReader.ConfigData.FindElementWaitTimeout);
        //}

        public void ClickAddButton()
        {
            AddButton.Click();
        }

        public void ClickNewTabButton()
        {
            NewTabButton.Click();
        }

        public void ClickHomeLink()
        {
            HomeLink.Click();
        }
    }
}
