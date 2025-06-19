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
            Name = nameof(ElementsPage);
        }

        private TextBlock ElementsWebTablesPageUniqueElement => new TextBlock(By.XPath("//*[@id='searchBox']"));

        private Button AddButton => new Button(By.XPath("//*[@id='addNewRecordButton']"));

        private Button NewTabButton => new Button(By.XPath("//*[@id='tabButton']"));

        private Button HomeLink => new Button(By.XPath("//*[@id='simpleLink']"));

        public bool IsElementsWebTablesDisplayed()
        {
            return ElementsWebTablesPageUniqueElement.IsDisplayed();
        }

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
