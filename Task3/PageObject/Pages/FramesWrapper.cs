using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class FramesWrapper : BasePage
    {
        FrameWrapperElement FrameWrapperEl { get; set; } = new FrameWrapperElement(By.XPath("//*[@id='sampleHeading']"));
        private string BigFrameId { get; set; } = "frame1";
        private string SmallFrameId { get; set; } = "frame2";

        public string GetBigFrameTextPair()
        {
            EnterFrame(BigFrameId);

            var text = FrameWrapperEl.FindElement().Text;

            ExitFrame();

            return text;
        }

        public string GetSmallFrameTextPair()
        {
            EnterFrame(SmallFrameId);

            var text = FrameWrapperEl.FindElement().Text;

            ExitFrame();

            return text;
        }

        public void EnterFrame(string frameId)
        {
            DriverFactory.GetInstance().SwitchTo().Frame(frameId);

        }

        public void ExitFrame()
        {
            DriverFactory.GetInstance().SwitchTo().DefaultContent();
        }
    }
}
