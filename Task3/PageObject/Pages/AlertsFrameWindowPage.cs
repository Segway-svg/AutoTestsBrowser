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
        private Alert alertForm { get; set; } = new Alert();

        public bool IsAlertsFrameWindowPageOpened()
        {
            return IsPageOpened(alertsFrameWindowPageUniqueElement, ConfigReader.DefaultWaitTimeout);
        }

        public void ClickAlertsTab()
        {
            alertsTabButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickAlertsClickMeButton()
        {
            alertsClickMeButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public bool IsAlertsFormClicked()
        {
            var alertText = alertForm.GetText(ConfigReader.FormWaitTimeout);

            return alertText == "You clicked a button";
        }

        public void ClickAlertOk()
        {
            alertForm.ClickOk(ConfigReader.FormWaitTimeout);
        }

        public bool IsAlertClosed()
        {
            return !alertForm.IsPresent(ConfigReader.FormWaitTimeout);
        }
    }
}