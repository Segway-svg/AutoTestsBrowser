using Task3.ConfigData.Configuration;
using Task3.ConfigData.Utils;
using Task3.PageObject.Pages;

namespace Task3.Tests
{
    public class AlertsTest : BaseTest
    {
        [Test]
        public void TestAlerts()
        {
            MainPage mainPage = new MainPage();

            Assert.That(mainPage.IsPageOpened(), "Main page did not open");

            mainPage.ClickAlertsButton();

            AlertsFrameWindowPage alertsFrameWindowPage = new AlertsFrameWindowPage();

            Assert.That(alertsFrameWindowPage.IsPageOpened(), "AlertsFrameWindow page did not open");

            alertsFrameWindowPage.ClickAlertsTab();
            alertsFrameWindowPage.ClickAlertsClickMeButton();

            Assert.That(AlertUtil.GetText() == ConfigManager.TestData.ClickedAButton, "AlertsFrame was clicked");
            
            AlertUtil.ClickOk();

            Assert.That(!AlertUtil.IsAlertPresent(), "Alerts from did not open");

            alertsFrameWindowPage.ClickConfirmButton();

            AlertUtil.ClickOk();

            Assert.That(alertsFrameWindowPage.IsConfirmAlertClicked(ConfigManager.TestData.SelectedOk), "Confirm Alert Clicked");

            alertsFrameWindowPage.IsPromptButtonDisplayed();

            alertsFrameWindowPage.ClickPromptButton();

            Assert.That(alertsFrameWindowPage.IsAlertTextFormOpened(ConfigManager.TestData.PlsEnterName), "Can't open Alert Text to Enter Form");

            var inputText = Guid.NewGuid().ToString();

            AlertUtil.SendKeys(inputText);
            
            AlertUtil.ClickOk();

            var resultText = alertsFrameWindowPage.GetEnteredTextResult();

            Assert.That(inputText == resultText, "Texts are different");
        }
    }
}