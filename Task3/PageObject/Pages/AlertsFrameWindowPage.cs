using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class AlertsFrameWindowPage : BasePage
    {
        private By alertsFrameWindowPageUniqueElement => By.XPath("//*[@id='app']//*[@class='left-pannel']");
        private Button alertsTabButton => new Button(By.XPath("//*[@id='item-1']//*[@class='text' and text()='Alerts']"));
        private Button alertsClickMeButton => new Button(By.XPath("//*[@id='alertButton']"));

        public bool IsAlertsFrameWindowPageOpened()
        {
            return IsPageOpened(alertsFrameWindowPageUniqueElement, ConfigReader.FindElementWaitTimeout);
        }

        public void ClickAlertsTab()
        {
            alertsTabButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public void ClickAlertsClickMeButton()
        {
            alertsClickMeButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public bool IsAlertsFormClicked()
        {
            return IsFormOpened(ConfigReader.FindElementWaitTimeout);
        }
    }
}