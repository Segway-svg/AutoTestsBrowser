using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class MainPage : BasePage
    {
        private By mainPageUniqueElement => By.XPath("//*[@class='category-cards']");

        private Button alertsButton => new Button(By.XPath("//*[@class='card mt-4 top-card' and *//@fill-rule='evenodd']"));
        private Button elementsButton => new Button(By.XPath("//*[@class='card mt-4 top-card' and *//@viewBox='0 0 448 512']"));


        public bool IsMainPageOpened()
        {
            return IsPageOpened(mainPageUniqueElement, ConfigReader.MainPageWaitTimeout);
        }

        public void ClickAlertsButton()
        {
            alertsButton.Click(ConfigReader.MainPageWaitTimeout);
        }

        public void ClickElementsButton()
        {
            elementsButton.Click(ConfigReader.MainPageWaitTimeout);
        }
    }
}
