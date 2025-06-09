using Task3.PageObject.Pages;

namespace Task3.Tests
{
    public class AlertsTest : BaseTest
    {
        [Test]
        public void TestAlerts()
        {
            MainPage mainPage = new MainPage();

            Assert.That(mainPage.IsMainPageOpened(), "Main page did not open");

            mainPage.ClickAlertsButton();

            AlertsFrameWindowPage alertsFrameWindowPage = new AlertsFrameWindowPage();

            Assert.That(alertsFrameWindowPage.IsAlertsFrameWindowPageOpened(), "AlertsFrameWindow page did not open");

            alertsFrameWindowPage.ClickAlertsTab();
            alertsFrameWindowPage.ClickAlertsClickMeButton();
            alertsFrameWindowPage.IsAlertsFormClicked();
            alertsFrameWindowPage.ClickAlertOk();

            Assert.That(alertsFrameWindowPage.IsAlertClosed(), "Alerts from did not open");

            alertsFrameWindowPage.ClickConfirmButton();
            alertsFrameWindowPage.ClickConfirmAlert();
            alertsFrameWindowPage.IsConfirmAlertClicked();
            alertsFrameWindowPage.ClickPromptButton();

            Assert.That(alertsFrameWindowPage.IsAlertTextFormOpened(), "Can't open Alert Text to Enter Form");

            var enteredText = alertsFrameWindowPage.EnterText();
            
            alertsFrameWindowPage.ClickAlertOk();

            var resultText = alertsFrameWindowPage.GetEnteredTextResult().Replace("You entered ", "");

            Assert.That(enteredText == resultText, "Texts are different");
        }
    }
}
