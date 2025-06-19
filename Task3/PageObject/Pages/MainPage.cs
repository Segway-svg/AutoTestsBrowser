using OpenQA.Selenium;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class MainPage : BasePage
    {
        public MainPage()
        {
            UniquePageLocator = By.XPath("//*[@class='category-cards']");
            Name = nameof(MainPage);
        }

        private Button AlertsButton => new Button(By.XPath("//*[@class='card mt-4 top-card' and contains(*//text(), 'Alerts, Frame & Windows')]"));
        private Button ElementsButton => new Button(By.XPath("//*[@class='card mt-4 top-card' and contains(*//text(), 'Elements')]"));

        public void ClickAlertsButton()
        {
            AlertsButton.Click();
        }

        public void ClickElementsButton()
        {
            ElementsButton.Click();
        }
    }
}
