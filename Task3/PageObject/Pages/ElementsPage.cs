using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class ElementsPage : BasePage
    {
        private By elementsPageUniqueElement => By.XPath("//*[@id='RightSide_Advertisement']");
        private By elementsWebTablesPageUniqueElement => By.XPath("//*[@id='searchBox']");
        private Button webTablesTabButton => new Button(By.XPath("//*[@id='item-3']//*[@class='text' and text()='Web Tables']"));
        private Button addButton => new Button(By.XPath("//*[@id='addNewRecordButton']"));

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
    }
}
