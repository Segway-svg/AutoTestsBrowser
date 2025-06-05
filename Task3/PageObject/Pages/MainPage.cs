using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class MainPage : BasePage
    {
        private By mainPageUniqueElement => By.XPath("//*[@class='category-cards']");

        private Button alertsButton => new Button(By.XPath("//*[@class='card mt-4 top-card' and *//@fill-rule='evenodd']"));


        public bool IsMainPageOpened()
        {
            return IsPageOpened(mainPageUniqueElement, ConfigReader.MainPageWaitTimeout);
        }

        public void ClickAlertsButton()
        {
            alertsButton.Click(ConfigReader.MainPageWaitTimeout);
        }

    }
}
