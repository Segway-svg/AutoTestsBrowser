using Task3.ConfigData.Configuration;
using Task3.ConfigData.Utils;
using Task3.PageObject.Pages;

namespace Task3.Tests
{
    public class IFrameTest : BaseTest
    {
        [Test]
        public void IframeTest()
        {
            MainPage mainPage = new MainPage();

            Assert.That(mainPage.IsPageOpened(), "Main page did not open");

            mainPage.ClickAlertsButton();

            AlertsFrameWindowPage alertsFrameWindowPage = new AlertsFrameWindowPage();

            Assert.That(alertsFrameWindowPage.IsPageOpened(), "AlertsFrameWindow page did not open");

            alertsFrameWindowPage.ClickNestedFramesTab();

            var childIframeText = FrameUtils.GetFrameWrapperText();
            var parentFrameText = FrameUtils.GetParentFrameText();

            Assert.That(childIframeText == ConfigManager.TestData.ChildFrame, "Incorrect ChildIframeText");
            Assert.That(parentFrameText == ConfigManager.TestData.ParentFrame, "Incorrect ParentFrameText");

            alertsFrameWindowPage.ClickFramesTab();

            var smallFrameText = FrameUtils.GetSmallFrameTextPair();
            var bigFrameText = FrameUtils.GetBigFrameTextPair();

            Assert.That(bigFrameText == smallFrameText, "Different texts");
        }
    }
}
