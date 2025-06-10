using Task3.PageObject.Pages;

namespace Task3.Tests
{
    public class IFrameTest : BaseTest
    {
        [Test]
        public void IframeTest()
        {
            MainPage mainPage = new MainPage();

            Assert.That(mainPage.IsMainPageOpened(), "Main page did not open");

            mainPage.ClickAlertsButton();

            AlertsFrameWindowPage alertsFrameWindowPage = new AlertsFrameWindowPage();

            Assert.That(alertsFrameWindowPage.IsAlertsFrameWindowPageOpened(), "AlertsFrameWindow page did not open");

            alertsFrameWindowPage.ClickNestedFramesTab();

            var childIframeText = alertsFrameWindowPage.GetFrameWrapperText();
            var parentFrameText = alertsFrameWindowPage.GetParentFrameText();

            Assert.That(childIframeText == "Child Iframe", "Incorrect ChildIframeText");
            Assert.That(parentFrameText == "Parent frame", "Incorrect ParentFrameText");

            alertsFrameWindowPage.ClickFramesTab();

            var textList = alertsFrameWindowPage.GetFrameTexts();

            var bigFrameText = textList[0];
            var smallFrameText = textList[1];

            Assert.That(bigFrameText == smallFrameText, "Different texts");
        }
    }
}
