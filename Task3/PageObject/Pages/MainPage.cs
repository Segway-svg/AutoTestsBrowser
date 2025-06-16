using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class MainPage : BasePage
    {
        private By MainPageUniqueElement => By.XPath("//*[@class='category-cards']");

        private Button AlertsButton => new Button(By.XPath("//*[@class='card mt-4 top-card' and *//@fill-rule='evenodd']"));
        private Button ElementsButton => new Button(By.XPath("//*[@class='card mt-4 top-card' and *//@viewBox='0 0 448 512']"));


        public bool IsMainPageOpened()
        {
            return IsPageOpened(MainPageUniqueElement, ConfigReader.MainPageWaitTimeout);
        }

        public void ClickAlertsButton()
        {
            AlertsButton.Click(ConfigReader.MainPageWaitTimeout);
        }

        public void ClickElementsButton()
        {
            ElementsButton.Click(ConfigReader.MainPageWaitTimeout);
        }
    }
}
