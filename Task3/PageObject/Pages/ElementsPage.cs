using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class ElementsPage : BasePage
    {
        private By elementsPageUniqueElement => By.XPath("//*[@id='RightSide_Advertisement']");
        private By elementsWebTablesPageUniqueElement => By.XPath("//*[@id='searchBox']");
        private Button webTablesTabButton => new Button(By.XPath("//*[@id='item-3']//*[@class='text' and text()='Web Tables']"));
        private Button addButton => new Button(By.XPath("//*[@id='addNewRecordButton']"));
        private Button alertsFrameWindowsTabButton => new Button(By.XPath("//*[@class='element-list collapse show']//*[@id=\"item-0\"]"));
        private Button newTabButton => new Button(By.XPath("//*[@id='tabButton']"));
        private Button elementsTabButton => new Button(By.XPath("//*[@class='header-wrapper' and contains(*//text(), 'Elements')]"));
        private Button linksTabButton => new Button(By.XPath("//*[@class='btn btn-light ' and @id='item-5']//*[text()='Links']"));

        public bool IsElementsPageOpened()
        {
            return IsPageOpened(elementsPageUniqueElement, ConfigReader.FindElementWaitTimeout);
        }
        public bool IsElementsWebTablesPageOpened()
        {
            return IsPageOpened(elementsWebTablesPageUniqueElement, ConfigReader.FindElementWaitTimeout);
        }

        public void ClickWebTablesButton()
        {
            webTablesTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }
        public void ClickAddButton()
        {
            addButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public void ClickAlertsFrameWindowsTabButton()
        {
            alertsFrameWindowsTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public void ClickNewTabButton()
        {
            newTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public void ClickElementsTab()
        {
            elementsTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public void ClickLinksTab()
        {
            linksTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }
    }
}
