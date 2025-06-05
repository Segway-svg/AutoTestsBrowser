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
        }

    }
}
