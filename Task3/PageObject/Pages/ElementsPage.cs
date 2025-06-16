using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class ElementsPage : BasePage
    {
        private By ElementsPageUniqueElement => By.XPath("//*[@id='RightSide_Advertisement']");
        private By ElementsWebTablesPageUniqueElement => By.XPath("//*[@id='searchBox']");
        private Button WebTablesTabButton => new Button(By.XPath("//*[@id='item-3']//*[@class='text' and text()='Web Tables']"));
        private Button AddButton => new Button(By.XPath("//*[@id='addNewRecordButton']"));
        private Button AlertsFrameWindowsTabButton => new Button(By.XPath("//*[@class='element-list collapse show']//*[@id=\"item-0\"]"));
        private Button NewTabButton => new Button(By.XPath("//*[@id='tabButton']"));
        private Button ElementsTabButton => new Button(By.XPath("//*[@class='header-wrapper' and contains(*//text(), 'Elements')]"));
        private Button LinksTabButton => new Button(By.XPath("//*[@class='btn btn-light ' and @id='item-5' and contains(*//text(), 'Links')]"));
        private Button HomeLink => new Button(By.XPath("//*[@id='simpleLink']"));
        private By CollpaseShow => By.XPath("//*[@class='element-list collapse show']");

        public bool IsElementsPageOpened()
        {
            return IsPageOpened(ElementsPageUniqueElement, ConfigReader.FindElementWaitTimeout);
        }
        public bool IsElementsWebTablesPageOpened()
        {
            return IsPageOpened(ElementsWebTablesPageUniqueElement, ConfigReader.FindElementWaitTimeout);
        }

        public void ClickWebTablesButton()
        {
            WebTablesTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }
        public void ClickAddButton()
        {
            AddButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public void ClickAlertsFrameWindowsTabButton()
        {
            AlertsFrameWindowsTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public void ClickNewTabButton()
        {
            NewTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public void ClickElementsTab()
        {
            ElementsTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public void ClickLinksTab()
        {
            IsPageOpened(CollpaseShow, ConfigReader.FindElementWaitTimeout);

            LinksTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }
        public void ClickHomeLink()
        {
            HomeLink.Click(ConfigReader.FindElementWaitTimeout);
        }
    }
}
